#if ADDRESSABLES
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// キーからアドレスを組み立てて、Addressables から入力アイコンを読み込む。
    /// 読み込んだアイコン (失敗したものも) は Dispose まで持ち続ける (入力アイコンは数が限られ、切り替えのたびに読み直さないため)
    /// </summary>
    public sealed class AddressablesKeyGuideIconProvider : IKeyGuideIconProvider, IDisposable
    {
        private readonly string _addressFormat;
        private readonly Dictionary<string, AsyncOperationHandle<Sprite>> _handles = new(StringComparer.OrdinalIgnoreCase);

        /// <param name="addressFormat">{0} にキーが入るアドレスの書式 (例: "Assets/Sprites/Input/{0}.png")</param>
        public AddressablesKeyGuideIconProvider(string addressFormat)
        {
            _addressFormat = addressFormat;
        }

        public void LoadIcon(string key, Action<Sprite> onLoaded)
        {
            if (string.IsNullOrEmpty(key))
            {
                onLoaded(null);
                return;
            }

            if (!_handles.TryGetValue(key, out var handle))
            {
                handle = Addressables.LoadAssetAsync<Sprite>(string.Format(_addressFormat, key));
                _handles.Add(key, handle);
            }

            handle.Completed += h =>
            {
                if (h.Status == AsyncOperationStatus.Succeeded)
                {
                    onLoaded(h.Result);
                    return;
                }

                Debug.LogWarning($"[KeyGuide] 入力アイコンを読み込めません: {string.Format(_addressFormat, key)}");
                onLoaded(null);
            };
        }

        public void Dispose()
        {
            foreach (var handle in _handles.Values)
            {
                if (handle.IsValid()) Addressables.Release(handle);
            }
            _handles.Clear();
        }
    }
}
#endif
