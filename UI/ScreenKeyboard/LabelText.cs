using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Void2610.UnityTemplate
{
    /// <summary>uGUI の Text と TextMeshPro の字を、同じ口で読み書きして測る</summary>
    internal static class LabelText
    {
        // TextMeshPro は行の終わりの空白を幅に数えないので、後ろに字を足して測り、その分を引く
        private const string END = "|";

        public static string Read(Graphic label) => label switch
        {
            TMP_Text rich => rich.text,
            Text plain => plain.text,
            _ => string.Empty,
        };

        public static void Write(Graphic label, string text)
        {
            if (label is TMP_Text rich) rich.text = text;
            else ((Text)label).text = text;
        }

        /// <summary>1 行に並べたときの幅。行の終わりの空白も数える</summary>
        public static float WidthOf(Graphic label, string text)
        {
            if (label is TMP_Text rich) return rich.GetPreferredValues(text + END).x - rich.GetPreferredValues(END).x;
            var plain = (Text)label;
            return plain.cachedTextGeneratorForLayout.GetPreferredWidth(text, plain.GetGenerationSettings(Vector2.zero)) / plain.pixelsPerUnit;
        }
    }
}
