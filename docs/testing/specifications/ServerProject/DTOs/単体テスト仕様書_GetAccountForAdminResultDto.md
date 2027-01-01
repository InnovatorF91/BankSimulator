# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（GetAccountForAdminResultDto） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | GetAccountForAdminResultDto |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/01 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 44a08a3cad000f48c7ada15b844ac64d84f46bb3 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/01 | 初版作成（DTOs 第7回（単件データ取得）、テスト設計案） |
| Ver.1.0 | 2027/01/01 | UT 実施結果確認（5/5件合格、行 21/21・100%、分岐 N/A）、確定 |

## 1. 目的

管理者による単一口座照会結果を表す DTO の公開ファクトリメソッドが、共通の成功・失敗契約に従い、指定値を保持する新規オブジェクトを生成することを確認する。

本書は単体テスト方針書 Ver.0.5 に従って作成する。失敗結果 DTO の生成自体は正常系として扱い、業務上の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.DTOs.GetAccountForAdminResultDto` | `SuccessDto(long, int, AccountType, decimal, CurrencyCode, AccountStatus, DateTime, DateTime?, DateTime)` | 未解約口座の取得（CloseDate = null） | UT-SV-DTOGETACCOUNTFORADMIN-001 |
| 2 | `ServerProject.DTOs.GetAccountForAdminResultDto` | `SuccessDto(long, int, AccountType, decimal, CurrencyCode, AccountStatus, DateTime, DateTime?, DateTime)` | 解約済み口座の取得（CloseDate あり） | UT-SV-DTOGETACCOUNTFORADMIN-002 |
| 3 | `ServerProject.DTOs.GetAccountForAdminResultDto` | `Failure(int, string)` | AccountNotFound による失敗結果生成 | UT-SV-DTOGETACCOUNTFORADMIN-003 |
| 4 | `ServerProject.DTOs.GetAccountForAdminResultDto` | `Failure(int, string)` | UnableToOperateDb による失敗結果生成 | UT-SV-DTOGETACCOUNTFORADMIN-004 |
| 5 | `ServerProject.DTOs.GetAccountForAdminResultDto` | `SuccessDto / Failure` | 複数回呼出し結果の独立性 | UT-SV-DTOGETACCOUNTFORADMIN-005 |

対象ソース：`ServerProject/DTOs/GetAccountForAdminResultDto.cs`。設計基準コミット上の実装、クラスの責務及び方針書 8.3.3 を仕様根拠とする。

参照箇所（設計基準コミット）：`ServerProject/Services/AccountAdminService.cs` の 384～386、398～408、414～416 行、`ShareProject/ShareProject/Common/Enums/ErrorCode/AccountErrorCode.cs`。列挙値は同 Enums 配下の実定義に従う。エラーコードとメッセージは利用側の実際の呼出しに合わせる。

CloseDate は DateTime? 型であり、null と値ありの両方を検証する。Status と CloseDate の業務上の整合性は利用側の責務とし、本 DTO は引渡し値を保持する。成功ケースでは未解約状態と解約済み状態を模した合成データを用いる。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Success、Code、Message、AccountId、CustomerId、AccountType、Balance、Currency、Status、OpenDate、CloseDate、UpdateDate の自動実装アクセサ | 単純な読み書きで独自処理なし。既存のプロパティ単位除外を維持する。 | 8.3.1、8.3.3 | ファクトリ実行後の公開 Getter で値及び既定値を確認する。結果生成処理は対象内。 |
| 2 | DtoBase の全状態遷移 | 基底クラスの責務として別途検証済み。 | 8.3.3 | 第1回 DtoBase UT（6/6件合格）。本書では各ファクトリからの状態設定結果を確認する。 |
| 3 | 照会対象の存在・権限・口座状態の判定、データ取得・マッピング、エラー選択 | DTO は引渡し値を保持し独自の業務判定を行わない。 | 2.1、6.3、8.3.3 | AccountAdminService の UT で確認する。 |
| 4 | DB マッピング、HTTP/JSON、通信 | ファクトリの責務外。 | 3、8.3.4 | Service、Repository、Controller の UT と結合テストで確認する。失敗時は既定値を有効な取得結果として返却しないことも利用側で確認する。 |
| 5 | Enum 定義・未定義値そのもの | 定義は独立 UT 対象外。 | 8.3.9 | 既定の列挙値と指定値の引渡しを確認する。 |
| 6 | Failure の0コード、非null契約への null、不正 ID 等 | DTO に独自検証がないため契約外入力を正常仕様として固定しない。 | 7、8.3.3 | 利用側の入力検証を別途確認する。 |

本クラスに独自条件分岐はない。失敗時の ID・金額は 0、Status は (AccountStatus)0（未定義値）、Currency は CurrencyCode.JPY（0）、非 nullable の日時は DateTime.MinValue（Kind = Unspecified）であり、有効な口座情報を意味しない。 AccountType は (AccountType)0（未定義値）、CloseDate は null。 成功時の日時は値と Kind を確認する。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | DTOs/GetAccountForAdminResultDtoTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.DTOs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 第5章参照。固定の合成データのみ（ID、列挙値、UTC 日時、decimal 金額）。 |
| 共通依存先・分離方法 | 実クラスの静的ファクトリを使用する。外部依存なし、モック不要。 |
| その他の実行条件 | DB・HTTP・時計・カルチャ・テスト実行順序に依存しない。 |

各ケースは独立した [Fact] として実装済みである。正式実行及びバージョン管理は方針書 6.5 に従い、UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-DTOGETACCOUNTFORADMIN-001 | GetAccountForAdminResultDto | `SuccessDto(long, int, AccountType, decimal, CurrencyCode, AccountStatus, DateTime, DateTime?, DateTime)` | 正常系（結果生成・値の保持） | 未解約口座の取得（CloseDate = null） | SuccessDto_OpenAccount_ReturnsSuccessState |
| UT-SV-DTOGETACCOUNTFORADMIN-002 | GetAccountForAdminResultDto | `SuccessDto(long, int, AccountType, decimal, CurrencyCode, AccountStatus, DateTime, DateTime?, DateTime)` | 正常系（結果生成・値の保持） | 解約済み口座の取得（CloseDate あり） | SuccessDto_ClosedAccount_ReturnsSuccessState |
| UT-SV-DTOGETACCOUNTFORADMIN-003 | GetAccountForAdminResultDto | `Failure(int, string)` | 正常系（失敗結果生成） | AccountNotFound による失敗結果生成 | Failure_AccountNotFound_ReturnsFailureState |
| UT-SV-DTOGETACCOUNTFORADMIN-004 | GetAccountForAdminResultDto | `Failure(int, string)` | 正常系（失敗結果生成） | UnableToOperateDb による失敗結果生成 | Failure_UnableToOperateDb_ReturnsFailureState |
| UT-SV-DTOGETACCOUNTFORADMIN-005 | GetAccountForAdminResultDto | `SuccessDto / Failure` | 正常系（インスタンス独立性） | 複数回呼出し結果の独立性 | Factories_MultipleCalls_ReturnIndependentResults |

合計：5件（5件合格、失敗・スキップ0件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、DTOGETACCOUNTFORADMIN を GetAccountForAdminResultDto のモジュール略称とする。
- テストケース ID と個別 [Fact] を1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DTOGETACCOUNTFORADMIN-001：未解約口座の取得（CloseDate = null）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.GetAccountForAdminResultDto` |
| テスト対象メソッド | `SuccessDto(long, int, AccountType, decimal, CurrencyCode, AccountStatus, DateTime, DateTime?, DateTime)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 全業務項目と共通成功状態を保持する。 CloseDate が null であることを確認する。 |
| 対応テストコード | `DTOs/GetAccountForAdminResultDtoTests.cs` / `GetAccountForAdminResultDtoTests` / `SuccessDto_OpenAccount_ReturnsSuccessState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var openDateA = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc);
var updateDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = GetAccountForAdminResultDto.SuccessDto(
    4000000001L,
    101,
    AccountType.Savings,
    125000m,
    CurrencyCode.JPY,
    AccountStatus.Active,
    openDateA,
    null,
    updateDateA);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `GetAccountForAdminResultDto` | `Assert.IsType<GetAccountForAdminResultDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.AccountId` | `4000000001L` | `Assert.Equal(4000000001L, dto.AccountId)` |
