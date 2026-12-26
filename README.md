# my-unity-utils

Unityプロジェクトで再利用可能なユーティリティスクリプト集

## 📦 概要

Unityゲーム開発で頻繁に使用するユーティリティスクリプトを34個収録しています。UI、アニメーション、オーディオ、デバッグツールなど、カテゴリ別に整理されています。

## 📂 スクリプト一覧

### UI/ (11ファイル)

- **ButtonSe.cs** - ボタンSE自動再生コンポーネント
- **ButtonSelectionGlow.cs** - ボタン選択/ホバー時のグロー効果
- **ButtonTween.cs** - ボタンアニメーション
- **CanvasGroupSwitcher.cs** - CanvasGroupの切り替え管理
- **FadeImageView.cs** - 画像フェード演出
- **MultiImageButton.cs** - 複数Graphic対応ボタン
- **MyButton.cs** - 拡張ボタンコンポーネント
- **SceneSwitchLeftButton.cs** - シーン切り替えボタン
- **TextAutoSizer.cs** - テキスト自動サイズ調整
- **TMPInputFieldCaretFixer.cs** - TextMeshPro InputFieldのキャレット修正
- **UILineRenderer.cs** - UI用ライン描画
- **Spotlight/SpotlightMask.cs** - 暗幕に縁のぼけた穴を開けて場所を示す (チュートリアルのクリック位置の誘導。穴の中のクリックは下へ通す。シェーダ・マテリアル同梱)

### UI/ScreenKeyboard/ (8ファイル)

コントローラーと、画面に触れる指だけで文字を打てる、画面のキーボード。uGUI の `InputField` と `TMP_InputField` のどちらの欄にも、欄の側を変えずに付く。Steam の SDK は使わない。

- **ScreenKeyboard.cs** - 進行役。選んで打っている欄を毎コマ見て、コントローラーを手にしていれば (Steam Deck では指でも) 出す。本物のキーで打ち始めたら引っ込む
- **ScreenKeyboardView.cs** - 鍵盤の見た目。Prefab の根に置き、板・行・鍵を結ぶ
- **ScreenKeyView.cs** - 鍵 1 つ。`Button` は押したときに選択を移して欄を閉じるので、使わない
- **TypedLine.cs** - 打っている字を写す行。長い字は文字の位置に合わせて送る
- **ScreenKeys.cs** - 面 (かな・カナ・英字) の字の並びと、鍵の行き来
- **TypedText.cs** - 打っている字と文字の位置。濁点・半濁点・小さい字の切り替えもここ
- **TypingField.cs** - uGUI と TextMeshPro の欄を同じに扱う口。`TypingField.Current` が、いま打っている欄
- **LabelText.cs** - `Text` と `TMP_Text` の文字を同じに扱う口
- **ScreenKeyboard.inputactions** - 割り当て (A 打つ、X 消す、Y 濁点か空白、LB・RB 面、LT・RT 文字の位置、Start・B おわる)
- **ScreenKeyboardView.prefab** - 無地の鍵盤。そのまま置いて使える。中の部品は **ScreenKeyView.prefab** (字の鍵)・**ScreenCommandKeyView.prefab** (字でない鍵)・**ScreenKeyIcon.prefab** (ボタンの絵)

使い方:

1. `ScreenKeyboardView.prefab` を、場面の Canvas (基準 1920x1080) のいちばん手前に置く。
2. `builder.RegisterEntryPoint(_ => new ScreenKeyboard(view, () => isJapanese), Lifetime.Singleton).AsSelf()` で登録する。2 つ目には、かなの面を出すかを渡す。VContainer を使わないなら、毎コマ `Tick` を呼ぶ。
3. 取り消しやショートカットを受ける所は、`IsActive` の間は何もしない。Arinn を使うなら `SetMoveBlocker(() => keyboard.IsActive || TypingField.Current.IsActive)` も渡す。

