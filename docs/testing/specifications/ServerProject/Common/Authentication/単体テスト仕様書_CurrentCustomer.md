# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（CurrentCustomer） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | CurrentCustomer |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/30 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.4 |
| 設計基準コミット | 6286a3481f16c5eeb94e9e33bc1b4d563c775e3d（ローカル修正前の基準） |
| 設計対象のローカル差分 | 提供ソース CurrentCustomer.cs（2026/12/30、Git 登録未確認） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/30 | 初版作成。CustomerId の認証判定・Claim 取得で同一のユーザー参照を利用する修正を反映 |
| Ver.1.0 | 2026/12/30 | レビュー了承、UT 18件合格、行・分岐100%確認、002・007 の Mock 検証順序修正及び再テスト結果を反映して確定 |

## 1. 目的

CurrentCustomer が現在の HTTP リクエストにおける認証状態の判定及び認証済みユーザーの uid Claim から顧客 ID を取得する処理を正しく実行することを確認する。HTTP コンテキスト・ユーザー・Identity の欠落、未認証、Claim の欠落及び整数変換不能時の処理、Int32 の境界値、コンストラクタから渡された依存先の使用を検証する。

CustomerId は認証判定と Claim 取得に同一の ClaimsPrincipal 参照を使用する。HTTP コンテキストの取得が一度であることも確認する。認証済みフラグの参照と Claim の抽出を検証するものであり、認証自体の成立、顧客の実在性及びアクセス権限を保証するものではない。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
| --- | --- | --- | --- | --- |
| 1 | ServerProject.Common.CurrentCustomer | CurrentCustomer(IHttpContextAccessor httpContextAccessor) | 依存先の保持（公開 Getter 経由） | UT-SV-CURAUTH-001～018 |
| 2 | ServerProject.Common.CurrentCustomer | `bool IsAuthenticated { get; }` | null 安全性、認証状態の正しい返却、コンテキスト取得回数 | UT-SV-CURAUTH-001～005 |
| 3 | ServerProject.Common.CurrentCustomer | `int CustomerId { get; }` | 認証判定、uid の検索・整数変換、例外型・メッセージ、Int32 境界、同一ユーザー参照及びコンテキスト取得回数 | UT-SV-CURAUTH-006～018 |

対象ソース：`ServerProject/Common/Authentication/CurrentCustomer.cs`。設計基準コミットに加え、2026/12/30 提供のローカル修正版 CurrentCustomer.cs を直接確認した。SHA-256：`358b2cd0314fcd0c946d2ffed841556a3cd4e3c1892b1d282c256a721204476e`。正式な実行コミットとは区別する。

コンストラクタを測定対象に含める。非公開フィールドをリフレクションで検証せず、公開 Getter がコンストラクタに渡した IHttpContextAccessor を使用することにより確認する。

両 Getter は独自の認証判定・入力検証・例外処理を含むため、単体テスト方針書8.3.1に従い測定対象とする。プロパティ単位・クラス単位の除外は行わない。CustomerId は IsAuthenticated Getter を呼び出さなくなったため、同じ欠落・未認証条件を両 Getter で個別に確認する。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
| --- | --- | --- | --- | --- |
| 1 | ICurrentCustomer の宣言 | 実行処理のないインターフェース | 8.3.9 | 実クラスを ICurrentCustomer として利用する |
| 2 | _httpContextAccessor の独立検証 | 非公開フィールドへの単純保持。独立した外部契約なし | 8.3.9 | コンストラクタ及び公開 Getter は対象。Verify で渡された依存先の使用を確認 |
| 3 | null の IHttpContextAccessor をコンストラクタに渡す場合 | DI の必須依存先であり、本クラスに独自 null 検証なし | 7、8.3.7、8.3.9 | DI 構成・必須依存先の解決は結合テスト等で確認。依存先の HttpContext が null の場合は本 UT の対象 |
| 4 | HTTP 実行基盤、ClaimsPrincipal、ClaimsIdentity、int.TryParse の内部実装 | フレームワーク・標準ライブラリの内部処理 | 8.3.9 | 独自処理の入力・出力契約を確認。整数変換の失敗と境界値は対象 |
| 5 | セッション／Token の有効性、署名・失効、認証の成立、認可、複数 Identity の信頼境界 | 認証・認可側の責務。本クラスは既存 Principal の認証状態と uid を参照する | 6.3、7、8.3.9 | SessionAuthenticationService、SessionAuthenticationMiddleware、利用側 UT 及び結合テストで確認 |
| 6 | 顧客 ID の実在性、正整数制約、重複 uid、業務上の顧客識別・権限 | 本クラスに業務制約を検証する処理なし | 7、8.3.9 | 認証情報の発行元及び利用側で確認。正整数制約は7.1の確認事項を参照 |

