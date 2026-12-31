# 確認済みの Flutter 移植差異

**この台帳が、確認済みの FloatSoda ↔ Flutter 差異の一次情報。** そもそも差異がいつ許されるかを
定める設計原則は [`API_DESIGN.md`](../../../../API_DESIGN.md)(「判断原則: Flutter 由来の
observable behavior に差異を作らない」)にあり、このファイルは個別のエントリを保持する。
差異をここ以外の場所に記録すると記録が分裂する — 必ずここに追記すること。

このファイルは軸B 列挙の**出発点**も兼ねる。完全なリストではない — Codex に渡して再発見ではなく
拡張をさせ、実行のたびに新たに確定したエントリを追記する。

突き合わせ用の Flutter クローン: `~/code_reading/flutter_reference`。`flutter-widget-source`
スキルで、ウィジェットから Widget / Element / RenderObject の実装を特定できる。

エントリは、**Status** 行に断りがない限りソース検証済み。未確認のエントリは列挙のための
手がかりであって、確定した知見ではない。

各エントリには、判断が下り次第ラベルが付く: **deliberate**(設計判断 — 未文書なら `docs/` の
ギャップになる)/ **not ported**(未移植。Issue を立てる)/ **port mistake**(実装されているが
誤り — 最も価値の高いカテゴリ)。

## エントリのテンプレート

最初の5フィールドは、`API_DESIGN.md` がすべての意図的差異に要求するもの(Flutter の挙動 /
FloatSoda の挙動 / 理由 / 差異を固定するテスト / 利用者向け docs)。
**`Test` の無い差異は、次の移植で静かに巻き戻される** — `deliberate` エントリの未設定の `Test` は、
完了した記録ではなく未処理のタスクとして扱うこと。

```markdown
## N. <差異の一行要約>

- **FloatSoda**: 何をするか。`src/…:line` の根拠つき。
- **Flutter**: Flutter が何をするか。対応するファイルつき。
- **Why**: なぜ差異が必要か。ラベルが `deliberate` になったら必須。
- **Test**: 差異を戻すと失敗するテストのファイル + テストメソッド名。未設定なら `— (not set)`。
- **Docs**: 利用者から観測できる場合、`docs/` のページやサンプルの `## Flutterとの違い` 節。
  利用者から見えないなら `— (not set)`。
