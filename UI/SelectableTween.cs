using System.Collections.Generic;
using LitMotion;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// LitMotionを使用した選択状態アニメーション
    /// EventSystemの選択状態に応じたスケールアニメーションを提供。
    /// パッドで選ばせない (Navigation が None の) 部品には選択が届かないので、マウスで指している間だけ大きくする
    /// </summary>
    public class SelectableTween : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("トゥイーン設定")]
        [SerializeField] private float scale = 1.1f;
        [SerializeField] private float duration = 0.1f;
        [SerializeField] private Ease easeType = Ease.OutQuad;

        private float _defaultScale = 1.0f;
        private readonly List<MotionHandle> _motionHandles = new();

        /// <summary>
        /// スケールを元に戻す
        /// </summary>
        public void ResetScale()
        {
            CancelAllMotions();
            var handle = transform.ScaleTo(Vector3.one * _defaultScale, duration, easeType, ignoreTimeScale: true);
            _motionHandles.Add(handle);
        }

        /// <summary>
        /// 即座にスケールを設定（アニメーションなし）
        /// </summary>
        /// <param name="newScale">設定するスケール</param>
        public void SetScale(float newScale)
        {
            CancelAllMotions();
            transform.localScale = Vector3.one * newScale;
        }

        /// <summary>
        /// 選択を外したときに戻る基準のスケールを変え、すぐにその大きさにする。
        /// 生成した後で大きさを変える要素 (ワールドマップのボスのノードなど) は、Awake で覚えた元の大きさへ戻らないようにこれを使う
        /// </summary>
        public void SetDefaultScale(float newDefaultScale)
        {
            CancelAllMotions();
            _defaultScale = newDefaultScale;
            transform.localScale = Vector3.one * _defaultScale;
        }

        /// <summary>
        /// アニメーション設定を更新
        /// </summary>
        /// <param name="newScale">新しいスケール値</param>
        /// <param name="newDuration">新しいアニメーション時間</param>
        /// <param name="newEase">新しいイージングタイプ</param>
        public void UpdateTweenSettings(float newScale = -1f, float newDuration = -1f, Ease newEase = Ease.Linear)
        {
            if (newScale > 0) scale = newScale;
            if (newDuration > 0) duration = newDuration;
            if (newEase != Ease.Linear) easeType = newEase;
        }

        /// <summary>
        /// 有効/無効を設定
        /// </summary>
        /// <param name="enabled">有効にするかどうか</param>
        public void SetTweenEnabled(bool enabled)
        {
            this.enabled = enabled;
            if (!enabled)
            {
                CancelAllMotions();
                transform.localScale = Vector3.one * _defaultScale;
            }
        }

        private void CancelAllMotions()
        {
            foreach (var handle in _motionHandles)
            {
                handle.TryCancel();
            }
            _motionHandles.Clear();
        }

        /// <summary>
        /// 選択時のアニメーション
        /// </summary>
        public void OnSelect(BaseEventData eventData)
        {
            ScaleUp();
        }

        /// <summary>
        /// 選択解除時のアニメーション
        /// </summary>
        public void OnDeselect(BaseEventData eventData)
        {
            ResetScale();
        }

        /// <summary>
        /// マウスで指したとき
        /// </summary>
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (TryGetComponent<Selectable>(out var selectable) && selectable.IsMouseOnly() && selectable.IsInteractable()) ScaleUp();
        }

        /// <summary>
        /// マウスを外したとき。指している間に押せなくなっていても、大きさは戻す
        /// </summary>
        public void OnPointerExit(PointerEventData eventData)
        {
            if (TryGetComponent<Selectable>(out var selectable) && selectable.IsMouseOnly()) ResetScale();
        }

        private void ScaleUp()
        {
            CancelAllMotions();
            var handle = transform.ScaleTo(Vector3.one * _defaultScale * scale, duration, easeType, ignoreTimeScale: true);
            _motionHandles.Add(handle);
        }

        private void Awake()
        {
            _defaultScale = transform.localScale.x;
        }

        // 選ばれたまま非表示になると OnDeselect が届かないので、次に出たときに拡大したまま残らないようにする
        private void OnDisable()
        {
            CancelAllMotions();
            transform.localScale = Vector3.one * _defaultScale;
        }

        private void OnDestroy()
        {
            CancelAllMotions();
        }
    }
}
