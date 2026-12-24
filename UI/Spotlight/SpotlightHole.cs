using UnityEngine;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// SpotlightMask の暗幕で明るく抜く場所。Space のローカル座標で表した矩形を、Space と同じ向きのまま Padding だけ広げて抜く
    /// </summary>
    public readonly struct SpotlightHole
    {
        public RectTransform Space { get; }
        public Rect Rect { get; }
        /// <summary>矩形より広げる横と縦の量 (暗幕のローカル座標。両側の合計)</summary>
        public Vector2 Padding { get; }
        /// <summary>穴の外側に付くぼかしの幅 (暗幕のローカル座標)。null なら暗幕に設定した幅</summary>
        public float? EdgeWidth { get; }
        /// <summary>穴の中のクリックを下へ通すか。押してほしい場所は通し、見せるだけの場所は通さない</summary>
        public bool PassesClicks { get; }

        public SpotlightHole(RectTransform space, Rect rect, Vector2 padding = default, float? edgeWidth = null, bool passesClicks = true)
        {
            Space = space;
            Rect = rect;
            Padding = padding;
            EdgeWidth = edgeWidth;
            PassesClicks = passesClicks;
        }

        /// <summary>目標とその子 (アイコンと文字の帯など) をまとめて囲む穴</summary>
        public static SpotlightHole Around(RectTransform target, Vector2 padding = default, float? edgeWidth = null, bool passesClicks = true)
        {
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(target);
            return new SpotlightHole(target, new Rect(bounds.min, bounds.size), padding, edgeWidth, passesClicks);
        }
    }
}