- **Observation**: `HEADLESS` か `VR` — 差異が実際に観測できる場所。
- **Label**: deliberate / not ported / port mistake / unlabelled。
```

以下でラベルが `unlabelled` のままのエントリには `Why` を書いていない: まだ判断されていない
エントリには、記録すべき合意された理由が存在しないため。

---

## 1. Widget の等価性が同一性ではなく構造的 — **解消済み**

- **Status**: 解消済み。PR #291 の監査で再現し、オーナーの判断で Flutter に揃えた。番号を他の
  エントリから参照しているため、エントリは削除せずに残す。
- **FloatSoda**: `src/FloatSoda/Elements/Element.cs` の `UpdateChild` が、`ReferenceEquals` で
  同じインスタンスのときだけ更新を省く。値が等しい新しいインスタンスは `CanUpdate` →
  `Update()` に進み、`DidUpdateWidget` が呼ばれて再構築される。修正前は `Widget` が
  `abstract record` のため `==` が値の等価性になり、値が等しい新しいインスタンスへの更新全体を
  短絡させていた。あわせて `BuildOwner.BuildScope` が、祖先の再構築で `Dirty` が解除された
  Element を構築し直さないようにした(Flutter の `Element.rebuild` と同じ判定)。
- **Flutter**: `Element.updateChild`(`widgets/framework.dart`、`8a9f61cfd67`)は
  `identical(child.widget, newWidget)` で比べる。新しいインスタンスは `canUpdate` →
  `child.update(newWidget)` → `didUpdateWidget` に到達する。
- **Test**: `tests/FloatSoda.Test/Widgets/BuilderFlutterParityTest.cs` の
  `Build_値が等しい新しいBuilderへ更新_もう一度呼び出す`、
  `tests/FloatSoda.Test/Elements/BuildOwnerTest.cs` の
  `BuildScope_祖先の再構築で更新済みの子_もう一度構築しない`。
- **Docs**: — (not set)。利用者から見えるのは `Build` と `DidUpdateWidget` が呼ばれる回数だけのため。
- **Observation**: `HEADLESS`
- **Label**: port mistake(2026-10-20 にオーナーが Flutter に揃えると判断)

## 2. inactive-element プールが無い

- **FloatSoda**: `src/FloatSoda/Elements/ComponentElement.cs:164` に明記されている — 再活性化
  プールが無いため `Deactivate` は終端(unmount と等価)。キー付きサブツリーを別の親へ移動すると
  `State` が破棄される。
- **Flutter**: `BuildOwner._inactiveElements` が deactivate された要素を保持し、同一フレーム内で
  再活性化できる。`finalizeTree()` が残りを unmount する。
- **Test**: — (not set)
- **Docs**: — (not set)
- **Observation**: `HEADLESS`
- **Label**: unlabelled

## 3. `GlobalKey` が未実装

- **FloatSoda**: `src/` 配下のどこにも出現しない。
- **Flutter**: ツリーをまたぐ `State` アクセスと reparenting がこれに依存する。
- **Test**: — (not set)
- **Docs**: — (not set)
- **Observation**: `HEADLESS`
- **Label**: not ported(#2 と対 — 再活性化がその前提)

## 4. InheritedWidget の登録キーが実行時型ではなく `ScopeType`

- **FloatSoda**: `src/FloatSoda/Widgets/InheritedWidget.cs:20` が `ScopeType` を定義(既定は
  `GetType()`、オーバーライド可)。`src/FloatSoda/Widgets/WindowWidget.cs:32` がこれを
  `typeof(WindowWidget)` にオーバーライドし、3つの具象ウィンドウ種別すべてが基底型で登録され、
  具象型が変わっても子孫が依存を保てるようにしている。
- **Flutter**: `runtimeType` がキー。`dependOnInheritedWidgetOfExactType<T>()` は完全一致。
- **Why**: 具象ウィンドウ型が差し替えられても子孫は `WindowWidget` への依存を保つ必要があるため、
  3つのウィンドウ種別すべてを基底型で登録する(issue #90 がこれに依存)。
- **Test**: — (not set)
- **Docs**: — (not set)
- **Observation**: `HEADLESS`
- **Label**: deliberate(issue #90 が依存)— よって文書化が必要。

## 5. レイアウトの early-return が boundary のみの変更をカバーしない — **解消済み**

- **Status**: 解消済み。PR #291 の監査で再現し、Flutter に揃えた。番号を他のエントリから
  参照しているため、エントリは削除せずに残す。
- **FloatSoda**: `src/FloatSoda/RenderObjects/RenderObject.cs` の `Layout` が、制約が不変で
  レイアウト Dirty でもなければ、境界だけを付け替えて子孫へ伝え、`PerformLayout()` を呼ばずに
  戻る。修正前は early return が `RelayoutBoundary == relayoutBoundary` も要求していたため、
  境界だけが変わると `PerformLayout()` と描画 Dirty 化が走っていた。
- **Flutter**: `RenderObject.layout`(`rendering/object.dart`、`8a9f61cfd67`)が、
  `_isRelayoutBoundary` を更新したあと、制約が不変で clean なら `performLayout` を呼ばずに
  return する。
- **境界の持ち方の違い**: Flutter は境界かどうかを `bool?` で持ち、`markNeedsLayout` が親を
  たどって境界を探す。FloatSoda は境界の RenderObject を参照で持つため、境界が変わったときは
  自身が境界でない子孫へ新しい参照を伝える。この違いは利用者から見えない。
- **Test**: `tests/FloatSoda.Test/RenderObjects/RenderObjectLayoutFlutterParityTest.cs` の
  `Layout_制約不変でRelayoutBoundaryだけ変更_PerformLayoutを繰り返さない`。
- **Docs**: — (not set)。利用者から見えるのはレイアウト回数だけのため。
- **Observation**: `HEADLESS`
- **Label**: port mistake

## 6. フレームフェーズに Flutter の複数ステージが欠けている

- **FloatSoda**: `src/FloatSoda/Core/WidgetBinding.cs:186-245` — transient コールバック → build →
  layout → paint → `PostRender`。post-frame コールバックが無く(`PostFrame` は `src/` 配下に
  出現しない)、`finalizeTree` も、compositing-bits の flush も、semantics も無い。
- **Flutter**: transient → persistent(build / layout / compositing bits / paint / composite /
  semantics)→ `finalizeTree` → post-frame コールバック。
- **Test**: — (not set)
- **Docs**: — (not set)
- **Observation**: `HEADLESS` — 上に挙げた欠落フェーズはすべてヘッドセット無しで観測できる。
- **Label**: unlabelled。移植者が最も頻繁に噛まれるのは `addPostFrameCallback` 相当の欠落。
  semantics は VR オーバーレイではスコープ外というのがありそうな線。
- **列挙時の注意**: 1シナリオが持つ判定は1つ。派生シナリオが、欠落フェーズそのものではなく
  レンダースレッドのタイミングに依存するなら、`VR` として別に列挙する。

## 7. ポインタ入力がフレーム境界に量子化されている

- **FloatSoda**: `FlushPointerEvents()` が `BeginFrame` の先頭で走る
  (`src/FloatSoda/Core/WidgetBinding.cs:234`、実装は `:277`)ため、入力はフレームごとに1回
  処理される。
- **Flutter**: `GestureBinding.handlePointerEvent` はフレームとは独立にディスパッチする。
- **Test**: — (not set)
- **Docs**: — (not set)
- **Observation**: `HEADLESS` — 量子化そのものは、1フレーム内に複数のポインタイベントを流し込み、
  まとめてディスパッチされることをアサートすれば検証できる。
- **Label**: unlabelled

## 8. フレームレート低下時の入力遅延または喪失 — **未確認**

- **Status**: ソース未検証。ここにある他のすべてのエントリと違い、これは実装を読んで得たものでは
  なく #7 からの*派生*で、列挙に拾わせるために載せている — 確立した差異としてではない。
  確定済みとして引用しないこと。
- #7 の利用者から見える帰結。**イベントが実際に落ちるのか、単に遅れるだけなのかが未解決の問い**で、
  実際のイベントソースと実際のフレームバジェットに依存する。
- **Test**: — (not set)
- **Docs**: — (not set)
- **Observation**: **`VR`** — SteamVR のイベント配送と実フレームレートが必要。合成イベントキュー
  からは再現できない。
- **Label**: unlabelled — まず #7 を解決する。ヘッドレスの判定で挙動の説明が付くなら、この
  エントリはそちらへ吸収される。

## 9. 既定フォントサイズが 14 ではなく 30

- **FloatSoda**: `FontSize` 未指定時は描画時に 30 へ解決される
  (`src/FloatSoda/Painting/TextStyle.cs` — `DefaultFontSize`。`ToRichTextKitStyle` で適用)。
  4299340「Textのスタイル指定を完成させる」で意図的に導入され、以来 `TextStyle` の既定値と
  `TextPainter` のフォールバックの両方が一貫して 30(現在は `TextStyle` へ一本化済み)。
- **Flutter**: 祖先がサイズを与えない場合のエンジン既定は 14.0
  (`DefaultTextStyle.fallback` の `TextStyle` は `fontSize: null`)。
- **Why**: 14 は HMD のレンズ越しでは小さすぎて読めないため、VR オーバーレイ向けに 30 へ引き上げた。
  **30 は暫定値** — 目視で決めたもので計測に基づかない。確定扱いにする前に、実機の可読性検証
  (device test)で再調整すること。
- **Test**: `tests/FloatSoda.Test/Widgets/TextTest.cs` —
  `ToRichTextKitStyle_全プロパティ未指定_既定値で描画書式を生成する`
- **Docs**: `docs/reference/find-widgets.md`(`Text` の既定書式の記載)
- **Observation**: 値の差異そのものは `HEADLESS`。30 が適切な値かどうかの判定は `VR`
  (レンズ越しの可読性)。
- **Label**: deliberate

## 10. `Stack` は範囲を超えた子をクリップしない(`clipBehavior` が無い) — **解消済み(#257)**

- **Status**: 解消済み。#257 で Flutter に揃えた。番号を他のエントリから参照しているため、
  エントリは削除せずに残す。
- **FloatSoda**: `src/FloatSoda/RenderObjects/Layout/RenderStack.cs` の `Paint` が、
  `ClipBehavior` が `Clip.None` 以外で、かつ `Positioned` の子がはみ出しているときだけ
  `PushClipRect` する。既定は `Clip.HardEdge`。はみ出しの判定は `PerformLayout` で行う。
  修正前は `ClipBehavior` が無く、子を無条件に描いていた。`SKSize` が `float` のため、1e-3 論理
  ピクセル以下の超過は丸め誤差とみなす(Flutter は `double` で厳密に比較する)。
- **Flutter**: `Stack.clipBehavior`(既定 `Clip.hardEdge`、`widgets/basic.dart:4753`)。
  `RenderStack.paint`(`rendering/stack.dart:717-719`)は
  `clipBehavior != Clip.none && _hasVisualOverflow` のときだけ `pushClipRect` する。
- **Test**: `tests/FloatSoda.Test/RenderObjects/RenderStackTest.cs` の
  `Paint_Positioned子がはみ出す_指定した方法のクリップレイヤーを積む`、
  `Paint_ClipNoneで子がはみ出す_クリップレイヤーを積まない`、
  `Paint_Positioned子が各辺をまたぐか接する_またぐときだけクリップレイヤーを積む`。
  `tests/FloatSoda.Test/Widgets/StackTest.cs` の
  `ClipBehavior_既定_子が範囲を超えた部分を切り取る`。
- **Docs**: `samples/Widgets/FloatSoda.Samples.Stack/README.md` の `## Flutterとの違い` と、
  `docs/reference/flutter-mapping.md` の「挙動が違うもの」から行を削除した。