複数 Identity・複数 uid の選択規則、空白付き整数及びカルチャ依存の字句解析を独立した業務仕様として固定しない。現行コードは FindFirst("uid") と int.TryParse の契約を利用する。必要性が確認された場合は仕様を明確化し、追加検証を検討する。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠。.NET 8.0 / xUnit v3 3.2.2 / Moq 4.21.0 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Authentication/CurrentCustomerTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.Common.Authentication |
| 実行方法 | Run-UnitTests.ps1（方針書6.4） |
| カバレッジ設定 | coverage.runsettings（新規除外なし） |
| 依存先・分離方法 | IHttpContextAccessor を Strict モック化。通常は DefaultHttpContext、ClaimsPrincipal、ClaimsIdentity の実インスタンスを利用。User が null の防御的ケースに限り HttpContext を Strict モック化 |
| その他の実行条件 | ケースごとにモック・Principal・sut を新規生成。実 HTTP サーバー、DB、実セッション、実 Token は不要。ケース間共有なし |

### 3.1 共通テストデータ及び確認方法

- `var accessor = new Mock<IHttpContextAccessor>(MockBehavior.Strict);` を各ケースで生成し、`accessor.SetupGet(x => x.HttpContext).Returns(context);` を設定する。context は各ケースの状態に応じて明示する。null は `(HttpContext?)null` を使う。
- `ICurrentCustomer sut = new CurrentCustomer(accessor.Object);` を生成し、各ケースで対象 Getter のみを1回参照する。CustomerId のテストでは IsAuthenticated を事前に参照しない。
- 認証済み Identity は `new ClaimsIdentity(claims, "Session")`、未認証 Identity は `new ClaimsIdentity(claims)` とする。認証フラグは authenticationType の有無で形成し、uid の有無だけで認証済みとしない。
- Identity なしは `new ClaimsPrincipal()`（Identity が null）を使用する。通常は `new DefaultHttpContext { User = principal }` に設定する。DefaultHttpContext.User は既定で空の Principal を返すことがあるため、User が null のケースには使用しない。
- User が null の2ケースのみ `var contextMock = new Mock<HttpContext>(MockBehavior.Strict);` とし、`contextMock.SetupGet(x => x.User).Returns((ClaimsPrincipal)null!);` で防御的な異常状態を構成する。ASP.NET Core の通常の非 null 契約から外れたケースであることを明記し、実 HTTP 実行環境の通常経路とは区別する。
- 全ケースで `accessor.VerifyGet(x => x.HttpContext, Times.Once);` と `accessor.VerifyNoOtherCalls();` を使用する。User null のケースは `contextMock.VerifyGet(x => x.User, Times.Once);` と `contextMock.VerifyNoOtherCalls();` も実施する。User null の2ケースでは子 Mock の検証を先に行い、親 Mock の VerifyAccessor（VerifyGet、VerifyNoOtherCalls）は最後に行う。CustomerId は単一取得の設計を回帰検証する。
- 正常な uid の基準値は半角文字列 "42"。数値境界は明示した10進文字列を使用する。カルチャ依存で符号解釈が変化しないよう、整数変換ケースの実行時 CurrentCulture は InvariantCulture とする。変更が必要な場合はテスト内で元の値を退避し finally で復元し、DefaultThreadCurrentCulture 等のグローバル設定は変更しない。
- 例外の期待値は製品定義の InvalidOperationException（型完全一致）と、次の Message の完全一致とする。実装中の文言を勝手に翻訳しない。

