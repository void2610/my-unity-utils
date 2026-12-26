using System;

namespace Void2610.UnityTemplate
{
    /// <summary>1 行の入力欄の中身と、文字の位置。Anchor と Caret が違えば、その間を選んでいる</summary>
    public readonly struct TypedText
    {
        public bool Selecting => Anchor != Caret;
        public int Start => Math.Min(Anchor, Caret);
        public int End => Math.Max(Anchor, Caret);
        public readonly string Text;
        public readonly int Anchor;
        public readonly int Caret;

        public TypedText(string text, int anchor, int caret)
        {
            Text = text;
            Anchor = anchor;
            Caret = caret;
        }

        private TypedText(string text, int caret) : this(text, caret, caret) { }

        /// <summary>
        /// limit 字までの欄に、もう 1 字打てるか。選んでいる所は打った字と入れ替わるので、その分も空きに数える。
        /// 入力欄の characterLimit と同じく、0 なら上限が無い
        /// </summary>
        public bool HasRoom(int limit) => limit <= 0 || Text.Length - (End - Start) < limit;

        /// <summary>1 字打つ。選んでいる所は、打った字と入れ替わる</summary>
        public TypedText Type(char letter) => new(Text.Remove(Start, End - Start).Insert(Start, letter.ToString()), Start + 1);

        /// <summary>選んでいる所を消す。選んでいなければ、前の 1 字を消す</summary>
        public TypedText Erase()
        {
            var from = Selecting ? Start : Beside(-1);
            return new TypedText(Text.Remove(from, End - from), from);
        }

        /// <summary>文字の位置を 1 字動かす。step は -1 で前、1 で後ろ。選んでいる所があれば、その端に立つ</summary>
        public TypedText Move(int step)
        {
            if (!Selecting) return new TypedText(Text, Beside(step));
            return new TypedText(Text, step < 0 ? Start : End);
        }

        /// <summary>前の字を、濁点・半濁点・小さい字へ順に替える</summary>
        public TypedText Turn()
        {
            if (Selecting || Caret == 0) return this;
            return new TypedText(Text.Remove(Caret - 1, 1).Insert(Caret - 1, ScreenKeys.Turn(Text[Caret - 1]).ToString()), Caret);
        }

        // 絵文字のように 2 つで 1 字になる物の間には立たない
        private int Beside(int step)
        {
            var to = Math.Clamp(Caret + step, 0, Text.Length);
            return to > 0 && to < Text.Length && char.IsSurrogatePair(Text[to - 1], Text[to]) ? to + step : to;
        }
    }
}