- **Observation**: `HEADLESS`(はみ出し子の描画有無はビットマップで判定できる)
- **Label**: not ported — 2026-09-14 にオーナーが確定。`IndexedStack` は #257 の範囲外(エントリ 23 を参照)。

## 11. `Container` がボーダーぶんの余白を `Padding` に加算しない — **解消済み(#267)**

- **Status**: 解消済み。#267 で Flutter に揃えた。番号を他のエントリから参照しているため、
  エントリは削除せずに残す。
- **FloatSoda**: `src/FloatSoda/Widgets/Layout/Container.cs` の `PaddingIncludingDecoration` が、
  `Padding` と `BoxDecoration.Padding`(`Border` の各辺の太さ)を加算して `Padding` として挿入する。
  修正前は指定された `Padding` だけを挿入し、`Border` 付きで `Padding` を省略すると、子がボーダーの
  下まで広がっていた。
- **Flutter**: `Container._paddingIncludingDecoration`(`widgets/container.dart:378-384`、
  `8a9f61cfd67`)が `padding` と `decoration.padding`(ボーダー寸法)を加算し、`build`
  (`:400-403`)で `Padding` として挿入する。
- **Test**: `tests/FloatSoda.Test/Widgets/ContainerTest.cs` の
  `Container_BorderありでPaddingを省略_子がボーダーの内側に収まる`、
  `Container_PaddingとBorderを指定_余白とボーダーの太さの和だけ子が内側へ寄る`、
  `Container_上辺だけにBorderを指定_上辺の太さだけ子が下へ寄る`。
