# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（GetCustomerAccountsResultDto） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | GetCustomerAccountsResultDto |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/01 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 44a08a3cad000f48c7ada15b844ac64d84f46bb3 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/01 | 初版作成（DTOs 第8回（集合データ取得）、テスト設計案） |
| Ver.1.0 | 2027/01/01 | UT 実施結果確認（5/5件合格、行 15/15・100%、分岐 N/A）、確定 |

## 1. 目的

管理者による顧客口座一覧の照会結果を表す DTO の公開ファクトリメソッドが、共通の成功・失敗契約に従い、指定値及び入力リストの参照を保持する新規オブジェクトを生成することを確認する。

本書は単体テスト方針書 Ver.0.5 に従って作成する。失敗結果 DTO の生成自体は正常系として扱い、業務上の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.DTOs.GetCustomerAccountsResultDto` | `SuccessDto(int, List<AccountDto>)` | 複数件の取得成功 | UT-SV-DTOGETCUSTOMERACCOUNTS-001 |
| 2 | `ServerProject.DTOs.GetCustomerAccountsResultDto` | `SuccessDto(int, List<AccountDto>)` | 0件の取得成功 | UT-SV-DTOGETCUSTOMERACCOUNTS-002 |
| 3 | `ServerProject.DTOs.GetCustomerAccountsResultDto` | `Failure(int, string)` | CustomerNotFound による失敗結果生成 | UT-SV-DTOGETCUSTOMERACCOUNTS-003 |
| 4 | `ServerProject.DTOs.GetCustomerAccountsResultDto` | `Failure(int, string)` | UnableToOperateDb による失敗結果生成 | UT-SV-DTOGETCUSTOMERACCOUNTS-004 |
| 5 | `ServerProject.DTOs.GetCustomerAccountsResultDto` | `SuccessDto / Failure` | 複数回呼出し結果の独立性 | UT-SV-DTOGETCUSTOMERACCOUNTS-005 |

対象ソース：`ServerProject/DTOs/GetCustomerAccountsResultDto.cs`。設計基準コミット上の実装、クラスの責務及び方針書 8.3.3 を仕様根拠とする。

参照箇所（設計基準コミット）：`ServerProject/Services/AccountAdminService.cs` の 642～644、693～695、702～704 行、`ServerProject/DTOs/AccountDto.cs`、`ShareProject/ShareProject/Common/Enums/ErrorCode/CustomerErrorCode.cs`、`ShareProject/ShareProject/Common/Enums/ErrorCode/AccountErrorCode.cs`。エラーコードとメッセージは利用側の実際の呼出しに合わせる。

成功時は `Accounts` に入力の `List<AccountDto>` をそのまま設定する（複製しない）。件数0の入力でも成功結果を返す。失敗時は新規 DTO の初期化子により非nullの空リストを保持する。成功結果のリスト参照は入力と同一であり、異なる入力リストを与えた場合は互いに独立する。入力側のリストを複製して変更から隔離する契約ではない。 成功時の CustomerId は指定値、失敗時は 0 であり、取得成功を意味しない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Success、Code、Message、CustomerId、Accounts の自動実装アクセサ | 単純な読み書きで独自処理なし。既存のプロパティ単位除外を維持する。 | 8.3.1、8.3.3 | ファクトリ実行後の公開 Getter で値及び既定値を確認する。結果生成処理及びリストの意味のある初期値は対象内。 |
| 2 | DtoBase の全状態遷移 | 基底クラスの責務として別途検証済み。 | 8.3.3 | 第1回 DtoBase UT（6/6件合格）。本書では各ファクトリからの状態設定結果を確認する。 |
| 3 | AccountDto の独立した単体テスト | 自動実装プロパティと単純な初期値のみのデータ保持専用クラス。既存のクラス単位除外を維持する。 | 8.3.3 | 本書では引渡し後の要素参照・値を確認する。独立したアクセサ試験は追加しない。 |
| 4 | 照会対象の存在・権限・状態の判定、検索条件・抽出・件数制限・ソート・データマッピング、エラー選択 | 本 DTO は引渡し値を保持し、独自の業務判定・並べ替えを行わない。 | 2.1、6.3、8.3.3 | AccountAdminService 及び Repository の UT で確認する。 |
| 5 | DB マッピング、HTTP/JSON、通信 | ファクトリの責務外。 | 3、8.3.4 | Service、Repository、Controller の UT と結合テストで確認する。 |
| 6 | Enum 定義・未定義値そのもの | 定義は独立 UT 対象外。 | 8.3.9 | 指定された定義済み列挙値の保持を確認する。 |
| 7 | Failure の0コード、非null契約への null、要素の null、無効ID、入力リストの同時変更 | DTO に独自検証及び同期処理がないため契約外入力や防御的コピーを正常仕様として固定しない。 | 7、8.3.3 | 利用側の入力検証・データ契約及び必要な排他処理を別途確認する。 |

本クラスに独自条件分岐はない。空集合の成功・失敗は共通状態（Success、Code、Message）で区別する。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | DTOs/GetCustomerAccountsResultDtoTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.DTOs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 第5章参照。固定の合成データのみ（ID、列挙値、UTC日時、金額、マスク済みカード番号等の対象項目）。 |
| 共通依存先・分離方法 | 実クラスの静的ファクトリを使用する。外部依存なし、モック不要。 |
| その他の実行条件 | DB・HTTP・時計・カルチャ・テスト実行順序に依存しない。 |

各ケースは独立した [Fact] として実装済みである。正式実行及びバージョン管理は方針書 6.5 に従い、UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-DTOGETCUSTOMERACCOUNTS-001 | GetCustomerAccountsResultDto | `SuccessDto(int, List<AccountDto>)` | 正常系（結果生成・値の保持） | 複数件の取得成功 | SuccessDto_MultipleItems_ReturnsSameListInOrder |
| UT-SV-DTOGETCUSTOMERACCOUNTS-002 | GetCustomerAccountsResultDto | `SuccessDto(int, List<AccountDto>)` | 正常系（境界値・結果生成） | 0件の取得成功 | SuccessDto_EmptyList_ReturnsSuccessState |
| UT-SV-DTOGETCUSTOMERACCOUNTS-003 | GetCustomerAccountsResultDto | `Failure(int, string)` | 正常系（失敗結果生成） | CustomerNotFound による失敗結果生成 | Failure_CustomerNotFound_ReturnsFailureState |
| UT-SV-DTOGETCUSTOMERACCOUNTS-004 | GetCustomerAccountsResultDto | `Failure(int, string)` | 正常系（失敗結果生成） | UnableToOperateDb による失敗結果生成 | Failure_UnableToOperateDb_ReturnsFailureState |
| UT-SV-DTOGETCUSTOMERACCOUNTS-005 | GetCustomerAccountsResultDto | `SuccessDto / Failure` | 正常系（インスタンス独立性） | 複数回呼出し結果の独立性 | Factories_MultipleCalls_ReturnIndependentResults |

合計：5件（5件合格、失敗・スキップ0件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、DTOGETCUSTOMERACCOUNTS を GetCustomerAccountsResultDto のモジュール略称とする。
- テストケース ID と個別 [Fact] を1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DTOGETCUSTOMERACCOUNTS-001：複数件の取得成功

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.GetCustomerAccountsResultDto` |
| テスト対象メソッド | `SuccessDto(int, List<AccountDto>)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 成功状態、入力コレクションそのものの参照、2件の要素参照と順序、各要素の全項目を確認する。コレクションの複製・再構築・順序変更を検出する。 |
| 対応テストコード | `DTOs/GetCustomerAccountsResultDtoTests.cs` / `GetCustomerAccountsResultDtoTests` / `SuccessDto_MultipleItems_ReturnsSameListInOrder` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。各リストはケース内で新規に生成する。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var itemA = new AccountDto
{
    AccountId = 4000000001L,
    AccountType = AccountType.Savings,
    Balance = 125000m,
    Currency = CurrencyCode.JPY,
    Status = AccountStatus.Active,
    OpenDate = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc),
    CloseDate = null,
    UpdateDate = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc)
};

var itemB = new AccountDto
{
    AccountId = 4000000002L,
    AccountType = AccountType.ForeignCurrency,
    Balance = 0m,
    Currency = CurrencyCode.USD,
    Status = AccountStatus.Closed,
    OpenDate = new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc),
    CloseDate = new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc),
    UpdateDate = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc)
};

var items = new List<AccountDto> { itemA, itemB };
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = GetCustomerAccountsResultDto.SuccessDto(101, items);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `GetCustomerAccountsResultDto` | `Assert.IsType<GetCustomerAccountsResultDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.CustomerId` | `101` | `Assert.Equal(101, dto.CustomerId)` |
| 6 | `dto.Accounts` | `items と同一参照` | `Assert.Same(items, dto.Accounts)` |
| 7 | `dto.Accounts` | `2件・itemA → itemB の順序` | `Assert.Collection(dto.Accounts, element => Assert.Same(itemA, element), element => Assert.Same(itemB, element))` |
| 8 | `dto.Accounts[0].AccountId` | `4000000001L` | `Assert.Equal(4000000001L, dto.Accounts[0].AccountId)` |
| 9 | `dto.Accounts[0].AccountType` | `AccountType.Savings` | `Assert.Equal(AccountType.Savings, dto.Accounts[0].AccountType)` |
| 10 | `dto.Accounts[0].Balance` | `125000m` | `Assert.Equal(125000m, dto.Accounts[0].Balance)` |
| 11 | `dto.Accounts[0].Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, dto.Accounts[0].Currency)` |
| 12 | `dto.Accounts[0].Status` | `AccountStatus.Active` | `Assert.Equal(AccountStatus.Active, dto.Accounts[0].Status)` |
| 13 | `dto.Accounts[0].OpenDate` | `new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc)` | `Assert.Equal(new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc), dto.Accounts[0].OpenDate)` |
| 14 | `dto.Accounts[0].OpenDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.Accounts[0].OpenDate.Kind)` |
| 15 | `dto.Accounts[0].CloseDate` | `null` | `Assert.Null(dto.Accounts[0].CloseDate)` |
| 16 | `dto.Accounts[0].UpdateDate` | `new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc)` | `Assert.Equal(new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc), dto.Accounts[0].UpdateDate)` |
| 17 | `dto.Accounts[0].UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.Accounts[0].UpdateDate.Kind)` |
| 18 | `dto.Accounts[1].AccountId` | `4000000002L` | `Assert.Equal(4000000002L, dto.Accounts[1].AccountId)` |
| 19 | `dto.Accounts[1].AccountType` | `AccountType.ForeignCurrency` | `Assert.Equal(AccountType.ForeignCurrency, dto.Accounts[1].AccountType)` |
| 20 | `dto.Accounts[1].Balance` | `0m` | `Assert.Equal(0m, dto.Accounts[1].Balance)` |
| 21 | `dto.Accounts[1].Currency` | `CurrencyCode.USD` | `Assert.Equal(CurrencyCode.USD, dto.Accounts[1].Currency)` |
| 22 | `dto.Accounts[1].Status` | `AccountStatus.Closed` | `Assert.Equal(AccountStatus.Closed, dto.Accounts[1].Status)` |
| 23 | `dto.Accounts[1].OpenDate` | `new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc)` | `Assert.Equal(new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc), dto.Accounts[1].OpenDate)` |
| 24 | `dto.Accounts[1].OpenDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.Accounts[1].OpenDate.Kind)` |
| 25 | `dto.Accounts[1].CloseDate.HasValue` | `true` | `Assert.True(dto.Accounts[1].CloseDate.HasValue)` |
| 26 | `dto.Accounts[1].CloseDate` | `new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc)` | `Assert.Equal<DateTime?>(new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc), dto.Accounts[1].CloseDate)` |
| 27 | `dto.Accounts[1].CloseDate.GetValueOrDefault().Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.Accounts[1].CloseDate.GetValueOrDefault().Kind)` |
| 28 | `dto.Accounts[1].UpdateDate` | `new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc)` | `Assert.Equal(new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc), dto.Accounts[1].UpdateDate)` |
| 29 | `dto.Accounts[1].UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.Accounts[1].UpdateDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-DTOGETCUSTOMERACCOUNTS-002：0件の取得成功

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.GetCustomerAccountsResultDto` |
| テスト対象メソッド | `SuccessDto(int, List<AccountDto>)` |
| テスト観点 | 正常系（境界値・結果生成） |
| 検証目的・仕様根拠 | 検索結果0件は成功である。空リストの参照と非null・0件を確認し、エラー状態と区別する。 |
| 対応テストコード | `DTOs/GetCustomerAccountsResultDtoTests.cs` / `GetCustomerAccountsResultDtoTests` / `SuccessDto_EmptyList_ReturnsSuccessState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。各リストはケース内で新規に生成する。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var items = new List<AccountDto>();
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = GetCustomerAccountsResultDto.SuccessDto(101, items);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `GetCustomerAccountsResultDto` | `Assert.IsType<GetCustomerAccountsResultDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.CustomerId` | `101` | `Assert.Equal(101, dto.CustomerId)` |
| 6 | `dto.Accounts` | `items と同一参照` | `Assert.Same(items, dto.Accounts)` |
| 7 | `dto.Accounts` | `null ではない` | `Assert.NotNull(dto.Accounts)` |
| 8 | `dto.Accounts` | `0件` | `Assert.Empty(dto.Accounts)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-DTOGETCUSTOMERACCOUNTS-003：CustomerNotFound による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.GetCustomerAccountsResultDto` |
| テスト対象メソッド | `Failure(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 利用側で使用される業務エラーのコードとメッセージを保持し、失敗状態と非nullの空リスト及び既定のIDを生成することを確認する。 |
| 対応テストコード | `DTOs/GetCustomerAccountsResultDtoTests.cs` / `GetCustomerAccountsResultDtoTests` / `Failure_CustomerNotFound_ReturnsFailureState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。各リストはケース内で新規に生成する。 |
| 入力値 | Act のエラーコードとメッセージ。 |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = GetCustomerAccountsResultDto.Failure((int)CustomerErrorCode.CustomerNotFound, "The customer does not exist.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `GetCustomerAccountsResultDto` | `Assert.IsType<GetCustomerAccountsResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `1001` | `Assert.Equal(1001, dto.Code)` |
| 4 | `dto.Message` | `"The customer does not exist."` | `Assert.Equal("The customer does not exist.", dto.Message)` |
| 5 | `dto.CustomerId` | `0` | `Assert.Equal(0, dto.CustomerId)` |
| 6 | `dto.Accounts` | `null ではない` | `Assert.NotNull(dto.Accounts)` |
| 7 | `dto.Accounts` | `0件` | `Assert.Empty(dto.Accounts)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-DTOGETCUSTOMERACCOUNTS-004：UnableToOperateDb による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.GetCustomerAccountsResultDto` |
| テスト対象メソッド | `Failure(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 利用側で使用されるDBエラーのコードとメッセージを保持し、失敗状態と非nullの空リスト及び既定のIDを生成することを確認する。 |
| 対応テストコード | `DTOs/GetCustomerAccountsResultDtoTests.cs` / `GetCustomerAccountsResultDtoTests` / `Failure_UnableToOperateDb_ReturnsFailureState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。各リストはケース内で新規に生成する。 |
| 入力値 | Act のエラーコードとメッセージ。 |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = GetCustomerAccountsResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `GetCustomerAccountsResultDto` | `Assert.IsType<GetCustomerAccountsResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `2999` | `Assert.Equal(2999, dto.Code)` |
| 4 | `dto.Message` | `"A database error occurred during the operation."` | `Assert.Equal("A database error occurred during the operation.", dto.Message)` |
| 5 | `dto.CustomerId` | `0` | `Assert.Equal(0, dto.CustomerId)` |
| 6 | `dto.Accounts` | `null ではない` | `Assert.NotNull(dto.Accounts)` |
| 7 | `dto.Accounts` | `0件` | `Assert.Empty(dto.Accounts)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.5 UT-SV-DTOGETCUSTOMERACCOUNTS-005：複数回呼出し結果の独立性

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.GetCustomerAccountsResultDto` |
| テスト対象メソッド | `SuccessDto / Failure` |
| テスト観点 | 正常系（インスタンス独立性） |
| 検証目的・仕様根拠 | 成功・失敗を交互に生成し、4つの結果及び4つのリストが相互に異なる参照であることを確認する。成功時は各入力リスト・要素の同一参照、全項目と成功状態、失敗時は別々の空リストと各エラー状態を確認する。先行結果の上書きや失敗時の共有リストを検出する。 |
| 対応テストコード | `DTOs/GetCustomerAccountsResultDtoTests.cs` / `GetCustomerAccountsResultDtoTests` / `Factories_MultipleCalls_ReturnIndependentResults` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。各リストはケース内で新規に生成する。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var itemA = new AccountDto
{
    AccountId = 4000000001L,
    AccountType = AccountType.Savings,
    Balance = 125000m,
    Currency = CurrencyCode.JPY,
    Status = AccountStatus.Active,
    OpenDate = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc),
    CloseDate = null,
    UpdateDate = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc)
};

var itemB = new AccountDto
{
    AccountId = 4000000002L,
    AccountType = AccountType.ForeignCurrency,
    Balance = 0m,
    Currency = CurrencyCode.USD,
    Status = AccountStatus.Closed,
    OpenDate = new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc),
    CloseDate = new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc),
    UpdateDate = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc)
};

var itemsA = new List<AccountDto> { itemA };
var itemsB = new List<AccountDto> { itemB };
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var s1 = GetCustomerAccountsResultDto.SuccessDto(101, itemsA);
var f1 = GetCustomerAccountsResultDto.Failure((int)CustomerErrorCode.CustomerNotFound, "The customer does not exist.");
var s2 = GetCustomerAccountsResultDto.SuccessDto(202, itemsB);
var f2 = GetCustomerAccountsResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `s1 / f1` | `異なる参照` | `Assert.NotSame(s1, f1)` |
| 2 | `s1 / s2` | `異なる参照` | `Assert.NotSame(s1, s2)` |
| 3 | `s1 / f2` | `異なる参照` | `Assert.NotSame(s1, f2)` |
| 4 | `f1 / s2` | `異なる参照` | `Assert.NotSame(f1, s2)` |
| 5 | `f1 / f2` | `異なる参照` | `Assert.NotSame(f1, f2)` |
| 6 | `s2 / f2` | `異なる参照` | `Assert.NotSame(s2, f2)` |
| 7 | `s1.Accounts / f1.Accounts` | `異なる参照` | `Assert.NotSame(s1.Accounts, f1.Accounts)` |
| 8 | `s1.Accounts / s2.Accounts` | `異なる参照` | `Assert.NotSame(s1.Accounts, s2.Accounts)` |
| 9 | `s1.Accounts / f2.Accounts` | `異なる参照` | `Assert.NotSame(s1.Accounts, f2.Accounts)` |
| 10 | `f1.Accounts / s2.Accounts` | `異なる参照` | `Assert.NotSame(f1.Accounts, s2.Accounts)` |
| 11 | `f1.Accounts / f2.Accounts` | `異なる参照` | `Assert.NotSame(f1.Accounts, f2.Accounts)` |
| 12 | `s2.Accounts / f2.Accounts` | `異なる参照` | `Assert.NotSame(s2.Accounts, f2.Accounts)` |
| 13 | `s1 の戻り値型` | `GetCustomerAccountsResultDto` | `Assert.IsType<GetCustomerAccountsResultDto>(s1)` |
| 14 | `s1.Success` | `true` | `Assert.True(s1.Success)` |
| 15 | `s1.Code` | `0` | `Assert.Equal(0, s1.Code)` |
| 16 | `s1.Message` | `null` | `Assert.Null(s1.Message)` |
| 17 | `s1.CustomerId` | `101` | `Assert.Equal(101, s1.CustomerId)` |
| 18 | `s1.Accounts` | `itemsA と同一参照` | `Assert.Same(itemsA, s1.Accounts)` |
| 19 | `s1.Accounts` | `1件・itemA と同一参照` | `Assert.Same(itemA, Assert.Single(s1.Accounts))` |
| 20 | `s1.Accounts[0].AccountId` | `4000000001L` | `Assert.Equal(4000000001L, s1.Accounts[0].AccountId)` |
| 21 | `s1.Accounts[0].AccountType` | `AccountType.Savings` | `Assert.Equal(AccountType.Savings, s1.Accounts[0].AccountType)` |
| 22 | `s1.Accounts[0].Balance` | `125000m` | `Assert.Equal(125000m, s1.Accounts[0].Balance)` |
| 23 | `s1.Accounts[0].Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, s1.Accounts[0].Currency)` |
| 24 | `s1.Accounts[0].Status` | `AccountStatus.Active` | `Assert.Equal(AccountStatus.Active, s1.Accounts[0].Status)` |
| 25 | `s1.Accounts[0].OpenDate` | `new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc)` | `Assert.Equal(new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc), s1.Accounts[0].OpenDate)` |
| 26 | `s1.Accounts[0].OpenDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.Accounts[0].OpenDate.Kind)` |
| 27 | `s1.Accounts[0].CloseDate` | `null` | `Assert.Null(s1.Accounts[0].CloseDate)` |
| 28 | `s1.Accounts[0].UpdateDate` | `new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc)` | `Assert.Equal(new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc), s1.Accounts[0].UpdateDate)` |
| 29 | `s1.Accounts[0].UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.Accounts[0].UpdateDate.Kind)` |
| 30 | `f1 の戻り値型` | `GetCustomerAccountsResultDto` | `Assert.IsType<GetCustomerAccountsResultDto>(f1)` |
| 31 | `f1.Success` | `false` | `Assert.False(f1.Success)` |
| 32 | `f1.Code` | `1001` | `Assert.Equal(1001, f1.Code)` |
| 33 | `f1.Message` | `"The customer does not exist."` | `Assert.Equal("The customer does not exist.", f1.Message)` |
| 34 | `f1.CustomerId` | `0` | `Assert.Equal(0, f1.CustomerId)` |
| 35 | `f1.Accounts` | `null ではない` | `Assert.NotNull(f1.Accounts)` |
| 36 | `f1.Accounts` | `0件` | `Assert.Empty(f1.Accounts)` |
| 37 | `s2 の戻り値型` | `GetCustomerAccountsResultDto` | `Assert.IsType<GetCustomerAccountsResultDto>(s2)` |
| 38 | `s2.Success` | `true` | `Assert.True(s2.Success)` |
| 39 | `s2.Code` | `0` | `Assert.Equal(0, s2.Code)` |
| 40 | `s2.Message` | `null` | `Assert.Null(s2.Message)` |
| 41 | `s2.CustomerId` | `202` | `Assert.Equal(202, s2.CustomerId)` |
| 42 | `s2.Accounts` | `itemsB と同一参照` | `Assert.Same(itemsB, s2.Accounts)` |
| 43 | `s2.Accounts` | `1件・itemB と同一参照` | `Assert.Same(itemB, Assert.Single(s2.Accounts))` |
| 44 | `s2.Accounts[0].AccountId` | `4000000002L` | `Assert.Equal(4000000002L, s2.Accounts[0].AccountId)` |
| 45 | `s2.Accounts[0].AccountType` | `AccountType.ForeignCurrency` | `Assert.Equal(AccountType.ForeignCurrency, s2.Accounts[0].AccountType)` |
| 46 | `s2.Accounts[0].Balance` | `0m` | `Assert.Equal(0m, s2.Accounts[0].Balance)` |
| 47 | `s2.Accounts[0].Currency` | `CurrencyCode.USD` | `Assert.Equal(CurrencyCode.USD, s2.Accounts[0].Currency)` |
| 48 | `s2.Accounts[0].Status` | `AccountStatus.Closed` | `Assert.Equal(AccountStatus.Closed, s2.Accounts[0].Status)` |
| 49 | `s2.Accounts[0].OpenDate` | `new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc)` | `Assert.Equal(new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc), s2.Accounts[0].OpenDate)` |
| 50 | `s2.Accounts[0].OpenDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s2.Accounts[0].OpenDate.Kind)` |
| 51 | `s2.Accounts[0].CloseDate.HasValue` | `true` | `Assert.True(s2.Accounts[0].CloseDate.HasValue)` |
| 52 | `s2.Accounts[0].CloseDate` | `new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc)` | `Assert.Equal<DateTime?>(new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc), s2.Accounts[0].CloseDate)` |
| 53 | `s2.Accounts[0].CloseDate.GetValueOrDefault().Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s2.Accounts[0].CloseDate.GetValueOrDefault().Kind)` |
| 54 | `s2.Accounts[0].UpdateDate` | `new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc)` | `Assert.Equal(new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc), s2.Accounts[0].UpdateDate)` |
| 55 | `s2.Accounts[0].UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s2.Accounts[0].UpdateDate.Kind)` |
| 56 | `f2 の戻り値型` | `GetCustomerAccountsResultDto` | `Assert.IsType<GetCustomerAccountsResultDto>(f2)` |
| 57 | `f2.Success` | `false` | `Assert.False(f2.Success)` |
| 58 | `f2.Code` | `2999` | `Assert.Equal(2999, f2.Code)` |
| 59 | `f2.Message` | `"A database error occurred during the operation."` | `Assert.Equal("A database error occurred during the operation.", f2.Message)` |
| 60 | `f2.CustomerId` | `0` | `Assert.Equal(0, f2.CustomerId)` |
| 61 | `f2.Accounts` | `null ではない` | `Assert.NotNull(f2.Accounts)` |
| 62 | `f2.Accounts` | `0件` | `Assert.Empty(f2.Accounts)` |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（分岐対象なし） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 公開ファクトリの生成処理及びリスト初期化を対象とする。既存の除外設定を変更しない。 |

2027/01/01 の第8回完了時のカバレッジ画面及び提供された Evidence 内の ServerProject.Tests.xml（Cobertura 形式）により、以下の実測値を確認した。

| 測定項目 | 目標値 | 実測値 | 達成判定 |
|---|---|---|---|
| 行カバレッジ | 15/15（100%） | 15/15（100%） | 達成 |
| 分岐カバレッジ | 0/0（N/A） | 0/0（N/A） | 対象外 |

個別除外・代替検証は従前の方針を維持する。カバレッジ値のみを目的とした製品コード変更は行わない。正式測定の Evidence とカバレッジ報告書の一括照合・記録は別途実施する。

## 7. 仕様書レビュー及び確定条件

- [x] 対象クラス及びメソッドの範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 必要な正常系・異常系・境界値及び分岐等が検討されている。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複していない。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 設計基準コミット及び仕様根拠が明確である。
- [x] 単体テスト方針書 Ver.0.5 との整合性が確認されている。
- [x] 仕様書レビュー了承、UT コード実装、クラス単位の全ケース合格及び行カバレッジ目標達成を確認した。

設計レビュー了承及び実施結果の確認により、本仕様書をクラス単位で Ver.1.0（確定）とした。DTOs 全体の段階的品質評価及び正式 Evidence の確認は今回の確定範囲に含めない。

### 7.1 確定結果

| 項目 | 内容 |
|---|---|
| 確定日 | 2027/01/01 |
| UT 実施結果 | 5/5件合格（失敗0件、スキップ0件） |
| 回帰結果 | 全体571/571件合格（失敗0件、スキップ0件）、DTOs 182/182件合格 |
| 行カバレッジ | 15/15（100%、未カバー0行） |
| 分岐カバレッジ | 0/0（N/A、対象分岐なし） |
| 対応 UT コード | `ServerProject.Tests/DTOs/GetCustomerAccountsResultDtoTests.cs`（実装済み） |
| 確認根拠 | 提供されたテストエクスプローラー及びカバレッジ画面、Evidence 内の ServerProject.Tests.xml（対象クラスの行・分岐） |
| 正式 Evidence | `docs/testing/evidence/ServerProject/DTOs/20270101-230824-418534e6.zip`（提供済み、正式報告書への反映及び全体照合は別途実施予定） |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

全体のテスト実行時間は画面表示上3.3秒、DTOs の累計行カバレッジは612/612（100%、未カバー0行）、対象分岐は0件である。個別アサーションの実測値は画面上で個別表示されていないため、クラス単位の全ケース合格に基づき判定した。

実際のテスト結果及び Evidence は単体テスト結果報告書、実測カバレッジはカバレッジ報告書に別途一括反映する。DTOs 第8回（集合データ取得）は実施上の分割単位であり、正式な段階的品質評価は DTOs ディレクトリ全体に対し方針書 9.1 に従い実施する。利用側 UT・結合テストによる代替検証は継続管理する。