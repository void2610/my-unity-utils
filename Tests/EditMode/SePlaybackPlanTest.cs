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
        public void フェードだけの指定はクリップの終わりに合わせてフェードする()
        {
            var plan = SePlaybackPlan.Create(clipLength: 5f, seconds: 0f, fadeOut: 1f);
            Assert.That(plan.EndsBySeManager, Is.True);
            Assert.That(plan.FullVolumeSeconds, Is.EqualTo(4f));
            Assert.That(plan.FadeSeconds, Is.EqualTo(1f));
        }

        [Test]
        public void 長さとフェードを指定すると長さの後にフェードして止める()
        {
            var plan = SePlaybackPlan.Create(clipLength: 10f, seconds: 2.5f, fadeOut: 1f);
            Assert.That(plan.EndsBySeManager, Is.True);
            Assert.That(plan.FullVolumeSeconds, Is.EqualTo(2.5f));
            Assert.That(plan.FadeSeconds, Is.EqualTo(1f));
        }

        [Test]
        public void 全長を超える長さは全長で止めフェードはその内側に収める()
        {
            var plan = SePlaybackPlan.Create(clipLength: 3f, seconds: 4f, fadeOut: 1f);
            Assert.That(plan.FullVolumeSeconds, Is.EqualTo(2f));
            Assert.That(plan.FadeSeconds, Is.EqualTo(1f));
        }

        [Test]
        public void フェード無しで全長より短い長さはその長さで止める()
        {
            var plan = SePlaybackPlan.Create(clipLength: 5f, seconds: 2f, fadeOut: 0f);
            Assert.That(plan.EndsBySeManager, Is.True);
            Assert.That(plan.FullVolumeSeconds, Is.EqualTo(2f));
            Assert.That(plan.FadeSeconds, Is.EqualTo(0f));
        }

        [Test]
        public void 長さもフェードも無ければ最後までそのまま鳴らす()
        {
            var plan = SePlaybackPlan.Create(clipLength: 5f, seconds: 0f, fadeOut: 0f);
            Assert.That(plan.EndsBySeManager, Is.False);
        }

        [Test]
        public void クリップ長が不明なら長さもフェードも掛けない()
        {
            var plan = SePlaybackPlan.Create(clipLength: 0f, seconds: 2f, fadeOut: 1f);
            Assert.That(plan.EndsBySeManager, Is.False);
        }
    }
}