| 区分 | 期待する Message |
|---|---|
| 未認証 | 当前请求未通过认证。 |
| Claim 欠落・整数変換不能 | 当前请求的用户信息不完整，无法获取客户ID。 |

各ケースは独立した [Fact] として AAA パターンで実装する。正式な単体テスト実行及び実行バージョン管理は方針書6.5に従う。UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
| --- | --- | --- | --- | --- | --- |
| UT-SV-CURAUTH-001 | CurrentCustomer | IsAuthenticated | 異常系（認証状態判定） | HttpContext 欠落 | IsAuthenticated_NullHttpContext_ReturnsFalse |
| UT-SV-CURAUTH-002 | CurrentCustomer | IsAuthenticated | 異常系（認証状態判定） | User 欠落 | IsAuthenticated_NullUser_ReturnsFalse |
| UT-SV-CURAUTH-003 | CurrentCustomer | IsAuthenticated | 異常系（認証状態判定） | Identity 欠落 | IsAuthenticated_NullIdentity_ReturnsFalse |
| UT-SV-CURAUTH-004 | CurrentCustomer | IsAuthenticated | 異常系（認証状態判定） | 未認証（uid あり） | IsAuthenticated_UnauthenticatedIdentity_ReturnsFalse |
| UT-SV-CURAUTH-005 | CurrentCustomer | IsAuthenticated | 正常系（認証状態判定） | 認証済み（uid なし） | IsAuthenticated_AuthenticatedIdentityWithoutUid_ReturnsTrue |
| UT-SV-CURAUTH-006 | CurrentCustomer | CustomerId | 異常系（未認証拒否） | HttpContext 欠落 | CustomerId_NullHttpContext_ThrowsInvalidOperationException |
| UT-SV-CURAUTH-007 | CurrentCustomer | CustomerId | 異常系（未認証拒否） | User 欠落 | CustomerId_NullUser_ThrowsInvalidOperationException |
| UT-SV-CURAUTH-008 | CurrentCustomer | CustomerId | 異常系（未認証拒否） | Identity 欠落 | CustomerId_NullIdentity_ThrowsInvalidOperationException |
| UT-SV-CURAUTH-009 | CurrentCustomer | CustomerId | 異常系（未認証拒否） | 未認証（uid あり） | CustomerId_UnauthenticatedIdentityWithUid_ThrowsInvalidOperationException |
| UT-SV-CURAUTH-010 | CurrentCustomer | CustomerId | 正常系（顧客 ID 取得） | 有効な uid の取得 | CustomerId_AuthenticatedWithValidUid_ReturnsCustomerId |
| UT-SV-CURAUTH-011 | CurrentCustomer | CustomerId | 異常系（Claim 欠落） | uid Claim が存在しない | CustomerId_AuthenticatedWithoutUid_ThrowsInvalidOperationException |
| UT-SV-CURAUTH-012 | CurrentCustomer | CustomerId | 異常系（整数変換・境界） | 非数値 uid | CustomerId_NonNumericUid_ThrowsInvalidOperationException |
| UT-SV-CURAUTH-013 | CurrentCustomer | CustomerId | 異常系（整数変換・境界） | 空文字 uid | CustomerId_EmptyUid_ThrowsInvalidOperationException |
| UT-SV-CURAUTH-014 | CurrentCustomer | CustomerId | 異常系（整数変換・境界） | Int32 上限超過 | CustomerId_AboveInt32MaxValue_ThrowsInvalidOperationException |
| UT-SV-CURAUTH-015 | CurrentCustomer | CustomerId | 異常系（整数変換・境界） | Int32 下限未満 | CustomerId_BelowInt32MinValue_ThrowsInvalidOperationException |
| UT-SV-CURAUTH-016 | CurrentCustomer | CustomerId | 正常系（整数変換境界・現行挙動） | Int32 上限 | CustomerId_Int32MaxValue_ReturnsParsedValue |
| UT-SV-CURAUTH-017 | CurrentCustomer | CustomerId | 正常系（整数変換境界・現行挙動） | Int32 下限（負値） | CustomerId_Int32MinValue_ReturnsParsedValue |
| UT-SV-CURAUTH-018 | CurrentCustomer | CustomerId | 正常系（整数変換境界・現行挙動） | ゼロ | CustomerId_ZeroUid_ReturnsParsedValue |

