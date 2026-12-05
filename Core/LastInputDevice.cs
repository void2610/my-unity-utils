using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

namespace Void2610.UnityTemplate
{
    /// <summary>最後に操作した入力がゲームパッドか (マウス・キーボード・タッチなら false)。操作説明の出し分けに使う</summary>
    public static class LastInputDevice
    {
        public static bool IsGamepad { get; private set; }

        /// <summary>ゲームパッドとそれ以外が入れ替わったときに流れる</summary>
        public static event Action Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize()
        {
            IsGamepad = false;
            Changed = null;
            InputSystem.onEvent -= OnInputEvent;
            InputSystem.onEvent += OnInputEvent;
        }

        private static void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
        {
            if (eventPtr.type != StateEvent.Type && eventPtr.type != DeltaStateEvent.Type) return;
            var isGamepad = device is Gamepad;
            if (isGamepad == IsGamepad) return;
            // スティックの遊びの揺れで切り替わらないよう、ゲームパッドはボタンを押し込んだときだけ数える
            if (isGamepad ? !HasPressedButton(eventPtr) : !HasChangedControl(eventPtr)) return;
            IsGamepad = isGamepad;
            Changed?.Invoke();
        }

        private static bool HasPressedButton(InputEventPtr eventPtr)
        {
            foreach (var control in eventPtr.EnumerateChangedControls())
            {
                if (control is ButtonControl button && button.ReadValueFromEvent(eventPtr) >= button.pressPointOrDefault) return true;
            }
            return false;
        }

        // 接続直後などの値の変わらない通知では切り替えない
        private static bool HasChangedControl(InputEventPtr eventPtr)
        {
            using var enumerator = eventPtr.EnumerateChangedControls().GetEnumerator();
            return enumerator.MoveNext();
        }
    }
}