見た目をゲームに合わせるときは、`ScreenKeyboardView.prefab` と `ScreenKeyView.prefab` の Variant を作り、字の鍵の Variant を鍵盤の `letterPrefab` に入れる。

- 書体は空で、TextMeshPro の既定の書体が入る。既定の書体にかなが無いゲームでは、2 つの Variant の文字に、かなのある書体を入れる。
- ボタンの絵は、`KeyGuideIcon.DefaultIconProvider` を設定したゲームで、コントローラーを使っているときだけ出る。
- 字でない鍵の日本語 (かな・カナ・英字・空白・消す・おわる) の訳は、ゲームの側で付ける。

打ち終えたときに欄の `onSubmit` は呼ばない。欄を閉じるだけなので、`onEndEdit` で受ける。漢字への変換は持たない。

### Animation/ (3ファイル)

- **FloatMove.cs** - オブジェクトの浮遊アニメーション
- **SpriteSheetAnimator.cs** - スプライトシートアニメーション再生
- **SteppedRotationAnimator.cs** - 角度を補間せずコマ送りで切り替える揺れ

### Core/ (6ファイル)

- **ExtendedMethods.cs** - 拡張メソッド集（Transform, Image, Text等）
- **IModule.cs** - シーンのDIへ組み込む機能単位
- **ModuleContainerBuilderExtensions.cs** - IModuleの登録ヘルパー
- **SerializableDictionary.cs** - Unity-serializable Dictionary実装
- **SingletonMonoBehaviour.cs** - スレッドセーフシングルトン
- **Utils.cs** - 汎用ユーティリティ関数

### Audio/ (2ファイル)

- **BgmManager.cs** - BGM再生管理（LitMotionフェード、ダッキング対応）
- **SeManager.cs** - SE再生管理（20チャンネル、重要度制御）

### Debug/ (3ファイル)

- **CurrentSelectedGameObjectChecker.cs** - UI選択状態デバッグツール
- **DebugLogDisplay.cs** - ゲーム画面上へのログ表示
- **GameViewCapture.cs** - ゲームビュースクリーンショット撮影

### System/ (12ファイル)

- **AsyncPrefabContainerBuilderExtensions.cs** - 非同期生成プレハブのVContainer登録ヘルパー
- **AsyncPrefabHost.cs** - Addressablesのプレハブをシーン開始時に生成しDIへ載せる
- **CameraAspectRatioHandler.cs** - カメラアスペクト比管理
- **CameraShake.cs** - カメラシェイク効果
- **CanvasAspectRatioFitter.cs** - Canvasアスペクト比調整
- **CreditService.cs** - クレジット表示サービス
- **DataPersistence.cs** - プラットフォーム非依存データ保存
- **InputActionExtensions.cs** - Input System + R3統合
- **IrisShot.cs** - アイリスショットトランジション
- **LicenseService.cs** - ライセンス管理サービス
- **MacGamepad/MacGamepadBridge.cs** - macOS で、Xbox Elite Series 2 のような「キーボードを兼ねるパッド」を「入力監視」の許可なしで使えるようにする (下の「macOS のパッド」)
- **RandomManager.cs** - シード付き乱数生成
- **RenderTextureAspectManager.cs** - RenderTextureアスペクト管理
- **TweetService.cs** - Twitter投稿サービス
- **VersionText.cs** - バージョン情報表示

### KeyGuide/ (6ファイル)

キー・ボタンの操作ガイドに出す入力アイコンを、割り当てと最後に触った入力 (`LastInputDevice`) から引く。アイコンの絵柄はゲームごとに用意する。

