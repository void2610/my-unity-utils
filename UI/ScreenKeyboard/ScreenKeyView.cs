using JetBrains.Annotations;
using LitMotion;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// 画面のキーボードの鍵 1 つ。Button にすると、指で押したときに選ぶ物が移り、打っている欄が閉じてしまう。
    /// 音などの手応えは Pressed を購読して足す
    /// </summary>
    public sealed class ScreenKeyView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image face;
        [Tooltip("Text か TextMeshPro")]
        [SerializeField] private Graphic label;
        [Tooltip("同じことができるボタンの絵 (KeyGuideIcon など)。使わないなら空")]
        [SerializeField, CanBeNull] private GameObject key;
        [SerializeField] private Color faceColor = Color.white;
        [SerializeField] private Color chosenColor = Color.yellow;
        [Tooltip("押した瞬間の大きさ。1 なら動かさない")]
        [SerializeField, Range(0.5f, 1f)] private float pressedScale = 0.92f;

        public RectTransform Face => face.rectTransform;
        public Observable<Unit> Pressed => _pressed;
        private const float RETURN_SECONDS = 0.22f;

        private readonly Subject<Unit> _pressed = new();
        private MotionHandle _motion;

        public void SetLabel(string text) => LabelText.Write(label, text);

        /// <summary>同じことができるボタンの絵を添えるか</summary>
        public void ShowKey(bool shown)
        {
            if (key) key.SetActive(shown);
        }

        /// <summary>開いている面の鍵を、面の色で示す</summary>
        public void Choose(bool chosen) => face.color = chosen ? chosenColor : faceColor;

        /// <summary>押す。コントローラーのボタンで打つときも、画面の鍵が縮んで見える</summary>
        public void Press()
        {
            if (pressedScale < 1f)
            {
                _motion.TryCancel();
                _motion = LMotion.Create(pressedScale, 1f, RETURN_SECONDS).WithEase(Ease.OutBack).WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                    .Bind(scale => transform.localScale = Vector3.one * scale);
            }
            _pressed.OnNext(Unit.Default);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) Press();
        }

        private void OnDestroy()
        {
            _motion.TryCancel();
            _pressed.Dispose();
        }
    }
}
