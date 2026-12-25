using NUnit.Framework;
using UnityEngine.InputSystem;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>KeyGuideResolver が割り当てから入力アイコンのキーを引けることを固定する</summary>
    [TestFixture]
    public class KeyGuideResolverTest
    {
        private InputActionMap _map;

        [SetUp]
        public void SetUp() => _map = new InputActionMap("Test");

        [TearDown]
        public void TearDown() => _map.Dispose();

        private InputAction AddAction(params string[] paths)
        {
            var action = _map.AddAction($"Action{_map.actions.Count}", InputActionType.Button);
            foreach (var path in paths) action.AddBinding(path);
            return action;
        }

        [TestCase("<Keyboard>/tab", false, ExpectedResult = "keyboard/tab")]
        [TestCase("<Keyboard>/shift", false, ExpectedResult = "keyboard/shift")]
        [TestCase("<Keyboard>/leftShift", false, ExpectedResult = "keyboard/shift")]
        [TestCase("<Keyboard>/rightCtrl", false, ExpectedResult = "keyboard/ctrl")]
        [TestCase("<Keyboard>/leftAlt", false, ExpectedResult = "keyboard/alt")]
        [TestCase("<Gamepad>/leftShoulder", true, ExpectedResult = "gamepad/leftshoulder")]
        [TestCase("<Mouse>/rightButton", false, ExpectedResult = "mouse/rightbutton")]
        [TestCase("<Gamepad>/buttonSouth", true, ExpectedResult = "gamepad/buttonsouth")]
        [TestCase("<XInputController>/leftStick/up", true, ExpectedResult = "gamepad/leftstick/up")]
        [TestCase("<DualShockGamepad>/buttonWest", true, ExpectedResult = "gamepad/buttonwest")]
        [TestCase("*/{Cancel}", false, ExpectedResult = "keyboard/escape")]
        [TestCase("*/{Cancel}", true, ExpectedResult = "gamepad/buttoneast")]
        [TestCase("*/{Submit}", false, ExpectedResult = "keyboard/enter")]
        [TestCase("*/{Submit}", true, ExpectedResult = "gamepad/buttonsouth")]
        [TestCase("<Keyboard>/space", true, ExpectedResult = null)]
        [TestCase("<Gamepad>/start", false, ExpectedResult = null)]
        [TestCase("<Mouse>/leftButton", true, ExpectedResult = null)]
        [TestCase("<Touchscreen>/press", false, ExpectedResult = null)]
        [TestCase("", false, ExpectedResult = null)]
        public string パスからキーを引く(string path, bool isGamepad) => KeyGuideResolver.ToKey(path, isGamepad);

        [Test]
        public void 今のデバイスの割り当てを選ぶ()
        {
            var action = AddAction("<Gamepad>/start", "<Keyboard>/escape");
            Assert.That(KeyGuideResolver.Resolve(action, false).Main, Is.EqualTo("keyboard/escape"));
            Assert.That(KeyGuideResolver.Resolve(action, true).Main, Is.EqualTo("gamepad/start"));
        }

        [Test]
        public void キーボードとマウスの両方にあればキーボードを選ぶ()
        {
            var action = AddAction("<Mouse>/leftButton", "<Keyboard>/enter");
            Assert.That(KeyGuideResolver.Resolve(action, false).Main, Is.EqualTo("keyboard/enter"));
        }

        [Test]
        public void マウスだけならマウスを選ぶ()
        {
            var action = AddAction("<Mouse>/leftButton", "<Gamepad>/buttonSouth");
            Assert.That(KeyGuideResolver.Resolve(action, false).Main, Is.EqualTo("mouse/leftbutton"));
        }

        [Test]
        public void 割り当ての変更を反映する()
        {
            var action = AddAction("<Keyboard>/s");
            action.ApplyBindingOverride(0, "<Keyboard>/q");
            Assert.That(KeyGuideResolver.Resolve(action, false).Main, Is.EqualTo("keyboard/q"));
        }

        [Test]
        public void マップのバインディングマスクで絞る()
        {
            var action = _map.AddAction("Masked", InputActionType.Button);
            action.AddBinding("<Keyboard>/a", groups: "Novel");
            action.AddBinding("<Keyboard>/b", groups: "PcGame");

            _map.bindingMask = InputBinding.MaskByGroup("PcGame");
            Assert.That(KeyGuideResolver.Resolve(action, false).Main, Is.EqualTo("keyboard/b"));

            Assert.That(KeyGuideResolver.ResolveWithMask(action, false, InputBinding.MaskByGroup("Novel")).Main, Is.EqualTo("keyboard/a"));
        }

        [Test]
        public void 修飾キー付きの割り当ては修飾キーも返す()
        {
            var action = _map.AddAction("Save", InputActionType.Button);
            action.AddCompositeBinding("OneModifier")
                .With("Modifier", "<Keyboard>/ctrl")
                .With("Binding", "<Keyboard>/s");
            action.AddBinding("<Gamepad>/select");

            var keyboard = KeyGuideResolver.Resolve(action, false);
            Assert.That(keyboard.Main, Is.EqualTo("keyboard/s"));
            Assert.That(keyboard.Modifier, Is.EqualTo("keyboard/ctrl"));

            var gamepad = KeyGuideResolver.Resolve(action, true);
            Assert.That(gamepad.Main, Is.EqualTo("gamepad/select"));
            Assert.That(gamepad.Modifier, Is.Null);
        }

        [Test]
        public void 方向の複合バインディングは使わない()
        {
            var action = _map.AddAction("Move", InputActionType.Value);
            action.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            Assert.That(KeyGuideResolver.Resolve(action, false).IsEmpty, Is.True);
        }

        [Test]
        public void 割り当てが無ければ代わりのアクションを試す()
        {
            var hide = AddAction("<Keyboard>/h");
            var cancel = AddAction("*/{Cancel}");
            Assert.That(KeyGuideResolver.Resolve(hide, true, cancel).Main, Is.EqualTo("gamepad/buttoneast"));
            Assert.That(KeyGuideResolver.Resolve(hide, false, cancel).Main, Is.EqualTo("keyboard/h"));
        }

        [Test]
        public void アクションが無ければ空()
        {
            Assert.That(KeyGuideResolver.Resolve(null, false).IsEmpty, Is.True);
        }
    }
}
