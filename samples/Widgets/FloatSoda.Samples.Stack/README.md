# Stack

## これは何か

`Stack` は複数の子を同じ領域へ重ねて配置するウィジェットです。Flutter の `Stack` に対応します。

子はリストの順に下から積まれ、後の子ほど手前に描かれます。子の位置は2通りの方法で決めます。`Positioned` で包んでいない子は `Alignment` の位置へまとめて配置され、`Positioned` で包んだ子は辺からの距離で絶対配置されます。

## 使い方

### 重ねる

`Children` へ並べるだけで重なります。後の子が手前です。

```csharp
new StackWidget
{
    Alignment = Alignment.Center,
    Children =
    {
        Marker(new Color(124, 205, 255), 110),
        Marker(new Color(255, 111, 97), 80),
        Marker(new Color(255, 209, 102), 50)
    }
}
```

このサンプルは名前空間が `FloatSoda.Samples.Stack` で型名 `Stack` と衝突するため、`StackWidget` というエイリアスを使っています。名前空間が衝突しないアプリでは `new Stack { ... }` と書けます。

### 配置位置を指定する

`Alignment` は `Positioned` を使わないすべての子に効きます。既定は `Alignment.TopLeft` です。

```csharp
new StackWidget
{
    Alignment = Alignment.BottomRight,
    Children =
    {
        Marker(new Color(124, 205, 255), 90),
        Marker(new Color(255, 111, 97), 50)
    }
}
```

### Positioned で絶対配置する

`Stack` の直接の子を `Positioned` で包むと、辺からの距離(`Left` / `Top` / `Right` / `Bottom`)と寸法(`Width` / `Height`)で位置を決められます。

```csharp
new Positioned
{
    Left = 10,
    Top = 10,
    Child = Marker(new Color(124, 205, 255), 48)
}
```

水平方向は `Left` / `Right` / `Width` のうち2つまで、垂直方向は `Top` / `Bottom` / `Height` のうち2つまで指定できます。3つ同時に指定すると `InvalidOperationException` になります。

### 両端を指定して引き伸ばす

同じ軸の両端(`Left` と `Right`、または `Top` と `Bottom`)を指定すると、子はその間の寸法へ引き伸ばされます。

```csharp
new Positioned
{
    Left = 10,
    Right = 10,
    Top = 59,
    Height = 32,
    Child = Fill(new Color(255, 209, 102))
}
```

### はみ出した子を見せる

`Stack` の範囲を超えた `Positioned` の子は、既定では `Stack` の端で切り取られます。はみ出した部分も見せたいときは、`ClipBehavior` に `Clip.None` を指定します。

```csharp
new StackWidget
{
    ClipBehavior = Clip.None,
    Children =
    {
        new Positioned
        {
            Left = 118,
            Top = 47,
            Width = 56,
            Height = 56,
            Child = Fill(new Color(255, 111, 97))
        }
    }
}
```

`Clip` は名前空間 `FloatSoda.Rendering.Layers` にあります。切り取りの判定に使うのは、直接の子の位置と大きさだけです。孫だけがはみ出しているときは切り取られないため、その場合は `ClipRect` で包みます。

## Flutterとの違い

| 項目 | FloatSoda | Flutter |
|---|---|---|
| `Alignment` の指定 | プリセット9種のほか `new Alignment(x, y)` で任意の位置を指定できる。既定は `TopLeft` で、`textDirection` による方向依存の解決は無い | `AlignmentDirectional.topStart` が既定で、`textDirection` の影響を受ける |
| `Positioned` の補助コンストラクタ | 無し | `Positioned.fill` / `Positioned.fromRect` / `Positioned.directional` がある |
| 同一軸に3つ指定した場合 | レイアウト時に `InvalidOperationException` | コンストラクタの `assert` で即座に失敗する(debug ビルド) |

はみ出した子の扱い(`ClipBehavior`、既定は `Clip.HardEdge`)は Flutter と同等です。`Fit`(`StackFit.Loose` / `Expand` / `Passthrough`)の3値と、`Positioned` を使わない子への効き方は Flutter と同等です。

## 実行

**HMD を PC へ接続し、SteamVR を起動してから**、リポジトリルートで実行します。
FloatSoda は表示先によらず起動時に OpenVR を初期化するため、デスクトップ表示でも HMD の接続が必要です。

デスクトップウィンドウへ表示する(HMD を被る必要はない):

```powershell
dotnet run --project samples/Widgets/FloatSoda.Samples.Stack -- --desktop
```

SteamVR ダッシュボードのタブとして表示する:

```powershell
dotnet run --project samples/Widgets/FloatSoda.Samples.Stack
```

## 関連

- [docs/reference/find-widgets.md](../../../docs/reference/find-widgets.md) — 組み込みウィジェット一覧
- [FloatSoda.Samples.Padding](../FloatSoda.Samples.Padding) — 重ねずに余白で位置を作る場合