合計：18件（正常系5件、異常系13件）。認証状態判定5件、顧客 ID 取得13件。負値及びゼロの正常返却は現行挙動として確認済みであり、業務的に有効な顧客 ID として承認するものではない（7.1参照）。

### 4.1 テストケースの管理方法

- 方針書10.4に従い、全 ID はプロジェクト内で一意とする。
- SV は ServerProject、CURAUTH は CurrentCustomer（Authentication）を表す。連番は3桁とする。
- テストケース ID、[Fact] のテストメソッド、結果報告書、不具合・再テスト管理を1対1で対応させる。

## 5. テストケース詳細

### 5.1 UT-SV-CURAUTH-001：HttpContext 欠落

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `bool IsAuthenticated { get; }` |
| テスト観点 | 異常系（認証状態判定） |
| 検証目的・仕様根拠 | null 又は未認証状態で認証済みと誤判定せず、例外を発生させない。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `IsAuthenticated_NullHttpContext_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | context = null。Principal、Identity、Claim は生成しない。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は null を返す。 |

#### Act：実行内容

`var actual = sut.IsAuthenticated;` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | false | Assert.False(actual) |
| 2 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-CURAUTH-002：User 欠落

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `bool IsAuthenticated { get; }` |
| テスト観点 | 異常系（認証状態判定） |
| 検証目的・仕様根拠 | null 又は未認証状態で認証済みと誤判定せず、例外を発生させない。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `IsAuthenticated_NullUser_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | Strict Mock<HttpContext> を生成し、User Getter を null に設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は contextMock.Object を返す。contextMock の User Getter は null を返す。 |
| HttpContext | User Getter | null を返す（防御的異常状態） |

#### Act：実行内容

