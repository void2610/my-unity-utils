using TMPro;
using UnityEngine;

namespace Void2610.UnityTemplate
{
    /// <summary>最後に操作した入力に合わせて、操作説明の文言 (「クリックで進む」など) をゲームパッド用と切り替える</summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class InputDeviceText : MonoBehaviour
    {
        [SerializeField, TextArea] private string pointerText;
        [SerializeField, TextArea] private string gamepadText;

        private TMP_Text _text;

        private void Apply() => _text.text = LastInputDevice.IsGamepad ? gamepadText : pointerText;

        private void Awake() => _text = GetComponent<TMP_Text>();

        private void OnEnable()
        {
            Apply();
            LastInputDevice.Changed += Apply;
        }

        private void OnDisable() => LastInputDevice.Changed -= Apply;
    }
}
