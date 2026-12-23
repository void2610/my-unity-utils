using UnityEngine;
using UnityEngine.UI;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// 後ろの部品へクリックを通さないために Raycast Target を有効にしてある画像の印。窓の背景や暗幕に付ける。
    /// 付けても動きは変わらない。見せるだけの画像の Raycast Target を切る検査 (VUA6024) が、これで見分ける
    /// </summary>
    [RequireComponent(typeof(Graphic))]
    public sealed class RaycastBlocker : MonoBehaviour
    {
    }
}
