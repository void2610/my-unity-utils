using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>画面のキーボードで打つときの、コントローラーの割り当てを固定する</summary>
    [TestFixture]
    public class ScreenKeyboardActionsTest
    {
        private static InputActionMap Map => AssetDatabase.FindAssets("ScreenKeyboard t:InputActionAsset")
            .Select(guid => AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetDatabase.GUIDToAssetPath(guid))).Single(asset => asset.name == "ScreenKeyboard").FindActionMap(ScreenKeyboard.MAP, true);

        [TestCase("Move", "<Gamepad>/leftStick", "<Gamepad>/dpad")]
        [TestCase("Type", "<Gamepad>/buttonSouth")]
        [TestCase("Erase", "<Gamepad>/buttonWest")]
        [TestCase("Assist", "<Gamepad>/buttonNorth")]
        [TestCase("PreviousPage", "<Gamepad>/leftShoulder")]
        [TestCase("NextPage", "<Gamepad>/rightShoulder")]
        [TestCase("Back", "<Gamepad>/leftTrigger")]
        [TestCase("Forward", "<Gamepad>/rightTrigger")]
        [TestCase("Done", "<Gamepad>/start", "<Gamepad>/buttonEast")]
        public void 割り当て(string action, params string[] paths)
        {
            Assert.That(Map.FindAction(action, true).bindings.Select(binding => binding.effectivePath), Is.EquivalentTo(paths));
        }
    }
}
