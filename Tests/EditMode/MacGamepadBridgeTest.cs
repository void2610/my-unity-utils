#if UNITY_EDITOR_OSX
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine.InputSystem.LowLevel;

namespace Void2610.UnityTemplate.Tests
{
    /// <summary>MacGamepadBridge の native ライブラリが読み込めて、C# から呼ぶ関数がそろっているかを確かめる (ビルドでだけ使うので、エディタの実行では気付けない)</summary>
    public sealed class MacGamepadBridgeTest
    {
        private const string LIBRARY = "GameControllerBridge";

        [DllImport(LIBRARY, EntryPoint = "GameControllerBridge_IsHidBlocked")]
        private static extern int IsHidBlocked();

        [DllImport(LIBRARY, EntryPoint = "GameControllerBridge_Count")]
        private static extern int CountPads();

        [DllImport(LIBRARY, EntryPoint = "GameControllerBridge_Read")]
        private static extern int ReadPad(int index, out GamepadState state);

        [DllImport(LIBRARY, EntryPoint = "GameControllerBridge_Supports")]
        private static extern int IsSupported(int vendorId, int productId);

        [Test]
        public void NativeLibrary_ExposesEveryFunctionCalledFromCSharp()
        {
            Assert.That(CountPads(), Is.GreaterThanOrEqualTo(0));
            Assert.That(IsHidBlocked(), Is.InRange(0, 1));
            Assert.That(ReadPad(-1, out _), Is.Zero, "つながっていない番号は読めないと返す");
            Assert.That(IsSupported(0, 0), Is.Zero, "つながっていない機種は代わりが無いと返す");
            Assert.That(Marshal.SizeOf<GamepadState>(), Is.EqualTo(28), "native 側の構造体と同じ大きさ");
        }
    }
}
#endif