`var actual = sut.IsAuthenticated;` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | false | Assert.False(actual) |
| 2 | User 取得 | User Getter 1回のみ | contextMock.VerifyGet(x => x.User, Times.Once); contextMock.VerifyNoOtherCalls(); |
| 3 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-CURAUTH-003：Identity 欠落

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `bool IsAuthenticated { get; }` |
| テスト観点 | 異常系（認証状態判定） |
| 検証目的・仕様根拠 | null 又は未認証状態で認証済みと誤判定せず、例外を発生させない。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `IsAuthenticated_NullIdentity_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User = new ClaimsPrincipal()。Identity は null、uid は存在しない。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = sut.IsAuthenticated;` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | false | Assert.False(actual) |
| 2 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-CURAUTH-004：未認証（uid あり）

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `bool IsAuthenticated { get; }` |
| テスト観点 | 異常系（認証状態判定） |
| 検証目的・仕様根拠 | null 又は未認証状態で認証済みと誤判定せず、例外を発生させない。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `IsAuthenticated_UnauthenticatedIdentity_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType なしの ClaimsIdentity（new Claim("uid", "42") を1件）を設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = sut.IsAuthenticated;` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | false | Assert.False(actual) |
| 2 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.5 UT-SV-CURAUTH-005：認証済み（uid なし）

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `bool IsAuthenticated { get; }` |
| テスト観点 | 正常系（認証状態判定） |
| 検証目的・仕様根拠 | 認証状態の判定は Identity.IsAuthenticated に従い、uid の有無を認証条件に追加しない。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `IsAuthenticated_AuthenticatedIdentityWithoutUid_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType = "Session" の ClaimsIdentity を設定する。 Claim は空（uid なし）。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = sut.IsAuthenticated;` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | true | Assert.True(actual) |
| 2 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.6 UT-SV-CURAUTH-006：HttpContext 欠落

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 異常系（未認証拒否） |
| 検証目的・仕様根拠 | CustomerId 自身が認証条件を判定し、未認証状態で ID を返さず未認証用の例外を送出する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_NullHttpContext_ThrowsInvalidOperationException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | context = null。Principal、Identity、Claim は生成しない。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は null を返す。 |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => { _ = sut.CustomerId; });` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外型 | InvalidOperationException（完全一致） | Assert.Throws<InvalidOperationException>。正常な ID を返さない |
| 2 | 例外メッセージ | 当前请求未通过认证。 | Assert.Equal("当前请求未通过认证。", actual.Message) |
| 3 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.7 UT-SV-CURAUTH-007：User 欠落

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 異常系（未認証拒否） |
| 検証目的・仕様根拠 | CustomerId 自身が認証条件を判定し、未認証状態で ID を返さず未認証用の例外を送出する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_NullUser_ThrowsInvalidOperationException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | Strict Mock<HttpContext> を生成し、User Getter を null に設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は contextMock.Object を返す。contextMock の User Getter は null を返す。 |
| HttpContext | User Getter | null を返す（防御的異常状態） |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => { _ = sut.CustomerId; });` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外型 | InvalidOperationException（完全一致） | Assert.Throws<InvalidOperationException>。正常な ID を返さない |
| 2 | 例外メッセージ | 当前请求未通过认证。 | Assert.Equal("当前请求未通过认证。", actual.Message) |
| 3 | User 取得 | User Getter 1回のみ | contextMock.VerifyGet(x => x.User, Times.Once); contextMock.VerifyNoOtherCalls(); |
| 4 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.8 UT-SV-CURAUTH-008：Identity 欠落

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 異常系（未認証拒否） |
| 検証目的・仕様根拠 | CustomerId 自身が認証条件を判定し、未認証状態で ID を返さず未認証用の例外を送出する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_NullIdentity_ThrowsInvalidOperationException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User = new ClaimsPrincipal()。Identity は null、uid は存在しない。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => { _ = sut.CustomerId; });` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外型 | InvalidOperationException（完全一致） | Assert.Throws<InvalidOperationException>。正常な ID を返さない |
| 2 | 例外メッセージ | 当前请求未通过认证。 | Assert.Equal("当前请求未通过认证。", actual.Message) |
| 3 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.9 UT-SV-CURAUTH-009：未認証（uid あり）

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 異常系（未認証拒否） |
| 検証目的・仕様根拠 | CustomerId 自身が認証条件を判定し、未認証状態で ID を返さず未認証用の例外を送出する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_UnauthenticatedIdentityWithUid_ThrowsInvalidOperationException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType なしの ClaimsIdentity（new Claim("uid", "42") を1件）を設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => { _ = sut.CustomerId; });` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外型 | InvalidOperationException（完全一致） | Assert.Throws<InvalidOperationException>。正常な ID を返さない |
| 2 | 例外メッセージ | 当前请求未通过认证。 | Assert.Equal("当前请求未通过认证。", actual.Message) |
| 3 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.10 UT-SV-CURAUTH-010：有効な uid の取得

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 正常系（顧客 ID 取得） |
| 検証目的・仕様根拠 | 認証済みユーザーの uid を整数へ変換する。他の Claim の数値ではなく uid の値42を返す。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_AuthenticatedWithValidUid_ReturnsCustomerId` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType = "Session" の ClaimsIdentity を設定する。 new Claim("sub", "99") と new Claim("uid", "42") をこの順序で設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = sut.CustomerId;` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | 42 | Assert.Equal(42, actual) |
| 2 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.11 UT-SV-CURAUTH-011：uid Claim が存在しない

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 異常系（Claim 欠落） |
| 検証目的・仕様根拠 | 別種の Claim が存在しても uid が見つからない場合、Claim 欠落用の例外を送出する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_AuthenticatedWithoutUid_ThrowsInvalidOperationException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType = "Session" の ClaimsIdentity を設定する。 new Claim("sub", "99") のみ。uid は設定しない。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => { _ = sut.CustomerId; });` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外型 | InvalidOperationException（完全一致） | Assert.Throws<InvalidOperationException>。正常な ID を返さない |
| 2 | 例外メッセージ | 当前请求的用户信息不完整，无法获取客户ID。 | Assert.Equal("当前请求的用户信息不完整，无法获取客户ID。", actual.Message) |
| 3 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.12 UT-SV-CURAUTH-012：非数値 uid

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 異常系（整数変換・境界） |
| 検証目的・仕様根拠 | uid が存在しても Int32 に変換できない場合、Claim 変換不能用の例外を送出する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_NonNumericUid_ThrowsInvalidOperationException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType = "Session" の ClaimsIdentity を設定する。 new Claim("uid", "abc") を1件設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => { _ = sut.CustomerId; });` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外型 | InvalidOperationException（完全一致） | Assert.Throws<InvalidOperationException>。正常な ID を返さない |
| 2 | 例外メッセージ | 当前请求的用户信息不完整，无法获取客户ID。 | Assert.Equal("当前请求的用户信息不完整，无法获取客户ID。", actual.Message) |
| 3 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.13 UT-SV-CURAUTH-013：空文字 uid

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 異常系（整数変換・境界） |
| 検証目的・仕様根拠 | uid が存在しても Int32 に変換できない場合、Claim 変換不能用の例外を送出する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_EmptyUid_ThrowsInvalidOperationException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType = "Session" の ClaimsIdentity を設定する。 new Claim("uid", "") を1件設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => { _ = sut.CustomerId; });` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外型 | InvalidOperationException（完全一致） | Assert.Throws<InvalidOperationException>。正常な ID を返さない |
| 2 | 例外メッセージ | 当前请求的用户信息不完整，无法获取客户ID。 | Assert.Equal("当前请求的用户信息不完整，无法获取客户ID。", actual.Message) |
| 3 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.14 UT-SV-CURAUTH-014：Int32 上限超過

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 異常系（整数変換・境界） |
| 検証目的・仕様根拠 | uid が存在しても Int32 に変換できない場合、Claim 変換不能用の例外を送出する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_AboveInt32MaxValue_ThrowsInvalidOperationException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType = "Session" の ClaimsIdentity を設定する。 new Claim("uid", "2147483648") を1件設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => { _ = sut.CustomerId; });` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外型 | InvalidOperationException（完全一致） | Assert.Throws<InvalidOperationException>。正常な ID を返さない |
| 2 | 例外メッセージ | 当前请求的用户信息不完整，无法获取客户ID。 | Assert.Equal("当前请求的用户信息不完整，无法获取客户ID。", actual.Message) |
| 3 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.15 UT-SV-CURAUTH-015：Int32 下限未満

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 異常系（整数変換・境界） |
| 検証目的・仕様根拠 | uid が存在しても Int32 に変換できない場合、Claim 変換不能用の例外を送出する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_BelowInt32MinValue_ThrowsInvalidOperationException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType = "Session" の ClaimsIdentity を設定する。 new Claim("uid", "-2147483649") を1件設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => { _ = sut.CustomerId; });` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外型 | InvalidOperationException（完全一致） | Assert.Throws<InvalidOperationException>。正常な ID を返さない |
| 2 | 例外メッセージ | 当前请求的用户信息不完整，无法获取客户ID。 | Assert.Equal("当前请求的用户信息不完整，无法获取客户ID。", actual.Message) |
| 3 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.16 UT-SV-CURAUTH-016：Int32 上限

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 正常系（整数変換境界・現行挙動） |
| 検証目的・仕様根拠 | 現行の整数変換契約を確認する。顧客の業務上の有効性を保証しない。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_Int32MaxValue_ReturnsParsedValue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType = "Session" の ClaimsIdentity を設定する。 new Claim("uid", "2147483647") を1件設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = sut.CustomerId;` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | int.MaxValue | Assert.Equal(int.MaxValue, actual) |
| 2 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.17 UT-SV-CURAUTH-017：Int32 下限（負値）

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 正常系（整数変換境界・現行挙動） |
| 検証目的・仕様根拠 | 現行の整数変換契約を確認する。顧客の業務上の有効性を保証しない。 業務仕様として確定するかは7.1で確認する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_Int32MinValue_ReturnsParsedValue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType = "Session" の ClaimsIdentity を設定する。 new Claim("uid", "-2147483648") を1件設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = sut.CustomerId;` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | int.MinValue | Assert.Equal(int.MinValue, actual) |
| 2 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.18 UT-SV-CURAUTH-018：ゼロ

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.CurrentCustomer |
| テスト対象メソッド | `int CustomerId { get; }` |
| テスト観点 | 正常系（整数変換境界・現行挙動） |
| 検証目的・仕様根拠 | 現行の整数変換契約を確認する。顧客の業務上の有効性を保証しない。 業務仕様として確定するかは7.1で確認する。 |
| 対応テストコード | `Common/Authentication/CurrentCustomerTests.cs` / `CurrentCustomerTests` / `CustomerId_ZeroUid_ReturnsParsedValue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 に従い Strict モック及び新規 sut を用意する。 |
| 入力値（HTTP ユーザー状態） | DefaultHttpContext.User に authenticationType = "Session" の ClaimsIdentity を設定する。 new Claim("uid", "0") を1件設定する。 |
| その他 | 対象 Getter 以外を事前参照しない。ケースごとに状態を分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| IHttpContextAccessor | HttpContext Getter | accessor の HttpContext Getter は設定済み DefaultHttpContext を返す。 |

