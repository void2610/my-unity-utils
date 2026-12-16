using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Void2610.UnityTemplate.Editor
{
    /// <summary>
    /// KeyGuideIconTable と同じフォルダ (サブフォルダを含む) のスプライトが増減・移動したら、表を登録し直して保存する。
    /// キーはフォルダからの相対パスを小文字にして拡張子を外したもの ("Gamepad/ButtonSouth.png" なら "gamepad/buttonsouth")
    /// </summary>
    internal sealed class KeyGuideIconTableRegisterer : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            var changedPaths = importedAssets.Concat(deletedAssets).Concat(movedAssets).Concat(movedFromAssetPaths).ToArray();
            foreach (var guid in AssetDatabase.FindAssets($"t:{nameof(KeyGuideIconTable)}"))
            {
                var tablePath = AssetDatabase.GUIDToAssetPath(guid);
                var directory = DirectoryOf(tablePath) + "/";
                // 表自身の作成・移動でも登録し直す。保存で呼ばれ直したときは中身が変わらないので保存せず、連鎖は止まる
                if (!changedPaths.Any(p => p.StartsWith(directory, StringComparison.Ordinal))) continue;
                Register(AssetDatabase.LoadAssetAtPath<KeyGuideIconTable>(tablePath));
            }
        }

        [MenuItem("CONTEXT/KeyGuideIconTable/同じフォルダのアイコンを登録し直す")]
        private static void RegisterFromContextMenu(MenuCommand command) => Register((KeyGuideIconTable)command.context);

        private static void Register(KeyGuideIconTable table)
        {
            if (!table) return;
            var directory = DirectoryOf(AssetDatabase.GetAssetPath(table));
            var entries = AssetDatabase.FindAssets("t:Sprite", new[] { directory })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Distinct()
                .OrderBy(path => path, StringComparer.Ordinal)
                .Select(path => new KeyGuideIconTable.Entry(ToKey(directory, path), LoadSprite(path)))
                .Where(entry => entry.Sprite)
                .ToList();

            var unchanged = table.Entries.Count == entries.Count
                && table.Entries.Zip(entries, (a, b) => a.Key == b.Key && a.Sprite == b.Sprite).All(same => same);
            if (unchanged) return;

            table.SetEntries(entries);
            EditorUtility.SetDirty(table);
            AssetDatabase.SaveAssetIfDirty(table);
        }

        private static string DirectoryOf(string assetPath) => Path.GetDirectoryName(assetPath)?.Replace('\\', '/');

        private static string ToKey(string directory, string assetPath)
        {
            var relative = assetPath.Substring(directory.Length + 1);
            var extension = Path.GetExtension(relative);
            return relative.Substring(0, relative.Length - extension.Length).ToLowerInvariant();
        }

        private static Sprite LoadSprite(string assetPath) => AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<Sprite>().FirstOrDefault();
    }
}
