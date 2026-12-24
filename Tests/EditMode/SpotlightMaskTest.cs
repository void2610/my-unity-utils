using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>
    /// SpotlightMask に複数の穴を開けたときの、穴ごとのクリックの通し方を固定する
    /// </summary>
    [TestFixture]
    public class SpotlightMaskTest
    {
        private static readonly Vector2 BUTTON_POSITION = new(300f, 200f);
        private static readonly Vector2 HINT_POSITION = new(-300f, -200f);
        private static readonly Vector2 CURTAIN_SIZE = new(1920f, 1080f);
        private static readonly Vector2 TARGET_SIZE = new(100f, 40f);

        private GameObject _root;
        private SpotlightMask _mask;
        private RectTransform _button;
        private RectTransform _hint;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject(nameof(SpotlightMaskTest), typeof(RectTransform));
            _button = CreateChild("Button", BUTTON_POSITION, TARGET_SIZE);
            _hint = CreateChild("Hint", HINT_POSITION, TARGET_SIZE);
            _mask = CreateChild("Curtain", Vector2.zero, CURTAIN_SIZE).gameObject.AddComponent<SpotlightMask>();
            // 暗幕が無効の間は動きを挟まず、その場で穴の状態が決まる
            _mask.gameObject.SetActive(false);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        [Test]
        public void 見せるだけの穴はクリックを受け止め_押させる穴だけが下へ通す()
        {
            _mask.OpenHoles(SpotlightHole.Around(_button), SpotlightHole.Around(_hint, passesClicks: false));

            Assert.IsFalse(IsBlockedAt(BUTTON_POSITION));
            Assert.IsTrue(IsBlockedAt(HINT_POSITION));
            Assert.IsTrue(IsBlockedAt(Vector2.zero));
        }

        [Test]
        public void 照らす場所を減らすと_挙げなかった穴は閉じる()
        {
            _mask.OpenHoles(SpotlightHole.Around(_button), SpotlightHole.Around(_hint));
            Assert.IsFalse(IsBlockedAt(HINT_POSITION));

            _mask.OpenHoles(SpotlightHole.Around(_button));

            Assert.IsFalse(IsBlockedAt(BUTTON_POSITION));
            Assert.IsTrue(IsBlockedAt(HINT_POSITION));
        }

        [Test]
        public void 暗幕を消すと_開いていた穴も閉じる()
        {
            _mask.OpenHoles(SpotlightHole.Around(_button));

            _mask.Hide();

            Assert.IsFalse(_mask.IsHoleOpen);
        }

        [Test]
        public void 上限より多くの穴は開けられない()
        {
            var holes = Enumerable.Repeat(SpotlightHole.Around(_button), SpotlightMask.MAX_HOLES + 1).ToArray();

            Assert.Throws<ArgumentException>(() => _mask.OpenHoles(holes));
        }

        private bool IsBlockedAt(Vector2 position) => _mask.IsRaycastLocationValid(position, null);

        private RectTransform CreateChild(string childName, Vector2 position, Vector2 size)
        {
            var child = (RectTransform)new GameObject(childName, typeof(RectTransform)).transform;
            child.SetParent(_root.transform, false);
            child.anchoredPosition = position;
            child.sizeDelta = size;
            return child;
        }
    }
}
