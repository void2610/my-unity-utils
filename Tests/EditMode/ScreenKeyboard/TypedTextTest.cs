using NUnit.Framework;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>1 行の欄を打つ・消す・文字の位置を動かすときの中身を固定する</summary>
    [TestFixture]
    public class TypedTextTest
    {
        private const string FACE = "\U0001F600";

        private static void AssertText(string text, int caret, TypedText typed)
        {
            Assert.AreEqual((text, caret, caret), (typed.Text, typed.Anchor, typed.Caret));
        }

        [Test]
        public void 選んでいる所は_打った字と入れ替わる()
        {
            AssertText("あ", 1, new TypedText("ミズサザレ", 0, 5).Type('あ'));
            AssertText("ミあレ", 2, new TypedText("ミズサザレ", 4, 1).Type('あ'));
            AssertText("ミあズ", 2, new TypedText("ミズ", 1, 1).Type('あ'));
        }

        [Test]
        public void 字数がいっぱいなら打てない_選んでいる所とは入れ替えられる()
        {
            Assert.IsTrue(new TypedText("あい", 2, 2).HasRoom(3));
            Assert.IsFalse(new TypedText("あいう", 3, 3).HasRoom(3));
            Assert.IsTrue(new TypedText("あいう", 2, 3).HasRoom(3));
        }

        [Test]
        public void 上限が0なら_いくらでも打てる()
        {
            Assert.IsTrue(new TypedText("あいう", 3, 3).HasRoom(0));
        }

        [Test]
        public void 消すと_選んでいる所か前の1字が無くなる()
        {
            AssertText("", 0, new TypedText("ミズ", 0, 2).Erase());
            AssertText("ミ", 1, new TypedText("ミズ", 2, 2).Erase());
            AssertText("ズ", 0, new TypedText("ミズ", 1, 1).Erase());
            AssertText("ミズ", 0, new TypedText("ミズ", 0, 0).Erase());
        }

        [Test]
        public void 文字の位置は_端で止まり_選んでいれば端に立つ()
        {
            AssertText("ミズ", 1, new TypedText("ミズ", 2, 2).Move(-1));
            AssertText("ミズ", 0, new TypedText("ミズ", 0, 0).Move(-1));
            AssertText("ミズ", 2, new TypedText("ミズ", 2, 2).Move(1));
            AssertText("ミズ", 0, new TypedText("ミズ", 0, 2).Move(-1));
            AssertText("ミズ", 2, new TypedText("ミズ", 2, 0).Move(1));
        }

        [Test]
        public void 前の字だけを替える()
        {
            AssertText("ばな", 1, new TypedText("はな", 1, 1).Turn());
            AssertText("はな", 0, new TypedText("はな", 0, 0).Turn());
            var selecting = new TypedText("はな", 0, 2).Turn();
            Assert.AreEqual(("はな", 0, 2), (selecting.Text, selecting.Anchor, selecting.Caret));
        }

        [Test]
        public void 二つで1字の絵文字は_丸ごと消し_丸ごと飛び越える()
        {
            AssertText("ミ", 1, new TypedText("ミ" + FACE, 3, 3).Erase());
            AssertText("ミ" + FACE, 1, new TypedText("ミ" + FACE, 3, 3).Move(-1));
            AssertText("ミ" + FACE, 3, new TypedText("ミ" + FACE, 1, 1).Move(1));
        }
    }
}
