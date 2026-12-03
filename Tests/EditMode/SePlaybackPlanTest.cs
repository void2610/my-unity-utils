using NUnit.Framework;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>
    /// 長さ・フェードアウト付き SE 再生の段取り (<see cref="SePlaybackPlan"/>) の検証
    /// </summary>
    [TestFixture]
    public class SePlaybackPlanTest
    {
        [Test]
        public void フェードだけの指定は待たずにクリップの終わりに合わせて後ろでフェードする()
        {
            var plan = SePlaybackPlan.Create(clipLength: 5f, seconds: 0f, fadeOut: 1f, waitUntilEnd: false);
            Assert.That(plan.WaitsFullVolume, Is.False);
            Assert.That(plan.WaitsFade, Is.False);
            Assert.That(plan.FadeSeconds, Is.EqualTo(1f));
            Assert.That(plan.FadeDelaySeconds, Is.EqualTo(4f));
        }

        [Test]
        public void 長さとフェードを指定すると長さの分だけ待ちフェードは後ろで掛ける()
        {
            var plan = SePlaybackPlan.Create(clipLength: 10f, seconds: 4f, fadeOut: 1f, waitUntilEnd: false);
            Assert.That(plan.WaitsFullVolume, Is.True);
            Assert.That(plan.FullVolumeSeconds, Is.EqualTo(4f));
            Assert.That(plan.WaitsFade, Is.False);
            Assert.That(plan.FadeSeconds, Is.EqualTo(1f));
            Assert.That(plan.FadeDelaySeconds, Is.EqualTo(0f));
        }

        [Test]
        public void 鳴り終わり待ちはフェードの終わりまで待つ()
        {
            var plan = SePlaybackPlan.Create(clipLength: 10f, seconds: 4f, fadeOut: 1f, waitUntilEnd: true);
            Assert.That(plan.WaitsFullVolume, Is.True);
            Assert.That(plan.FullVolumeSeconds, Is.EqualTo(4f));
            Assert.That(plan.WaitsFade, Is.True);
        }

        [Test]
        public void 全長を超える長さは全長で止めフェードはその内側に収める()
        {
            var plan = SePlaybackPlan.Create(clipLength: 3f, seconds: 4f, fadeOut: 1f, waitUntilEnd: false);
            Assert.That(plan.FullVolumeSeconds, Is.EqualTo(2f));
            Assert.That(plan.FadeSeconds, Is.EqualTo(1f));
        }

        [Test]
        public void フェード無しで全長より短い長さはその場で止める()
        {
            var plan = SePlaybackPlan.Create(clipLength: 5f, seconds: 2f, fadeOut: 0f, waitUntilEnd: false);
            Assert.That(plan.WaitsFullVolume, Is.True);
            Assert.That(plan.FullVolumeSeconds, Is.EqualTo(2f));
            Assert.That(plan.StopsEarly, Is.True);
        }

        [Test]
        public void 鳴り終わり待ちだけなら全長を待ち途中で止めない()
        {
            var plan = SePlaybackPlan.Create(clipLength: 5f, seconds: 0f, fadeOut: 0f, waitUntilEnd: true);
            Assert.That(plan.WaitsFullVolume, Is.True);
            Assert.That(plan.FullVolumeSeconds, Is.EqualTo(5f));
            Assert.That(plan.StopsEarly, Is.False);
            Assert.That(plan.FadeSeconds, Is.EqualTo(0f));
        }

        [Test]
        public void 指定が無ければ鳴らすだけで待たない()
        {
            var plan = SePlaybackPlan.Create(clipLength: 5f, seconds: 0f, fadeOut: 0f, waitUntilEnd: false);
            Assert.That(plan.WaitsFullVolume, Is.False);
            Assert.That(plan.FadeSeconds, Is.EqualTo(0f));
            Assert.That(plan.StopsEarly, Is.False);
        }

        [Test]
        public void クリップ長が不明なら長さもフェードも掛けない()
        {
            var plan = SePlaybackPlan.Create(clipLength: 0f, seconds: 2f, fadeOut: 1f, waitUntilEnd: true);
            Assert.That(plan.FadeSeconds, Is.EqualTo(0f));
            Assert.That(plan.StopsEarly, Is.False);
            Assert.That(plan.WaitsFullVolume, Is.False);
        }
    }
}