#### Act：実行内容

`var actual = sut.CustomerId;` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | 0 | Assert.Equal(0, actual) |
| 2 | 依存先呼出し | HttpContext Getter 1回のみ | accessor.VerifyGet(x => x.HttpContext, Times.Once); accessor.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠 |
| 本モジュール固有の留意事項 | コンストラクタ、IsAuthenticated、CustomerId の全実行処理を対象とする。null 条件式、認証条件、Claim 欠落と int.TryParse の短絡評価を個別に確認する。新規除外なし |

### 6.1 測定範囲の変更確認（UT 実装前）

変更前の EV-SV-JWT-001（20261230-222103-72ee956c）の原始 XML より、以下の値を確認した。

| 対象 | 測定対象行数 | 分岐数 | 実行済み行数 / 分岐数 |
|---|---:|---:|---|
| コンストラクタ | 4 | 0 | 0 / 0 |
| IsAuthenticated | 1 | 6 | 0 / 0 |
| CustomerId | 10 | 10 | 0 / 0 |
| 合計 | 15 | 16 | 0 / 0 |

ローカル修正後は CustomerId にて一度取得した User を認証判定と Claim 取得に使用する。認証判定のロジックが CustomerId にも含まれるようになったため、変更後の測定対象行数・分岐数は実測で確認する。単純に旧分岐数から重複 null 分岐を差し引いて推定しない。上表は変更前の実測値であり、修正後の実測値を以下に示す。

