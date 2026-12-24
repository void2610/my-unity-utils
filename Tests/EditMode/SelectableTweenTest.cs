using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>
    /// SelectableTween の検証。生成した後で大きさを変えた要素が、選択を外したときに元の大きさへ戻らないことと、パッドで選ばせない部品がマウスに反応することを固定する
    /// </summary>
    [TestFixture]
    public class SelectableTweenTest
    {
        private GameObject _gameObject;
        private SelectableTween _tween;

        [SetUp]
        public void SetUp()
        {
            _gameObject = new GameObject(nameof(SelectableTweenTest));
            _tween = _gameObject.AddComponent<SelectableTween>();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_gameObject);

        [Test]
        public void SetDefaultScaleですぐにその大きさになる()
        {
            _tween.SetDefaultScale(2f);

            Assert.That(_gameObject.transform.localScale, Is.EqualTo(Vector3.one * 2f));
        }

        [Test]
        public void SetDefaultScaleの後は元に戻す先がその大きさになる()
        {
            _tween.SetDefaultScale(2f);
            _gameObject.transform.localScale = Vector3.one * 2.2f;

            // 無効にするとアニメーションなしで基準の大きさへ戻す
            _tween.SetTweenEnabled(false);

            Assert.That(_gameObject.transform.localScale, Is.EqualTo(Vector3.one * 2f));
        }

        [UnityTest]
        public IEnumerator パッドで選ばせない部品は_マウスで指している間だけ大きくなる()
        {
            AddButton(Navigation.Mode.None);

            _tween.OnPointerEnter(null);
            yield return null;
            Assert.That(_gameObject.transform.localScale.x, Is.EqualTo(1.1f).Within(0.001f));

            _tween.OnPointerExit(null);
            yield return null;
            Assert.That(_gameObject.transform.localScale.x, Is.EqualTo(1f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator パッドで選べる部品は_マウスで指しただけでは変わらない()
        {
            AddButton(Navigation.Mode.Automatic);

            _tween.OnPointerEnter(null);
            yield return null;

            Assert.That(_gameObject.transform.localScale, Is.EqualTo(Vector3.one));
        }

        private void AddButton(Navigation.Mode mode)
        {
            _gameObject.AddComponent<Button>().navigation = new Navigation { mode = mode };
            // 待たずに終わりの大きさを見られるよう、尺を 0 にする
            var serialized = new SerializedObject(_tween);
            serialized.FindProperty("duration").floatValue = 0f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
