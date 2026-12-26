using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>画面のキーボードの Prefab を、どのゲームに置いても打てる形に保つ</summary>
    [TestFixture]
    public class ScreenKeyboardPrefabTest
    {
        // 同じ名前の Prefab をゲームの側も持つので、割り当てと同じフォルダの物を開く
        private static string Folder => AssetDatabase.FindAssets("ScreenKeyboard t:InputActionAsset").Select(AssetDatabase.GUIDToAssetPath).Single(path => path.EndsWith("/ScreenKeyboard.inputactions")).Replace("/ScreenKeyboard.inputactions", "");

        [TestCase("Tabs/PreviousPage", "PreviousPage")]
        [TestCase("Tabs/NextPage", "NextPage")]
        [TestCase("Turn", "Assist")]
        [TestCase("Space", "Assist")]
        [TestCase("Erase", "Erase")]
        [TestCase("Back", "Back")]
        [TestCase("Forward", "Forward")]
        [TestCase("Done", "Done")]
        public void 鍵に添えた絵は_同じことができるボタンを指す(string key, string action)
        {
            var board = AssetDatabase.LoadAssetAtPath<ScreenKeyboardView>($"{Folder}/ScreenKeyboardView.prefab").transform;
            Assert.That(board.Find($"Board/{key}").GetComponentInChildren<KeyGuideIcon>(true).InputActionReference.action.name, Is.EqualTo(action));
        }

        // Unity で開いて保存すると、そのゲームの既定の書体が書き込まれる
        [Test]
        public void ゲームの側の物を指していない()
        {
            var shared = Folder.Replace("/UI/ScreenKeyboard", "/");
            var outside = Directory.GetFiles(Folder, "*.prefab")
                .SelectMany(file => Regex.Matches(File.ReadAllText(file), "guid: ([0-9a-f]{32})").Select(match => (file, path: AssetDatabase.GUIDToAssetPath(match.Groups[1].Value))))
                .Where(reference => !reference.path.StartsWith(shared) && !reference.path.StartsWith("Packages/")).Distinct();
            Assert.That(outside, Is.Empty);
        }
    }
}