修正後・UT 実施後（EV-SV-CURAUTH-001 / 20261230-230354-5541c2af）：

| 対象 | 測定対象行数 | 分岐数 | 実行済み行数 / 分岐数 |
|---|---:|---:|---|
| コンストラクタ | 4 | 0 | 4 / 0 |
| IsAuthenticated | 1 | 6 | 1 / 6 |
| CustomerId | 11 | 12 | 11 / 12 |
| 合計 | 16 | 18 | 16 / 18 |

行・分岐カバレッジ共に100%。旧測定範囲15行・16分岐から1行・2分岐増加。カバレッジ報告書 Ver.0.11 の CV-CHG-SV-008 に記録した。

同一ユーザー参照に基づく認証判定・Claim 取得という変更理由及び実測差分をカバレッジ報告書の測定範囲変更履歴に記録した。カバレッジ目標のみを目的とした除外・製品コード変更は行わない。

### 6.2 主な条件分岐とテストケースの対応

| 条件・処理経路 | 確認ケース |
|---|---|
| IsAuthenticated：HttpContext が null / 非 null | 001 / 002～005 |
| IsAuthenticated：User が null / 非 null | 002 / 003～005 |
| IsAuthenticated：Identity が null / 非 null | 003 / 004～005 |
| IsAuthenticated：未認証 / 認証済み | 004 / 005 |
| CustomerId：HttpContext が null / 非 null | 006 / 007～018 |
| CustomerId：User が null / 非 null | 006～007 / 008～018 |
| CustomerId：Identity が null / 非 null | 008 / 009～018 |
| CustomerId：認証条件不成立 / 成立 | 006～009 / 010～018 |
| CustomerId：uid Claim が null / 非 null | 011 / 010、012～018 |
| CustomerId：int.TryParse が false / true | 012～015 / 010、016～018 |
| CustomerId：正常返却時の Int32 境界 | 016～018 |

