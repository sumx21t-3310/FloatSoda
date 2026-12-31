← [ガイド](../../Home.md)

# HMD を被らずに確かめる

## どの方法を使うか

見た目や動きを確かめるために HMD を被る回数は、デスクトップの窓に出す方法、画像にして見る方法、コードから操作と時間を進めて確かめる方法の3つで減らせます。窓に出す方法は、画面をモニターで見ながらマウスで操作でき、マウスの操作に対する動きも確かめられます。画像にする方法は、ウィジェットを PNG ファイルに書き出すので、SteamVR も HMD も要りません。コードから確かめる方法も SteamVR と HMD が要らず、`WidgetTester` でタップやホバー、アニメーションの進行を自動で検証できます。

| 方法 | できること | SteamVR と HMD |
| :-- | :-- | :-- |
| 方法1: デスクトップの窓に出す | 画面をモニターで見る。マウスで押す | 起動と接続が要る |
| 方法2: 画像にして比べる | ウィジェットのある時点の見た目を PNG にして、保存した画像を開いて見る。動きと操作は確かめられない | 要らない |
| 方法3: コードから操作と時間を進めて確かめる | `WidgetTester` で仮想の 800 × 600 画面へマウントし、`Finder` や座標指定のタップ・ホバー・押下中の離脱とテスト時計の進行をコードで検証する | 要らない |

どの方法も、HMD の中で動くことの確認の代わりにはなりません。最後は HMD で確かめます。

## 前提条件

- 方法1: `DashboardWindow` で出している起動のコードがあること
- 方法1: SteamVR を起動し、HMD を接続していること
- 方法2・方法3: テストしたいウィジェットがあること
- 方法2・方法3: プロジェクトに `FloatSoda.Testing` パッケージを足していること

<!-- ※要確認: `FloatSoda.Testing` の取得元(NuGet での公開の有無)と導入コマンド。src/FloatSoda.Testing/FloatSoda.Testing.csproj に PackageId はあるが、NuGet で公開されているかは確かめていない -->

