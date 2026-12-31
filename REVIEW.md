# Code Review Guidelines

このドキュメントは、FloatSoda のコードレビューで**何を、どの優先度で見るか**を定めます。人間のレビュアーと、レビューを行うコーディングエージェントの両方に適用します。

レビューの観点、指摘の優先順位、blocking の判定基準は、このファイルが一次情報です。それ以外の規約は次の場所にあるので、このファイルには書かないでください。

| 目的 | 置き場所 |
|---|---|
| 開発・コントリビューション規約(ブランチ命名 / namespace / skill / PR 運用 / テスト観点) | [CONTRIBUTING.md](CONTRIBUTING.md) |
| API 設計原則・Flutter parity | [API_DESIGN.md](API_DESIGN.md) |
| 変更ごとに直す docs(Documentation Impact Matrix) | [WRITING_DOCUMENTATION.md](WRITING_DOCUMENTATION.md) |
| エージェントの入口・実行方針 | [AGENTS.md](AGENTS.md) |
| リリース前の確認とゲート | [RELEASING.md](RELEASING.md) |

本文中の **必須** は MUST、**推奨** は SHOULD の強さで読んでください。

レビュー出力は**日本語**で書きます(→ [AGENTS.md](AGENTS.md#output-language) の Output Language)。コード・識別子・型名・ファイルパスは原文のままにします。

---

## 1. 重要度の順序

指摘は概ね次の順で重要です。上位の問題を差し置いて下位の指摘を並べないでください。

1. **behavioral correctness** — 仕様どおりに動くか
2. **tree lifecycle / state transitions** — mount / update / dispose と状態遷移が壊れていないか
3. **incremental update correctness** — 差分更新(dirty 伝播・再構築範囲)が正しいか
4. **public API consistency** — 既存 API・[API_DESIGN.md](API_DESIGN.md) と一貫しているか
5. **test coverage** — behavioral contract を押さえたテストがあるか
6. **documentation consistency** — docs / XML ドキュメントコメントと実挙動が一致しているか。更新対象の判断は [Documentation Impact Matrix](WRITING_DOCUMENTATION.md#3-documentation-impact-matrix) に合っているか
7. **performance** — **concrete impact のあるもののみ**
8. **style / maintainability**

---

## 2. finding の基準

指摘を出すときは、次の基準をすべて守ってください(必須)。

- **concrete failure mode を説明できる問題を優先すること**
- **subjective な好みだけの指摘をしないこと**
- **hypothetical な問題を過剰に報告しないこと**
- **Issue のスコープ外の改善要求を、安易に blocking にしないこと**
- **既存コードがそうなっているという理由だけで、正しい仕様と判断しないこと**

「どの入力・状態で、何が壊れるか」を書けない指摘は、書けるようになるまで格下げします。規約・契約・failure mode のいずれにも紐づかない「私ならこう書く」は、指摘ではありません。「将来こう使われたら壊れるかもしれない」は、その使い方が実際に到達可能であることを示せる場合にのみ挙げます。

スコープ外で気づいた点は、「別 Issue 向け」と明示して非 blocking で伝えます(→ [8 章](#8-scope-discipline))。正しい仕様の確かめ方は、[3 章](#3-仕様の一次情報と優先順位)の優先順位に従います。

blocking にしてよいのは、重要度 1〜5 に該当し、かつ concrete failure mode を説明できる指摘です。6〜8 は原則として非 blocking の提案とします。

---

## 3. 仕様の一次情報と優先順位

仕様が食い違ったときは、**上から順に**確認します(必須)。

1. **FloatSoda で明示的に定義された差異・設計判断** — [API_DESIGN.md](API_DESIGN.md)、[known-divergences.md](.agents/skills/floatsoda-device-test-gen/references/known-divergences.md) の `Label: deliberate` エントリ、`docs/` 各ページの明記
2. **Flutter 由来機能は、Flutter の仕様・実装・公式テスト** — 1 に該当する記述が無いなら、Flutter の仕様が一次情報
3. **既存の FloatSoda 実装は根拠にならない** — 実装がそうなっていることは、それが正しいことを意味しない

known-divergences.md の `deliberate` 以外のラベル(unlabelled / port mistake / not ported)は意図が確定していないため、一次情報としては扱いません。

**古い Issue や既存実装だけを根拠に、新しい挙動を決めないでください**(必須)。Issue が書かれた時点の前提が今も成り立つかを確認します。

Flutter の実装とテストを引く方法は、[CONTRIBUTING.md](CONTRIBUTING.md#テスト観点) の「テスト観点」にあります。

---

## 4. FloatSoda 固有の不変条件

RenderObject / Element / Widget / Layer に触れる変更では、次を確認します。該当する変更が無ければ、その項目は飛ばしてかまいません。

### ツリーの所有権とライフサイクル

- **parent / child ownership**
  - 子の差し替え時に、旧 child が drop され、新 child が adopt されているか
  - `SingleChildContainer<T>` / `MultiChildrenCollection<T>` を経由せず、親子リンクを直接書き換えていないか
  - 片方向だけ張られて、`Parent` が古いまま残っていないか
- **adopt / drop**
  - 代入のたびに対称に走るか
  - 同じ子を二重に adopt していないか
  - drop 後に `Parent` が `null` に戻るか
- **attach / detach**
  - 子の追加・削除で attach / detach が転送されるか
  - detach 済みのノードが `RenderPipeline` の dirty リストに残らないか
- **mount / update / replace / dispose**
  - `Element.Mount()` / `UpdateChild()` / `InflateWidget()` の呼び出しの流れが正しいか
  - `State.Dispose()` の呼び漏れがないか
  - Flutter の再活性化を前提にしたコードを移植していないか
- **keyed update**
  - `Widget.CanUpdate`(同一 runtime 型 + `Key` 一致)の判定と、`MultiChildRenderObjectElement.UpdateChildren()` の二端差分が正しいか
  - Key 付きの子を並べ替えたとき、`State` と RenderObject が意図どおり保持されるか
  - 重複 Key が入り込まないか

**FloatSoda には inactive-element プールが無く、`Deactivate` は終端(= unmount 相当)です。** keyed subtree を別の親へ移すと `State` は破棄されます(→ known-divergences #2)。

### 差分更新

- **dirty element scheduling**
  - `MarkNeedsBuild()` → `BuildOwner` の dirty リスト → `BuildScope()` が `Depth` 昇順(親が先)で処理されるか
  - ビルド中に追加された dirty が同一フレームで拾われるか
- **`MarkNeedsLayout` / `MarkNeedsPaint`**
  - 最も近い relayout / repaint boundary まで伝播し、**その境界ノードが** `RenderPipeline.NodesNeedingLayout` / `NodesNeedingPaint` に登録されるか
  - dirty フラグを立てただけでリスト登録を忘れていないか
- **relayout / repaint boundary**
  - 境界の成立条件が正しいか
  - 境界をまたいで伝播が止まるべき箇所で止まっているか
  - 制約が変わらず境界だけ変わったケースを正しく扱っているか(→ known-divergences #5)
- **不要な rebuild / layout / paint が発生していないこと**
  - 値が変わっていないのに `MarkNeeds*` を呼んでいないか
  - `UpdateRenderObject()` が受け取った値を無条件に代入して、毎回 dirty 化していないか
  - レイアウトだけで足りるのに paint まで落としていないか

不要な rebuild / layout / paint は、**重要度 3(incremental update correctness)であって、7 の performance ではありません。**

### Layer

- **Layer clone 後に意図しない mutable state の共有がないこと**(必須)
  - メインスレッド側と `SKPicture` / 子レイヤーのリスト / `SKPaint` などの**可変オブジェクトを共有していないか**
  - 新しい Layer 型を追加した場合、`Clone()` が新しく持たせたフィールドをコピーしているか

レイヤーツリーは `ILayer.Clone()` してレンダースレッドへ渡します。ここを外すとデータレースになり、テストではまず落ちません。

---

## 5. テスト

観点と命名の規約は、[CONTRIBUTING.md](CONTRIBUTING.md#テスト方針) の「テスト方針」にあります。レビューでは次を確認します。

- 「テスト観点」の表のうち、**該当するのに検証されていない観点がないか**(必須)
- テストが **observable behavior / behavioral contract / invariant** を検証しているか(必須)
- **バグ修正に regression test があるか**(必須)
- Flutter 由来の Widget / RenderObject で、**Flutter 本体の実装分岐・公式テストに対応する重要ケースが押さえられているか**(必須)
- 新しいテストの命名が `対象メンバー名_条件_期待結果` に従っているか

private フィールドや呼び出し回数をなぞるだけの、実装詳細のミラーになっているテストは指摘対象です。リファクタリングで壊れても、挙動の誤りは検知できないためです。

regression test は、**修正を戻せば失敗するか**を確認します。修正コードと同時に読んで、「このテストは修正前に落ちたはずか」を判断してください。Flutter 由来の部品では、FloatSoda 側で想像したケースだけになっていないかを見ます。**既存テストの一括リネームは求めません。**

---

## 6. Flutter parity

判断基準の一次情報は [API_DESIGN.md](API_DESIGN.md#判断原則-flutter-由来の-observable-behavior-に差異を作らない) の「判断原則: Flutter 由来の observable behavior に差異を作らない」です。parity の対象になる項目の一覧も、そこにあります。レビューでは次を確認します。

- Flutter 由来の Widget / RenderObject に、**明示された理由のない observable behavior の差異が入っていないか**(必須)
- 「実装しやすい」「こちらの方が安全」「こちらの方が自然」**だけ**を理由にした独自仕様になっていないか(必須)
- **差異が必要と判断された場合、記録必須 5 項目が揃っているか**(必須) — Flutter の挙動 / FloatSoda の挙動 / 差異が必要な理由 / 差異を固定するテスト / 利用者に影響する場合のドキュメント
- Semantics ほか、既に明示された**非移植方針を parity を理由に破っていないか**(必須)
- Flutter を参照した PR で、**Flutter version / commit・参照した source・参照した tests** が PR から追跡できるか(推奨)

5項目の記録先は [known-divergences.md](.agents/skills/floatsoda-device-test-gen/references/known-divergences.md) です。

C#/.NET として自然な表現への置換(`event`、`init` / `required`、`record` / `record struct`、.NET 標準機構の利用)は **behavioral difference ではありません**。これを差異として指摘しないでください。

---

## 7. namespace / ディレクトリ

規約は [CONTRIBUTING.md](CONTRIBUTING.md#namespace-とディレクトリ) の「namespace とディレクトリ」にあります。レビューでは、**namespace とディレクトリの片方だけが変わっていないか**を確認します(必須)。ファイルを移動したのに namespace が古いまま、あるいは namespace を変えたのにファイルが元のディレクトリに残っている、という差分は指摘対象です。例外が必要な場合、その理由が書かれているかを見ます。

---

## 8. scope discipline

規約は [CONTRIBUTING.md](CONTRIBUTING.md#pr-のスコープ) の「PR のスコープ」にあります。レビューでは次を確認します。

- Issue / PR の目的に**不要な変更が混ざっていないか**(必須)
- public API または observable behavior を変更する PR で、**breaking change の有無が明示的に判断され、PR 本文に書かれているか**(必須)

不要な変更が混ざっている場合は、別 PR への分離を求めます。逆に、レビュアー自身がスコープ外の改善を要求して PR を膨らませないでください(必須)。指摘は「別 Issue 向け」と明示します。

---

## 9. レビューの層と分担

この基準を適用するレビューは三層あります。**上の層で拾えるものを、下の層で重複報告しないでください**。

| 層 | 主体・タイミング | 主に担う範囲 |
|---|---|---|
| 入口(自動) | CodeRabbit。PR ごとに自動実行。設定は [.coderabbit.yaml](.coderabbit.yaml) | 重要度 4・6・7・8 と、差分内で静的に読み取れる浅い正しさ。コードを実行できないため、失敗の証明はできない |
| 入口(判断) | 人間・エージェントによる PR レビュー | この文書の全章。blocking 判断はここで行う |
| 出口(フェーズ末) | Codex による敵対的監査。手順は [phase2-adversarial-review](.agents/skills/phase2-adversarial-review/SKILL.md) | 重要度 1〜3 と 6章 parity を、フェーズ横断のサーフェスに対して。finding は再現する失敗テストを添えたものだけ受理する。7〜8 は報告しない |

次の確認は、コードレビューではなく隣接する検証が受け持ちます。

- SteamVR 実行時にしか観測できない挙動 — シナリオの列挙とテスト生成は [`floatsoda-device-test-gen`](.agents/skills/floatsoda-device-test-gen/SKILL.md)、実機での起動・判定・記録・トリアージは [`floatsoda-device-test-run`](.agents/skills/floatsoda-device-test-run/SKILL.md)
- docs / API の発見性・誤誘導 — [`floatsoda-junior-coder-test`](.agents/skills/floatsoda-junior-coder-test/SKILL.md)。リリース時の合格基準は [RELEASING.md](RELEASING.md#ジュニアコーダーゲート)
