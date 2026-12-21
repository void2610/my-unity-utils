using System.IO;
using System.Text.RegularExpressions;
using Void2610.UnityTemplate.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.TestTools;

namespace Void2610.UnityTemplate.Tests
{
    public sealed class AudioImportBuildGuardTest
    {
        private const string TEMP_FOLDER = "Assets/__AudioImportBuildGuardTest";
        private const string BROKEN_AUDIO = TEMP_FOLDER + "/broken.wav";

        [TearDown]
        public void TearDown()
        {
            if (AssetDatabase.IsValidFolder(TEMP_FOLDER)) AssetDatabase.DeleteAsset(TEMP_FOLDER);
        }

        [Test]
        public void プロジェクトの音声はすべてAudioClipとして取り込まれている()
        {
            CollectionAssert.IsEmpty(AudioImportBuildGuard.FindAudioFilesWithoutClip());
        }

        [Test]
        public void 取り込みに失敗した音声があるとビルドを止める()
        {
            ImportBrokenAudio();

            CollectionAssert.Contains(AudioImportBuildGuard.FindAudioFilesWithoutClip(), BROKEN_AUDIO);
            var e = Assert.Throws<BuildFailedException>(() => new AudioImportBuildGuard().PrepareForBuild(null));
            StringAssert.Contains(BROKEN_AUDIO, e.Message);
        }

        // 音声として読めない中身を wav として取り込ませ、AAC 変換に失敗したときと同じく DefaultAsset にする
        private static void ImportBrokenAudio()
        {
            AssetDatabase.CreateFolder("Assets", Path.GetFileName(TEMP_FOLDER));
            File.WriteAllBytes(BROKEN_AUDIO, new byte[4096]);
            // 取り込み失敗の文言はエディタの表示言語で変わるので、取り込んだファイルのパスで見分ける
            LogAssert.Expect(LogType.Error, new Regex(Regex.Escape(BROKEN_AUDIO)));
            AssetDatabase.ImportAsset(BROKEN_AUDIO, ImportAssetOptions.ForceSynchronousImport);
        }
    }
}
