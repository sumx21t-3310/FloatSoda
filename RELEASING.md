# リリース手順

このドキュメントは、FloatSoda のリリース担当者が、**タグを切る前後に人手で行う手順と、リリースしてよい条件**を定めます。

タグ(`v*`)を push すると、[`.github/workflows/release.yml`](.github/workflows/release.yml) がビルド、テスト、pack、NuGet への公開(Trusted Publishing)を自動で行います。同じタグで [`.github/workflows/docs-site.yml`](.github/workflows/docs-site.yml) が公開サイトを更新します。

FloatSoda は **Alpha 段階**(API は予告なく破壊的変更あり)ですが、公開パッケージが起動即クラッシュするような事故を防ぐため、下記のゲートを必ず通してください。

リリースの条件と手順は、このファイルが一次情報です。関連する規約は次の場所にあります。

| 目的 | 置き場所 |
|---|---|
| PR を出す前の検証コマンド、ブランチ名、PR の進め方 | [CONTRIBUTING.md](CONTRIBUTING.md#ブランチprフロー) |
| breaking change の判定基準 | [API_DESIGN.md](API_DESIGN.md#6-バージョニングと後方互換性) のセクション6 |
| この手順を実行するエージェント用スキル | [`floatsoda-release`](.agents/skills/floatsoda-release/SKILL.md) |
| ジュニアコーダーテストの実行方法 | [`floatsoda-junior-coder-test`](.agents/skills/floatsoda-junior-coder-test/SKILL.md) |

手順やゲートの方針を変えるときは、必ずこのファイルを直してください。スキルは実行役なので、「今はこうする」という分岐をスキル側に持たせません。

---

## リリースの流れ

### 1. リリース範囲を確定する

前回タグから `HEAD` までの変更を洗い出し、[`CHANGELOG.md`](CHANGELOG.md) の `[Unreleased]` に漏れがないか突き合わせます。

```bash
git describe --tags --abbrev=0
```

```bash
git log --oneline <前回タグ>..HEAD
```

あわせて該当する[マイルストーン](https://github.com/sumx21t-3310/FloatSoda/milestones)の Issue を照合し、このリリースに含まれる変更で閉じられる Issue が実際に閉じているかを確認します。

### 2. バージョンを決めて更新する

SemVer で刻みを決め、[`Directory.Build.props`](Directory.Build.props) の `<Version>` を更新します。0.x 系では **破壊的変更で minor を上げます**(patch は後方互換の修正のみ)。

タグ名(`vX.Y.Z`)はこの値と**完全一致**している必要があります。不一致だと release.yml の `Verify tag matches Directory.Build.props version` ステップで失敗します。

### 3. CHANGELOG を確定する

[`CHANGELOG.md`](CHANGELOG.md) は [Keep a Changelog](https://keepachangelog.com/ja/1.1.0/) 形式です。次の順に直します。

1. `## [Unreleased]` を `## [X.Y.Z] - YYYY-MM-DD` に確定し、その上に新しい空の `## [Unreleased]` を置く
2. **ファイル末尾のリンク定義**で、`[Unreleased]` の比較リンクを `.../compare/vX.Y.Z...main` に付け替える
3. 同じ場所に `[X.Y.Z]: https://github.com/sumx21t-3310/FloatSoda/releases/tag/vX.Y.Z` の行を追加する

最も抜けやすいのは、末尾のリンク定義の更新です。書き終えたら、ファイルの最後の数行を読み返してください。

各節の書き方は次のとおりです。

- 節見出しは `Added` / `Changed` / `Deprecated` / `Removed` / `Fixed` / `Security` を使い、破壊的変更は `### Removed (Breaking)` のように明示すること
- 記述は**利用者から見た変化**で書き、利用者に影響がない内部リファクタは書かないこと

### 4. ローカルで CI と同じ検証を通す(内部動作の回帰)

[CONTRIBUTING.md](CONTRIBUTING.md#ブランチprフロー) の「ブランチ・PRフロー」にあるコマンドを、上から順にすべて実行します。すべて成功することを確認してください。

続けて、タグを push したあとの失敗を防ぐために、次の2つを確認します。

**タグとバージョンの一致。** タグ名から先頭の `v` を除いた文字列が、`Directory.Build.props` の `<Version>` と同じであることを確認します。release.yml と同じ判定です。切ろうとしているタグが、まだ存在しないことも確認します。

**pack の中身。** 出力先をリポジトリの外にして、次のコマンドを実行します。

```bash
dotnet pack --configuration Release --no-build --output <リポジトリ外のディレクトリ>
```

生成された `.nupkg` が、意図した公開パッケージだけであることを確認します。公開対象になるのは、`src/` のうち `IsPackable=false` を指定していないプロジェクトです。`samples/` と `tests/` のパッケージが混ざっていないことも確認してください。`artifacts/` は `.gitignore` されていないため、リポジトリ内に出すと未追跡ファイルが残ります。

### 5. ジュニアコーダーゲートを通す(LLM 体験の回帰)

下記の[ジュニアコーダーゲート](#ジュニアコーダーゲート)を通します。

このゲートは**最終的にタグを打つコミットに対して有効である必要があります**。ゲートを通したコミットの SHA を控えておき、手順7で照合します。

### 6. リリース変更をコミットして main へ反映する

手順2・3で編集した `Directory.Build.props` の `<Version>` と `CHANGELOG.md` は、この時点ではまだ**未コミット**です。`main` へは直接 push できないため、他の変更と同じ PR フローで反映します。ブランチ名は、[CONTRIBUTING.md](CONTRIBUTING.md#ブランチ名) の「ブランチ名」に従います。次の例は、対応する Issue がない場合の名前です。

```bash
git checkout -b release-vX-Y-Z
git add Directory.Build.props CHANGELOG.md
git commit -m "chore(release): vX.Y.Z のバージョンとCHANGELOGを確定する"
git push origin release-vX-Y-Z
gh pr create --base main --title "chore(release): vX.Y.Z"
```

PRが `main` にマージされ、**そのマージコミットが `origin/main` の HEAD になっていること**を確認してから次の手順に進みます。ここを飛ばしてタグだけ切ると、release.yml が旧 `<Version>` のコミットを checkout して `Verify tag matches Directory.Build.props version` ステップで失敗し、CHANGELOG の更新もリリースに含まれません。

### 7. タグを切って push する

タグは、手順6で `origin/main` の HEAD になったことを確認したリリースコミットに対して打ちます。**そのとき確認した SHA を固定して使ってください。** `git checkout main && git pull` で取り直すと、確認からタグ作成までの間に別のコミットが入った場合に、意図しないコミットへタグが付きます。release.yml の検証はタグ名と `<Version>` の一致しか見ないため、このズレは検出されません。

```bash
git fetch origin main
RELEASE_SHA=<手順6で確認したマージコミットのSHA>
test "$(git rev-parse origin/main)" = "$RELEASE_SHA"   # 一致しなければ止める
```

**タグ対象のコミットがジュニアコーダーゲートの検証範囲に収まっていることを確認します。** ゲートは特定のコミットの docs と public API に対する検証です。手順5でゲートを通したのはリリースコミットを作る前の状態なので、`RELEASE_SHA` そのものはゲートを通っていません。

ゲートが測っている面(docs と public API)が変わっていなければ再実行は不要です。それを差分で確認します。

```bash
GATED_SHA=<手順5でゲートを通したコミットのSHA>
git diff --name-only "$GATED_SHA" "$RELEASE_SHA"
```

出力が `Directory.Build.props` と `CHANGELOG.md` **だけ**であることが第一の条件です。**それ以外のファイルが1つでも出た場合は、手順5のゲートを `RELEASE_SHA` に対して通し直してください。** マージ待ちの間に `main` へ別のコミットが入った場合がこれに当たります。

ファイル名だけでは不十分です。`Directory.Build.props` にはアナライザや `GenerateDocumentationFile` などビルドに効く設定も入っており、版数以外の変更が同じファイルに混ざっていてもファイル名の確認は通ってしまいます。中身も確認します。

```bash
git diff -U0 "$GATED_SHA" "$RELEASE_SHA" -- Directory.Build.props |
  grep -E '^[+-]' | grep -vE '^(\+\+\+|---)' | grep -vE '^[+-][[:space:]]*<Version>'
```

**出力が空**であれば、`Directory.Build.props` の変更は `<Version>` の値だけです。ここまで満たしたときに限り、ゲートの再実行を省いて次へ進みます。何か出力された場合は版数以外の変更が入っているので、ゲートを通し直してください。

省略してよい根拠は「ゲートが測る docs と public API の面が変わっていない」ことだけです。それを確認せずに省略すると、検証していない状態をリリースすることになります。

```bash
git tag vX.Y.Z "$RELEASE_SHA"
```

```bash
git push origin vX.Y.Z
```

### 8. 自動リリースの完了を確認する

次の3つを確認します。

- GitHub Actions の Release ワークフローが緑であること
- NuGet 上に新バージョンが公開されたこと
- Docs Site ワークフローの `deploy` ジョブが緑で、[公開サイト](https://docs.floatsoda.dev)がタグ時点の docs に更新されたこと

NuGet への反映には、数分かかることがあります。

Docs Site の `deploy` だけが失敗したときは、NuGet のバージョンに影響しないので、新しいバージョンは要りません。環境の保護ルールで拒否されたときは、[`website/README.md`](website/README.md#デプロイ) の「デプロイ」にある `github-pages` 環境の設定を直してから、同じ実行の失敗したジョブを再実行します。

### 9. GitHub Release を作成する

release.yml は NuGet へ push するだけで、**GitHub Release ページは作りません**。NuGet の説明文だけでは変更点が利用者に届かないため、タグ push 後に必ず手で作成します。

```bash
gh release create vX.Y.Z --title "vX.Y.Z — <一言見出し>" --notes-file <本文ファイル>
```

- タイトルは `vX.Y.Z — <一言見出し>` 形式にすること(例: `v0.1.0 — 宣言的UIコア完成・初回正式リリース`)。見出しが不要な小さいリリースは `vX.Y.Z` だけでもよい
- 本文は CHANGELOG の当該バージョンの節をそのまま使うこと

---

## ジュニアコーダーゲート

FloatSoda の第一利用者は「コードを LLM に書かせる VRChatter」です(→ [AGENTS.md](AGENTS.md#target-users))。xunit テストは**内部動作**の回帰を守りますが、それとは別に **「docs だけを読んだ LLM が FloatSoda で物を作れるか」= LLM 体験** の回帰を守るのがこのゲートです。

**リリース対象のコミット上で**、スキル [`floatsoda-junior-coder-test`](.agents/skills/floatsoda-junior-coder-test/SKILL.md) を実行します。モデルの既定値と実行の手順は、スキルにあります。リリースゲートとしての条件は次のとおりです。

- **お題**は `main`(状態を持つ動的UI)を基本とし、レンダーツリーや OVR 層に変更が入ったリリースでは `hard` も追加すること
- **テーマは毎リリース持ち回り**(トースト通知 / 写真アルバム / FaceEmo 切替 …)にし、1つのお題に過学習させないこと
- ジュニア役のモデルには **docs だけ**を渡し、`src/` は見せないこと(ブラックボックス)
- ビルドしてから SteamVR 実機で実行し、4分類(ⓐ捏造 / ⓑdocsバグ / ⓒlibバグ / ⓓ逸脱)でトリアージすること

### 合格基準

- [ ] `src/` を見せていないのにスクラッチプロジェクトが**ビルドできる**(= docs だけで API に到達できた)
- [ ] SteamVR 実機で**クラッシュせず動作する**
- [ ] **ⓑ docs バグ / ⓒ ライブラリバグが 0 件**
- [ ] ⓐ 発見性ギャップ / ⓓ 仕様逸脱を記録した
- [ ] 実行条件(モデル・エフォート・お題・docs 提供方法)と結果をメモログに追記した

ⓑ/ⓒ が見つかったら**リリースをブロック**し、修正してからゲートを再実行します。ⓐ/ⓓ は、重大でなければブロックしません。

ⓑ/ⓒ は「動くコードにする」修正、ⓐ の一部と発見性の問題は「docs / API 側」の修正です。前者はこのリリースに含め、後者は状況に応じて Issue 化(→ [`.github/ISSUE_TEMPLATE/`](.github/ISSUE_TEMPLATE/))を検討してください。

新しい public API を追加する PR でも、同じテストを受け入れ条件に使います。条件は [CONTRIBUTING.md](CONTRIBUTING.md#新しい-public-api-を追加する場合の受け入れ条件) の「新しい public API を追加する場合の受け入れ条件」にあります。
