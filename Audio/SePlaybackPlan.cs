using UnityEngine;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// 長さ・フェードアウト付き SE 再生の段取り (<see cref="SeManager.PlaySeAsync"/> が使う)。
    /// 鳴る長さは「フェードを除く長さ + フェード」で、クリップ全長を超える指定は全長で止める。
    /// </summary>
    public readonly struct SePlaybackPlan
    {
        /// <summary>フェードに入るまで元の音量で鳴らす秒数</summary>
        public float FullVolumeSeconds { get; }

        /// <summary>フェードアウトの秒数。0 はフェードしない</summary>
        public float FadeSeconds { get; }

        /// <summary>呼び出し側が元の音量の区間を待つか (長さ指定か鳴り終わり待ちのとき)</summary>
        public bool WaitsFullVolume { get; }

        /// <summary>呼び出し側がフェードの終わりまで待つか</summary>
        public bool WaitsFade { get; }

        /// <summary>フェード無しで全長より短く止めるか</summary>
        public bool StopsEarly { get; }

        /// <summary>
        /// フェードを始めるまでの待ち (呼び出し側が待たない場合に、後ろで音の終わりに合わせて始めるため)
        /// </summary>
        public float FadeDelaySeconds => WaitsFullVolume ? 0f : FullVolumeSeconds;

        private SePlaybackPlan(float fullVolumeSeconds, float fadeSeconds, bool waitsFullVolume, bool waitsFade, bool stopsEarly)
        {
            FullVolumeSeconds = fullVolumeSeconds;
            FadeSeconds = fadeSeconds;
            WaitsFullVolume = waitsFullVolume;
            WaitsFade = waitsFade;
            StopsEarly = stopsEarly;
        }

        /// <summary>
        /// クリップ長と指定から段取りを決める。
        /// フェードアウトだけの指定では待たず、フェードは音の終わりに合わせて後ろで掛ける
        /// </summary>
        /// <param name="clipLength">クリップ長 (秒、ピッチ 1 前提)。0 以下は不明</param>
        /// <param name="seconds">フェードを除いて鳴らす長さ (秒)。0 以下はクリップ全長</param>
        /// <param name="fadeOut">フェードアウトの長さ (秒)。0 以下はフェードしない</param>
        /// <param name="waitUntilEnd">鳴り終わり (フェードの終わり) まで待つか</param>
        public static SePlaybackPlan Create(float clipLength, float seconds, float fadeOut, bool waitUntilEnd)
        {
            // 長さが読めないときは長さ・フェードを掛けられない (鳴り終わり待ちは SeManager が再生状態を見て待つ)
            if (clipLength <= 0f) return default;

            var fadeSeconds = Mathf.Max(0f, fadeOut);
            var playSeconds = seconds > 0f ? Mathf.Min(seconds + fadeSeconds, clipLength) : clipLength;
            fadeSeconds = Mathf.Min(fadeSeconds, playSeconds);
            var waitsFullVolume = seconds > 0f || waitUntilEnd;
            var stopsEarly = fadeSeconds <= 0f && playSeconds < clipLength;
            return new SePlaybackPlan(playSeconds - fadeSeconds, fadeSeconds, waitsFullVolume, waitUntilEnd && fadeSeconds > 0f, stopsEarly);
        }
    }
}
