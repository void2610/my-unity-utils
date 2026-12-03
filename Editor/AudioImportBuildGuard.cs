using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Void2610.UnityTemplate.Editor
{
    /// <summary>
    /// 音声が AudioClip として取り込めていないままビルドさせない (失敗した音声は DefaultAsset になり、BGM / SE の登録は null のまま焼き込まれて無音のビルドが成功する)
    /// </summary>
    // 前処理 (IPreprocessBuildWithReport) で止めると他の前処理は呼ばれ続け、性能テストが Assets/Resources に書いた一時ファイルを後処理が消せずに残すため、準備段で止める
    public sealed class AudioImportBuildGuard : BuildPlayerProcessor
    {
        private const int LISTED_PATH_LIMIT = 10;

        /// <summary>音声の取り込み手順で取り込まれたのに、AudioClip になっていない Assets 配下のファイル</summary>
        public static List<string> FindAudioFilesWithoutClip() => AssetDatabase.GetAllAssetPaths().Where(path => path.StartsWith("Assets/")).Where(path => AssetDatabase.GetImporterType(path) == typeof(AudioImporter)).Where(path => AssetDatabase.GetMainAssetTypeAtPath(path) != typeof(AudioClip)).OrderBy(path => path).ToList();

        public override void PrepareForBuild(BuildPlayerContext buildPlayerContext)
        {
            var failed = FindAudioFilesWithoutClip();
            if (failed.Count == 0) return;

            var listed = string.Join("\n", failed.Take(LISTED_PATH_LIMIT).Select(path => $"  - {path}"));
            var more = failed.Count > LISTED_PATH_LIMIT ? $"\n  ほか {failed.Count - LISTED_PATH_LIMIT} 件" : "";
            // WebGL 向けの AAC 変換は Unity が afconvert を絶対パスでなく名前で呼ぶため、PATH に /usr/bin が無い CI ランナーで全件落ちる
            throw new BuildFailedException(
                $"音声 {failed.Count} 件が AudioClip として取り込めていないため、ビルドを止めます (ビルド先: {EditorUserBuildSettings.activeBuildTarget})。\n"
                + $"{listed}{more}\n"
                + "取り込みのエラーは Console に出ています。macOS で WebGL 向けにビルドするなら、Unity を起動する環境の PATH に /usr/bin (afconvert) があるかを確かめてください。");
        }
    }
}
