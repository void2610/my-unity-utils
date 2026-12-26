using System;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using VContainer.Unity;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// コントローラーと、画面に触れる指で文字を打つ。選んで打っている欄 (uGUI か TextMeshPro) を毎コマ見て、画面のキーボードを出し、打った字を欄に書き込む。
    /// 本物のキーで打ち始めたら引っ込み、次にコントローラーに触れるまで出さない。
    /// VContainer のエントリーポイントとして登録するか、毎コマ Tick を呼ぶ
    /// </summary>
    public sealed class ScreenKeyboard : ITickable, IDisposable
    {
        /// <summary>
        /// 打つのに入力を使っているか。出ている間と、打ち終えたコマは真になる。
        /// 打ち終えたボタンを後ろの画面が続けて使わないよう、その間は取り消しやショートカットを受けない
        /// </summary>
        public bool IsActive { get; private set; }
        /// <summary>選んでいる鍵の面。出していなければ null</summary>
        public RectTransform Target => _view.IsOpen ? _view.Target.Face : null;
        public const string MAP = "Typing";
        // 押し続けたときに、繰り返し始めるまでの秒数と、鍵を移る間・字を消す間の秒数
        private const float REPEAT_DELAY = 0.35f;
        private const float MOVE_SECONDS = 0.1f;
        private const float EDIT_SECONDS = 0.07f;
        private const float STICK_DEAD = 0.5f;
        // Steam が、Steam Deck で起動するゲームに渡す
        private static readonly bool ON_STEAM_DECK = Environment.GetEnvironmentVariable("SteamDeck") == "1";

        private readonly ScreenKeyboardView _view;
        private readonly Func<bool> _hasKana;
        private readonly Func<bool> _wanted;
        private readonly InputActionMap _map;
        private readonly InputAction _move;
        private readonly InputAction _type;
        private readonly InputAction _erase;
        private readonly InputAction _assist;
        private readonly InputAction _previousPage;
        private readonly InputAction _nextPage;
        private readonly InputAction _back;
        private readonly InputAction _forward;
        private readonly InputAction _done;
        private readonly CompositeDisposable _disposables = new();
        private TypingField _field;
        private EventSystem _events;
        private InputSystemUIInputModule _module;
        private bool _sentNavigation;
        private bool _deselected;
        private ScreenKeyPage _page;
        private bool _capital;
        // 次の 1 字だけを大文字で打つ
        private bool _capitalOnce;
        private bool _yielded;
        private Vector2Int _direction;
        private float _moveAt;
        private float _editAt;

        /// <param name="view">場面に置いた見た目</param>
        /// <param name="hasKana">かなの面を出すか。偽なら英字だけ</param>
        /// <param name="wanted">欄を選んだときに出すか。省くと、最後に触ったのがコントローラーのときと、Steam Deck で動いているときに出す</param>
        public ScreenKeyboard(ScreenKeyboardView view, Func<bool> hasKana, Func<bool> wanted = null)
        {
            _view = view;
            _hasKana = hasKana;
            _wanted = wanted ?? (() => LastInputDevice.IsGamepad || ON_STEAM_DECK);
            _map = view.Actions.FindActionMap(MAP, true);
            _move = _map["Move"];
            _type = _map["Type"];
            _erase = _map["Erase"];
            _assist = _map["Assist"];
            _previousPage = _map["PreviousPage"];
            _nextPage = _map["NextPage"];
            _back = _map["Back"];
            _forward = _map["Forward"];
            _done = _map["Done"];
            _map.Enable();
            _view.Typed.Subscribe(Type).AddTo(_disposables);
            _view.Turn.Pressed.Subscribe(_ => TurnLetter()).AddTo(_disposables);
            _view.Erase.Pressed.Subscribe(_ => Write(_field.Typed.Erase())).AddTo(_disposables);
            _view.Back.Pressed.Subscribe(_ => Write(_field.Typed.Move(-1))).AddTo(_disposables);
            _view.Forward.Pressed.Subscribe(_ => Write(_field.Typed.Move(1))).AddTo(_disposables);
            _view.PagePressed.Subscribe(OpenPage).AddTo(_disposables);
            _view.DonePressed.Subscribe(_ => Finish()).AddTo(_disposables);
        }

        public void Tick() => Tick(false);

        /// <summary>1 コマ進める。blocked は、案内などが手前に出て入力を受けている間</summary>
        public void Tick(bool blocked)
        {
            if (!_view.IsOpen) Release();
            if (Keyboard.current?.anyKey.wasPressedThisFrame == true) _yielded = true;
            else if (Touched()) _yielded = false;
            if (_view.IsOpen && !blocked) Handle();
            Watch();
        }

        // コントローラーの、打つのに使うボタンのどれかを押したか
        private bool Touched()
        {
            foreach (var action in _map.actions)
            {
                if (action.WasPressedThisFrame()) return true;
            }
            return false;
        }

        private void Watch()
        {
            var field = TypingField.Current;
            if (_view.IsOpen)
            {
                if (!field.IsActive || _yielded) _view.Close();
                return;
            }
            if (!field.IsActive) return;
            if (_done.WasPressedThisFrame())
            {
                // 本物のキーで打っている途中でも、コントローラーで打ち終えられる
                Take();
                field.End();
                return;
            }
            // 指で遊ぶ機器では、機器のキーボードが出る
            if (!_yielded && !Application.isMobilePlatform && _wanted()) Open(field);
        }

        private void Handle()
        {
            if (_done.WasPressedThisFrame())
            {
                Finish();
                return;
            }
            if (_previousPage.WasPressedThisFrame()) _view.PressBesidePage(-1);
            if (_nextPage.WasPressedThisFrame()) _view.PressBesidePage(1);
            if (_assist.WasPressedThisFrame()) _view.PressAssist();
            if (Repeats(_erase)) _view.Erase.Press();
            if (Repeats(_back)) _view.Back.Press();
            if (Repeats(_forward)) _view.Forward.Press();
            var direction = DirectionOf(_move.ReadValue<Vector2>());
            var held = direction != Vector2Int.zero;
            if (Repeats(held && direction != _direction, held, MOVE_SECONDS, ref _moveAt)) _view.Move(direction);
            _direction = direction;
            if (_type.WasPressedThisFrame()) _view.Target.Press();
        }

        private bool Repeats(InputAction action) => Repeats(action.WasPressedThisFrame(), action.IsPressed(), EDIT_SECONDS, ref _editAt);

        // 押したコマと、押し続けて少し待ったあとは一定の間隔で真
        private static bool Repeats(bool began, bool held, float seconds, ref float at)
        {
            var now = Time.unscaledTime;
            if (!began && (!held || now < at)) return false;
            at = now + (began ? REPEAT_DELAY : seconds);
            return true;
        }

        // 深く倒した方の軸だけを見る
        private static Vector2Int DirectionOf(Vector2 stick)
        {
            if (stick.sqrMagnitude < STICK_DEAD * STICK_DEAD) return Vector2Int.zero;
            return Mathf.Abs(stick.x) >= Mathf.Abs(stick.y) ? new Vector2Int(Math.Sign(stick.x), 0) : new Vector2Int(0, Math.Sign(stick.y));
        }

        private void Open(TypingField field)
        {
            Take();
            _field = field;
            _direction = Vector2Int.zero;
            var paged = _hasKana();
            var typed = field.Typed;
            _page = paged ? ScreenKeys.PageOf(typed.Text, ScreenKeyPage.Hiragana) : ScreenKeyPage.Latin;
            CapitalizeStart();
            _view.Open(field.Hint, _page, _capital, paged);
            _view.Show(typed, field.Limit);
        }

        private void Finish()
        {
            _field.End();
            _view.Close();
        }

        // 欄は選んだまま打つので、決定・取り消し・移動を後ろの欄へ届けず、鍵の間や板の外を指で押しても選択を外さない
        private void Take()
        {
            if (IsActive) return;
            IsActive = true;
            _events = EventSystem.current;
            _sentNavigation = _events.sendNavigationEvents;
            _events.sendNavigationEvents = false;
            if (!_events.TryGetComponent(out _module)) return;
            _deselected = _module.deselectOnBackgroundClick;
            _module.deselectOnBackgroundClick = false;
        }

        // 打ち終えた決定が欄へ届くと、もう一度打ち始めてしまうので、戻すのは次のコマ
        private void Release()
        {
            if (!IsActive) return;
            IsActive = false;
            if (_events) _events.sendNavigationEvents = _sentNavigation;
            if (_module) _module.deselectOnBackgroundClick = _deselected;
        }

        private void OpenPage(ScreenKeyPage page)
        {
            _page = page;
            CapitalizeStart();
            _view.ShowPage(_page, _capital);
        }

        // 行の先頭の 1 字は、大文字から始める
        private void CapitalizeStart() => _capital = _capitalOnce = _field.Typed.Start == 0;

        private void Type(char letter)
        {
            var typed = _field.Typed;
            if (!typed.HasRoom(_field.Limit))
            {
                _view.ShowFull();
                return;
            }
            Write(typed.Type(letter));
            if (!_capitalOnce) return;
            _capital = _capitalOnce = false;
            _view.ShowPage(_page, _capital);
        }

        private void TurnLetter()
        {
            if (_page != ScreenKeyPage.Latin)
            {
                Write(_field.Typed.Turn());
                return;
            }
            (_capital, _capitalOnce) = (!_capital, false);
            _view.ShowPage(_page, _capital);
        }

        private void Write(TypedText typed)
        {
            _field.Write(typed);
            _view.Show(typed, _field.Limit);
        }

        public void Dispose()
        {
            _disposables.Dispose();
            _map.Disable();
            Release();
        }
    }
}
