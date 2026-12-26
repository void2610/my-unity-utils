#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.HID;
using UnityEngine.InputSystem.LowLevel;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// macOS で、キーボードを兼ねるパッド (Xbox Elite Series 2 など) を「入力監視」の許可なしで使えるようにする。置くだけで効く
    ///
    /// Input System はパッドを HID から読むが、キーボードを兼ねるパッドの入力は、許可の無いアプリには渡らない。
    /// その間だけ、許可の要らない GameController から読んだ入力を、代わりのパッドとして Input System へ流す
    /// </summary>
    internal static class MacGamepadBridge
    {
        private const string LIBRARY = "GameControllerBridge";
        private const string HID_INTERFACE = "HID";

        private static readonly List<Gamepad> _pads = new();
        private static readonly List<GamepadState> _states = new();
        private static readonly List<Gamepad> _replacedPads = new();
        private static readonly HashSet<int> _checkedDeviceIds = new();
        private static int _connectedCount;

        [DllImport(LIBRARY, EntryPoint = "GameControllerBridge_IsHidBlocked")]
        private static extern int IsHidBlocked();

        [DllImport(LIBRARY, EntryPoint = "GameControllerBridge_Count")]
        private static extern int CountPads();

        [DllImport(LIBRARY, EntryPoint = "GameControllerBridge_Read")]
        private static extern int ReadPad(int index, out GamepadState state);

        [DllImport(LIBRARY, EntryPoint = "GameControllerBridge_Supports")]
        private static extern int IsSupported(int vendorId, int productId);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            try
            {
                CountPads();
            }
            catch (DllNotFoundException e)
            {
                Debug.LogWarning($"[MacGamepadBridge] ライブラリが無いので、許可の無いパッドは使えません: {e.Message}");
                return;
            }
            InputSystem.onBeforeUpdate += Poll;
        }

        private static void Poll()
        {
            var count = CountPads();
            if (count != _connectedCount)
            {
                _connectedCount = count;
                ReplacePads(count > 0 && IsHidBlocked() != 0 ? count : 0);
            }
            if (_pads.Count == 0) return;

            DisableReplacedPads();
            for (var i = 0; i < _pads.Count; i++)
            {
                // 触っていない間も送ると、最後に触った入力がパッドのままになる
                if (ReadPad(i, out var state) == 0 || IsSame(state, _states[i])) continue;
                _states[i] = state;
                InputSystem.QueueStateEvent(_pads[i], state);
            }
        }

        private static void ReplacePads(int count)
        {
            foreach (var pad in _pads) InputSystem.RemoveDevice(pad);
            _pads.Clear();
            _states.Clear();
            foreach (var pad in _replacedPads)
            {
                if (pad.added) InputSystem.EnableDevice(pad);
            }
            _replacedPads.Clear();
            _checkedDeviceIds.Clear();
            if (count == 0) return;

            for (var i = 0; i < count; i++)
            {
                _pads.Add(InputSystem.AddDevice<Gamepad>($"MacGamepad{i}"));
                _states.Add(default);
            }
            Debug.Log($"[MacGamepadBridge] 「入力監視」の許可が無いので、パッド {count} 台を GameController から読みます");
        }

        // 塞がれていないパッドは HID からも届くので、同じ入力が二重にならないよう、代わりのある HID のパッドを止める
        private static void DisableReplacedPads()
        {
            foreach (var pad in Gamepad.all)
            {
                if (pad.description.interfaceName != HID_INTERFACE || !_checkedDeviceIds.Add(pad.deviceId)) continue;
                var descriptor = HID.HIDDeviceDescriptor.FromJson(pad.description.capabilities);
                if (IsSupported(descriptor.vendorId, descriptor.productId) == 0) continue;
                InputSystem.DisableDevice(pad);
                _replacedPads.Add(pad);
            }
        }

        private static bool IsSame(in GamepadState a, in GamepadState b)
        {
            return a.buttons == b.buttons && a.leftStick == b.leftStick && a.rightStick == b.rightStick
                && Mathf.Approximately(a.leftTrigger, b.leftTrigger) && Mathf.Approximately(a.rightTrigger, b.rightTrigger);
        }
    }
}
#endif