上表はソースコード上の論理経路であり、Coverlet が計上する IL の分岐数とは区別する。測定後、未実行箇所がある場合は実際の制御経路及び検証の必要性をレビューする。

## 7. 仕様書レビュー及び確定条件

- [x] 対象クラス及び Getter の範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 認証状態と顧客 ID 取得の独立した正常系・異常系・境界値及び分岐が検討されている。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複していない。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 設計基準コミットとローカル修正後の仕様根拠が明確である。
- [x] 単体テスト方針書との整合性が確認されている。
- [x] 同一ユーザー参照、コンテキスト取得回数、例外型・メッセージ及び境界値の方針が適切である。

### 7.1 レビュー時の確認事項

| No. | 確認事項 | 現時点の対応方針 | 状態 |
|---|---|---|---|
| 1 | CustomerId に正整数制約を設ける必要があるか | 017・018 の現行返却契約を確認済み。業務制約の責務・必要性は別途確認し、勝手に制約を追加しない | 現行挙動確認済み・業務制約別途確認 |
| 2 | User null の防御的ケース | Strict Mock による防御的異常状態を確認。002・007 は子 Mock を先に検証する順序へ修正後に合格 | 確認済み |
| 3 | IsAuthenticated の XML コメント | 実装の認証状態判定を検証済み。コメントの記載と実装の差異は確認済み、修正要否は別途検討 | 実装確認済み・コメント別途確認 |
| 4 | 修正後の測定範囲 | 行16/16・分岐18/18、除外設定変更なし。変更履歴 CV-CHG-SV-008 に反映 | 確認済み |

レビュー項目は、未確認の場合は [ ]、確認済みの場合は [x] として管理する。指摘事項への対応及びレビュー了承後にテストコード実装へ移行し、対応確認後に仕様書を確定する。変更時は改訂履歴に反映する。

正式な単体テスト実行は方針書6.5に従う。実際の結果、合否、エビデンス、不具合及び再テスト結果は単体テスト結果報告書に、実測カバレッジ及び測定範囲変更はカバレッジ報告書に記録する。モジュール単位の完了判定は方針書9.1、工程全体は9.2に従う。SessionOption 及び JwtProvider の既存代替検証事項は、本仕様書における認証状態・uid 検証とは別管理を継続する。

### 7.2 確定結果

| 項目 | 内容 |
|---|---|
| 確定日 | 2026/12/30 |
| UT 実施結果 | 18/18 合格（正常系5件・異常系13件、最終失敗0件・未実施0件） |
| 回帰結果 | 全154件合格（最終失敗0件・スキップ0件） |
| 行カバレッジ | 100%（16/16） |
| 分岐カバレッジ | 100%（18/18） |
| UT コード不具合及び再テスト | TEST-SV-CURAUTH-001、RT-SV-CURAUTH-001・RT-SV-CURAUTH-002（002・007、最終合格） |
| エビデンス ID | EV-SV-CURAUTH-001 |
| カバレッジ測定実行 ID | 20261230-230354-5541c2af |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |
| Evidence の Git 登録 | 未確認（ローカル配置・ZIP 内容確認済み） |

UT-SV-CURAUTH-002・007 の初回不合格は、親 Mock の VerifyNoOtherCalls が子 Mock の未検証 User Getter 呼出しまで検査したことによる Moq.MockException。子 Mock の VerifyGet(User, Times.Once) と VerifyNoOtherCalls を先に行い、その後 VerifyAccessor(accessor) を行う順序へ修正することで再テスト両件合格を確認した。検証条件・件数及び製品コードは変更しない。修正後コードの Git 照合はアップロード後に実施する。

負値及びゼロの返却は現行の Int32 変換契約として確認済みであり、業務上有効な顧客 ID の保証ではない。正整数制約の責務及び XML コメントの修正要否は別途確認する。 18件のテストケース及び最終実施結果を確認し、仕様書 Ver.1.0 として確定する。正式実行コミット及び成果物の Git 登録は別途確認する。詳細は単体テスト結果報告書及びカバレッジ報告書 Ver.0.11 を参照する。