- **Docs**: `samples/Widgets/FloatSoda.Samples.Container/README.md` の `## Flutterとの違い` から行を削除した。
- **Observation**: `HEADLESS`(子の配置位置はビットマップで判定できる)
- **Label**: port mistake — 余白合成は実装済みで加算だけが抜けていた。PR #264 の Codex レビューで発見。

## 12. `Child` の無い `Container` が緩い制約の下で 0 に縮む — **解消済み(#268)**

- **Status**: 解消済み。#268 で Flutter に揃えた。番号を他のエントリから参照しているため、
  エントリは削除せずに残す。
- **FloatSoda**: `src/FloatSoda/Widgets/Layout/Container.cs` の `Build` が、`Child` の無いときに
  `LimitedBox(0, 0)` と `ConstrainedBox(BoxConstraints.Expand())` を使う。修正前は
  `Child ?? new SizedBox()` で、緩い制約では最小サイズになっていた。あわせて、Flutter にあって
  無かった `BoxConstraints.Expand` を追加し、`RenderConstrainedBox` の intrinsic が無限の上限を
  固定値として返す誤りを Flutter の `hasBoundedWidth` / `hasInfiniteWidth` の判定に揃えた。
  同じ修正で、子のない `RenderConstrainedBox` が前回の `Size` を引き継ぐ誤りも、Flutter の
  `constrain(Size.zero)`(`rendering/proxy_box.dart:299`、`8a9f61cfd67`)と同じ結果に揃えた。
- **Flutter**: `Container.build`(`widgets/container.dart:390-395`、`8a9f61cfd67`)は
  `child == null && (constraints == null || !constraints.isTight)` のとき
  `LimitedBox(maxWidth: 0, maxHeight: 0, child: ConstrainedBox(BoxConstraints.expand()))` を使う。
  有限の制約では最大まで広がり、無限の制約でだけ 0 になる。`alignment` を子がある場合だけ
  適用する点は FloatSoda と同じ。
- **Test**: `tests/FloatSoda.Test/Widgets/ContainerTest.cs` の `Container_Childなしで*` の各テスト。
  `tests/FloatSoda.Test/RenderObjects/IntrinsicLayoutTest.cs` の
  `GetIntrinsicDimension_ConstrainedBoxのExpandで*` の各テスト。
  `tests/FloatSoda.Test/Widgets/ConstrainedBoxTest.cs` の `*子なし*` の各テスト。
- **Docs**: `samples/Widgets/FloatSoda.Samples.Container/README.md` の `## Flutterとの違い` と、
  `docs/reference/flutter-mapping.md` の「挙動が違うもの」から行を削除した。
- **Observation**: `HEADLESS`(サイズはレイアウト結果で判定できる)
- **Label**: port mistake — 修正は #268(breaking)。PR #264 の Codex レビューで発見。

## 13. RTL(右から左)レイアウトと start/end ベースの API が無い

- **FloatSoda**: `src/` 配下に `Directionality` / `TextDirection` / `*Directional` 系の型が1つも無い。
  レイアウトは水平 LTR 固定で、`EdgeInsets` / `Alignment` / `Positioned` は left/right だけを持つ。
- **Flutter**: `Directionality`(`widgets/basic.dart:171`、`8a9f61cfd67`)が `TextDirection` を
  配り、`EdgeInsetsDirectional` / `AlignmentDirectional` / `PositionedDirectional` などが
  start/end を方向に応じて解決する。
- **Why**: 初期の対象言語が日本語・英語・中国語・韓国語で、RTL の要望がまだ無いため。CJK フォント
  フォールバックや絵文字など、優先する項目が先にある。UI の RTL ミラーリングと、ユーザー生成文字列の
  Unicode 双方向テキスト処理は別の関心事として扱う。
