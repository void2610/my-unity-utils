using System;
using System.Linq;
using LitMotion;
using LitMotion.Adapters;
using UnityEngine;
using UnityEngine.UI;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// 全面の暗幕に、境界のぼけた穴を開けて見せたい場所を照らす (チュートリアルのクリック位置の誘導など)。穴は同時にいくつも開けられる。
    /// 暗幕の Image に付け、SpotlightMask シェーダのマテリアルを当てる。穴の中のクリックは、クリックを通す穴なら暗幕を素通りして下へ届く。
    /// 指定した矩形がそのまま明るく抜け、その外側のぼかしの帯で暗幕へなだらかに戻る。
    /// 暗幕の出し入れと穴の開閉はフェードし、開いている穴は次の場所へ滑らせて動かす
    /// </summary>
    [RequireComponent(typeof(Image))]
    public sealed class SpotlightMask : MonoBehaviour, ICanvasRaycastFilter
    {
        /// <summary>同時に開けられる穴の数 (シェーダの配列の長さと同じ)</summary>
        public const int MAX_HOLES = 8;

        [Tooltip("穴の外側に付くぼかしの幅 (暗幕のローカル座標)。この距離で暗幕の濃さに戻る。穴ごとに指定があればそちらを使う")]
        [SerializeField] private float edgeWidth = 65f;
        [Tooltip("暗幕の出し入れと穴の開閉のフェードの秒数")]
        [SerializeField] private float fadeDuration = 0.25f;
        [Tooltip("開いている穴を次の場所へ動かす秒数")]
        [SerializeField] private float moveDuration = 0.25f;
        [SerializeField] private Ease ease = Ease.OutCubic;

        // 誘導は一時停止中 (timeScale=0) のメニューの上にも出すので、実時間で動かす
        private static readonly IMotionScheduler SCHEDULER = MotionScheduler.UpdateIgnoreTimeScale;
        private static readonly int CURTAIN_ALPHA = Shader.PropertyToID("_CurtainAlpha");
        private static readonly int HOLE_COUNT = Shader.PropertyToID("_HoleCount");
        private static readonly int HOLES = Shader.PropertyToID("_Holes");
        private static readonly int WORLD_TO_HOLE = Shader.PropertyToID("_WorldToHole");

        /// <summary>穴が開いているか (閉じているときは全面を暗くし、クリックも全面で受け止める)</summary>
        public bool IsHoleOpen => _holes.Any(hole => hole.IsOpen);

        private readonly Hole[] _holes = Enumerable.Range(0, MAX_HOLES).Select(_ => new Hole()).ToArray();
        private readonly Vector4[] _holeValues = new Vector4[MAX_HOLES];
        private readonly Matrix4x4[] _worldToHoles = new Matrix4x4[MAX_HOLES];
        private Image _image;
        private Material _material;
        private float _curtainAlpha;
        private MotionHandle _curtainHandle;

        /// <summary>暗幕を有効にしてフェードインする</summary>
        public void Show()
        {
            gameObject.SetActive(true);
            _curtainHandle.TryCancel();
            if (isActiveAndEnabled) _curtainHandle = Animate(_curtainAlpha, 1f, fadeDuration).Bind(v => _curtainAlpha = v).AddTo(this);
            else _curtainAlpha = 1f;
        }

        /// <summary>暗幕をフェードアウトし、消え切ったら穴を閉じて無効にする</summary>
        public void Hide()
        {
            _curtainHandle.TryCancel();
            if (!isActiveAndEnabled)
            {
                Deactivate();
                return;
            }
            _curtainHandle = Animate(_curtainAlpha, 0f, fadeDuration)
                .WithOnComplete(Deactivate)
                .Bind(v => _curtainAlpha = v).AddTo(this);
        }

        /// <summary>
        /// 渡した場所だけを照らす。開いている穴は渡した順に次の場所へ滑らせ、足りない分はその場でフェードインし、余った穴は閉じる。
        /// 照らす場所が動いている間は呼ばない (呼んだ時点の位置に開く)
        /// </summary>
        public void OpenHoles(params SpotlightHole[] holes)
        {
            if (holes.Length > MAX_HOLES) throw new ArgumentException($"同時に開けられる穴は {MAX_HOLES} 個までです ({holes.Length} 個)", nameof(holes));
            for (var i = 0; i < MAX_HOLES; i++)
            {
                if (i < holes.Length) Open(_holes[i], ShapeOf(holes[i]), holes[i].PassesClicks);
                else Close(_holes[i]);
            }
        }

        public void CloseHoles()
        {
            foreach (var hole in _holes) Close(hole);
        }

        // クリックを通す穴の中だけ、クリックを下へ通す
        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, screenPoint, eventCamera, out var point)) return true;
            foreach (var hole in _holes)
            {
                // 滑らせている間も行き先で通し、動き終わるまで目標を押せないことが無いようにする
                if (hole.IsOpen && hole.PassesClicks && hole.Goal.Contains(point)) return false;
            }
            return true;
        }

        // 穴を開けたまま消すと、次に出したときに前の場所から滑ってきたり、もう照らさない場所が少しの間明るく残ったりする
        private void Deactivate()
        {
            _curtainAlpha = 0f;
            gameObject.SetActive(false);
            CloseHoles();
        }

        private HoleShape ShapeOf(SpotlightHole hole)
        {
            var position = transform.InverseTransformPoint(hole.Space.TransformPoint(hole.Rect.center));
            // 傾いた目標を軸に沿った矩形で囲むと角が欠けるので、目標と同じ向きに回す
            var rotation = Quaternion.Inverse(transform.rotation) * hole.Space.rotation;
            var scale = hole.Space.lossyScale.x / transform.lossyScale.x;
            return new HoleShape(position, rotation, hole.Rect.size * scale + hole.Padding, hole.EdgeWidth ?? edgeWidth);
        }

        // 開いている穴は滑らせ、閉じている穴はその場に置いてからフェードインする (前の場所から飛んでくるように見せない)
        private void Open(Hole hole, HoleShape goal, bool passesClicks)
        {
            hole.MoveHandle.TryCancel();
            var slides = hole.IsOpen && isActiveAndEnabled;
            hole.Start = slides ? hole.Current : goal;
            hole.Goal = goal;
            hole.Progress = slides ? 0f : 1f;
            if (slides) hole.MoveHandle = Animate(0f, 1f, moveDuration).Bind(hole, static (v, h) => h.Progress = v).AddTo(this);
            hole.PassesClicks = passesClicks;
            hole.IsOpen = true;
            FadeTo(hole, 1f);
        }

        private void Close(Hole hole)
        {
            if (!hole.IsOpen) return;
            hole.MoveHandle.TryCancel();
            hole.IsOpen = false;
            FadeTo(hole, 0f);
        }

        // 暗幕が無効の間は Tween を回さずその場で値を合わせる (一度も有効になっていないと破棄で Tween を止められない)
        private void FadeTo(Hole hole, float alpha)
        {
            hole.FadeHandle.TryCancel();
            if (isActiveAndEnabled) hole.FadeHandle = Animate(hole.Alpha, alpha, fadeDuration).Bind(hole, static (v, h) => h.Alpha = v).AddTo(this);
            else hole.Alpha = alpha;
        }

        private MotionBuilder<float, NoOptions, FloatMotionAdapter> Animate(float from, float to, float duration)
        {
            return LMotion.Create(from, to, duration).WithEase(ease).WithScheduler(SCHEDULER);
        }

        private void Awake()
        {
            _image = GetComponent<Image>();
            // 共有マテリアルへ書くとアセットが汚れ、同じマテリアルの別の暗幕とも穴を取り合うので専用に複製する
            _material = new Material(_image.material);
            _image.material = _material;
        }

        // 穴も暗幕も動いている間は毎フレーム形が変わるので、描画直前に合わせる
        private void LateUpdate()
        {
            var count = 0;
            foreach (var hole in _holes)
            {
                if (hole.Alpha <= 0f) continue;
                var shape = hole.Current;
                _worldToHoles[count] = shape.ToLocal * transform.worldToLocalMatrix;
                _holeValues[count] = new Vector4(shape.HalfSize.x, shape.HalfSize.y, shape.EdgeWidth, hole.Alpha);
                count++;
            }
            _material.SetFloat(CURTAIN_ALPHA, _curtainAlpha);
            _material.SetFloat(HOLE_COUNT, count);
            _material.SetVectorArray(HOLES, _holeValues);
            _material.SetMatrixArray(WORLD_TO_HOLE, _worldToHoles);
        }

        private void OnDestroy()
        {
            _curtainHandle.TryCancel();
            foreach (var hole in _holes)
            {
                hole.MoveHandle.TryCancel();
                hole.FadeHandle.TryCancel();
            }
            Destroy(_material);
        }

        /// <summary>穴 1 つの開閉と動き</summary>
        private sealed class Hole
        {
            public bool IsOpen;
            public bool PassesClicks;
            public HoleShape Start;
            public HoleShape Goal;
            public float Progress;
            public float Alpha;
            public MotionHandle MoveHandle;
            public MotionHandle FadeHandle;

            public HoleShape Current => HoleShape.Lerp(Start, Goal, Progress);
        }

        /// <summary>穴の形 (暗幕のローカル座標での中心・向き・大きさ・ぼかしの幅)</summary>
        private readonly struct HoleShape
        {
            public Vector2 HalfSize => _size * 0.5f;
            public float EdgeWidth { get; }
            /// <summary>暗幕のローカル座標を、穴の中心を原点にした穴の向きの座標へ移す</summary>
            public Matrix4x4 ToLocal => Matrix4x4.TRS(_position, _rotation, Vector3.one).inverse;

            private readonly Vector3 _position;
            private readonly Quaternion _rotation;
            private readonly Vector2 _size;

            public HoleShape(Vector3 position, Quaternion rotation, Vector2 size, float edgeWidth)
            {
                _position = position;
                _rotation = rotation;
                _size = size;
                EdgeWidth = edgeWidth;
            }

            public static HoleShape Lerp(HoleShape from, HoleShape to, float progress)
            {
                return new HoleShape(
                    Vector3.LerpUnclamped(from._position, to._position, progress),
                    Quaternion.SlerpUnclamped(from._rotation, to._rotation, progress),
                    Vector2.LerpUnclamped(from._size, to._size, progress),
                    Mathf.LerpUnclamped(from.EdgeWidth, to.EdgeWidth, progress));
            }

            public bool Contains(Vector2 point)
            {
                var local = ToLocal.MultiplyPoint3x4(point);
                return Mathf.Abs(local.x) <= HalfSize.x && Mathf.Abs(local.y) <= HalfSize.y;
            }
        }
    }
}