- **KeyGuideResolver.cs** - InputAction の割り当てからアイコンのキー (`keyboard/tab`, `gamepad/buttonsouth`, `mouse/leftbutton`) を求める。割り当ての変更・バインディングマスク・修飾キー付きの割り当て・`*/{Cancel}` などに対応し、XInput / DualShock は `gamepad/` にまとめる
- **KeyGuideKeys.cs** - 求めたキーの組 (本体と修飾キー)
- **KeyGuideIcon.cs** - InputActionReference のアイコンを uGUI の Image に出すコンポーネント。入力の切り替えで自動で引き直し、`KeyGuideIcon.RefreshAll()` で割り当て変更後に引き直す
- **IKeyGuideIconProvider.cs** - キーからアイコンを渡す口。`KeyGuideIcon.DefaultIconProvider` に起動時に設定するか、コンポーネントに表を持たせる
- **KeyGuideIconTable.cs** - キーとアイコンの対応表 (ScriptableObject)。同じフォルダのスプライトを相対パスのキーでエディタが自動登録する
- **AddressablesKeyGuideIconProvider.cs** - キーから組み立てたアドレスで Addressables から読み込む (`ADDRESSABLES` 定義時のみ)

### Editor/

- **KeyGuideIconTableRegisterer.cs** - KeyGuideIconTable へ同じフォルダの入力アイコンを自動登録する
- **AudioImportBuildGuard.cs** - 音声が AudioClip として取り込めていないときにビルドを止める (下の「音声の取り込みの検査」)

## 🔊 音声の取り込みの検査 (AudioImportBuildGuard)

音声の取り込みに失敗したまま、無音のビルドが成功するのを防ぐ。置くだけで効き、設定は要らない。

### 仕組み

- WebGL 向けの AudioClip は AAC (mp4) に変換して取り込まれる。macOS のエディタでは Unity の FSBTool が `afconvert -f mp4f -d aac ...` を**絶対パスでなく名前で**呼ぶ
- `afconvert` は `/usr/bin` にあるので、Unity を起動した環境の PATH に `/usr/bin` が無いと、変換が `FSBTool ERROR: Failed encoding audio clip '...' to AAC.` で失敗する (nix-darwin の `services.github-runners` で動かす CI ランナー等)
- 取り込みに失敗した音声は AudioClip ではなく `DefaultAsset` になる。`BgmManager` / `SeManager` の登録はクリップを解決できず、null のままビルドに焼き込まれる。ビルドは成功し、例外も出ない
- 実行時は `PlayBGM` / `PlaySe` がクリップの無い AudioSource を鳴らすだけなので、Web Audio へは読み込みも再生も頼まれず、音は一つも出ない
- 失敗した取り込み結果は Library にキャッシュされる。PATH を直しただけでは取り込み直されないので、直したあとは音声を再インポートする (Library を作り直す CI なら不要)

### 見分け方

- Library: `Library/Artifacts` に `Failed encoding audio clip` を含む ImportLog が残る。`Library/LastBuild.buildreport` に音声ファイルが 1 件も無い
- ビルド: `build.data` の中の `globalgamemanagers.assets` で、BGM / SE の登録 (名前の直後の PPtr) が `fileID 0 / pathID 0` になっている
- ブラウザ: framework の `_JS_Sound_Load` / `_JS_Sound_Play` が一度も呼ばれない (`_JS_Sound_Init` とリスナー位置の更新だけが呼ばれる)

### 検査

- 音声の取り込み手順 (`AudioImporter`) で取り込まれたのに AudioClip になっていない `Assets/` 配下のファイルを探し、1 件でもあれば `BuildFailedException` でビルドを止める。使っていない音声でも止める (取り込めない音声が残っていること自体が直すべき状態のため)
- 止めるのは前処理 (`IPreprocessBuildWithReport`) ではなく、その前の準備段 (`BuildPlayerProcessor.PrepareForBuild`)。前処理の 1 つが例外を投げても Unity は残りの前処理を呼び続けるため、性能テストのパッケージが `Assets/Resources` に書く一時ファイル (`PerformanceTestRun*.json`) が、走らない後処理に消されずに作業ツリーへ残る
- EditMode テスト `AudioImportBuildGuardTest` が、プロジェクトの音声がすべて AudioClip として取り込まれていることと、壊れた wav でビルドが止まることを確かめる

