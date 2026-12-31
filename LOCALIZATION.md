# Localization

このドキュメントは、FloatSoda におけるローカライゼーション方針(言語の優先順位、リソースの管理方法、翻訳の追加手順)をまとめたものです。

## 1. 基本方針: 日本語がデフォルト

FloatSoda は**日本語をニュートラル(既定)言語**とし、英語をサテライトリソースとして提供します。

これは意図的な選択です。[AGENTS.md の Target Users](AGENTS.md#target-users) が定義する3ペルソナ(バイブコーディングする VRChatter、Booth 創作者、uGUI を避けたいエンジニア)は、いずれも日本語話者を第一に想定しているため、`docs/` も日本語で書かれています。例外メッセージ、ドキュメントコメント、ドキュメントの言語を日本語で揃えることで、バイブコーディング時に LLM がユーザーへ提示するエラー説明の言語も一致します。

対象ごとの方針は次の通りです。

| 対象 | 方針 |
|---|---|
| 例外メッセージ | resx でローカライズ。ニュートラル = 日本語、`en` サテライト = 英語(実装済み) |
| XML ドキュメントコメント | ソースコードには**日本語のみ**を書く。英語版は将来サテライト XML で後から追加する(未実装、§4) |
| `docs/` 配下のドキュメント | 日本語のみ |
| テストメソッド名 | `対象メンバー名_条件_期待結果` の条件・期待結果を日本語で書く(規約は [CONTRIBUTING.md](CONTRIBUTING.md)) |
| API 識別子(型名・プロパティ名) | 英語(.NET の慣習通り。ローカライズ対象外) |

> **コントリビュータへ**: 「英語がデフォルトであるべき」と直したくなるかもしれませんが、ニュートラル = 日本語という指定は意図的な設計判断です。変更する場合は必ず issue で議論してください。

## 2. フォールバックの仕組み

リソースの解決は、`CultureInfo.CurrentUICulture`(通常は OS の表示言語)に基づく .NET 標準のフォールバックに従います。

```mermaid
graph LR
    A["CurrentUICulture = ja-JP"] -->|"ja サテライトなし →<br/>ニュートラルへ"| N["ニュートラル (日本語)"]
    B["CurrentUICulture = en-US"] -->|"en サテライトあり"| E["en サテライト (英語)"]
    C["CurrentUICulture = de-DE など<br/>(未対応言語)"] -->|"de サテライトなし →<br/>ニュートラルへ"| N
```

特に重要な点として、**日本語でも英語でもない環境(ドイツ語 Windows など)では日本語が表示されます**。国際展開を最優先するなら「ニュートラル = 英語、`ja` サテライト = 日本語」とするのが定石ですが、FloatSoda は主な対象ユーザーと Booth での流通を優先し、「迷ったら日本語」という方針を選択しています。

## 3. 例外メッセージ (実装済み)

`FloatSoda` 本体と `FloatSoda.OVR` の例外メッセージは resx でローカライズされています。どちらも、それぞれのプロジェクトの `Exceptions/Resources/` に次の3ファイルを置いています。次の表は `FloatSoda.OVR` の例です。本体では、英語サテライトが `en/FloatSoda.resources.dll` として出力されます。

| ファイル | 役割 |
|---|---|
| `src/FloatSoda.OVR/Exceptions/Resources/ExceptionMessages.resx` | ニュートラルリソース(**日本語**)。メインアセンブリに埋め込まれる |
| `src/FloatSoda.OVR/Exceptions/Resources/ExceptionMessages.en.resx` | 英語サテライト。`en/FloatSoda.OVR.resources.dll` として出力される |
| `src/FloatSoda.OVR/Exceptions/Resources/ExceptionMessages.cs` | 強い型付けアクセサ。`ResourceManager.GetString(key, CurrentUICulture)` で解決し、見つからなければキー文字列そのものを返す |

キーの命名規則は、アセンブリごとに次のとおりです。

| アセンブリ | 命名規則 | 例 |
|---|---|---|
| `FloatSoda.OVR` | `{例外クラス名}_{OpenVRエラー列挙子}`。OpenVR のエラー列挙値と1対1で対応させる | `VRApplicationException_NoManifest` |
| `FloatSoda` | `{対象}_{理由}`。対象は、メッセージが説明する型か概念の名前。同じ意味のメッセージは1つのキーを共有する | `Opacity_OutOfRange` |

値を埋め込むメッセージは、resx に `{0}` 形式のプレースホルダーを書き、アクセサを引数付きのメソッドにします(例: `ExceptionMessages.Color_InvalidFormat(webColor)`)。「幅」「高さ」のように翻訳が必要な語は、プレースホルダーで差し込まず、語ごとにキーを分けます。

```xml
<!-- ExceptionMessages.resx (ニュートラル = 日本語) -->
<data name="VRApplicationException_NoManifest" xml:space="preserve">
  <value>アプリケーションマニフェストが見つかりません。</value>
</data>

<!-- ExceptionMessages.en.resx (英語サテライト) -->
<data name="VRApplicationException_NoManifest" xml:space="preserve">
  <value>The application manifest was not found.</value>
</data>
```

### メッセージを追加する手順

1. `ExceptionMessages.resx` に日本語で `<data>` エントリを追加する
2. `ExceptionMessages.en.resx` に**同じキー**で英語エントリを追加する(両ファイルのキー集合は常に一致させる)
3. `ExceptionMessages.cs` に対応する静的プロパティ(値を埋め込む場合は静的メソッド)を追加する
4. 例外を投げる側からそのプロパティまたはメソッドを参照する

### メッセージの文体

- 日本語: 敬体(「〜です」「〜ます」「〜できません」)。句点で終える
- 英語: 平叙文。ピリオドで終える
- どちらも「何が起きたか」を1文で述べる。対処法は例外の XML ドキュメントコメント側に書く

### 既知の未対応事項

`[assembly: NeutralResourcesLanguage("ja")]` は現在未設定です。設定すると、日本語環境で存在しない `ja` サテライトを探すコストを省けます。また、「ニュートラル = 日本語」という設計判断をコード上でも明示できます。

## 4. XML ドキュメントコメント

ソースコードの XML ドキュメントコメントを**日本語のみ**で書く方針は [DOCUMENTATION_COMMENTS.md](DOCUMENTATION_COMMENTS.md) に移動しました。ここではローカライズの仕組みだけを扱います。

resx と異なり、XML ドキュメントコメントはビルド時に `FloatSoda.OVR.xml` のような単一の XML ファイルとして書き出されるため、resx の仕組みではローカライズできません。ローカライズする場合は、翻訳済みの XML をサテライト XML として NuGet パッケージの `lib/net10.0/{culture}/FloatSoda.OVR.xml` に同梱します。Visual Studio / Rider の IntelliSense はこの配置を認識します。

英語版サテライト XML の生成は**未実装**です。将来的にはビルドパイプラインで機械翻訳(LLM)による生成を検討しています。それまでは、ソースコードには日本語だけを書いてください。

## 5. 新しいアセンブリでローカライズが必要になったら

現在ローカライズ済みリソースを持つのは `FloatSoda` 本体と `FloatSoda.OVR` です。他のアセンブリ(`FloatSoda.UI.*` など)でユーザーに表示する文字列が必要になった場合も、同じ手順を踏襲してください。

- `Exceptions/Resources/`(またはリソースの種類に応じたフォルダ)に `{用途}Messages.resx`(日本語)+ `{用途}Messages.en.resx`(英語)を置く
- 強い型付けアクセサクラスを手書きし、`GetString(key, CurrentUICulture) ?? key` のフォールバックを付ける
- キー欠落で例外を投げない(リソース解決の失敗でアプリを落とさない)

ただし [API_DESIGN.md](API_DESIGN.md) の設計哲学に注意してください。**UI に表示する文字列はフレームワークが持たない**のが原則です。たとえば `new Text(...)` に渡す文字列は利用者のアプリに属します。フレームワークのローカライズ対象はエラーメッセージと診断メッセージに限られます。

## 6. RTL(右から左へのレイアウト)は現時点でスコープ外

FloatSoda v0.x は、日本語・英語・中国語・韓国語を対象とした水平 LTR レイアウトのみをサポートします。`Directionality`、`PositionedDirectional`、`EdgeInsetsDirectional`、`AlignmentDirectional` など start/end ベースのレイアウト API は導入していません。RTL レイアウトへの対応は、利用者からの要望が確認できるまで見送ります。

これは、VRChat エコシステムで日本語・英語・中国語・韓国語を使う層を初期の対象言語とする製品判断です。RTL より優先する項目は次の通りです。

- CJK フォントフォールバック
- 絵文字の描画
- VRChat のユーザー名・メッセージに含まれる Unicode 文字
- 日本語とラテン文字の混在
- テキストの折り返しと省略

なお、UI レベルでの RTL ミラーリングと、ユーザー生成文字列内の Unicode 双方向テキスト処理は別の関心事です。VRChat のユーザー生成コンテンツが双方向テキスト処理を要求する場合、RTL 対応より先に双方向テキスト処理が必要になる可能性があります。

## 関連ページ

- [AGENTS.md の Target Users](AGENTS.md#target-users) — 日本語デフォルトの根拠となる想定利用者
- [API_DESIGN.md](API_DESIGN.md) — API 設計規約(識別子は英語)
- [OVR 層](docs/contributor/2-understand/ovr-layer.md) — 例外型の全体像