| 6 | `dto.CustomerId` | `101` | `Assert.Equal(101, dto.CustomerId)` |
| 7 | `dto.AccountType` | `AccountType.Savings` | `Assert.Equal(AccountType.Savings, dto.AccountType)` |
| 8 | `dto.Balance` | `125000m` | `Assert.Equal(125000m, dto.Balance)` |
| 9 | `dto.Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, dto.Currency)` |
| 10 | `dto.Status` | `AccountStatus.Active` | `Assert.Equal(AccountStatus.Active, dto.Status)` |
| 11 | `dto.OpenDate` | `openDateA` | `Assert.Equal(openDateA, dto.OpenDate)` |
| 12 | `dto.OpenDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.OpenDate.Kind)` |
| 13 | `dto.CloseDate` | `null` | `Assert.Null(dto.CloseDate)` |
| 14 | `dto.UpdateDate` | `updateDateA` | `Assert.Equal(updateDateA, dto.UpdateDate)` |
| 15 | `dto.UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.UpdateDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-DTOGETACCOUNTFORADMIN-002：解約済み口座の取得（CloseDate あり）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.GetAccountForAdminResultDto` |
| テスト対象メソッド | `SuccessDto(long, int, AccountType, decimal, CurrencyCode, AccountStatus, DateTime, DateTime?, DateTime)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 解約日時の HasValue、値及び Kind の保持と全項目のマッピングを確認する。解約済み口座の取得可否は利用側の責務とする。 |
| 対応テストコード | `DTOs/GetAccountForAdminResultDtoTests.cs` / `GetAccountForAdminResultDtoTests` / `SuccessDto_ClosedAccount_ReturnsSuccessState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var openDateB = new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc);
var closeDateB = new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc);
var updateDateB = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = GetAccountForAdminResultDto.SuccessDto(
    4000000002L,
    202,
    AccountType.ForeignCurrency,
    0m,
    CurrencyCode.USD,
    AccountStatus.Closed,
    openDateB,
    closeDateB,
    updateDateB);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `GetAccountForAdminResultDto` | `Assert.IsType<GetAccountForAdminResultDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.AccountId` | `4000000002L` | `Assert.Equal(4000000002L, dto.AccountId)` |
