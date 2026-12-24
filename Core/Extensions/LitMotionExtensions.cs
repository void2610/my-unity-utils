using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using LitMotion;
using LitMotion.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Void2610.UnityTemplate
{
#pragma warning disable VUA3001
    /// <summary>
    /// LitMotionアニメーションの拡張メソッド
    /// </summary>
    public static class LitMotionExtensions
    {
        /// <summary>
        /// SpriteRendererの透明度をLitMotionでフェードインさせる
        /// </summary>
        public static MotionHandle FadeIn(this SpriteRenderer sr, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            var originalColor = sr.color;
            return LMotion.Create(sr.color.a, 1f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .Bind(alpha =>
                {
                    var color = originalColor;
                    color.a = alpha;
                    sr.color = color;
                })
                .AddTo(sr.gameObject);
        }

        /// <summary>
        /// SpriteRendererの透明度をLitMotionでフェードアウトさせる
        /// </summary>
        public static MotionHandle FadeOut(this SpriteRenderer sr, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            var originalColor = sr.color;
            return LMotion.Create(sr.color.a, 0f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .Bind(alpha =>
                {
                    var color = originalColor;
                    color.a = alpha;
                    sr.color = color;
                })
                .AddTo(sr.gameObject);
        }

        /// <summary>
        /// Imageの透明度をLitMotionでフェードインさせる
        /// </summary>
        public static MotionHandle FadeIn(this Image image, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(image.color.a, 1f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToColorA(image)
                .AddTo(image.gameObject);
        }

        /// <summary>
        /// Imageの透明度をLitMotionでフェードアウトさせる
        /// </summary>
        public static MotionHandle FadeOut(this Image image, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(image.color.a, 0f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToColorA(image)
                .AddTo(image.gameObject);
        }

        /// <summary>
        /// 2つのImageの透明度をLitMotionでクロスフェード
        /// シーン遷移や画像切り替えに便利
        /// </summary>
        public static (MotionHandle fadeOutHandle, MotionHandle fadeInHandle) CrossFade(
            this Image fromImage,
            Image toImage,
            float duration,
            Ease ease = Ease.Linear,
            bool ignoreTimeScale = false)
        {
            var fadeOutHandle = LMotion.Create(fromImage.color.a, 0f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToColorA(fromImage)
                .AddTo(fromImage.gameObject);
            var fadeInHandle = LMotion.Create(toImage.color.a, 1f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToColorA(toImage)
                .AddTo(toImage.gameObject);
            return (fadeOutHandle, fadeInHandle);
        }

        /// <summary>
        /// ImageのfillAmountをLitMotionでアニメーション
        /// </summary>
        public static MotionHandle FillTo(this Image image, float targetFill, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(image.fillAmount, targetFill, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .Bind(value => image.fillAmount = value)
                .AddTo(image.gameObject);
        }

        /// <summary>
        /// Imageの色をLitMotionで変更する
        /// </summary>
        public static MotionHandle ColorTo(this Image image, Color targetColor, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(image.color, targetColor, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToColor(image)
                .AddTo(image.gameObject);
        }

        /// <summary>
        /// CanvasGroupの透明度をLitMotionでフェードインさせる
        /// 完了時にinteractableとblocksRaycastsをtrueに設定
        /// </summary>
        public static MotionHandle FadeIn(this CanvasGroup canvasGroup, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            CancelActiveFade(canvasGroup);
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            return TrackFade(canvasGroup, LMotion.Create(canvasGroup.alpha, 1f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .WithOnComplete(() =>
                {
                    canvasGroup.interactable = true;
                    canvasGroup.blocksRaycasts = true;
                })
                .BindToAlpha(canvasGroup)
                .AddTo(canvasGroup.gameObject));
        }

        /// <summary>
        /// CanvasGroupの透明度をLitMotionでフェードアウトさせる
        /// 完了時にinteractableとblocksRaycastsをfalseに設定
        /// </summary>
        public static MotionHandle FadeOut(this CanvasGroup canvasGroup, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            CancelActiveFade(canvasGroup);
            return TrackFade(canvasGroup, LMotion.Create(canvasGroup.alpha, 0f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .WithOnComplete(() =>
                {
                    canvasGroup.interactable = false;
                    canvasGroup.blocksRaycasts = false;
                })
                .BindToAlpha(canvasGroup)
                .AddTo(canvasGroup.gameObject));
        }

        /// <summary>
        /// フェード中のモーションを止めて即座に非表示状態 (alpha 0 / 入力無効) にする
        /// View の初期化など、フェードの過渡フレームすら見せたくない場面で使う
        /// </summary>
        public static void HideImmediate(this CanvasGroup canvasGroup)
        {
            CancelActiveFade(canvasGroup);
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        /// <summary>
        /// CanvasGroupの透明度をLitMotionでフェードさせる
        /// 完了時のinteractable / blocksRaycastsは目標alphaから導出する (0なら無効、それ以外は有効)
        /// </summary>
        public static MotionHandle FadeTo(this CanvasGroup canvasGroup, float duration, float alpha, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            CancelActiveFade(canvasGroup);
            var visible = alpha > 0f;
            return TrackFade(canvasGroup, LMotion.Create(canvasGroup.alpha, alpha, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .WithOnComplete(() =>
                {
                    canvasGroup.interactable = visible;
                    canvasGroup.blocksRaycasts = visible;
                })
                .BindToAlpha(canvasGroup)
                .AddTo(canvasGroup.gameObject));
        }

        /// <summary>
        /// TextMeshProUGUIの色をLitMotionで変更
        /// </summary>
        public static MotionHandle ColorTo(this TextMeshProUGUI text, Color targetColor, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(text.color, targetColor, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToColor(text)
                .AddTo(text.gameObject);
        }

        /// <summary>
        /// TextMeshProUGUIの透明度をLitMotionでフェードイン
        /// </summary>
        public static MotionHandle FadeIn(this TextMeshProUGUI text, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            var startAlpha = text.color.a;
            return LMotion.Create(startAlpha, 1f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToColorA(text)
                .AddTo(text.gameObject);
        }

        /// <summary>
        /// TextMeshProUGUIの透明度をLitMotionでフェードアウト
        /// </summary>
        public static MotionHandle FadeOut(this TextMeshProUGUI text, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            var startAlpha = text.color.a;
            return LMotion.Create(startAlpha, 0f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToColorA(text)
                .AddTo(text.gameObject);
        }

        /// <summary>
        /// TextMeshProUGUIにタイプライター効果を適用（1文字ずつ表示）
        /// ノベルゲームやチュートリアル表示に最適
        /// </summary>
        /// <param name="text">対象のTextMeshProUGUI</param>
        /// <param name="message">表示するメッセージ</param>
        /// <param name="charSpeed">1文字あたりの表示時間（秒）</param>
        /// <param name="skipOnClick">クリックでスキップ可能にするか</param>
        /// <param name="cancellationToken">キャンセル用トークン</param>
        /// <returns>クリックでスキップされた場合はtrue、通常終了の場合はfalse</returns>
        public static async UniTask<bool> TypewriterAnimation(
            this TextMeshProUGUI text,
            string message,
            float charSpeed = 0.05f,
            bool skipOnClick = true,
            CancellationToken cancellationToken = default
            )
        {
            if (!text || string.IsNullOrEmpty(message)) return false;

            // 初期状態でテキストをクリア
            text.text = "";

            // LitMotionで文字数を増やすアニメーション
            var totalDuration = charSpeed * message.Length;
            var currentLength = 0;

            var motion = LMotion.Create(0f, message.Length, totalDuration)
                .WithEase(Ease.Linear)
                .Bind(value =>
                {
                    var newLength = Mathf.FloorToInt(value);
                    if (newLength != currentLength && text)
                    {
                        currentLength = newLength;
                        text.text = message.Substring(0, currentLength);
                    }
                })
                .AddTo(text.gameObject);

            var wasSkipped = false;

            try
            {
                if (skipOnClick)
                {
                    // クリック検知タスクとアニメーションタスクを並行実行
                    var animationTask = motion.ToUniTask(cancellationToken);
                    var clickTask = UniTask.WaitUntil(() => Input.GetMouseButtonUp(0), cancellationToken: cancellationToken);

                    // どちらかが完了したら処理を進める
                    var winIndex = await UniTask.WhenAny(animationTask, clickTask);

                    // クリックされた場合はアニメーションをキャンセル
                    if (winIndex == 1) // clickTaskが完了
                    {
                        motion.TryCancel();
                        wasSkipped = true;
                    }
                }
                else
                {
                    // 通常のアニメーション実行
                    await motion.ToUniTask(cancellationToken);
                }
            }
            catch (System.OperationCanceledException)
            {
                // キャンセル時は完全なテキストを表示
                if (text) text.text = message;
                throw;
            }

            // 最終的に完全なテキストを表示（念のため）
            if (text) text.text = message;

            return wasSkipped;
        }

        /// <summary>
        /// リッチテキストを含む文字列にタイプライター効果を適用（1文字ずつ表示）
        /// TypewriterAnimationは文字列を切り詰めるためタグが途中まで見えてしまう。こちらはタグを崩さない
        /// </summary>
        /// <param name="text">対象のTextMeshProUGUI</param>
        /// <param name="message">表示するメッセージ（TMPタグを含んでよい）</param>
        /// <param name="charSpeed">1文字あたりの表示時間（秒）</param>
        /// <param name="cancellationToken">キャンセル用トークン</param>
        public static async UniTask RichTextTypewriterAnimation(
            this TextMeshProUGUI text,
            string message,
            float charSpeed = 0.05f,
            CancellationToken cancellationToken = default
            )
        {
            if (!text || string.IsNullOrEmpty(message)) return;

            text.text = message;

            // タグを除いた実際の表示文字数はメッシュ更新後にしか分からない
            text.ForceMeshUpdate();
            var total = text.textInfo.characterCount;
            if (total <= 0) return;

            text.maxVisibleCharacters = 0;

            var motion = LMotion.Create(0f, total, charSpeed * total)
                .WithEase(Ease.Linear)
                .Bind(value =>
                {
                    if (text) text.maxVisibleCharacters = Mathf.Min(Mathf.FloorToInt(value), total);
                })
                .AddTo(text.gameObject);

            try
            {
                await motion.ToUniTask(cancellationToken);
            }
            catch (System.OperationCanceledException)
            {
                // キャンセル時は全文を表示
                if (text) text.maxVisibleCharacters = total;
                throw;
            }

            if (text) text.maxVisibleCharacters = total;
        }

        /// <summary>
        /// TransformをLitMotionで指定位置に移動
        /// </summary>
        public static MotionHandle MoveTo(this Transform transform, Vector3 targetPosition, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(transform.localPosition, targetPosition, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToLocalPosition(transform)
                .AddTo(transform.gameObject);
        }

        /// <summary>
        /// TransformをLitMotionで指定スケールに変更
        /// </summary>
        public static MotionHandle ScaleTo(this Transform transform, Vector3 targetScale, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(transform.localScale, targetScale, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToLocalScale(transform)
                .AddTo(transform.gameObject);
        }

        /// <summary>
        /// TransformをLitMotionで指定回転に変更
        /// </summary>
        public static MotionHandle RotateTo(this Transform transform, Quaternion targetRotation, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(transform.rotation, targetRotation, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToRotation(transform)
                .AddTo(transform.gameObject);
        }

        /// <summary>
        /// バウンドアニメーション（Transform版）
        /// オブジェクトが跳ねるような動きを実現
        ///
        /// 注意: このメソッドはUtils.EaseOutBounce関数に依存しています
        /// Utils.csがプロジェクトに含まれていることを確認してください
        /// </summary>
        /// <param name="trans">対象のTransform</param>
        /// <param name="targetPos">目標位置</param>
        /// <param name="duration">アニメーション時間</param>
        /// <returns>アニメーションハンドル</returns>
        public static MotionHandle CreateBounceMotion(this Transform trans, Vector3 targetPos, float duration)
        {
            var startPos = trans.position;
            return LMotion.Create(0f, 1f, duration)
                .WithEase(Ease.Linear)
                .WithOnComplete(() => { })
                .Bind(t =>
                {
                    var bounceValue = Utils.EaseOutBounce(t);
                    var y = Mathf.Lerp(startPos.y, targetPos.y, bounceValue);
                    var x = Mathf.Lerp(startPos.x, targetPos.x, t);
                    var z = Mathf.Lerp(startPos.z, targetPos.z, t);
                    trans.position = new Vector3(x, y, z);
                })
                .AddTo(trans.gameObject);
        }

        /// <summary>
        /// RectTransformをLitMotionで指定位置に移動（anchoredPosition）
        /// </summary>
        public static MotionHandle MoveToAnchored(this RectTransform rectTransform, Vector2 targetPosition, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(rectTransform.anchoredPosition, targetPosition, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToAnchoredPosition(rectTransform)
                .AddTo(rectTransform.gameObject);
        }

        /// <summary>
        /// RectTransformをLitMotionで開始位置から指定位置に移動（anchoredPosition）
        /// </summary>
        public static MotionHandle MoveToAnchoredFrom(this RectTransform rectTransform, Vector2 startPosition, Vector2 targetPosition, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(startPosition, targetPosition, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToAnchoredPosition(rectTransform)
                .AddTo(rectTransform.gameObject);
        }

        /// <summary>
        /// RectTransformのX座標のみをLitMotionで移動
        /// </summary>
        public static MotionHandle MoveToX(this RectTransform rectTransform, float targetX, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(rectTransform.anchoredPosition.x, targetX, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .Bind(x => rectTransform.anchoredPosition = new Vector2(x, rectTransform.anchoredPosition.y))
                .AddTo(rectTransform.gameObject);
        }

        /// <summary>
        /// RectTransformのY座標のみをLitMotionで移動
        /// </summary>
        public static MotionHandle MoveToY(this RectTransform rectTransform, float targetY, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(rectTransform.anchoredPosition.y, targetY, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .Bind(y => rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, y))
                .AddTo(rectTransform.gameObject);
        }

        /// <summary>
        /// RectTransformを左右に震わせ、元の位置で止める（できない操作の知らせなど）
        /// 震えている途中で重ねて呼ぶときは、基準の位置がずれないように前のハンドルを完了させてから呼ぶ
        /// </summary>
        public static MotionHandle ShakeX(this RectTransform rectTransform, float strength, float duration, int frequency = 6)
        {
            return LMotion.Punch.Create(rectTransform.anchoredPosition.x, strength, duration)
                .WithFrequency(frequency)
                .BindToAnchoredPositionX(rectTransform)
                .AddTo(rectTransform.gameObject);
        }

        /// <summary>
        /// RectTransformをLitMotionで指定サイズに変更（sizeDelta）
        /// </summary>
        public static MotionHandle SizeTo(this RectTransform rectTransform, Vector2 targetSize, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(rectTransform.sizeDelta, targetSize, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .BindToSizeDelta(rectTransform)
                .AddTo(rectTransform.gameObject);
        }

        /// <summary>
        /// AudioSourceを再生しながら音量をフェードインさせる
        /// </summary>
        public static MotionHandle PlayWithFadeIn(this AudioSource audioSource, float targetVolume, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            audioSource.volume = 0f;
            audioSource.Play();
            return LMotion.Create(0f, targetVolume, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .Bind(v => audioSource.volume = v)
                .AddTo(audioSource.gameObject);
        }

        /// <summary>
        /// AudioSourceの音量をフェードアウトさせて停止する
        /// </summary>
        public static MotionHandle StopWithFadeOut(this AudioSource audioSource, float duration, Ease ease = Ease.Linear, bool ignoreTimeScale = false)
        {
            return LMotion.Create(audioSource.volume, 0f, duration)
                .WithEase(ease)
                .WithScheduler(ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update)
                .WithOnComplete(() => audioSource.Stop())
                .Bind(v => audioSource.volume = v)
                .AddTo(audioSource.gameObject);
        }

        /// <summary>
        /// バウンドアニメーション（RectTransform版・anchoredPosition用）
        /// UI要素が跳ねるような動きを実現
        ///
        /// 注意: このメソッドはUtils.EaseOutBounce関数に依存しています
        /// Utils.csがプロジェクトに含まれていることを確認してください
        /// </summary>
        /// <param name="rectTrans">対象のRectTransform</param>
        /// <param name="targetPos">目標位置</param>
        /// <param name="duration">アニメーション時間</param>
        /// <returns>アニメーションハンドル</returns>
        public static MotionHandle CreateBounceMotion(this RectTransform rectTrans, Vector2 targetPos, float duration)
        {
            var startPos = rectTrans.anchoredPosition;
            return LMotion.Create(0f, 1f, duration)
                .WithEase(Ease.Linear)
                .WithOnComplete(() => { })
                .Bind(t =>
                {
                    var bounceValue = Utils.EaseOutBounce(t);
                    var y = Mathf.Lerp(startPos.y, targetPos.y, bounceValue);
                    var x = Mathf.Lerp(startPos.x, targetPos.x, t);
                    rectTrans.anchoredPosition = new Vector2(x, y);
                })
                .AddTo(rectTrans.gameObject);
        }

        /// <summary>
        /// Materialのfloatプロパティをアニメーションする
        /// </summary>
        public static MotionHandle MaterialFloatTo(this Material material, int propertyId, float target, float duration, Ease ease = Ease.Linear, GameObject owner = null)
        {
            var builder = LMotion.Create(material.GetFloat(propertyId), target, duration)
                .WithEase(ease)
                .Bind(value => material.SetFloat(propertyId, value));
            return owner ? builder.AddTo(owner) : builder;
        }

        /// <summary>
        /// 複数のUI要素をスタッガード（順次遅延）でスライド+フェードインさせる
        /// 各要素は現在位置からslideOffset分ずれた位置から元の位置へスライドする
        /// </summary>
        /// <param name="targets">アニメーション対象のリスト。CanvasGroupがnullの場合フェードなし</param>
        /// <param name="slideOffset">目標位置からの開始オフセット</param>
        /// <param name="duration">各要素のアニメーション時間</param>
        /// <param name="staggerDelay">各要素間の遅延時間</param>
        /// <param name="handles">生成されたMotionHandleの追加先</param>
        /// <param name="moveEase">移動アニメーションのイージング</param>
        /// <param name="fadeEase">フェードアニメーションのイージング。nullでフェードなし</param>
        /// <param name="ignoreTimeScale">TimeScaleを無視するか</param>
        public static void StaggeredSlideIn(
            this IReadOnlyList<(RectTransform rect, CanvasGroup canvasGroup)> targets,
            Vector2 slideOffset,
            float duration,
            float staggerDelay,
            List<MotionHandle> handles,
            Ease moveEase = Ease.OutCubic,
            Ease? fadeEase = Ease.OutCubic,
            bool ignoreTimeScale = false)
        {
            var scheduler = ignoreTimeScale ? MotionScheduler.UpdateIgnoreTimeScale : MotionScheduler.Update;

            for (var i = 0; i < targets.Count; i++)
            {
                var (rect, canvasGroup) = targets[i];
                var targetPos = rect.anchoredPosition;
                var startPos = targetPos + slideOffset;
                var delay = staggerDelay * i;

                rect.anchoredPosition = startPos;

                var moveHandle = LMotion.Create(startPos, targetPos, duration)
                    .WithEase(moveEase)
                    .WithDelay(delay)
                    .WithScheduler(scheduler)
                    .BindToAnchoredPosition(rect)
                    .AddTo(rect.gameObject);
                handles.Add(moveHandle);

                // フェードアニメーション（fadeEaseがnullでなく、CanvasGroupが存在する場合）
                if (fadeEase.HasValue && canvasGroup)
                {
                    canvasGroup.alpha = 0f;
                    var fadeHandle = LMotion.Create(0f, 1f, duration)
                        .WithEase(fadeEase.Value)
                        .WithDelay(delay)
                        .WithScheduler(scheduler)
                        .BindToAlpha(canvasGroup)
                        .AddTo(canvasGroup.gameObject);
                    handles.Add(fadeHandle);
                }
            }
        }
        // 同一 CanvasGroup 上の Fade 競合対策。同フレームで FadeOut→FadeIn が重なると
        // 完了順の不定性で「閉じ勝ち」に固着するため、新しい Fade が常に前の Fade を打ち切る
        private static readonly System.Collections.Generic.Dictionary<CanvasGroup, MotionHandle> ActiveFades = new();

        private static void CancelActiveFade(CanvasGroup canvasGroup)
        {
            if (ActiveFades.TryGetValue(canvasGroup, out var handle) && handle.IsActive()) handle.Cancel();
            ActiveFades.Remove(canvasGroup);
        }

        private static MotionHandle TrackFade(CanvasGroup canvasGroup, MotionHandle handle)
        {
            ActiveFades[canvasGroup] = handle;
            return handle;
        }

    }
#pragma warning restore VUA3001
}
