using UnityEngine;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// 長さ・フェードアウト付き SE 再生の段取り (<see cref="SeManager.PlaySeWithFadeOut"/> が使う)。
    /// 鳴る長さは「フェードを除く長さ + フェード」で、クリップ全長を超える指定は全長で止める。
    /// </summary>
    public readonly struct SePlaybackPlan
    {
        /// <summary>鳴らし始めからフェード (フェード無しなら停止) に入るまでの秒数</summary>
        public float FullVolumeSeconds { get; }

        /// <summary>フェードアウトの秒数。0 はフェードしない</summary>
        public float FadeSeconds { get; }

        /// <summary>SeManager がフェードか停止で終わりを掛けるか (false ならクリップの終わりまでそのまま鳴る)</summary>
        public bool EndsBySeManager { get; }

        private SePlaybackPlan(float fullVolumeSeconds, float fadeSeconds, bool endsBySeManager)
        {
            FullVolumeSeconds = fullVolumeSeconds;
            FadeSeconds = fadeSeconds;
            EndsBySeManager = endsBySeManager;
        }

        /// <summary>
        /// クリップ長と指定から段取りを決める。フェードアウトだけの指定ではフェードを音の終わりに合わせる
        /// </summary>
        /// <param name="clipLength">クリップ長 (秒、ピッチ 1 前提)。0 以下は不明</param>
        /// <param name="seconds">フェードを除いて鳴らす長さ (秒)。0 以下はクリップ全長</param>
        /// <param name="fadeOut">フェードアウトの長さ (秒)。0 以下はフェードしない</param>
        public static SePlaybackPlan Create(float clipLength, float seconds, float fadeOut)
        {
            // 長さが読めないときは切る位置もフェードの始まりも決まらないので、そのまま鳴らす
            if (clipLength <= 0f) return default;

            var fadeSeconds = Mathf.Max(0f, fadeOut);
            var playSeconds = seconds > 0f ? Mathf.Min(seconds + fadeSeconds, clipLength) : clipLength;
            fadeSeconds = Mathf.Min(fadeSeconds, playSeconds);
            return new SePlaybackPlan(playSeconds - fadeSeconds, fadeSeconds, fadeSeconds > 0f || playSeconds < clipLength);
        }
    }
}
