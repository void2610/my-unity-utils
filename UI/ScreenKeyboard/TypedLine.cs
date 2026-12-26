using LitMotion;
using UnityEngine;
using UnityEngine.UI;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// 打っている 1 行。文字の位置に縦線を立て、選んでいる所に色を敷き、字数と上限を添える。長い行は、文字の位置が見える所まで送る。
    /// 字の部品は Text でも TextMeshPro でもよい
    /// </summary>
    public sealed class TypedLine : MonoBehaviour
    {
        [SerializeField] private RectTransform window;
        [SerializeField] private RectTransform strip;
        [SerializeField] private Graphic label;
        [SerializeField] private Graphic hint;
        [SerializeField] private Graphic count;
        [SerializeField] private Image caret;
        [SerializeField] private RectTransform selection;
        // 文字の位置の線が点いて消える 1 回りの秒数
        private const float BLINK_SECONDS = 1f;
        private const float FULL_SCALE = 1.3f;
        private const float FULL_SECONDS = 0.25f;

        private MotionHandle _full;
        private TypedText _typed;
        private float _movedAt;

        public void SetHint(string text) => LabelText.Write(hint, text);

        /// <summary>中身を写す。limit が 0 なら字数を出さない</summary>
        public void Show(TypedText typed, int limit)
        {
            _typed = typed;
            _movedAt = Time.unscaledTime;
            LabelText.Write(label, typed.Text);
            hint.enabled = typed.Text.Length == 0;
            LabelText.Write(count, limit > 0 ? $"{typed.Text.Length} / {limit}" : string.Empty);
            Arrange();
        }

        /// <summary>もう打てないことを、字数を弾ませて知らせる</summary>
        public void ShowFull()
        {
            _full.TryCancel();
            _full = LMotion.Create(FULL_SCALE, 1f, FULL_SECONDS).WithEase(Ease.OutBack).WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .Bind(scale => count.transform.localScale = Vector3.one * scale);
        }

        private void Arrange()
        {
            var at = XOf(_typed.Caret);
            var width = XOf(_typed.Text.Length);
            var thickness = caret.rectTransform.rect.width;
            var room = window.rect.width - thickness;
            var x = Mathf.Clamp(strip.anchoredPosition.x, -at, room - at);
            // 行の終わりより先までは送らない
            strip.anchoredPosition = new Vector2(Mathf.Clamp(x, Mathf.Min(0f, room - width), 0f), 0f);
            // 幅の無い枠は、左の端に重なったときに RectMask2D が外してしまうので、字の枠にも幅を持たせる
            Span(label.rectTransform, 0f, width);
            Span(selection, XOf(_typed.Start), XOf(_typed.End));
            Span(caret.rectTransform, at, at + thickness);
        }

        // 行の左の端から測った from と to の間に置く
        private static void Span(RectTransform part, float from, float to)
        {
            part.sizeDelta = new Vector2(to - from, part.sizeDelta.y);
            part.anchoredPosition = new Vector2((from + to) / 2f, 0f);
        }

        private float XOf(int index) => LabelText.WidthOf(label, _typed.Text[..index]);

        private void OnRectTransformDimensionsChange()
        {
            if (_typed.Text != null) Arrange();
        }

        private void Update()
        {
            caret.enabled = !_typed.Selecting && Mathf.Repeat(Time.unscaledTime - _movedAt, BLINK_SECONDS) < BLINK_SECONDS / 2f;
        }

        private void OnDestroy() => _full.TryCancel();
    }
}
