using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Void2610.UnityTemplate
{
    /// <summary>いま打っている 1 行の入力欄。uGUI の InputField と TextMeshPro の TMP_InputField を、同じ口で読み書きする</summary>
    public readonly struct TypingField
    {
        /// <summary>選んでいて、打っている欄。無ければ IsActive が偽の物を返す</summary>
        public static TypingField Current => EventSystem.current ? Of(EventSystem.current.currentSelectedGameObject) : default;

        /// <summary>打てるか。欄が閉じると偽になる</summary>
        public bool IsActive => _plain ? _plain.isFocused : _rich && _rich.isFocused;
        /// <summary>打てる字数。0 なら上限が無い</summary>
        public int Limit => _plain ? _plain.characterLimit : _rich.characterLimit;
        /// <summary>欄が空のときに見せる薄い案内</summary>
        public string Hint => LabelText.Read(_plain ? _plain.placeholder : _rich.placeholder);
        /// <summary>中身と、文字の位置</summary>
        public TypedText Typed => _plain
            ? new TypedText(_plain.text, _plain.selectionAnchorPosition, _plain.selectionFocusPosition)
            : new TypedText(_rich.text, _rich.selectionStringAnchorPosition, _rich.selectionStringFocusPosition);

        private readonly InputField _plain;
        private readonly TMP_InputField _rich;

        private TypingField(InputField plain, TMP_InputField rich)
        {
            _plain = plain;
            _rich = rich;
        }

        /// <summary>target に付いた、打っている欄。打っていないか、書き込めない欄なら IsActive が偽の物を返す</summary>
        public static TypingField Of(GameObject target)
        {
            if (!target) return default;
            if (target.TryGetComponent<TMP_InputField>(out var rich)) return rich.isFocused && !rich.readOnly ? new TypingField(null, rich) : default;
            return target.TryGetComponent<InputField>(out var plain) && plain.isFocused && !plain.readOnly ? new TypingField(plain, null) : default;
        }

        /// <summary>中身と文字の位置を書き換える。欄の onValueChanged も呼ばれる</summary>
        public void Write(TypedText typed)
        {
            if (_plain)
            {
                _plain.text = typed.Text;
                (_plain.selectionAnchorPosition, _plain.selectionFocusPosition) = (typed.Anchor, typed.Caret);
                _plain.ForceLabelUpdate();
                return;
            }
            _rich.text = typed.Text;
            (_rich.selectionStringAnchorPosition, _rich.selectionStringFocusPosition) = (typed.Anchor, typed.Caret);
            _rich.ForceLabelUpdate();
        }

        /// <summary>打つのを終える。打った字は残し、欄の onEndEdit が呼ばれる</summary>
        public void End()
        {
            if (_plain) _plain.DeactivateInputField();
            else _rich.DeactivateInputField();
        }
    }
}
