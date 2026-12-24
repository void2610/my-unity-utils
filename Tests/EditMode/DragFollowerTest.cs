using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>
    /// DragFollower の離し方ごとの戻り方を固定する
    /// </summary>
    [TestFixture]
    public class DragFollowerTest
    {
        private static readonly Vector2 HOME_POSITION = new(10f, 20f);
        private static readonly Vector2 RELEASE_POSITION = new(300f, -150f);
        private static readonly Vector3 SLOT_POSITION = new(-80f, 40f, 0f);
        private const float RETURN_TIMEOUT_SECONDS = 2f;

        private GameObject _parent;
        private DragFollower _follower;
        private CanvasGroup _group;

        [SetUp]
        public void SetUp()
        {
            _parent = new GameObject(nameof(DragFollowerTest), typeof(RectTransform));
            var element = new GameObject("Element", typeof(RectTransform), typeof(CanvasGroup));
            element.transform.SetParent(_parent.transform, false);
            ((RectTransform)element.transform).anchoredPosition = HOME_POSITION;
            _group = element.GetComponent<CanvasGroup>();
            _follower = element.AddComponent<DragFollower>();
            _follower.PickUp(new PointerEventData(null) { position = RELEASE_POSITION });
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_parent);

        [Test]
        public void 掴むとポインタに付いていきレイキャストを通す()
        {
            Assert.That(AnchoredPosition, Is.EqualTo(RELEASE_POSITION));
            Assert.That(_group.blocksRaycasts, Is.False);
        }

        [Test]
        public void 受け取り先に収めるとその位置に残り後片付けでホームへ戻る()
        {
            _follower.Place(SLOT_POSITION);

            Assert.That(_follower.transform.position, Is.EqualTo(SLOT_POSITION));
            Assert.That(_follower.IsHeld, Is.False);

            _follower.SnapHome();

            Assert.That(AnchoredPosition, Is.EqualTo(HOME_POSITION));
        }

        [UnityTest]
        public IEnumerator 置き損ねると掴んだ場所へすべって戻り着いてから再び掴める()
        {
            var landed = false;
            _follower.Return(() => landed = true);

            // 戻りの途中は掴ませない
            Assert.That(_group.blocksRaycasts, Is.False);
            var deadline = Time.realtimeSinceStartup + RETURN_TIMEOUT_SECONDS;
            while (!landed && Time.realtimeSinceStartup < deadline) yield return null;

            Assert.That(landed, Is.True);
            Assert.That(AnchoredPosition, Is.EqualTo(HOME_POSITION));
            Assert.That(_group.blocksRaycasts, Is.True);
        }

        [Test]
        public void 打ち切るとホームへ戻すが入力の可否は呼び出し側に任せる()
        {
            _follower.SnapHome();

            Assert.That(AnchoredPosition, Is.EqualTo(HOME_POSITION));
            Assert.That(_group.blocksRaycasts, Is.False);
        }

        [Test]
        public void ホームへ置いた後に動かされても打ち切りでホームへ置き直す()
        {
            // 次の出題で打ち切られた後に、前の問題の落下演出がホームから動かす順序
            _follower.SnapHome();
            ((RectTransform)_follower.transform).anchoredPosition = RELEASE_POSITION;

            _follower.SnapHome();

            Assert.That(AnchoredPosition, Is.EqualTo(HOME_POSITION));
        }

        [Test]
        public void 掴んだ点を保つ設定では掴んだ場所がポインタに付いたまま動く()
        {
            _follower.SnapHome();
            SetOption("keepGrabPoint");
            var grabbedAt = new Vector2(5f, -3f);

            _follower.PickUp(new PointerEventData(null) { pressPosition = HOME_POSITION + grabbedAt, position = RELEASE_POSITION });

            Assert.That(AnchoredPosition, Is.EqualTo(RELEASE_POSITION - grabbedAt));
        }

        [Test]
        public void ルートCanvasへ持ち上げた要素は離すと元の親に戻り後片付けで並び順も戻る()
        {
            _follower.SnapHome();
            var canvas = new GameObject("Canvas", typeof(Canvas));
            try
            {
                _parent.transform.SetParent(canvas.transform, false);
                new GameObject("Front", typeof(RectTransform)).transform.SetParent(_parent.transform, false);
                SetOption("liftToRootCanvas");

                _follower.Lift();
                Assert.That(_follower.transform.parent, Is.EqualTo(canvas.transform));

                _follower.Place(SLOT_POSITION);
                Assert.That(_follower.transform.parent, Is.EqualTo(_parent.transform));
                Assert.That(_follower.transform.position, Is.EqualTo(SLOT_POSITION));

                _follower.SnapHome();
                Assert.That(_follower.transform.GetSiblingIndex(), Is.EqualTo(0));
                Assert.That(AnchoredPosition, Is.EqualTo(HOME_POSITION));
            }
            finally
            {
                _parent.transform.SetParent(null, false);
                Object.DestroyImmediate(canvas);
            }
        }

        private void SetOption(string property)
        {
            var serialized = new SerializedObject(_follower);
            serialized.FindProperty(property).boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private Vector2 AnchoredPosition => ((RectTransform)_follower.transform).anchoredPosition;
    }
}
