using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Void2610.UnityTemplate.Tests
{
    public sealed class DataPersistenceTest
    {
        private const string KEY = "save";

        private string _directory;
        private string _previousDirectory;

        [SetUp]
        public void SetUp()
        {
            _previousDirectory = DataPersistence.RootDirectoryOverride;
            _directory = Path.Combine(Path.GetTempPath(), "data-persistence-test", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_directory);
            DataPersistence.RootDirectoryOverride = _directory;
        }

        [TearDown]
        public void TearDown()
        {
            DataPersistence.RootDirectoryOverride = _previousDirectory;
            Directory.Delete(_directory, true);
        }

        [Test]
        public void 上書きした後に書きかけのファイルを残さない()
        {
            DataPersistence.SaveData(KEY, "1");
            DataPersistence.SaveData(KEY, "2");

            Assert.That(DataPersistence.LoadData(KEY), Is.EqualTo("2"));
            Assert.That(Directory.GetFiles(_directory), Has.Length.EqualTo(1));
        }

        [Test]
        public void 書き込みに失敗しても前の内容が残る()
        {
            DataPersistence.SaveData(KEY, "1");
            // 書きかけのファイルと同じ名前のフォルダを置いて、書き込みを失敗させる
            Directory.CreateDirectory(Path.Combine(_directory, KEY + ".json.tmp"));
            LogAssert.Expect(LogType.Error, new Regex("データの保存に失敗しました"));

            Assert.That(DataPersistence.SaveData(KEY, "2"), Is.False);
            Assert.That(DataPersistence.LoadData(KEY), Is.EqualTo("1"));
        }
        [Test]
        public void 一時ファイルと本体をキー単位で消し繰り返しも成功する()
        {
            DataPersistence.SaveData(KEY, "1");
            File.WriteAllText(Path.Combine(_directory, KEY + ".json.tmp"), "途中");
            DataPersistence.SaveData("other", "2");
            Assert.That(DataPersistence.TryDeleteDataWithTemporary(KEY), Is.True);
            Assert.That(DataPersistence.DataExists(KEY), Is.False);
            Assert.That(Directory.GetFiles(_directory), Is.EqualTo(new[] { Path.Combine(_directory, "other.json") }));
            Assert.That(DataPersistence.TryDeleteDataWithTemporary(KEY), Is.True);
        }

        [Test]
        public void 一時ファイルを消せないときは本体を残す()
        {
            DataPersistence.SaveData(KEY, "1");
            var obstacle = Directory.CreateDirectory(Path.Combine(_directory, KEY + ".json.tmp"));
            Assert.That(DataPersistence.TryDeleteDataWithTemporary(KEY), Is.False);
            Assert.That(DataPersistence.LoadData(KEY), Is.EqualTo("1"));
            obstacle.Delete();
            Assert.That(DataPersistence.TryDeleteDataWithTemporary(KEY), Is.True);
        }

    }
}
