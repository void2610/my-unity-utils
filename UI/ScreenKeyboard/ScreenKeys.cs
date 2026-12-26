using System;

namespace Void2610.UnityTemplate
{
    /// <summary>画面のキーボードの面</summary>
    public enum ScreenKeyPage
    {
        /// <summary>ひらがな</summary>
        Hiragana,
        /// <summary>カタカナ</summary>
        Katakana,
        /// <summary>英数字</summary>
        Latin,
    }

    /// <summary>画面のキーボードに並べる字と、濁点や小さい字への替え方</summary>
    public static class ScreenKeys
    {
        public const int COLUMNS = 10;
        public const int ROWS = 5;
        // ひらがなからカタカナまでの、文字の番号の差
        private const int KATAKANA_SHIFT = 'ァ' - 'ぁ';

        // 五十音の空いた所には、名前や題名に使う記号を置く
        private static readonly string[] KANA = { "あかさたなはまやらわ", "いきしちにひみ！りを", "うくすつぬふむゆるん", "えけせてねへめ？れー", "おこそとのほもよろ・" };
        private static readonly string[] LATIN = { "1234567890", "QWERTYUIOP", "ASDFGHJKL'", "ZXCVBNM,.-", "!?&+/:()_~" };

        // 続けて替えるときの順。最後まで来たら先頭へ戻る
        private static readonly string[] TURNS =
        {
            "あぁ", "いぃ", "うぅゔ", "えぇ", "おぉ",
            "かが", "きぎ", "くぐ", "けげ", "こご",
            "さざ", "しじ", "すず", "せぜ", "そぞ",
            "ただ", "ちぢ", "つっづ", "てで", "とど",
            "はばぱ", "ひびぴ", "ふぶぷ", "へべぺ", "ほぼぽ",
            "やゃ", "ゆゅ", "よょ", "わゎ",
        };

        public static char Letter(ScreenKeyPage page, int row, int column, bool capital) => page switch
        {
            ScreenKeyPage.Hiragana => KANA[row][column],
            ScreenKeyPage.Katakana => ToKatakana(KANA[row][column]),
            _ => capital ? LATIN[row][column] : char.ToLowerInvariant(LATIN[row][column]),
        };

        /// <summary>字を替える鍵に書く、替えると出てくる字の見本</summary>
        public static string TurnSample(ScreenKeyPage page) => page switch
        {
            ScreenKeyPage.Hiragana => "が ぱ っ",
            ScreenKeyPage.Katakana => "ガ パ ッ",
            _ => "Aa",
        };

        /// <summary>続きを打つときに開く面。いちばん後ろの、面の分かる字に合わせる。無ければ empty</summary>
        public static ScreenKeyPage PageOf(string text, ScreenKeyPage empty)
        {
            for (var i = text.Length - 1; i >= 0; i--)
            {
                if (IsHiragana(text[i])) return ScreenKeyPage.Hiragana;
                if (IsKatakana(text[i])) return ScreenKeyPage.Katakana;
                if (text[i] is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z')) return ScreenKeyPage.Latin;
            }
            return empty;
        }

        /// <summary>letter を、濁点・半濁点・小さい字へ順に替える。替え方の無い字はそのまま返す</summary>
        public static char Turn(char letter)
        {
            var katakana = IsKatakana(letter);
            var kana = katakana ? (char)(letter - KATAKANA_SHIFT) : letter;
            var turns = Array.Find(TURNS, turns => turns.Contains(kana));
            if (turns == null) return letter;
            var next = turns[(turns.IndexOf(kana) + 1) % turns.Length];
            return katakana ? ToKatakana(next) : next;
        }

        // 長音や記号は、ひらがなの並びの外にあるのでそのまま返る
        private static char ToKatakana(char letter) => IsHiragana(letter) ? (char)(letter + KATAKANA_SHIFT) : letter;

        private static bool IsHiragana(char letter) => letter is >= 'ぁ' and <= 'ゖ';

        private static bool IsKatakana(char letter) => letter is >= 'ァ' and <= 'ヶ';
    }
}