| 6 | `dto.CustomerId` | `202` | `Assert.Equal(202, dto.CustomerId)` |
| 7 | `dto.AccountType` | `AccountType.ForeignCurrency` | `Assert.Equal(AccountType.ForeignCurrency, dto.AccountType)` |
| 8 | `dto.Balance` | `0m` | `Assert.Equal(0m, dto.Balance)` |
| 9 | `dto.Currency` | `CurrencyCode.USD` | `Assert.Equal(CurrencyCode.USD, dto.Currency)` |
| 10 | `dto.Status` | `AccountStatus.Closed` | `Assert.Equal(AccountStatus.Closed, dto.Status)` |
| 11 | `dto.OpenDate` | `openDateB` | `Assert.Equal(openDateB, dto.OpenDate)` |
| 12 | `dto.OpenDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.OpenDate.Kind)` |
| 13 | `dto.CloseDate.HasValue` | `true` | `Assert.True(dto.CloseDate.HasValue)` |
| 14 | `dto.CloseDate` | `closeDateB` | `Assert.Equal<DateTime?>(closeDateB, dto.CloseDate)` |
| 15 | `dto.CloseDate.GetValueOrDefault().Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.CloseDate.GetValueOrDefault().Kind)` |
| 16 | `dto.UpdateDate` | `updateDateB` | `Assert.Equal(updateDateB, dto.UpdateDate)` |
| 17 | `dto.UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.UpdateDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-DTOGETACCOUNTFORADMIN-003：AccountNotFound による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.GetAccountForAdminResultDto` |
| テスト対象メソッド | `Failure(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定されたエラーコードとメッセージ、全業務項目の既定値を確認する。 |
| 対応テストコード | `DTOs/GetAccountForAdminResultDtoTests.cs` / `GetAccountForAdminResultDtoTests` / `Failure_AccountNotFound_ReturnsFailureState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | Act のエラーコードとメッセージ。 |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = GetAccountForAdminResultDto.Failure((int)AccountErrorCode.AccountNotFound, "The account does not exist.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `GetAccountForAdminResultDto` | `Assert.IsType<GetAccountForAdminResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `2001` | `Assert.Equal(2001, dto.Code)` |
| 4 | `dto.Message` | `"The account does not exist."` | `Assert.Equal("The account does not exist.", dto.Message)` |
| 5 | `dto.AccountId` | `0L` | `Assert.Equal(0L, dto.AccountId)` |
| 6 | `dto.CustomerId` | `0` | `Assert.Equal(0, dto.CustomerId)` |
| 7 | `dto.AccountType` | `(AccountType)0` | `Assert.Equal((AccountType)0, dto.AccountType)` |
| 8 | `dto.Balance` | `0m` | `Assert.Equal(0m, dto.Balance)` |
| 9 | `dto.Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, dto.Currency)` |
| 10 | `dto.Status` | `(AccountStatus)0` | `Assert.Equal((AccountStatus)0, dto.Status)` |
| 11 | `dto.OpenDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, dto.OpenDate)` |
| 12 | `dto.OpenDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, dto.OpenDate.Kind)` |
| 13 | `dto.CloseDate` | `null` | `Assert.Null(dto.CloseDate)` |
| 14 | `dto.UpdateDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, dto.UpdateDate)` |
| 15 | `dto.UpdateDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-DTOGETACCOUNTFORADMIN-004：UnableToOperateDb による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.GetAccountForAdminResultDto` |
| テスト対象メソッド | `Failure(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定されたエラーコードとメッセージ、全業務項目の既定値を確認する。 |
| 対応テストコード | `DTOs/GetAccountForAdminResultDtoTests.cs` / `GetAccountForAdminResultDtoTests` / `Failure_UnableToOperateDb_ReturnsFailureState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | Act のエラーコードとメッセージ。 |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = GetAccountForAdminResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `GetAccountForAdminResultDto` | `Assert.IsType<GetAccountForAdminResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `2999` | `Assert.Equal(2999, dto.Code)` |
| 4 | `dto.Message` | `"A database error occurred during the operation."` | `Assert.Equal("A database error occurred during the operation.", dto.Message)` |
| 5 | `dto.AccountId` | `0L` | `Assert.Equal(0L, dto.AccountId)` |
| 6 | `dto.CustomerId` | `0` | `Assert.Equal(0, dto.CustomerId)` |
| 7 | `dto.AccountType` | `(AccountType)0` | `Assert.Equal((AccountType)0, dto.AccountType)` |
| 8 | `dto.Balance` | `0m` | `Assert.Equal(0m, dto.Balance)` |
| 9 | `dto.Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, dto.Currency)` |
| 10 | `dto.Status` | `(AccountStatus)0` | `Assert.Equal((AccountStatus)0, dto.Status)` |
| 11 | `dto.OpenDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, dto.OpenDate)` |
| 12 | `dto.OpenDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, dto.OpenDate.Kind)` |
| 13 | `dto.CloseDate` | `null` | `Assert.Null(dto.CloseDate)` |
| 14 | `dto.UpdateDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, dto.UpdateDate)` |
| 15 | `dto.UpdateDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.5 UT-SV-DTOGETACCOUNTFORADMIN-005：複数回呼出し結果の独立性

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.GetAccountForAdminResultDto` |
| テスト対象メソッド | `SuccessDto / Failure` |
| テスト観点 | 正常系（インスタンス独立性） |
| 検証目的・仕様根拠 | 成功・失敗を交互に生成し、すべての結果が異なるインスタンスであり、先に生成した結果を上書きしないことを確認する。 異なる ID、列挙値、金額、日時を使用し、固定値代入とフィールド取違えを検出する。 |
| 対応テストコード | `DTOs/GetAccountForAdminResultDtoTests.cs` / `GetAccountForAdminResultDtoTests` / `Factories_MultipleCalls_ReturnIndependentResults` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var openDateA = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc);
var updateDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);

var openDateB = new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc);
var closeDateB = new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc);
var updateDateB = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var s1 = GetAccountForAdminResultDto.SuccessDto(
    4000000001L,
    101,
    AccountType.Savings,
    125000m,
    CurrencyCode.JPY,
    AccountStatus.Active,
    openDateA,
    null,
    updateDateA);
var f1 = GetAccountForAdminResultDto.Failure((int)AccountErrorCode.AccountNotFound, "The account does not exist.");
var s2 = GetAccountForAdminResultDto.SuccessDto(
    4000000002L,
    202,
    AccountType.ForeignCurrency,
    0m,
    CurrencyCode.USD,
    AccountStatus.Closed,
    openDateB,
    closeDateB,
    updateDateB);
var f2 = GetAccountForAdminResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `s1 / f1 のインスタンス` | `異なるインスタンス` | `Assert.NotSame(s1, f1)` |
| 2 | `s1 / s2 のインスタンス` | `異なるインスタンス` | `Assert.NotSame(s1, s2)` |
| 3 | `s1 / f2 のインスタンス` | `異なるインスタンス` | `Assert.NotSame(s1, f2)` |
| 4 | `f1 / s2 のインスタンス` | `異なるインスタンス` | `Assert.NotSame(f1, s2)` |
| 5 | `f1 / f2 のインスタンス` | `異なるインスタンス` | `Assert.NotSame(f1, f2)` |
| 6 | `s2 / f2 のインスタンス` | `異なるインスタンス` | `Assert.NotSame(s2, f2)` |
| 7 | `s1 の戻り値型` | `GetAccountForAdminResultDto` | `Assert.IsType<GetAccountForAdminResultDto>(s1)` |
| 8 | `s1.Success` | `true` | `Assert.True(s1.Success)` |
| 9 | `s1.Code` | `0` | `Assert.Equal(0, s1.Code)` |
| 10 | `s1.Message` | `null` | `Assert.Null(s1.Message)` |
| 11 | `s1.AccountId` | `4000000001L` | `Assert.Equal(4000000001L, s1.AccountId)` |
| 12 | `s1.CustomerId` | `101` | `Assert.Equal(101, s1.CustomerId)` |
| 13 | `s1.AccountType` | `AccountType.Savings` | `Assert.Equal(AccountType.Savings, s1.AccountType)` |
| 14 | `s1.Balance` | `125000m` | `Assert.Equal(125000m, s1.Balance)` |
| 15 | `s1.Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, s1.Currency)` |
| 16 | `s1.Status` | `AccountStatus.Active` | `Assert.Equal(AccountStatus.Active, s1.Status)` |
| 17 | `s1.OpenDate` | `openDateA` | `Assert.Equal(openDateA, s1.OpenDate)` |
| 18 | `s1.OpenDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.OpenDate.Kind)` |
| 19 | `s1.CloseDate` | `null` | `Assert.Null(s1.CloseDate)` |
| 20 | `s1.UpdateDate` | `updateDateA` | `Assert.Equal(updateDateA, s1.UpdateDate)` |
| 21 | `s1.UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.UpdateDate.Kind)` |
| 22 | `f1 の戻り値型` | `GetAccountForAdminResultDto` | `Assert.IsType<GetAccountForAdminResultDto>(f1)` |
| 23 | `f1.Success` | `false` | `Assert.False(f1.Success)` |
| 24 | `f1.Code` | `2001` | `Assert.Equal(2001, f1.Code)` |
| 25 | `f1.Message` | `"The account does not exist."` | `Assert.Equal("The account does not exist.", f1.Message)` |
| 26 | `f1.AccountId` | `0L` | `Assert.Equal(0L, f1.AccountId)` |
| 27 | `f1.CustomerId` | `0` | `Assert.Equal(0, f1.CustomerId)` |
| 28 | `f1.AccountType` | `(AccountType)0` | `Assert.Equal((AccountType)0, f1.AccountType)` |
| 29 | `f1.Balance` | `0m` | `Assert.Equal(0m, f1.Balance)` |
| 30 | `f1.Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, f1.Currency)` |
| 31 | `f1.Status` | `(AccountStatus)0` | `Assert.Equal((AccountStatus)0, f1.Status)` |
| 32 | `f1.OpenDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, f1.OpenDate)` |
| 33 | `f1.OpenDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, f1.OpenDate.Kind)` |
| 34 | `f1.CloseDate` | `null` | `Assert.Null(f1.CloseDate)` |
| 35 | `f1.UpdateDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, f1.UpdateDate)` |
| 36 | `f1.UpdateDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, f1.UpdateDate.Kind)` |
| 37 | `s2 の戻り値型` | `GetAccountForAdminResultDto` | `Assert.IsType<GetAccountForAdminResultDto>(s2)` |
| 38 | `s2.Success` | `true` | `Assert.True(s2.Success)` |
| 39 | `s2.Code` | `0` | `Assert.Equal(0, s2.Code)` |
| 40 | `s2.Message` | `null` | `Assert.Null(s2.Message)` |
| 41 | `s2.AccountId` | `4000000002L` | `Assert.Equal(4000000002L, s2.AccountId)` |
| 42 | `s2.CustomerId` | `202` | `Assert.Equal(202, s2.CustomerId)` |
| 43 | `s2.AccountType` | `AccountType.ForeignCurrency` | `Assert.Equal(AccountType.ForeignCurrency, s2.AccountType)` |
| 44 | `s2.Balance` | `0m` | `Assert.Equal(0m, s2.Balance)` |
| 45 | `s2.Currency` | `CurrencyCode.USD` | `Assert.Equal(CurrencyCode.USD, s2.Currency)` |
| 46 | `s2.Status` | `AccountStatus.Closed` | `Assert.Equal(AccountStatus.Closed, s2.Status)` |
| 47 | `s2.OpenDate` | `openDateB` | `Assert.Equal(openDateB, s2.OpenDate)` |
| 48 | `s2.OpenDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s2.OpenDate.Kind)` |
| 49 | `s2.CloseDate.HasValue` | `true` | `Assert.True(s2.CloseDate.HasValue)` |
| 50 | `s2.CloseDate` | `closeDateB` | `Assert.Equal<DateTime?>(closeDateB, s2.CloseDate)` |
| 51 | `s2.CloseDate.GetValueOrDefault().Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s2.CloseDate.GetValueOrDefault().Kind)` |
| 52 | `s2.UpdateDate` | `updateDateB` | `Assert.Equal(updateDateB, s2.UpdateDate)` |
| 53 | `s2.UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s2.UpdateDate.Kind)` |
| 54 | `f2 の戻り値型` | `GetAccountForAdminResultDto` | `Assert.IsType<GetAccountForAdminResultDto>(f2)` |
| 55 | `f2.Success` | `false` | `Assert.False(f2.Success)` |
| 56 | `f2.Code` | `2999` | `Assert.Equal(2999, f2.Code)` |
| 57 | `f2.Message` | `"A database error occurred during the operation."` | `Assert.Equal("A database error occurred during the operation.", f2.Message)` |
| 58 | `f2.AccountId` | `0L` | `Assert.Equal(0L, f2.AccountId)` |
| 59 | `f2.CustomerId` | `0` | `Assert.Equal(0, f2.CustomerId)` |
| 60 | `f2.AccountType` | `(AccountType)0` | `Assert.Equal((AccountType)0, f2.AccountType)` |
| 61 | `f2.Balance` | `0m` | `Assert.Equal(0m, f2.Balance)` |
| 62 | `f2.Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, f2.Currency)` |
| 63 | `f2.Status` | `(AccountStatus)0` | `Assert.Equal((AccountStatus)0, f2.Status)` |
| 64 | `f2.OpenDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, f2.OpenDate)` |
| 65 | `f2.OpenDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, f2.OpenDate.Kind)` |
| 66 | `f2.CloseDate` | `null` | `Assert.Null(f2.CloseDate)` |
| 67 | `f2.UpdateDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, f2.UpdateDate)` |
| 68 | `f2.UpdateDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, f2.UpdateDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（分岐対象なし） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 公開ファクトリの生成処理を対象とする。既存の除外設定を変更しない。 |

