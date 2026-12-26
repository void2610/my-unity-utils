using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>uGUI の InputField と TextMeshPro の TMP_InputField を、同じ口で読み書きできることを固定する</summary>
    [TestFixture]
    public class TypingFieldTest
    {
        private GameObject _object;

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_object);

        private T Place<T>() where T : Component
        {
            _object = new GameObject("Field", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(T));
            return _object.GetComponent<T>();
        }

        // 打ち始めるのは次の描画の前なので、EditMode では打っている印を直に立てる
        private static void Focus<T>(T field) => typeof(T).GetField("m_AllowInput", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(field, true);

        [Test]
        public void 打っていない欄と_欄でない物は_打てない()
        {
            Assert.IsFalse(TypingField.Of(null).IsActive);
            Place<Button>();
            Assert.IsFalse(TypingField.Of(_object).IsActive);
            Object.DestroyImmediate(_object);
            Place<InputField>();
            Assert.IsFalse(TypingField.Of(_object).IsActive);
        }

        [Test]
        public void uGUIの欄に書き込む()
        {
            var field = Place<InputField>();
            field.characterLimit = 5;
            Focus(field);
            var typing = TypingField.Of(_object);
            Assert.IsTrue(typing.IsActive);
            Assert.AreEqual(5, typing.Limit);
            var changed = string.Empty;
            field.onValueChanged.AddListener(text => changed = text);
            typing.Write(new TypedText("ミズ", 1, 1));
            Assert.AreEqual(("ミズ", "ミズ"), (field.text, changed));
            Assert.AreEqual((1, 1), (typing.Typed.Anchor, typing.Typed.Caret));
        }

        [Test]
        public void TextMeshProの欄に書き込む()
        {
            var field = Place<TMP_InputField>();
            field.textComponent = new GameObject("Text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            field.textComponent.transform.SetParent(_object.transform, false);
            Focus(field);
            var typing = TypingField.Of(_object);
            Assert.IsTrue(typing.IsActive);
            Assert.AreEqual(0, typing.Limit);
            var changed = string.Empty;
            field.onValueChanged.AddListener(text => changed = text);
            typing.Write(new TypedText("ミズ", 1, 1));
            Assert.AreEqual(("ミズ", "ミズ"), (field.text, changed));
            Assert.AreEqual((1, 1), (typing.Typed.Anchor, typing.Typed.Caret));
        }

        [Test]
        public void 書き込めない欄には_打てない()
        {
            var field = Place<InputField>();
            Focus(field);
            field.readOnly = true;
            Assert.IsFalse(TypingField.Of(_object).IsActive);
        }
    }
}
