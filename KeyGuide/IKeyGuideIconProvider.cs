using System;
using UnityEngine;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// キー ("keyboard/tab" など) から入力アイコンを渡す。絵柄はゲームごとに違うため、ゲーム側で用意する。
    /// 同梱の実装は KeyGuideIconTable (直接参照) と AddressablesKeyGuideIconProvider (アドレスで読み込み)
    /// </summary>
    public interface IKeyGuideIconProvider
    {
        /// <summary>key のアイコンを onLoaded に渡す。読み込みを待つ実装は後から呼んでよい。無ければ null を渡す</summary>
        void LoadIcon(string key, Action<Sprite> onLoaded);
    }
}