## 🎮 macOS のパッド (MacGamepadBridge)

置くだけで効き、設定は要らない。macOS のビルドでだけ動く (エディタでは動かない)。

- Input System は macOS のパッドを HID から読む。Xbox Elite Series 2 のように「キーボードを兼ねる機器」として名乗るパッドは、macOS が「入力監視」(システム設定 → プライバシーとセキュリティ) の許可を求め、許可の無いアプリには入力を渡さない。Input System の一覧には出るのに、押しても何も届かない
- この許可は実行ファイルごとに覚えられる。署名が ad-hoc のビルドは作り直すたびに別物とみなされるので、前のビルドで許可していても、次のビルドでは効かない
- 許可が無い間だけ、許可の要らない Apple の GameController から同じパッドを読み、代わりの `Gamepad` として流す。その間は、代わりのある HID のパッドを止めて、入力が二重に届かないようにする (GameController が扱わないパッドは止めない)。許可があれば何もしない
- 効いているときは、プレイヤーのログに `[MacGamepadBridge] 「入力監視」の許可が無いので…` が 1 行出る
- `libGameControllerBridge.dylib` は `System/MacGamepad/Native~/build.sh` で作る (Apple silicon と Intel の両対応)。Windows で Mac 版をビルドするときも使えるよう、作ったものを置いてある

## 🔧 使用方法

### Git Submoduleとして使用（推奨）

my-unity-templateと組み合わせて使用する場合：

```bash
# 自動セットアップ（my-unity-templateを使用）
# Unity Editor: Tools > Unity Template > Setup Utils Submodule
```

手動セットアップ：

```bash
# プロジェクトルートにSubmoduleを追加
git submodule add https://github.com/void2610/my-unity-utils.git my-unity-utils

# シンボリックリンクを作成
# Windows:
mklink /J Assets\Scripts\Utils ..\..\my-unity-utils

# macOS/Linux:
ln -s ../../my-unity-utils Assets/Scripts/Utils
```

### 直接コピー

```bash
# スクリプトをプロジェクトに直接コピー
cp -r my-unity-utils/* <YourUnityProject>/Assets/Scripts/Utils/
```

## 📚 依存関係

一部のスクリプトは以下のパッケージに依存しています：

- **Unity Input System** - InputActionExtensions.cs
- **TextMeshPro** - 各種TMPro関連スクリプト
- **R3** - ExtendedMethods.cs（条件付きコンパイル）
- **UniTask** - 各種async/await対応スクリプト
- **LitMotion** - BgmManager.cs, FloatMove.cs等
- **UIEffect** - IrisShot.cs
- **Addressables** - IrisShot.cs, AsyncPrefabHost.cs, MultiPlatformBuildWindowBase.cs（条件付きコンパイル）

### Addressablesを使用する場合

Addressablesパッケージをインストールすれば、asmdefの`versionDefines`により`ADDRESSABLES`シンボルが自動で定義される。Scripting Define Symbolsへの手動追加は不要。

パッケージ未導入の場合、`AsyncPrefabHost.cs`はコンパイル対象から外れ、IrisShotのAddressables経路とビルド時のAddressablesコンテンツ生成は無効になる。

## 🔄 更新方法

### Submoduleとして使用している場合

```bash
# 最新版を取得
cd my-unity-utils
git pull origin main
cd ..
git add my-unity-utils
git commit -m "Update my-unity-utils submodule"
```

### スクリプトを編集した場合

```bash
cd my-unity-utils
git add .
git commit -m "Update utility scripts"
git push
```

## 📄 ライセンス

MIT License

## 🔗 関連リポジトリ

- **[my-unity-template](https://github.com/void2610/my-unity-template)** - Unity開発環境自動セットアップツール
