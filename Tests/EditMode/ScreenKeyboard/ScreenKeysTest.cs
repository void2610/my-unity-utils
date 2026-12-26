using System.Linq;
using NUnit.Framework;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>画面のキーボードで打てる字と、濁点・小さい字への替え方を固定する</summary>
    [TestFixture]
    public class ScreenKeysTest
    {
        private static readonly ScreenKeyPage[] PAGES = { ScreenKeyPage.Hiragana, ScreenKeyPage.Katakana, ScreenKeyPage.Latin };

        private static string LettersOf(ScreenKeyPage page, bool capital)
        {
            var letters = from row in Enumerable.Range(0, ScreenKeys.ROWS) from column in Enumerable.Range(0, ScreenKeys.COLUMNS) select ScreenKeys.Letter(page, row, column, capital);
            return string.Concat(letters);
        }

        // 替えて出す字も含めて、その面で打てる字
        private static string Typeable(ScreenKeyPage page)
        {
            var letters = LettersOf(page, false) + LettersOf(page, true);
            var turned = letters.Select(ScreenKeys.Turn).ToArray();
            return letters + string.Concat(turned) + string.Concat(turned.Select(ScreenKeys.Turn));
        }

        [Test]
        public void どの面も_同じ字を二度並べない([ValueSource(nameof(PAGES))] ScreenKeyPage page)
        {
            Assert.That(LettersOf(page, true), Is.Unique);
            Assert.That(LettersOf(page, false), Is.Unique);
        }

        [TestCase(ScreenKeyPage.Hiragana, "あいうえおかきくけこさしすせそたちつてとなにぬねのはひふへほまみむめもやゆよらりるれろわをんがぎぐげござじずぜぞだぢづでどばびぶべぼぱぴぷぺぽぁぃぅぇぉっゃゅょー！？・")]
        [TestCase(ScreenKeyPage.Katakana, "アイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワヲンガギグゲゴザジズゼゾダヂヅデドバビブベボパピプペポァィゥェォッャュョヴー！？・")]
        [TestCase(ScreenKeyPage.Latin, "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789'!?.,-")]
        public void 名前に使う字は_どれも打てる(ScreenKeyPage page, string letters)
        {
            Assert.That(letters.Except(Typeable(page)), Is.Empty);
        }

        [TestCase("は", "ばぱは")]
        [TestCase("つ", "っづつ")]
        [TestCase("ウ", "ゥヴウ")]
        [TestCase("ャ", "ヤャ")]
        [TestCase("ん", "ん")]
        [TestCase("ー", "ー")]
        [TestCase("a", "a")]
        public void 続けて替えると_ひと回りして戻る(string letter, string turns)
        {
            var now = letter[0];
            foreach (var next in turns)
            {
                now = ScreenKeys.Turn(now);
                Assert.AreEqual(next, now);
            }
        }

        [TestCase("", ScreenKeyPage.Hiragana)]
        [TestCase("ミズサザレ", ScreenKeyPage.Katakana)]
        [TestCase("ミズの子2", ScreenKeyPage.Hiragana)]
        [TestCase("Moss!", ScreenKeyPage.Latin)]
        [TestCase("123", ScreenKeyPage.Hiragana)]
        public void 続きの字と同じ面から始める(string text, ScreenKeyPage page)
        {
            Assert.AreEqual(page, ScreenKeys.PageOf(text, ScreenKeyPage.Hiragana));
        }
    }
}
