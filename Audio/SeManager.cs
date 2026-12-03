using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using LitMotion;
using UnityEngine;
using UnityEngine.Audio;
using DelayType = Cysharp.Threading.Tasks.DelayType;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// 効果音再生を管理するシングルトンクラス
    /// 20チャンネル対応、重要度制御、ランダムピッチ機能付き
    /// </summary>
    public class SeManager : SingletonMonoBehaviour<SeManager>
    {
        [System.Serializable]
        public class SoundData
        {
            public string name;
            public AudioClip audioClip;
            public float volume = 1.0f;
        }

        [Header("設定")]
        [SerializeField] private AudioMixerGroup seMixerGroup;
        [SerializeField] private SoundData[] soundData;
        [SerializeField] private int maxChannels = 20;

        /// <summary>
        /// Inspector に登録済みの SE 名とクリップを列挙する（エディタのリファレンス表示・試聴等の目録用途）
        /// </summary>
        public IEnumerable<(string name, AudioClip clip)> EnumerateSeEntries() => soundData.Select(d => (d.name, d.audioClip));

        /// <summary>
        /// SE音量プロパティ（0.0f～1.0f）
        /// </summary>
        public float SeVolume
        {
            get => _seVolume;
            set
            {
                _seVolume = Mathf.Clamp01(value);
                if (_seVolume <= 0.0f) _seVolume = 0.0001f;

                seMixerGroup.audioMixer.SetFloat("SeVolume", Mathf.Log10(_seVolume) * 20);
                PlayerPrefs.SetFloat(AudioVolumePrefs.SeVolumeKey, _seVolume);
            }
        }

        private AudioSource[] _seAudioSourceList;
        // 各チャンネルで現在再生中の再生ハンドル (StopSe(handle) で「その再生だけ」を狙い撃ちするため)。0 = 無効
        private int[] _seHandles;
        private int _handleSeq;
        private float _seVolume = 0.5f;

        /// <summary>
        /// 遅延してSEを再生
        /// </summary>
        /// <param name="seName">SE名</param>
        /// <param name="delayTime">遅延時間（秒）</param>
        /// <param name="volume">音量倍率</param>
        /// <param name="pitch">ピッチ</param>
        /// <param name="important">重要なSEフラグ</param>
        public void WaitAndPlaySe(string seName, float delayTime, float volume = 1.0f, float pitch = 1.0f, bool important = false) => WaitAndPlaySeAsync(seName, delayTime, volume, pitch, important).Forget();

        /// <summary>
        /// 遅延してAudioClipを再生
        /// </summary>
        /// <param name="clip">再生するAudioClip</param>
        /// <param name="delayTime">遅延時間（秒）</param>
        /// <param name="volume">音量倍率</param>
        /// <param name="pitch">ピッチ</param>
        /// <param name="important">重要なSEフラグ</param>
        public void WaitAndPlaySe(AudioClip clip, float delayTime, float volume = 1.0f, float pitch = 1.0f, bool important = false) => WaitAndPlaySeAsync(clip, delayTime, volume, pitch, important).Forget();

        /// <summary>
        /// 現在再生中のSE数を取得
        /// </summary>
        /// <returns>再生中のSE数</returns>
        public int GetPlayingSeCount() => _seAudioSourceList.Count(audioSource => audioSource.isPlaying);

        /// <summary>
        /// AudioClipを直接指定してSEを再生
        /// </summary>
        /// <param name="clip">再生するAudioClip</param>
        /// <param name="volume">音量倍率</param>
        /// <param name="pitch">ピッチ</param>
        /// <param name="important">重要なSEフラグ（チャンネル不足時に強制再生）</param>
        /// <returns>この再生の再生ハンドル (<see cref="StopSe(int)"/> で停止可能。失敗時は 0)</returns>
        public int PlaySe(AudioClip clip, float volume = 1.0f, float pitch = 1.0f, bool important = false)
        {
            var audioSource = GetAvailableAudioSource(important);
            if (!clip)
            {
                Debug.LogError("AudioClip could not be found.");
                return 0;
            }
            if (!audioSource)
            {
                Debug.LogWarning("There is no available AudioSource.");
                return 0;
            }

            audioSource.clip = clip;
            audioSource.volume = volume;
            audioSource.pitch = pitch;
            audioSource.Play();
            return AssignHandle(audioSource);
        }

        /// <summary>
        /// 再生したチャンネルに一意の再生ハンドルを割り当てて返す (プール内部は隠蔽したまま狙い撃ち停止を可能にする)
        /// </summary>
        private int AssignHandle(AudioSource source)
        {
            var index = System.Array.IndexOf(_seAudioSourceList, source);
            if (index < 0) return 0;
            var handle = ++_handleSeq;
            _seHandles[index] = handle;
            return handle;
        }

        /// <summary>
        /// 再生ハンドルを指定してその再生だけを停止する。
        /// 既にそのチャンネルが別の SE に再利用されていればハンドルが一致せず何もしない (誤って他の音を切らない)。
        /// </summary>
        /// <param name="handle"><see cref="PlaySe(string, float, float, bool)"/> 等が返した再生ハンドル</param>
        public void StopSe(int handle)
        {
            if (handle <= 0) return;

            for (var i = 0; i < _seAudioSourceList.Length; i++)
            {
                if (_seHandles[i] != handle) continue;
                if (_seAudioSourceList[i].isPlaying) _seAudioSourceList[i].Stop();
                _seHandles[i] = 0;
                return;
            }
        }

        /// <summary>
        /// 再生ハンドルの再生がまだ鳴っているか。鳴り終わった・止めた・チャンネルが別の SE に再利用された場合は false
        /// </summary>
        /// <param name="handle"><see cref="PlaySe(string, float, float, bool)"/> 等が返した再生ハンドル</param>
        public bool IsPlaying(int handle)
        {
            if (handle <= 0) return false;
            for (var i = 0; i < _seAudioSourceList.Length; i++)
            {
                if (_seHandles[i] == handle) return _seAudioSourceList[i].isPlaying;
            }
            return false;
        }

        /// <summary>
        /// 名前を指定してSEを再生
        /// </summary>
        /// <param name="seName">SE名</param>
        /// <param name="volume">音量倍率</param>
        /// <param name="pitch">ピッチ（-1でランダム）</param>
        /// <param name="important">重要なSEフラグ</param>
        /// <returns>この再生の再生ハンドル (<see cref="StopSe(int)"/> で停止可能。失敗時は 0)</returns>
        public int PlaySe(string seName, float volume = 1.0f, float pitch = -1.0f, bool important = false)
        {
            var data = soundData.FirstOrDefault(t => t.name == seName);
            var audioSource = GetAvailableAudioSource(important);

            if (data == null)
            {
                Debug.LogWarning($"SE '{seName}' が見つかりません。");
                return 0;
            }
            if (!audioSource) return 0;

            audioSource.clip = data.audioClip;
            audioSource.volume = data.volume * volume;

            // ピッチがマイナスの場合はランダム化
            audioSource.pitch = pitch < 0.0f ? UnityEngine.Random.Range(0.8f, 1.2f) : pitch;
            audioSource.Play();
            return AssignHandle(audioSource);
        }

        /// <summary>
        /// 登録済みSEの長さ（秒）を返す。未登録なら0
        /// </summary>
        /// <param name="seName">SE名</param>
        public float GetSeLength(string seName)
        {
            var data = soundData.FirstOrDefault(t => t.name == seName);
            return data?.audioClip ? data.audioClip.length : 0f;
        }

        /// <summary>
        /// 音量・長さ・フェードアウトを指定して SE を鳴らし、待たずに返す (フェードインなしの <see cref="PlaySeWithFade"/>)
        /// </summary>
        public int PlaySeWithFadeOut(string seName, float volume = 1.0f, float seconds = 0f, float fadeOut = 0f, CancellationToken cancellationToken = default)
            => PlaySeWithFade(seName, volume, seconds, 0f, fadeOut, cancellationToken);

        /// <summary>
        /// 音量・長さ・フェードイン・フェードアウトを指定して SE を鳴らし、待たずに返す。長さで切る・フェードは後ろで掛ける。
        /// ピッチは 1 に固定する (ランダムピッチでは長さが変わり、切る位置とフェードの始まりが決まらないため)
        /// </summary>
        /// <param name="seName">SE名</param>
        /// <param name="volume">音量倍率</param>
        /// <param name="seconds">フェードアウトを除いて鳴らす長さ (秒)。フェードインはこの長さの頭に含む。0 以下はクリップ全長</param>
        /// <param name="fadeIn">鳴らし始めのフェードインの長さ (秒)。0 以下はフェードしない</param>
        /// <param name="fadeOut">フェードアウトの長さ (秒)。seconds が無ければクリップの終わりに合わせて掛ける。0 以下はフェードしない</param>
        /// <param name="cancellationToken">取り消すと後ろで掛けている切り・フェードをやめ、その場で音を止める</param>
        /// <returns>この再生の再生ハンドル (失敗時は 0)</returns>
        public int PlaySeWithFade(string seName, float volume, float seconds, float fadeIn, float fadeOut, CancellationToken cancellationToken = default)
        {
            var handle = PlaySe(seName, volume, 1f);
            if (handle <= 0) return handle;
            if (fadeIn > 0f) FadeInSeAsync(handle, fadeIn, cancellationToken).Forget();

            var clipLength = GetSeLength(seName);
            // 長さが読めないときは切る位置もフェードの始まりも決まらないので、そのまま鳴らす
            if (clipLength <= 0f) return handle;

            // 鳴る長さは「フェードを除く長さ + フェード」で、クリップ全長を超える指定は全長で止める
            var playSeconds = seconds > 0f ? Mathf.Min(seconds + Mathf.Max(0f, fadeOut), clipLength) : clipLength;
            var fadeSeconds = Mathf.Clamp(fadeOut, 0f, playSeconds);
            if (fadeSeconds > 0f || playSeconds < clipLength) FadeOutSeAsync(handle, fadeSeconds, playSeconds - fadeSeconds, cancellationToken).Forget();
            return handle;
        }

        /// <summary>
        /// 鳴らし始めた再生ハンドルの音量を 0 から登録音量まで上げる。取り消し・鳴り終わり・再利用されたチャンネルには触らない
        /// </summary>
        private async UniTaskVoid FadeInSeAsync(int handle, float fadeDuration, CancellationToken cancellationToken)
        {
            var source = FindSource(handle);
            if (!source) return;
            var targetVolume = source.volume;
            source.volume = 0f;
            await LMotion.Create(0f, targetVolume, fadeDuration)
                .Bind(v => { if (IsPlaying(handle)) source.volume = v; })
                .ToUniTask(cancellationToken)
                .SuppressCancellationThrow();
        }

        /// <summary>
        /// 再生ハンドルの音量を 0 まで落としてから止める。鳴り終わっていれば何もしない (fadeDuration が 0 ならその場で止める)
        /// </summary>
        /// <param name="handle"><see cref="PlaySe(string, float, float, bool)"/> 等が返した再生ハンドル</param>
        /// <param name="fadeDuration">フェードアウト時間（秒）</param>
        /// <param name="delay">フェードを始めるまでの待ち（秒）</param>
        /// <param name="cancellationToken">キャンセルトークン。取り消すとその場で音を止める</param>
        public async UniTask FadeOutSeAsync(int handle, float fadeDuration, float delay = 0f, CancellationToken cancellationToken = default)
        {
            try
            {
                if (delay > 0f) await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: cancellationToken);
                var source = FindSource(handle);
                if (!source || !source.isPlaying) return;

                if (fadeDuration > 0f)
                {
                    await LMotion.Create(source.volume, 0f, fadeDuration)
                        // 鳴り終わった・止められた・別の SE に再利用されたチャンネルは触らない
                        .Bind(v => { if (IsPlaying(handle)) source.volume = v; })
                        .ToUniTask(cancellationToken);
                }
                StopSe(handle);
            }
            catch (OperationCanceledException)
            {
                StopSe(handle);
                throw;
            }
        }

        /// <summary>
        /// すべてのSE再生を停止
        /// </summary>
        public void StopAllSe()
        {
            foreach (var audioSource in _seAudioSourceList)
            {
                if (audioSource.isPlaying)
                {
                    audioSource.Stop();
                }
            }
        }

        /// <summary>
        /// 指定したSEを停止
        /// </summary>
        /// <param name="clip">停止するAudioClip</param>
        public void StopSe(AudioClip clip)
        {
            if (!clip) return;

            foreach (var audioSource in _seAudioSourceList)
            {
                if (audioSource.isPlaying && audioSource.clip == clip)
                {
                    audioSource.Stop();
                }
            }
        }

        /// <summary>
        /// 名前を指定してSEをフェードインしながら再生
        /// </summary>
        /// <param name="seName">SE名</param>
        /// <param name="fadeDuration">フェードイン時間（秒）</param>
        /// <param name="volume">最終音量倍率</param>
        /// <param name="pitch">ピッチ</param>
        /// <param name="important">重要なSEフラグ</param>
        public async UniTaskVoid PlaySeWithFadeIn(string seName, float fadeDuration, float volume = 1.0f, float pitch = 1.0f, bool important = false)
        {
            var data = soundData.FirstOrDefault(t => t.name == seName);
            var audioSource = GetAvailableAudioSource(important);

            if (data == null)
            {
                Debug.LogWarning($"SE '{seName}' が見つかりません。");
                return;
            }
            if (!audioSource) return;

            audioSource.clip = data.audioClip;
            audioSource.volume = 0f;
            audioSource.pitch = pitch;
            audioSource.Play();

            var targetVolume = data.volume * volume;
            var elapsed = 0f;

            while (elapsed < fadeDuration && audioSource.isPlaying)
            {
                elapsed += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / fadeDuration);
                await UniTask.Yield();
            }

            audioSource.volume = targetVolume;
        }

        /// <summary>
        /// 名前を指定してSEをループ再生する（CancellationTokenでキャンセル可能）
        /// 足音や環境音など、継続的に再生したいSEに最適
        /// </summary>
        /// <param name="seName">SE名</param>
        /// <param name="interval">再生間隔（秒）</param>
        /// <param name="volume">音量倍率</param>
        /// <param name="pitchMin">ピッチの最小値</param>
        /// <param name="pitchMax">ピッチの最大値</param>
        /// <param name="ignoreTimeScale">タイムスケールを無視するか</param>
        /// <param name="count">再生回数 (-1 で無限。キャンセルまで繰り返す)</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        public async UniTaskVoid PlaySeLoop(string seName, float interval = 0.08f, float volume = 1.0f, float pitchMin = 0.95f, float pitchMax = 1.05f, bool ignoreTimeScale = false, int count = -1, CancellationToken cancellationToken = default)
        {
            try
            {
                var played = 0;
                while (!cancellationToken.IsCancellationRequested && (count < 0 || played < count))
                {
                    PlaySe(seName, volume, UnityEngine.Random.Range(pitchMin, pitchMax));
                    played++;
                    if (count >= 0 && played >= count) return;
                    await UniTask.Delay(TimeSpan.FromSeconds(interval), ignoreTimeScale ? DelayType.UnscaledDeltaTime : DelayType.DeltaTime, cancellationToken: cancellationToken);
                }
            }
            catch (OperationCanceledException) { }
        }

        /// <summary>
        /// 再生ハンドルの再生を受け持つチャンネルを返す。無ければ null
        /// </summary>
        private AudioSource FindSource(int handle)
        {
            if (handle <= 0) return null;
            var index = Array.IndexOf(_seHandles, handle);
            return index < 0 ? null : _seAudioSourceList[index];
        }

        /// <summary>
        /// 遅延SE再生の内部処理（名前指定）
        /// </summary>
        private async UniTaskVoid WaitAndPlaySeAsync(string seName, float delayTime, float volume, float pitch, bool important)
        {
            await UniTask.Delay((int)(delayTime * 1000));
            PlaySe(seName, volume, pitch, important);
        }

        /// <summary>
        /// 遅延SE再生の内部処理（AudioClip指定）
        /// </summary>
        private async UniTaskVoid WaitAndPlaySeAsync(AudioClip clip, float delayTime, float volume, float pitch, bool important)
        {
            await UniTask.Delay((int)(delayTime * 1000));
            PlaySe(clip, volume, pitch, important);
        }

        /// <summary>
        /// 利用可能なAudioSourceを取得する
        /// </summary>
        /// <param name="important">重要な効果音フラグ</param>
        /// <returns>利用可能なAudioSource</returns>
        private AudioSource GetAvailableAudioSource(bool important = false)
        {
            // 使用中でないAudioSourceを探す
            var unusedAudioSource = _seAudioSourceList.FirstOrDefault(t => !t.isPlaying);
            if (unusedAudioSource) return unusedAudioSource;

            // importantフラグがtrueの場合、強制的に最初のAudioSourceを使用
            if (important)
            {
                var forcedAudioSource = _seAudioSourceList[0];
                forcedAudioSource.Stop(); // 現在の再生を停止
                return forcedAudioSource;
            }

            // 利用可能なAudioSourceがない場合はnullを返す
            return null;
        }

        protected override void Awake()
        {
            base.Awake();

            // AudioSourceリストを初期化
            _seAudioSourceList = new AudioSource[maxChannels];
            _seHandles = new int[maxChannels];
            for (var i = 0; i < _seAudioSourceList.Length; ++i)
            {
                _seAudioSourceList[i] = gameObject.AddComponent<AudioSource>();
                _seAudioSourceList[i].outputAudioMixerGroup = seMixerGroup;
                _seAudioSourceList[i].playOnAwake = false;
            }

            // 保存された音量を読み込み
            _seVolume = PlayerPrefs.GetFloat(AudioVolumePrefs.SeVolumeKey, 0.5f);
            SeVolume = _seVolume;
        }

        private void Start()
        {
            seMixerGroup.audioMixer.SetFloat("SeVolume", Mathf.Log10(_seVolume) * 20);
        }
    }
}
