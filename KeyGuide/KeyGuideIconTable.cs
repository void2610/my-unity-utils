using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// キーと入力アイコンの対応表。同じフォルダ (サブフォルダを含む) のスプライトを、
    /// フォルダからの相対パスを小文字にしたキー ("keyboard/tab.png" なら "keyboard/tab") でエディタが自動で登録する
    /// </summary>
    [CreateAssetMenu(menuName = "Void2610/Key Guide Icon Table", fileName = "KeyGuideIconTable")]
    public sealed class KeyGuideIconTable : ScriptableObject, IKeyGuideIconProvider
    {
        [Serializable]
        public struct Entry
        {
            [SerializeField] private string key;
            [SerializeField] private Sprite sprite;

            public string Key => key;
            public Sprite Sprite => sprite;

            public Entry(string key, Sprite sprite)
            {
                this.key = key;
                this.sprite = sprite;
            }
        }

        [SerializeField] private List<Entry> entries = new();

        private Dictionary<string, Sprite> _lookup;

        public IReadOnlyList<Entry> Entries => entries;

        /// <summary>key のアイコン。無ければ null</summary>
        public Sprite GetIcon(string key)
        {
            if (key == null) return null;
            _lookup ??= entries.Where(e => !string.IsNullOrEmpty(e.Key))
                .GroupBy(e => e.Key, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Sprite, StringComparer.OrdinalIgnoreCase);
            return _lookup.TryGetValue(key, out var sprite) ? sprite : null;
        }

        public void LoadIcon(string key, Action<Sprite> onLoaded) => onLoaded(GetIcon(key));

        /// <summary>エディタの自動登録から呼ぶ</summary>
        public void SetEntries(IEnumerable<Entry> newEntries)
        {
            entries = newEntries.ToList();
            _lookup = null;
        }

        private void OnValidate() => _lookup = null;
    }
}