方法1でも HMD の接続が要る理由は、FloatSoda が表示先によらず、起動時に OpenVR を初期化するためです。HMD が未接続だと `Init_HmdNotFound` で起動に失敗します(追跡: #140)。方法1で省けるのは、HMD を頭に付ける手間だけです。

<!-- ※要確認: HMD を接続していない PC で `--desktop` が動かない状況の回避策が今あるか。FloatSodaApp.Initialize() を読み直して確かめる -->

## 方法1: デスクトップの窓に出す

起動のコードで `DashboardWindow` を渡している箇所を、`DesktopWindow` に替えます。`DesktopWindow` は、開発機のデスクトップ上に見える窓として画面を出します。

```csharp
var useDesktop = args.Contains("--desktop");
var hostArgs = args.Where(argument => argument != "--desktop").ToArray();

var builder = Host.CreateApplicationBuilder(hostArgs);
builder.Services.AddFloatSoda();

using var host = builder.Build();
var app = host.Services.GetRequiredService<FloatSodaApp>();

app.CreateWindow(useDesktop
    ? new DesktopWindow { Title = "MyOverlay", Child = root }
    : new DashboardWindow { Dpm = new Dpm(100), Title = "MyOverlay", Child = root });

await host.RunAsync();
```

`Dpm` は `FloatSoda.Abstractions.Geometries` の名前空間にあります。`--desktop` を付けて起動すると窓に出て、付けないと従来どおりダッシュボードに出ます。`--desktop` はこのアプリで処理する引数なので、`Host.CreateApplicationBuilder` に渡す引数から取り除きます。このコードは、[GestureDetector のサンプル](../../../../samples/Widgets/FloatSoda.Samples.GestureDetector/Program.cs)と同じ形です。

```powershell
dotnet run -- --desktop
```

**できた?** デスクトップに窓が出て、マウスで操作できれば、方法1は完了です。

<!-- ※要確認: `DesktopWindow` の窓のサイズが `Size` の指定どおりになるか。実行して確かめる -->

<details>
<summary>できなかったら</summary>

窓が出ない、または起動時に例外が出るときは、[エラーを読んで直す](../../5-troubleshoot/read-errors.md)で原因を切り分けます。HMD を接続していない場合は、前提条件のとおり `Init_HmdNotFound` で失敗します。

</details>

デスクトップで動いても、ダッシュボードで動く証明にはなりません。ウィンドウの種類ごとに、ポインターの座標が届く仕組みが違うためです(追跡: #182)。ボタンを押せる画面は、最後に HMD のダッシュボードでも確かめます。

## 方法2: 画像にして比べる

`WidgetBitmapRenderer.Render` にウィジェットと画像のサイズを渡すと、ビルド、レイアウト、ペイントを1回実行して、結果を `SKBitmap` で返します。この方法は SteamVR を使いません。

```csharp
using FloatSoda.Testing;
using SkiaSharp;

var renderer = new WidgetBitmapRenderer();

using var bitmap = renderer.Render(root, new SKSizeI(400, 300));
using var image = SKImage.FromBitmap(bitmap);
using var data = image.Encode(SKEncodedImageFormat.Png, 100);

File.WriteAllBytes("widget.png", data.ToArray());
```

`root` には、HMD の中に出したい画面のウィジェットを渡します。`Render` は1回しか実行しないので、`Image` ウィジェットのように、画像を非同期で読み込む部品は、読み込み前の状態で描かれます。画像まで描きたいときは、`Image` に渡すものと同じプロバイダーを変数に持ち、`Render` の前に `await provider.ResolveAsync()` を実行します。返されたハンドルは、描画が終わるまで手放さないでください。次の例は、`using var` で、スコープの終わりまでハンドルを保持します。

```csharp
using FloatSoda.Core.Providers;

var provider = new FileImageProvider("photo.png");
Widget imageRoot = new Image { Provider = provider };

using var handle = await provider.ResolveAsync();
using var bitmap = renderer.Render(imageRoot, new SKSizeI(400, 300));
```

`FloatSoda.Samples.PaintingSample` も、ウィジェットのツリーを PNG に書き出します。コードは[PaintingSample の Program.cs](../../../../samples/Showcase/FloatSoda.Samples.PaintingSample/Program.cs)にあります。

<!-- ※要確認: `FloatSoda.Testing` が NuGet で配布されているか(csproj に PackageId はある。公開の有無は NuGet で確かめる) -->

画像を期待する画像と自動で比べる方法は、この手順では扱いません。書き出した PNG を開いて、目で見て確かめます。

**できた?** `widget.png` が保存され、開くと、400 × 300 ピクセルの画像の中で、配置、色、文字が意図どおりになっていれば、方法2は完了です。HMD の中での実寸と操作は、HMD で別に確かめます。

<details>
<summary>できなかったら</summary>

画像の中の配置や大きさが思ったとおりでないときは、[レイアウトの考え方](../../5-troubleshoot/layout-model.md)で、大きさの決まり方を確かめます。例外が出るときは、[エラーを読んで直す](../../5-troubleshoot/read-errors.md)に進みます。

</details>

## 方法3: コードから操作と時間を進めて確かめる

`WidgetTester` を使うと、SteamVR も HMD も起動せずに、800 × 600 ピクセルの仮想画面へウィジェットをマウントし、ポインター操作とテスト時計の進行をコードから検証できます。特定のテストフレームワークには依存しないため、xUnit や通常のコンソールアプリからそのまま呼べます。使い終えたら `using` で `Dispose` し、ツリー内の `State` を破棄してください。

### ポインターを操作して結果を確かめる

`PumpWidget` でウィジェットをマウントしたあと、`Tap` に `Finder` を渡して要素の中心をタップするか、`TapAt`、`MoveTo`、`StartGesture` にオーバーレイ左上を原点とするピクセル座標（`Offset`）を渡して入力を流します。要素のグローバル座標を調べたいときは、`GetCenter` と `GetTopLeft` を使います。`Transform`、`RotatedBox`、`FittedBox` で回転や拡大縮小がかかった要素でも、変換後の位置を計算してタップします。ポインター操作はフレームを進めないため、`OnTap` や `OnPointerEnter` の中で `SetState` した結果をツリーへ反映するには、続けて `await tester.Pump()` を呼びます。

```csharp
using FloatSoda.Geometry;
using FloatSoda.Testing;
using FloatSoda.Widgets;

using var tester = new WidgetTester();
await tester.PumpWidget(root);

// Finder で要素を探して中心をタップし、1フレーム進めて表示の更新を反映する
await tester.Tap(tester.Find.Text("count 0"));
await tester.Pump();

// 更新後のツリーから Text を探して内容と位置を確かめる
var labelFinder = tester.Find.Text("count 1");
Text label = tester.Widget<Text>(labelFinder);
Offset topLeft = tester.GetTopLeft(labelFinder);
Offset center = tester.GetCenter(labelFinder);

// 座標を直接指定してタップすることもできる
await tester.TapAt(new Offset(10, 10));
await tester.Pump();
```

ボタンを押さずにホバーだけ動かしたいときは `MoveTo` を使います。押したままドラッグしたり、押下中にレーザーがオーバーレイの枠外へ抜ける挙動（`Cancel` と `Exit` の発火）を確かめたりするときは、`StartGesture` が返す `TestPointer` を使います。

```csharp
// ホバーを動かして PointerRegion の Enter / Exit を確かめる
await tester.MoveTo(new Offset(10, 10));
await tester.MoveTo(new Offset(300, 300));

// 押したまま動かし、枠外へ抜けたときの Cancel / Exit を確かめる
var pointer = await tester.StartGesture(new Offset(10, 10));
await pointer.MoveTo(new Offset(20, 20));
await pointer.Leave(new Offset(150, 150));
await tester.Pump();
```

押下をそのまま離したいときは、`Leave` の代わりに `await pointer.Up()` を呼びます。

ポインター操作には次の制約があります。

- ポインターは1本だけのため、`StartGesture` で作った `TestPointer` を `Up()` か `Leave()` で終えるまで、`Tap`、`TapAt`、`MoveTo`、`StartGesture` を呼ぶと `InvalidOperationException` になること
- 操作を終えた `TestPointer` に再び `MoveTo`、`Up`、`Leave` を呼ぶと `InvalidOperationException` になること
- `Tap(Finder)`、`GetCenter(Finder)`、`GetTopLeft(Finder)` は、一致が0件または2件以上のとき、もしくは一致した要素に対応する `RenderBox` がないときに `WidgetAssertionException` になること

### テスト時計でアニメーションを進める

`WidgetTester` は、実時間と切り離されたテスト時計（`tester.Clock`、初期値 `TimeSpan.Zero`）を持っています。時計の進め方は、確かめたい対象に合わせて2つから選びます。

| メソッド | 使いどころ | 終了条件 |
| :-- | :-- | :-- |
| `Pump(TimeSpan duration)` | アニメーションの途中経過を確かめるとき、または繰り返し続けるアニメーションを進めるとき | `duration` だけ時計を進めて1フレーム回して終わる |
| `PumpUntilSettled(TimeSpan step, TimeSpan timeout)` | 有限時間で終わるアニメーションや再構築が、最後まで落ち着いた状態を確かめるとき | 未発火のフレームコールバック、再構築待ちの Element、未処理の継続タスクがなくなるまで `step` ずつ進める |

```csharp
using var tester = new WidgetTester();
await tester.PumpWidget(animatedRoot);

// 500ms 進めて途中経過を確かめる
await tester.Pump(TimeSpan.FromMilliseconds(500));

// 残りが終わるまで 100ms 刻みで進める（上限 10 秒）
int frames = await tester.PumpUntilSettled(
    TimeSpan.FromMilliseconds(100),
    TimeSpan.FromSeconds(10)
);
```

テスト時計を使うときは、次の条件に注意してください。

- `PumpWidget` を呼ぶ前に `Pump` または `PumpUntilSettled` を呼ぶと `InvalidOperationException` になること
- 繰り返し続けるアニメーションや止まらない `Ticker` がある状態で `PumpUntilSettled` を呼ぶと、`timeout` を超えて `WidgetAssertionException` になること（この場合は `Pump(TimeSpan)` で必要な時間だけ進めること）

**できた?** テストを実行し、タップ後の表示変化や、指定時刻でのアニメーションの状態が想定どおりになっていれば、方法3は完了です。

<details>
<summary>できなかったら</summary>

タップ後に表示が変わらないときは、操作のあとに `await tester.Pump()` を呼んでいるかと、指定した `Offset` が部品の領域内かを確かめます。反応しない原因の切り分けは[反応しないときに切り分ける](../../5-troubleshoot/not-responding.md)にあります。

</details>

## 結果を確かめる

窓または画像では、次の3点を見ます。コードで確かめる場合は、表示内容の変化やコールバックの発火を `tester.Find` とアサーションで確認します。

- 配置: 部品が思った場所に、思った大きさで並んでいる
- 色: 背景と文字の色が指定どおりに出ている
- 文字: 文字が切れずに、読める大きさで出ている

HMD の中で最後に確かめる項目は、押せるかどうかと、実寸の大きさです。見た目の指定は[見た目を整える](../screen/style-appearance.md)、押せる部品は[ボタンやトグルを組み立てる](../screen/build-buttons-toggles.md)で扱います。

## うまくいかないとき

窓が出ない、または起動やテストの実行で例外が出るときは、[エラーを読んで直す](../../5-troubleshoot/read-errors.md)で原因を切り分けます。
