namespace Void2610.UnityTemplate
{
    /// <summary>
    /// 入力アイコンを引くキーの組。修飾キー付きの割り当て (Ctrl + S など) なら Modifier にも入る。
    /// キーはデバイス種別とコントロールのパスを小文字にしたもの ("keyboard/tab", "gamepad/buttonsouth", "mouse/leftbutton")
    /// </summary>
    public readonly struct KeyGuideKeys
    {
        public static readonly KeyGuideKeys Empty = default;

        public string Main { get; }
        public string Modifier { get; }

        /// <summary>表示できる割り当てが無い</summary>
        public bool IsEmpty => Main == null;

        public KeyGuideKeys(string main, string modifier = null)
        {
            Main = main;
            Modifier = modifier;
        }

        public override string ToString() => Modifier == null ? Main ?? "(none)" : $"{Modifier} + {Main}";
    }
}
