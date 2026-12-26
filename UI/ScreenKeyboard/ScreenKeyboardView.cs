using System.Collections.Generic;
using JetBrains.Annotations;
using LitMotion;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// コントローラーと指で文字を打つ、画面のキーボードの見た目。打つ欄は後ろの画面にあり、ここには同じ中身を写す。
    /// 画面の全体に敷き、どの画面よりも手前に置く。動かすのは ScreenKeyboard
    /// </summary>
    public sealed class ScreenKeyboardView : MonoBehaviour, IPointerClickHandler
    {
        [Tooltip("打つときのボタンの割り当て (ScreenKeyboard.inputactions)")]
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform board;
        [SerializeField] private TypedLine line;
        [SerializeField] private ScreenKeyView letterPrefab;
        [SerializeField] private RectTransform letters;
        [SerializeField] private ScreenKeyView turn;
        [SerializeField] private ScreenKeyView space;
        [SerializeField] private ScreenKeyView erase;
        [SerializeField] private ScreenKeyView back;
        [SerializeField] private ScreenKeyView forward;
        [SerializeField] private ScreenKeyView done;
        [SerializeField] private RectTransform tabs;
        [Tooltip("面の鍵。ひらがな・カタカナ・英字の順")]
        [SerializeField] private ScreenKeyView[] pages;
        [Tooltip("選んでいる鍵の後ろに敷く縁。ゲームの側で選んでいる物の印を出すなら空")]
        [SerializeField, CanBeNull] private RectTransform frame;

        public bool IsOpen { get; private set; }
        public InputActionAsset Actions => actions;
        public ScreenKeyView Turn => turn;
        public ScreenKeyView Erase => erase;
        public ScreenKeyView Back => back;
        public ScreenKeyView Forward => forward;
        /// <summary>選んでいる鍵</summary>
        public ScreenKeyView Target => _keys[_at.y, _at.x];
        public Observable<char> Typed => _typed;
        public Observable<ScreenKeyPage> PagePressed => _page;
        /// <summary>「おわる」か、板の外が押された</summary>
        public Observable<Unit> DonePressed => done.Pressed.Merge(_outside);
        // 字の列の右に、字でない鍵を 2 列で並べる。幅の広い鍵は、両方の列に同じ物が入る
        private const int COLUMNS = ScreenKeys.COLUMNS + 2;
        // 行とタブの間
        private const float TAB_GAP = 20f;
        private const float FRAME_EDGE = 6f;
        private const float RISE = 40f;
        private const float OPEN_SECONDS = 0.18f;

        private readonly ScreenKeyView[,] _keys = new ScreenKeyView[ScreenKeys.ROWS, COLUMNS];
        private readonly Subject<char> _typed = new();
        private readonly Subject<ScreenKeyPage> _page = new();
        private readonly Subject<Unit> _outside = new();
        private MotionHandle _motion;
        private Vector2Int _at;
        private ScreenKeyPage _shown;
        private bool _capital;
        private float _boardY;

        /// <summary>打っている 1 行を写す。limit は打てる字数で、0 なら上限が無い</summary>
        public void Show(TypedText typed, int limit) => line.Show(typed, limit);

        /// <summary>もう打てないことを知らせる</summary>
        public void ShowFull() => line.ShowFull();

        /// <summary>いまの面でよく使う、字でない鍵を押す。かなでは濁点と小さい字、英字では空白</summary>
        public void PressAssist() => (_shown == ScreenKeyPage.Latin ? space : turn).Press();

        /// <summary>出す。hint は欄が空のときに見せる薄い案内。paged が偽なら、面は英字だけにする</summary>
        public void Open(string hint, ScreenKeyPage page, bool capital, bool paged)
        {
            IsOpen = true;
            // マウスとキーボードだけで遊ぶ人には要らないので、初めて開くときに並べる
            if (!_keys[0, 0]) PlaceLetters();
            line.SetHint(hint);
            SetPaged(paged);
            ShowPage(page, capital);
            // かなは「あ」から、英字は数字の列をとばして「Q」から始める
            Aim(page == ScreenKeyPage.Latin ? new Vector2Int(0, 1) : Vector2Int.zero);
            group.Show();
            _motion.TryCancel();
            _motion = LMotion.Create(0f, 1f, OPEN_SECONDS).WithEase(Ease.OutCubic).WithScheduler(MotionScheduler.UpdateIgnoreTimeScale).Bind(t =>
            {
                group.alpha = t;
                board.anchoredPosition = new Vector2(board.anchoredPosition.x, _boardY - (RISE * (1f - t)));
            });
        }

        public void Close()
        {
            IsOpen = false;
            _motion.TryCancel();
            group.Hide();
        }

        public void ShowPage(ScreenKeyPage page, bool capital)
        {
            (_shown, _capital) = (page, capital);
            for (var row = 0; row < ScreenKeys.ROWS; row++)
            {
                for (var column = 0; column < ScreenKeys.COLUMNS; column++) _keys[row, column].SetLabel(LetterAt(row, column).ToString());
            }
            for (var i = 0; i < pages.Length; i++) pages[i].Choose(i == (int)page);
            var kana = page != ScreenKeyPage.Latin;
            turn.SetLabel(ScreenKeys.TurnSample(page));
            turn.Choose(!kana && capital);
            turn.ShowKey(kana);
            space.ShowKey(!kana);
        }

        /// <summary>隣の面のタブを押す。step は -1 で左、1 で右</summary>
        public void PressBesidePage(int step)
        {
            if (tabs.gameObject.activeSelf) pages[((int)_shown + step + pages.Length) % pages.Length].Press();
        }

        /// <summary>隣の鍵へ移る。端では反対の端へ回る</summary>
        public void Move(Vector2Int step)
        {
            var from = Target;
            var to = _at;
            do
            {
                to = new Vector2Int((to.x + step.x + COLUMNS) % COLUMNS, (to.y - step.y + ScreenKeys.ROWS) % ScreenKeys.ROWS);
            } while (_keys[to.y, to.x] == from);
            Aim(to);
        }

        private char LetterAt(int row, int column) => ScreenKeys.Letter(_shown, row, column, _capital);

        private void Aim(Vector2Int at)
        {
            _at = at;
            if (!frame) return;
            var key = (RectTransform)Target.transform;
            frame.position = key.position;
            frame.sizeDelta = key.rect.size + (Vector2.one * (FRAME_EDGE * 2f));
        }

        // 面が 1 つなら、タブの分まで行を広げる
        private void SetPaged(bool paged)
        {
            tabs.gameObject.SetActive(paged);
            var row = (RectTransform)line.transform;
            var right = paged ? tabs.offsetMin.x - TAB_GAP : tabs.offsetMax.x;
            row.offsetMax = new Vector2(right, row.offsetMax.y);
        }

        private void PlaceLetters()
        {
            var size = ((RectTransform)letterPrefab.transform).sizeDelta;
            var gap = (letters.rect.size - (size * new Vector2(ScreenKeys.COLUMNS, ScreenKeys.ROWS))) / new Vector2(ScreenKeys.COLUMNS - 1, ScreenKeys.ROWS - 1);
            for (var row = 0; row < ScreenKeys.ROWS; row++)
            {
                for (var column = 0; column < ScreenKeys.COLUMNS; column++)
                {
                    var (atRow, atColumn) = (row, column);
                    var key = _keys[row, column] = Instantiate(letterPrefab, letters);
                    ((RectTransform)key.transform).anchoredPosition = new Vector2((column * (size.x + gap.x)) + (size.x / 2f), -(row * (size.y + gap.y)) - (size.y / 2f));
                    key.Pressed.Subscribe(_ => _typed.OnNext(LetterAt(atRow, atColumn)));
                }
            }
        }

        private void Awake()
        {
            var rows = new List<(ScreenKeyView Left, ScreenKeyView Right)> { (turn, turn), (space, space), (erase, erase), (back, forward), (done, done) };
            for (var row = 0; row < rows.Count; row++) (_keys[row, ScreenKeys.COLUMNS], _keys[row, ScreenKeys.COLUMNS + 1]) = rows[row];
            space.Pressed.Subscribe(_ => _typed.OnNext(' '));
            for (var i = 0; i < pages.Length; i++)
            {
                var page = (ScreenKeyPage)i;
                pages[i].Pressed.Subscribe(_ => _page.OnNext(page));
            }
            _boardY = board.anchoredPosition.y;
            Close();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            // 鍵の間を押したときも親のここへ届く
            if (eventData.pointerPressRaycast.gameObject == gameObject) _outside.OnNext(Unit.Default);
        }

        private void OnDestroy()
        {
            _motion.TryCancel();
            _typed.Dispose();
            _page.Dispose();
            _outside.Dispose();
        }
    }
}