2027/01/01 に提供された第7回完了時のカバレッジ画面により、以下の実測値を確認した。

| 測定項目 | 目標値 | 実測値 | 達成判定 |
|---|---|---|---|
| 行カバレッジ | 21/21（100%） | 21/21（100%） | 達成 |
| 分岐カバレッジ | 0/0（N/A） | 0/0（N/A） | 対象外 |

個別除外・代替検証は従前の方針を維持する。カバレッジ値のみを目的とした製品コード変更は行わない。正式測定の Evidence 及びカバレッジ報告書への記録は DTOs 全対象の UT 完了後に一括実施する。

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
| UT 実施結果 | 5/5件合格（失敗・スキップ0件） |
| 回帰結果 | 全546/546件合格（ShareProject 61件、ServerProject 485件、うち DTOs 累計157件・第7回18件）、失敗・スキップ0件 |
| 行カバレッジ | 21/21（100%）、未カバー0行 |
| 分岐カバレッジ | 0/0（N/A、対象分岐なし） |
| 対応 UT コード | `ServerProject.Tests/DTOs/GetAccountForAdminResultDtoTests.cs`（実装済み） |
| 確認根拠 | 2027/01/01 提供の Visual Studio テストエクスプローラー及びカバレッジ結果画面 |
| 正式 Evidence | DTOs 全対象 UT 完了後に一括登録・内容確認予定 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

全体のテスト実行時間は画面表示上 3.3 秒、DTOs の累計行カバレッジは 540/612（画面表示 88.2%）である。個々のアサーションの実測値はスクリーンショット上では個別表示されないため、クラス単位の全ケース合格に基づき判定した。正式 Evidence のアーカイブ及び正式実行コミットは未確認である。

実際のテスト結果及び Evidence は単体テスト結果報告書、実測カバレッジはカバレッジ報告書に DTOs 全対象 UT 完了後に一括反映する。DTOs 第7回（単件データ取得）は実施上の分割単位であり、正式な段階的品質評価は DTOs ディレクトリ全体に対し方針書 9.1 に従い実施する。利用側 UT・結合テストによる代替検証は継続管理する。