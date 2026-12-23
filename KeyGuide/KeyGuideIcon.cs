using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// InputAction に割り当てたキー・ボタンのアイコンを、最後に触った入力 (キーボード・マウス / ゲームパッド) に合わせて出す。
    /// 修飾キー付きの割り当てでは修飾キーのアイコンと「+」も出す。
    /// アイコンは iconTable、空なら DefaultIconProvider から引く。アイコンの Image は子オブジェクトに置く (表示の切り替えで GameObject ごと消すため)
    /// </summary>
    public class KeyGuideIcon : MonoBehaviour
    {
        [SerializeField] private InputActionReference inputActionReference;
        [SerializeField, CanBeNull] private KeyGuideIconTable iconTable;
        [SerializeField] private Image mainIconImage;
        [SerializeField, CanBeNull, Tooltip("修飾キー用。使わないなら空")] private Image modifierIconImage;
        [SerializeField, CanBeNull, Tooltip("修飾キーと本体の間の「+」。使わないなら空")] private GameObject plusSignObject;

        private static event Action RefreshRequested;
        private static IKeyGuideIconProvider _defaultIconProvider;

        /// <summary>
        /// iconTable を持たない KeyGuideIcon がアイコンを引く先。ゲームの起動時に設定する。
        /// 設定すると表示中のものも引き直すので、シーンの KeyGuideIcon より後に設定してよい
        /// </summary>
        public static IKeyGuideIconProvider DefaultIconProvider
        {
            get => _defaultIconProvider;
            set
            {
                _defaultIconProvider = value;
                RefreshAll();
            }
        }

        /// <summary>キー割り当ての変更後などに、表示中のすべての KeyGuideIcon を引き直す</summary>
        public static void RefreshAll() => RefreshRequested?.Invoke();

        // 読み込みを待つ提供元で、古い表示の読み込み完了が新しい表示を上書きしないための番号
        private int _version;

        public InputActionReference InputActionReference => inputActionReference;

        /// <summary>最後に触った入力に合わせて引き直す</summary>
        public void Refresh() => Show(KeyGuideResolver.Resolve(inputActionReference.action, LastInputDevice.IsGamepad));

        /// <summary>指定したキーのアイコンを出す。エディタのプレビューなど、デバイスを決め打ちするときに使う</summary>
        public void Show(KeyGuideKeys keys)
        {
            var version = ++_version;
            var provider = iconTable ? iconTable : DefaultIconProvider;
            SetIcon(mainIconImage, keys.Main, provider, version);
            if (modifierIconImage) SetIcon(modifierIconImage, keys.Modifier, provider, version);
            UpdatePlusSign();
        }

        private void SetIcon(Image image, string key, IKeyGuideIconProvider provider, int version)
        {
            if (key == null || provider == null)
            {
                image.gameObject.SetActive(false);
                return;
            }

            provider.LoadIcon(key, sprite =>
            {
                // 読み込み中に表示し直されたか、破棄されたなら捨てる
                if (!this || version != _version) return;
                image.sprite = sprite;
                image.gameObject.SetActive(sprite);
                UpdatePlusSign();
            });
        }

        private void UpdatePlusSign()
        {
            if (!plusSignObject) return;
            var showsModifier = modifierIconImage && modifierIconImage.gameObject.activeSelf;
            plusSignObject.SetActive(showsModifier && mainIconImage.gameObject.activeSelf);
        }

        private void Awake()
        {
            mainIconImage.gameObject.SetActive(false);
            if (modifierIconImage) modifierIconImage.gameObject.SetActive(false);
            if (plusSignObject) plusSignObject.SetActive(false);
        }

        private void OnEnable()
        {
            LastInputDevice.Changed += Refresh;
            RefreshRequested += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            LastInputDevice.Changed -= Refresh;
            RefreshRequested -= Refresh;
            _version++;
        }
    }
}
