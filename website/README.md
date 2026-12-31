# FloatSoda ドキュメントサイト

`https://docs.floatsoda.dev` で公開するドキュメントサイトです。[Astro Starlight](https://starlight.astro.build/) で組み、LLM 向けに `llms.txt`(索引)/ `llms-full.txt`(全文)/ `_llms-txt/<系統>.txt`(系統ごとの分割)と各ページの素の Markdown も配信します(Issue #219)。

## ソースは `docs/` と、ランディングだけ

ドキュメントのページは、リポジトリ直下の `docs/` 配下の Markdown(サブディレクトリ込み)から**ビルドのたびに生成**します。このディレクトリが持つ本文は、サイト専用の入口(ランディング)だけです。

| 場所 | 役割 | Git 管理 |
|---|---|---|
| `../docs/**/*.md` | ドキュメントの唯一のソース。ページを直すときはここを編集する | あり |
| `content/index.mdx` | ランディング(`/`)の本文と hero。docs の入口としての導線を書く。コードが変わると誤りになる事実(今の制約、バージョン、件数)は書かず、`docs/` へリンクする | あり |
| `src/pages/index.astro` | ランディングを Starlight の `StarlightPage` で描画する。docs コレクションの外なので、サイドバーと `llms-*.txt` には入らない | あり |
| `scripts/sync-docs.mjs` | `docs/` → Starlight 形式への変換と、ランディングの導線データの生成(`npm run build` / `npm run dev` の前に自動実行) | あり |
| `scripts/api-reference.mjs` | `src/` の XML ドキュメントコメント → API リファレンスのページの生成(`npm run build` の前に自動実行。`npm run dev` では実行しない) | あり |
| `generated/api/` | 生成結果。`docs/` と同じ形の Markdown で、`sync-docs.mjs` が `api` のタブとして変換する | **なし(生成物)** |
| `src/content/docs/` | 変換結果。Starlight が読む | **なし(生成物)** |
| `public/<slug>.md` | 変換結果。LLM 向けの素の Markdown(`https://docs.floatsoda.dev/<slug>.md`) | **なし(生成物)** |
| `src/generated/landing.json` | ランディングの導線(3 系統の入口と主要ページへのリンク先)。`docs/` の実在から計算する | **なし(生成物)** |
| `dist/` | ビルド出力。GitHub Pages へそのままデプロイされる | なし |

### `docs/` の構造がそのままサイトの構造になる

#188 の情報設計(User / Contributor / API Reference の 3 系統)に合わせ、`docs/` のディレクトリを一次情報にします。

| `docs/` | サイト | サイドバー |
|---|---|---|
| `Home.md` | `/home/` | 先頭の単独リンク |
| `user/Home.md` | `/user/` | 「User Guide」グループの先頭(ラベルはこの `Home.md` の H1) |
| `user/Concepts.md` | `/user/concepts/` | 同グループ内。並びは `user/Home.md` でリンクされる順、残りはアルファベット順 |

系統どうしの並びは `docs/Home.md` でリンクされる順です。ランディングの 3 入口は、`docs/user/Home.md` などが現れると自動で `/user/` へ向き、それまでは `/home/` へ送ります(API Reference は「準備中」表示)。

`docs/` 直下に置かれたページは、再編が済むまでの暫定として `docs/Home.md` の「ページ一覧」表の「対象読者」列でグループ化します(`利用者向け` / `コントリビュータ向け`)。全ページが系統ディレクトリへ移ったら、この分岐は `scripts/docs-source.mjs` から消します。

変換で行うこと(詳細はスクリプト冒頭のコメント):

- 先頭の H1 を frontmatter の `title` に移す
- `docs/Home.md` の「ページ一覧」表の「内容」列を、直下ページの `description` にする(表に無いページは本文の最初の段落)
- `← [Home](Home.md)` / `← [Home](../Home.md)` のナビ行を除く
- `Foo.md#anchor` や `../Foo.md` 形式のリンクをサイト内パスへ、`../CONTRIBUTING.md` のように `docs/` の外を指すリンクを GitHub の URL へ書き換える
- `editUrl`(GitHub の編集ページ)と `lastUpdated`(`docs/` 側の最終コミット日時)を付ける
- ランディングが参照するページ(`GettingStarted` など)をファイル名で探し、見つからなければ失敗する(改名・削除の検出)

ランディングのコード例(「欲しいのは画面のレイアウト」の節)は、`samples/Showcase/FloatSoda.Samples.GettingStarted/Program.cs` をビルド時に読み込んで表示します。サンプルを直せばランディングも追従します。

ドキュメントの公開先は、このサイトだけです。以前は同じ `docs/` を GitHub Wiki にも同期していましたが、#319 で止めました。

## API リファレンスは `src/` から生成する

API リファレンスのタブ(`/api/`)は、`src/` の XML ドキュメントコメントから `scripts/api-reference.mjs` が生成します(#318)。`docs/` には書きません。

1. リポジトリ直下の `dotnet-tools.json` で版を固定した docfx が、`PROJECTS` に並べたプロジェクトの public API を Markdown にする。OpenVR の生バインディング(`src/FloatSoda.OVR/openvr_api.cs`)の型は、フィルターで外す
2. 出力を `generated/api/<名前空間>/` に書き直す。見出しを日本語にし、型どうしのリンクを生成したページへの相対リンクにする
3. `sync-docs.mjs` が `docs/` のページと同じ変換をかけ、サイドバー・`llms-*.txt`・ページごとの素の Markdown に入れる。生成物なので、編集リンクと最終更新日は付けない

生成には .NET 10 SDK と `dotnet tool restore` が要ります。`npm run dev` は生成しないので、手元で API のタブを見るときは先に `npm run api` を実行します。

## コマンド

```bash
cd website
npm ci            # 依存の導入(Node 22 以上)
npm run api       # API リファレンスを src/ から生成する(初回だけ、リポジトリ直下で dotnet tool restore)
npm run dev       # http://localhost:4321 で確認(docs/ を編集したら dev を再起動して再変換)
npm run build     # API リファレンスを生成してから dist/ を生成
npm run verify    # dist/ の検査。ページ・llms-*.txt の網羅と索引、_llms-txt/ の文字数の上限、サイト内リンクとアンカーの実在、UTF-8 を確認する
```

`npm run verify` は CI(`.github/workflows/docs-site.yml`)でも必須にしています。`docs/` のリンク先やアンカーを壊すと、ここで落ちます。

## LLM 向け出力

読む側の取得上限に合わせて、4 つの粒度で配信します。どれも `docs/` から生成され、内容は同じです。

| ファイル | 中身 | 使いどころ |
|---|---|---|
| `/llms.txt` | 索引。全ページの素の Markdown へのリンクと一行説明、分割ファイルの一覧 | エージェントに最初に渡す |
| `/llms-full.txt` | `docs/` の全ページの全文(約 29 万文字)。API リファレンスは含めない(`scripts/trim-llms-full.mjs`、#364) | 約 29 万文字を一度に読み切れる読ませ先 |
| `/_llms-txt/<系統>.txt` | サイドバーのグループ(`tutorials` / `guide` / `reference` / `contributor` / `api`)ごとの全文。7 万文字を超えるグループは、下の規則で分ける。各 7 万文字以下 | 取得上限が 10 万文字前後の読ませ先(Claude.ai など) |
| `/<slug>.md` | ページ単位の素の Markdown | 上限が小さい読ませ先、または必要なページだけ読むとき |

7 万文字を超えるグループは、`scripts/docs-source.mjs` の `llmsCustomSets()` が次の順に分けます。

1. グループの中のサブディレクトリごとに分ける(API リファレンスでは名前空間ごと)。例: `guide-4-build.txt`、`api-floatsoda-gesture.txt`
2. それでも 7 万文字を超える組は、ページの並び順のまま区切り、連番を付ける。例: `api-floatsoda-widgets-1.txt`、`api-floatsoda-widgets-2.txt`

どのファイルにどのページが入っているかは、`llms.txt` の Documentation Sets の説明に載ります。ページが増えると連番の区切りは動くので、特定のページを指すときは `/<slug>.md` を使ってください。

`npm run verify` は、`_llms-txt/` に 7 万文字(`LLMS_SET_LIMIT`)を超えるファイルがあると失敗します。成功したときは `llms-full.txt` の文字数と、`_llms-txt/` の最大の文字数を表示するので、上の表の値はこの表示に合わせます。

分割ファイルの単位と索引の並びは `scripts/docs-source.mjs` の `sidebarGroups()` から作るので、`docs/` の構造が変わればサイドバーと一緒に追従します。HTML しか取得できない読ませ先(2026-09-09 時点の Gemini の Web チャット)には、各ページの HTML をそのまま読ませます。

`npm run preview`(`astro preview`)は `llms.txt` や `/<slug>.md` を charset なしの `text/plain` で返すため、ブラウザで開くと日本語が化けて見えます。ファイル自体は UTF-8 で、本番の GitHub Pages は `text/plain; charset=utf-8` を付けて配信します。ローカルで中身を確かめるときは `npm run verify`(UTF-8 の検査を含む)か、`curl http://localhost:4321/llms.txt` を使ってください。

## デプロイ

公開面は **NuGet の最新リリースと同じコミット**の `docs/` を映します。リリースタグ(`v*`)の push で `.github/workflows/docs-site.yml` がそのコミットをビルド・検査し、GitHub Pages へデプロイします。`main` への push と Pull Request では、同じビルドと検査だけを行い、公開はしません。`main` にしか無い API を利用者(と `llms-full.txt` を読む LLM)に見せないためです。docs の修正は次のリリースで公開されます。

初回だけ、リポジトリのオーナーによる設定と手動デプロイが必要です。

1. GitHub の Settings → Pages → Source を **GitHub Actions** にする
2. Cloudflare DNS の `floatsoda.dev` のゾーンに `docs` の CNAME レコード(値 `sumx21t-3310.github.io`、プロキシはオフ)を追加する
3. Settings → Pages → Custom domain に `docs.floatsoda.dev` を入れ、Enforce HTTPS を有効にする
4. Settings → Environments → `github-pages` → Deployment branches and tags に、Tag のルール `v*` を追加する(`main` のルールは残す)。許可が `main` だけだと、タグの push のデプロイが `Tag "vX.Y.Z" is not allowed to deploy to github-pages due to environment protection rules.` で拒否される(#288)
5. Actions → Docs Site → Run workflow を `main` で実行する(過去のタグにはこの workflow が無いので、最初の1回だけ `main` から公開する。次のリリースからはタグで自動)

カスタムドメイン名は `public/CNAME` にもあり、ビルド出力に含めてデプロイのたびに GitHub Pages へ渡します。

## 設定の置き場所

| 変えたいこと | 場所 |
|---|---|
| サイト URL、リポジトリ URL | `scripts/docs-source.mjs`(1 箇所で定義し、Astro 設定と変換スクリプトの両方が参照する) |
| サイドバーのグループと並び | `docs/` のディレクトリ構造と、各 `Home.md` のリンク順(直下のページは `docs/Home.md` の表の「対象読者」列と行順) |
| ページの一行説明 | `docs/Home.md` の表の「内容」列 |
| ランディングの文言 | `content/index.mdx` |
| ランディングの導線(どのページへ送るか) | `scripts/sync-docs.mjs` の `landingData()` |
| サイト名、`llms.txt` のプロジェクト説明、mermaid、配色 | `astro.config.mjs` |