- **Test**: — (not set)。型が存在しないことを固定するテストは作りにくい。移植時に `Directional`
  系の型を足す PR は、このエントリと `LOCALIZATION.md` の方針を先に見直す。
- **Docs**: `LOCALIZATION.md` の「6. RTL(右から左へのレイアウト)は現時点でスコープ外」(PR #265)
- **Observation**: `HEADLESS`(API の有無と、レイアウト結果が LTR 固定であること)
- **Label**: deliberate — 2026-09-16 にオーナーが確定。PR #265 の Codex レビューで記録漏れを指摘された。

## 14. `Image.LoadingBuilder` は読み込み中だけ呼ばれ、完成した画像を受け取らない

- **FloatSoda**: `LoadingBuilder` は `Func<IBuildContext, ImageLoadingProgress?, Widget>`。読み込みが完了するまでのあいだだけ呼ばれ、
  返したウィジェットが画像の**代わりに**表示される。完了後は呼ばれない(`src/FloatSoda/Widgets/Paint/Image.cs` の `BuildSnapshot`)。
  `ErrorBuilder` は `Func<IBuildContext, Exception, Widget>` で、引数にスタックトレースを持たない(`Exception.StackTrace` にある)。
- **Flutter**: `ImageLoadingBuilder` は `(context, child, loadingProgress)`。読み込み完了後も毎回呼ばれ、完成した画像を `child` として
  受け取って包む。`loadingProgress == null` が「完了または進捗なし」を表す(`widgets/image.dart:231`、`:878`)。
  `errorBuilder` は `(context, error, stackTrace)`(`:893`)。
- **Why**: 「`null` なら完了なので `child` を返す」という読み替えを、API の利用者である LLM が取り違えやすい。戻り値を
  「読み込み中に表示するもの」に限定すると、取り違えても完成した画像が消えない。2026-09-20 にオーナーが #214 で確定。
- **Test**: `tests/FloatSoda.Test/Widgets/ImageTest.cs` の `Build_読み込みが完了_LoadingBuilderの結果を画像へ置き換える` と
  `Build_読み込みが未完了_LoadingBuilderへnullの進捗を渡して結果を表示する`。
- **Docs**: `samples/Widgets/FloatSoda.Samples.Image/README.md` の `## Flutterとの違い`。
- **Observation**: `HEADLESS`
- **Label**: deliberate

## 15. 画像キャッシュが、借りられているあいだしか画像を保持しない(LRU が無い)

- **FloatSoda**: `ImageCache`(internal)は `ImageHandle` の参照カウントだけで寿命を決める。最後のハンドルが破棄された時点で
  `SKImage` を解放し、エントリを取り除く(`src/FloatSoda/Core/Providers/ImageCache.cs` の `Release`)。同じ画像を表示し直すと
  再度読み込む。
- **Flutter**: `ImageCache` は LRU で、表示が終わった画像も `maximumSize`(既定 1000 件)/ `maximumSizeBytes`(既定 100 MiB)まで
  保持する(`painting/image_cache.dart:86`、`:490`)。
- **Why**: —(差異を意図していない。LRU は #214 の対象外として後続 Issue に分けた)
- **Test**: — (not set)
- **Docs**: `samples/Widgets/FloatSoda.Samples.Image/README.md` の `## Flutterとの違い`。
- **Observation**: `HEADLESS`
- **Label**: not ported(#275)— `ImageHandle` の貸し借りの形は LRU を足しても変わらないので、public API を壊さずに追加できる。

## 16. 破棄した `GestureRecognizer` が、ポインタの route とジェスチャアリーナに残る

- **FloatSoda**: `src/FloatSoda/Gesture/GestureRecognizer.cs:69` の `Dispose()` が空で、`TapGestureRecognizer` と
  `PanGestureRecognizer` も上書きしない。`RawGestureDetectorState` は `src/FloatSoda/Widgets/Gesture/GestureDetector.cs:132`、
  `:149-153` で `Dispose()` を呼ぶが、`PointerRouter` の route とアリーナへの参加が残る。押下中に `GestureDetector` を外すと、
  指を離したときに外したウィジェットの `OnTap` が呼ばれる。入れ子で内側だけを外すと、外した内側が外側に勝つ。
- **Flutter**: `OneSequenceGestureRecognizer.dispose` が `resolve(GestureDisposition.rejected)` を呼び、追跡中のポインタの
  route をすべて外す(`gestures/recognizer.dart:485-493`)。
- **Test**: — (not set)
- **Docs**: — (not set)
- **Observation**: `HEADLESS`
- **Label**: port mistake(#297)

## 17. `RenderTransform` のヒットテストが、変換前の大きさで範囲を切り、変換をヒットパスへ積まない

- **FloatSoda**: `RenderTransform`(`src/FloatSoda/RenderObjects/Painting/RenderTransform.cs`)は `HitTest` を上書きせず、
  継承した `src/FloatSoda/RenderObjects/RenderBox.cs:136-140` の `Size.Contains` が変換前の大きさで範囲を切る。
  `HitTestChildren`(`RenderTransform.cs:84-98`)は子へ逆変換した座標を渡すだけで、`HitTestResult` に変換を積まない。
  拡大や回転ではみ出した見た目の部分を押しても反応せず、`PointerEvent.Transform` は平行移動だけになる。
  `src/FloatSoda/RenderObjects/Layout/RenderRotatedBox.cs:61-65` も、変換を積まない同じ形(再現は未実施)。
- **Flutter**: `RenderTransform.hitTest` は範囲を確かめずに `hitTestChildren` を呼び、`hitTestChildren` は
  `result.addWithPaintTransform` で変換を積む(`rendering/proxy_box.dart:2714-2733`)。
- **Test**: — (not set)
- **Docs**: — (not set)
- **Observation**: `HEADLESS`
- **Label**: port mistake(#298)

## 18. クリップ系の RenderObject が、ヒットテストでクリップの形を見ない

- **FloatSoda**: `src/FloatSoda/RenderObjects/Painting/RenderCustomClip.cs:33-102` の基底クラスと4つの派生クラス(`:107`、
  `:133`、`:171`、`:208`)は、どれも `HitTest` を上書きせず、箱の範囲だけで判定する。`ClipOval` の楕円の外の角や、
  `Clipper` で切り落とした領域を押しても、子が反応する。
- **Flutter**: `RenderClipOval.hitTest` は `clipper` の有無によらず楕円の外を除く(`rendering/proxy_box.dart:1921-1935`)。
  `RenderClipRect` / `RenderClipRRect` / `RenderClipPath` は、`clipper` があるときに `_clip.contains` の外を除く
  (`:1628-1638`、`:1733-1743`、`:2009-2019`)。`clipper` の無い `ClipRRect` の角は、Flutter でも反応する。
- **Test**: — (not set)
- **Docs**: — (not set)
- **Observation**: `HEADLESS`
- **Label**: port mistake(#299)— RenderObject は移植済みで、`hitTest` の上書きだけが持ち込まれていない。

## 19. `FlushPaint` が、汚れた再描画境界を浅い順(親が先)に処理する

- **FloatSoda**: `src/FloatSoda/Core/RenderPipeline.cs:57` が `NodesNeedingPaint.OrderBy(x => x.Depth)` で浅い順に処理する
  (XML ドキュメントコメントも「祖先から子孫の順に」)。親子がともに汚れたときは、親の `CompositeChild`
  (`src/FloatSoda/RenderObjects/PaintingContext.cs:246-257`)が子を描き直すので、描き直しの回数は Flutter と同じ。
  違うのは `Paint` の呼び出し順で、深い境界の `Paint` が書いた共有の値を浅い境界の `Paint` が読むと、浅い境界は1フレーム古い値で描く。
  起きるのは次の2つの形で、どちらも一時的なテストで確認した。
  - 祖先関係のない境界どうし: 別のサブツリーの浅い境界が、深い境界の書いた値を読む。
  - 親子の境界: 親の `Paint` が、`base.Paint`(子の `CompositeChild`)より前に、子の `Paint` が書く値を読む。
    浅い順では、親が古い値を読んでから子が値を書き換える。Flutter の深い順では、子が先に描き直されて値を書き換え、
    親は新しい値を読み、親から子を合成するときは子のレイヤーをそのまま使う。
- **Flutter**: `PipelineOwner.flushPaint` は深い順(`b.depth - a.depth`)に処理する(`rendering/object.dart:1318-1319`)。
  Flutter は flutter/flutter#98219 で浅い順に変えたが、Paint の順序に依存するテストが壊れたため flutter/flutter#98520 で元に戻した。
- **Test**: — (not set)
- **Docs**: — (not set)
- **Observation**: `HEADLESS`
- **Label**: unlabelled — 描画結果に違いが出るのは、ある境界の `Paint` が書いた値を別の境界の `Paint` が読むときだけ。
  そうした値を読み書きしない RenderObject では、FloatSoda の描画結果は Flutter と同じ。Flutter に揃えるか、性能を理由に浅い順を残すかは未判断。

## 20. `TestPointer.Leave` で、押下中のポインタをオーバーレイの外へ出せる

- **FloatSoda**: `src/FloatSoda.Testing/TestPointer.cs:91` の `Leave(position)` は、生ポインタイベントの `Leave` を
  `PointerController` へ流す。押下中なので `PointerController` が `Cancel` と `Remove` を合成し、押したウィジェットには
  `Cancel`、ホバー中の領域には `Exit` が届き、`OnTap` は発火しない。
- **Flutter**: `TestGesture` に同じ操作はない。近いのは `cancel()` と `removePointer()` を順に呼ぶ書き方
  (`packages/flutter_test/lib/src/test_pointer.dart:596`、`:524`)。
- **Why**: #239 の本文で意図的な違いとした。VR オーバーレイでは、押下中にレーザーが枠外へ抜ける遷移が日常的に起きるため、
  実機の `PointerController` が合成する `Cancel` を、テストでも1回の操作で通せるようにする。
- **Test**: `tests/FloatSoda.Testing.Test/WidgetTesterPointerTest.cs` の
  `Leave_押下中にLeaveしたとき_CancelとExitが届き_そのあとのタップが効くこと`
- **Docs**: `docs/guide/4-build/input/test-without-hmd.md` の「方法3: コードから操作と時間を進めて確かめる」
- **Observation**: `HEADLESS`
- **Label**: unlabelled — 2026-11-29 にオーナーが deliberate を外し、DevEx を確かめてから決めると判断した。
  Why の理由は VR の使い方に由来し、deliberate を C# 側の理由に限る基準に当たらないため。

## 21. `WidgetTester.MoveTo` で、ボタンを押さずにホバーを動かせる

- **FloatSoda**: `src/FloatSoda.Testing/WidgetTester.cs:306` の `MoveTo(position)` は、ポインタが枠外なら `Enter`、枠内なら
  `Move` を流す。`PointerRegion` に `OnPointerEnter` と `OnPointerExit` が届く。
- **Flutter**: `WidgetTester` に同じ操作はない。マウスの `TestGesture` を `createGesture(kind: PointerDeviceKind.mouse)` で作り、
  `addPointer` と `moveTo` で動かす(`packages/flutter_test/lib/src/controller.dart:1863`)。
- **Test**: `tests/FloatSoda.Testing.Test/WidgetTesterPointerTest.cs` の `MoveTo_領域の内外へ動かしたとき_EnterとExitが届くこと`
- **Docs**: `docs/guide/4-build/input/test-without-hmd.md` の「方法3: コードから操作と時間を進めて確かめる」
- **Observation**: `HEADLESS`
- **Label**: unlabelled — #239 の API 案にあるが、意図的な違いとして挙げられているのは `TestPointer.Leave` だけ。

## 22. `WidgetTester` のポインタは1本だけで、押下中に別のポインタを使えない

- **FloatSoda**: `StartGesture` で作った `TestPointer` を `Up` か `Leave` で終えるまで、`TapAt`、`MoveTo`、`StartGesture` は
  `InvalidOperationException` を投げる(`src/FloatSoda.Testing/WidgetTester.cs:379`)。`PointerController` が
  ポインタを1本しか扱わないため(`src/FloatSoda.Engine.Abstractions/Input/PointerController.cs`)。
- **Flutter**: ポインタの番号を指定しない `tapAt` や `startGesture` は、`_getNextPointer()` で新しい番号を振る
  (`packages/flutter_test/lib/src/controller.dart:1837-1843`)。そのため、押下中のジェスチャがあっても別のポインタで操作できる。
- **Test**: `tests/FloatSoda.Testing.Test/WidgetTesterPointerTest.cs` の
  `StartGesture_操作中にTapAtを呼んだとき_InvalidOperationExceptionを投げること`
- **Docs**: `docs/guide/4-build/input/test-without-hmd.md` の「方法3: コードから操作と時間を進めて確かめる」
- **Observation**: `HEADLESS`
- **Label**: unlabelled — 2本のコントローラーのレーザーを同時に扱う入力の対応と合わせて決める。

## 23. `IndexedStack` は範囲を超えた子をクリップしない(`clipBehavior` が無い)

- **FloatSoda**: `src/FloatSoda/RenderObjects/Layout/RenderIndexedStack.cs` の `Paint` が、選択された
  子を無条件に `PaintChild` する。`RenderStack` から継承した `ClipBehavior` は描画に反映されない。
  `src/FloatSoda/Widgets/Layout/IndexedStack.cs` に `ClipBehavior` は無い。
- **Flutter**: `RenderIndexedStack` は `paintStack` だけを上書きするため、`RenderStack.paint`
  (`rendering/stack.dart:717-719`)のクリップがそのまま効く。`IndexedStack.clipBehavior` の既定は
  `Clip.hardEdge`。
- **Test**: `tests/FloatSoda.Test/Widgets/IndexedStackTest.cs` の
  `Paint_選択した子が範囲を超える_切り取らずに描画する`
- **Docs**: `samples/Widgets/FloatSoda.Samples.Visibility/README.md` の `## Flutterとの違い`
- **Observation**: `HEADLESS`
- **Label**: unlabelled

---

## Triage 2026-09-09 — 範囲の振り分けと着手順(Phase 2 リリース後に実施)

上の9件を「どの範囲のテストで固定できるか」で振り分けた記録です。エントリ本体は変更していません。方法の全体は
[`docs/contributor/3-prepare/test-strategy.md`](../../../../docs/contributor/3-prepare/test-strategy.md) にあります。

**テストを書く前にラベルを決めます。** deliberate は差異を固定するテスト、port mistake は修正前に落ちる
regression test、not ported は Issue で、unlabelled のままテストを書くとバグを仕様として固定します。

| # | 範囲 | ラベル案 | 次の一手 |
|---|---|---|---|
| 1 | HEADLESS 単体 | deliberate 候補(`AGENTS.md` が fast path として説明済み) | ラベル確定後に `UpdateChild_構造的に等しい新Widget_DidUpdateWidgetを呼ばない` を `tests/FloatSoda.Test/Elements/` に追加。参照型プロパティを in-place で変更した場合に `DidUpdateWidget` が呼ばれない点を `docs/` に書く |
| 2 | HEADLESS 単体 | not ported | #3 と統合する。再活性プールが効くのは `GlobalKey` 付きの要素だけで、通常の `Key` では Flutter でも別親への移動で `State` は作り直される。単独では利用者に見えない |
| 3 | HEADLESS 単体 | not ported | Issue。`GlobalKey` を移植するか、コントローラ(`ChangeNotifier` 系)を代替として文書化するかを決める。優先度は junior-coder test で LLM が `GlobalKey` を書くかどうかで決める |
| 4 | HEADLESS 単体 | deliberate(確定済み) | **今すぐ書ける。** `ScopeType_具象Windowを差し替え_依存Elementが再構築される` を `tests/FloatSoda.Test/Widgets/WindowWidgetTest.cs` に追加。既存の `Of_FindsConcreteWindow_ViaBaseTypeLookup` は検索側だけを検証している。`Docs` も未設定なので `docs/reference/find-widgets.md` に1行書く |
| 5 | HEADLESS 単体 | port mistake(確定) | **今すぐ書ける。** `Layout_制約が同じで再レイアウト境界だけ変わる_PerformLayoutを再実行しない` を `tests/FloatSoda.Test/RenderObjects/` に追加。`PerformLayout` の回数を数えるプローブは `Widgets/IndexedStackTest.cs` の方式を流用する。現状では落ちる(red)ので、修正は別コミット |
| 6 | HEADLESS 結合 | 4件に分割 | post-frame callback は not ported として Issue(LLM は `addPostFrameCallback` を当然のように書く)。`finalizeTree` は #2 へ吸収。compositing bits は FloatSoda の Layer 構造で必要かを判断してから。semantics は非移植方針が `REVIEW.md` にあるので文書のみ |
| 7 | HEADLESS 結合 | deliberate 候補 | Why 案: OpenVR のオーバーレイ入力は `PollNextOverlayEvent` で取り出す方式で、プッシュで受け取る仕組みが無い。量子化はプラットフォームの性質。`BeginFrame_フレーム間の複数ポインタイベント_次のBeginFrameでまとめて配信する` を `tests/FloatSoda.Test/Core/WidgetBindingTest.cs` に追加。`IEngineWindow` の test double がテストに無いので、`PointerSource` を持つ fake を同じファイルに足す |
| 8 | HEADLESS 結合 → VR | #7 に大半を吸収 | ヘッドレスで答えが出る部分: `PointerController` の待ち行列は無制限の `ConcurrentQueue` で、`SystemEventDispatcher.PollEvents` は毎フレーム全件を取り出す。FloatSoda の内側では「遅延」であって「欠落」は起きない。VR で確かめる問いは「フレームを落としたとき OpenVR 側のイベントバッファが溢れるか」だけに絞る |
| 9 | VR | deliberate(確定済み) | ヘッドレス側は完了。30 が妥当な値かは、レンズ越しの可読性を人が判定する device test のシナリオにする。xunit では扱わない |

### 台帳の更新案(着手時に反映)

- **#5 の Flutter 欄が古い。** ローカル clone `8a9f61cfd67`(2026-07-11)の `packages/flutter/lib/src/rendering/object.dart:2863` では、
  `_isRelayoutBoundary`(bool)を早期 return の**前に**代入するだけで、境界の付け替えも子の掃除も行わない。
  どちらの版でも `performLayout` は走らないので port mistake の判定は変わらないが、直し方は版で異なる。
  書き直すときは参照 commit を添える
- **#2 と #3 を1エントリに統合する**(上の表のとおり)
- **#6 を4エントリに分割する**(上の表のとおり)
- **#8 の Status を「ヘッドレスで一部確認済み」に更新し、VR の問いを絞る**

### 着手順

#4 → #5 → #1 → #7。#4 は判断済みで書くだけ、#5 は red test がそのまま証拠になる。#1 と #7 はラベルと Why を先に1行書く。
