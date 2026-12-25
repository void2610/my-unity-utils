using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// InputAction の割り当てから、入力アイコンを引くキーを求める。
    /// パッドは XInput / DualShock などの派生レイアウトも "gamepad/" にまとめるので、アイコンはパッド 1 種類分を用意すればよい。
    /// 左右の修飾キーも "keyboard/shift" のように 1 つにまとめる。
    /// キー割り当ての変更 (ApplyBindingOverride) とバインディングマスク (キーマップの切り替え) を反映する
    /// </summary>
    public static class KeyGuideResolver
    {
        private const string KEYBOARD = "keyboard";
        private const string MOUSE = "mouse";
        private const string GAMEPAD = "gamepad";

        /// <summary>
        /// action の割り当てからキーを求める。action に無ければ fallbacks を順に試す (Cancel 経由で閉じる操作など)。
        /// バインディングマスクは各 action の属するマップ、無ければアセットのものを使う
        /// </summary>
        public static KeyGuideKeys Resolve(InputAction action, bool isGamepad, params InputAction[] fallbacks)
        {
            var keys = Find(action, isGamepad, DefaultMaskOf(action));
            if (!keys.IsEmpty || fallbacks == null) return keys;
            foreach (var fallback in fallbacks)
            {
                keys = Find(fallback, isGamepad, DefaultMaskOf(fallback));
                if (!keys.IsEmpty) return keys;
            }
            return KeyGuideKeys.Empty;
        }

        /// <summary>マップに設定していないマスクで引くときに使う。mask が null ならマスクを掛けない</summary>
        public static KeyGuideKeys ResolveWithMask(InputAction action, bool isGamepad, InputBinding? mask, params InputAction[] fallbacks)
        {
            var keys = Find(action, isGamepad, mask);
            if (!keys.IsEmpty || fallbacks == null) return keys;
            foreach (var fallback in fallbacks)
            {
                keys = Find(fallback, isGamepad, mask);
                if (!keys.IsEmpty) return keys;
            }
            return KeyGuideKeys.Empty;
        }

        /// <summary>
        /// バインディングのパス 1 つをキーにする。今のデバイス種別で押せないパスなら null。
        /// "*/{Cancel}" のような使い道で指したパスは、そのデバイスの代表のボタンに引き直す
        /// </summary>
        public static string ToKey(string path, bool isGamepad)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (path.StartsWith("*/{", StringComparison.Ordinal) && path.EndsWith("}", StringComparison.Ordinal)) return FromUsage(path[3..^1], isGamepad);
            if (path[0] != '<') return null;

            var close = path.IndexOf('>');
            if (close < 0) return null;
            var slash = path.IndexOf('/', close);
            if (slash < 0 || slash == path.Length - 1) return null;

            var kind = KindOf(path.Substring(1, close - 1), isGamepad);
            return kind == null ? null : $"{kind}/{WithoutSide(path[(slash + 1)..].ToLowerInvariant())}";
        }

        private static string WithoutSide(string control) => control switch
        {
            "leftshift" or "rightshift" => "shift",
            "leftctrl" or "rightctrl" => "ctrl",
            "leftalt" or "rightalt" => "alt",
            _ => control
        };

        private static InputBinding? DefaultMaskOf(InputAction action)
        {
            var map = action?.actionMap;
            return map?.bindingMask ?? map?.asset?.bindingMask;
        }

        private static KeyGuideKeys Find(InputAction action, bool isGamepad, InputBinding? mask)
        {
            if (action == null) return KeyGuideKeys.Empty;
            var bindings = action.bindings;

            // キーボードとマウスの両方に割り当てがあればキーボードを見せる。1 周目でマウス以外、2 周目でマウスも探す
            for (var pass = 0; pass < 2; pass++)
            {
                var allowMouse = pass == 1;
                for (var i = 0; i < bindings.Count; i++)
                {
                    var binding = bindings[i];
                    if (binding.isPartOfComposite) continue;

                    var keys = binding.isComposite ? FromComposite(bindings, i, isGamepad, mask) : new KeyGuideKeys(KeyOf(binding, isGamepad, mask));
                    if (keys.IsEmpty) continue;
                    if (!allowMouse && IsMouse(keys.Main)) continue;
                    return keys;
                }
                if (isGamepad) break;
            }
            return KeyGuideKeys.Empty;
        }

        // 修飾キー付きの複合バインディング (OneModifier / TwoModifiers) は修飾キーと本体を組で返す。
        // それ以外の複合 (2DVector など) は向きごとのキーを 1 つに絞れないので扱わない
        private static KeyGuideKeys FromComposite(ReadOnlyArray<InputBinding> bindings, int compositeIndex, bool isGamepad, InputBinding? mask)
        {
            string main = null;
            string modifier = null;
            var hasModifierPart = false;
            for (var i = compositeIndex + 1; i < bindings.Count && bindings[i].isPartOfComposite; i++)
            {
                var part = bindings[i];
                var isMainPart = IsPart(part, "binding");
                var isModifierPart = IsPart(part, "modifier") || IsPart(part, "modifier1");
                hasModifierPart |= isModifierPart;
                if (!isMainPart && !isModifierPart) continue;

                var key = KeyOf(part, isGamepad, mask);
                if (key == null) continue;
                if (isMainPart) main = key;
                else modifier = key;
            }

            if (main == null || (hasModifierPart && modifier == null)) return KeyGuideKeys.Empty;
            return new KeyGuideKeys(main, modifier);
        }

        private static bool IsPart(InputBinding binding, string partName) => string.Equals(binding.name, partName, StringComparison.OrdinalIgnoreCase);

        private static string KeyOf(InputBinding binding, bool isGamepad, InputBinding? mask)
        {
            if (mask.HasValue && !mask.Value.Matches(binding)) return null;
            return ToKey(binding.effectivePath, isGamepad);
        }

        private static string KindOf(string layout, bool isGamepad)
        {
            if (isGamepad) return IsBasedOn(layout, "Gamepad") ? GAMEPAD : null;
            if (IsBasedOn(layout, "Keyboard")) return KEYBOARD;
            return IsBasedOn(layout, "Mouse") ? MOUSE : null;
        }

        private static bool IsBasedOn(string layout, string baseLayout) =>
            string.Equals(layout, baseLayout, StringComparison.OrdinalIgnoreCase) || InputSystem.IsFirstLayoutBasedOnSecond(layout, baseLayout);

        private static bool IsMouse(string key) => key.StartsWith(MOUSE + "/", StringComparison.Ordinal);

        private static string FromUsage(string usage, bool isGamepad)
        {
            // Submit / Cancel はキーボードのレイアウトで複数のキーが持ちうるため、代表のキーを決めておく
            if (string.Equals(usage, "Cancel", StringComparison.OrdinalIgnoreCase)) return isGamepad ? $"{GAMEPAD}/buttoneast" : $"{KEYBOARD}/escape";
            if (string.Equals(usage, "Submit", StringComparison.OrdinalIgnoreCase)) return isGamepad ? $"{GAMEPAD}/buttonsouth" : $"{KEYBOARD}/enter";
            if (!isGamepad) return null;

            foreach (var control in InputSystem.LoadLayout("Gamepad").controls)
            {
                foreach (var controlUsage in control.usages)
                {
                    if (string.Equals(controlUsage.ToString(), usage, StringComparison.OrdinalIgnoreCase)) return $"{GAMEPAD}/{control.name.ToString().ToLowerInvariant()}";
                }
            }
            return null;
        }
    }
}
