# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（WithdrawResultDto） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | WithdrawResultDto |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/01 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 44a08a3cad000f48c7ada15b844ac64d84f46bb3 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/01 | 初版作成（DTOs 第6回、テスト設計案） |
| Ver.1.0 | 2027/01/01 | UT 実施結果確認（4/4件合格、行 20/20・100%、分岐 N/A）、確定 |

## 1. 目的

出金結果を表す DTO の公開ファクトリメソッドが、共通の成功・失敗契約に従い、指定値を保持する新規オブジェクトを生成することを確認する。

本書は単体テスト方針書 Ver.0.5 に従って作成する。失敗結果 DTO の生成自体は正常系として扱い、業務上の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.DTOs.WithdrawResultDto` | `SuccessDto(long, long, decimal, decimal, decimal, TransactionStatus, CurrencyCode, DateTime)` | 成功結果と全業務項目の保持 | UT-SV-DTOWITHDRAW-001 |
| 2 | `ServerProject.DTOs.WithdrawResultDto` | `Failure(int, string)` | InsufficientBalance による失敗結果生成 | UT-SV-DTOWITHDRAW-002 |
| 3 | `ServerProject.DTOs.WithdrawResultDto` | `Failure(int, string)` | UnableToOperateDb による失敗結果生成 | UT-SV-DTOWITHDRAW-003 |
| 4 | `ServerProject.DTOs.WithdrawResultDto` | `SuccessDto / Failure` | 複数回呼出し結果の独立性 | UT-SV-DTOWITHDRAW-004 |

対象ソース：`ServerProject/DTOs/WithdrawResultDto.cs`。設計基準コミット上の実装、クラスの責務及び方針書 8.3.3 を仕様根拠とする。

参照箇所（設計基準コミット）：`ServerProject/Services/TransactionService.cs` の 687、767～768、811～820、834 行、`ShareProject/ShareProject/Common/Enums/ErrorCode/TransactionErrorCode.cs`、同 Enums 配下の TransactionStatus.cs、CurrencyCode.cs。エラーコードとメッセージは利用側の実際の呼出しに合わせる。

出金金額（正数）と減少後の残高をそれぞれ保持することを確認する。TXDTO-01 は出金金額の正数契約に合わせたコメント修正済みとの利用者報告に基づく。DTO は符号反転や残高計算を行わない。正数の金額保持に関する UT を含む4件は実行結果画面により合格を確認した。コメント修正後のローカルソース自体は未取得であり、正式実行コミット確認時に反映状況を確認する。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Success、Code、Message、TransactionId、AccountId、AmountDelta、BalanceBefore、BalanceAfter、Status、Currency、CreatedAt の自動実装アクセサ | 単純な読み書きで独自処理なし。既存のプロパティ単位除外を維持する。 | 8.3.1、8.3.3 | ファクトリ実行後の公開 Getter で値及び既定値を確認する。結果生成処理は対象内。 |
| 2 | DtoBase の全状態遷移 | 基底クラスの責務として別途検証済み。 | 8.3.3 | 第1回 DtoBase UT（6/6件合格）。本書では各ファクトリからの状態設定結果を確認する。 |
| 3 | 業務判定、金額妥当性、精度・上限、残高計算、通貨・権限・口座状態判定、エラー選択 | DTO は引渡し値を保持し独自の業務判定を行わない。 | 2.1、6.3、8.3.3 | TransactionService の UT で確認する。 |
| 4 | 取引の原子性、排他制御、デッドロック処理、ロールバック、DB マッピング、HTTP/JSON | ファクトリの責務外。 | 3、8.3.4 | Service、Repository、Controller の UT と結合テストで確認する。失敗時は既定値を有効な取引情報として返却しないことも利用側で確認する。 |
| 5 | Enum 定義・未定義値そのもの | 定義は独立 UT 対象外。 | 8.3.9 | 既定の列挙値と指定値の引渡しを確認する。 |
| 6 | Failure の0コード、非null契約への null、不正 ID、契約外の金額 | DTO に独自検証がないため契約外入力を正常仕様として固定しない。 | 7、8.3.3 | 利用側の入力検証を別途確認する。 |

本クラスに独自条件分岐はない。失敗時の Status は TransactionStatus.Pending（0）、Currency は CurrencyCode.JPY（0）、ID・金額は 0、日時は DateTime.MinValue（Kind = Unspecified）であり、有効な取引結果を意味しない。 成功時には固定 UTC 日時の値と Kind を確認する。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | DTOs/WithdrawResultDtoTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.DTOs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 第5章参照。固定の合成データのみ（long ID、decimal 金額、UTC 日時）。 |
| 共通依存先・分離方法 | 実クラスの静的ファクトリを使用する。外部依存なし、モック不要。 |
| その他の実行条件 | DB・HTTP・時計・カルチャ・テスト実行順序に依存しない。 |

各ケースは独立した [Fact] として実装済みである。正式実行及びバージョン管理は方針書 6.5 に従い、UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-DTOWITHDRAW-001 | WithdrawResultDto | `SuccessDto(long, long, decimal, decimal, decimal, TransactionStatus, CurrencyCode, DateTime)` | 正常系（結果生成・値の保持） | 成功結果と全業務項目の保持 | SuccessDto_ValidWithdrawData_ReturnsSuccessState |
| UT-SV-DTOWITHDRAW-002 | WithdrawResultDto | `Failure(int, string)` | 正常系（失敗結果生成） | InsufficientBalance による失敗結果生成 | Failure_InsufficientBalance_ReturnsFailureState |
| UT-SV-DTOWITHDRAW-003 | WithdrawResultDto | `Failure(int, string)` | 正常系（失敗結果生成） | UnableToOperateDb による失敗結果生成 | Failure_UnableToOperateDb_ReturnsFailureState |
| UT-SV-DTOWITHDRAW-004 | WithdrawResultDto | `SuccessDto / Failure` | 正常系（インスタンス独立性） | 複数回呼出し結果の独立性 | Factories_MultipleCalls_ReturnIndependentResults |

合計：4件（4件合格、失敗・スキップ0件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、DTOWITHDRAW を WithdrawResultDto のモジュール略称とする。
- テストケース ID と個別 [Fact] を1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DTOWITHDRAW-001：成功結果と全業務項目の保持

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.WithdrawResultDto` |
| テスト対象メソッド | `SuccessDto(long, long, decimal, decimal, decimal, TransactionStatus, CurrencyCode, DateTime)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 指定された全項目、共通成功状態、日時の値及び Kind を正しく保持する。 |
| 対応テストコード | `DTOs/WithdrawResultDtoTests.cs` / `WithdrawResultDtoTests` / `SuccessDto_ValidWithdrawData_ReturnsSuccessState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var createdAtA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = WithdrawResultDto.SuccessDto(
    5000000002L,
    4000000002L,
    125.25m,
    1000.50m,
    875.25m,
    TransactionStatus.Completed,
    CurrencyCode.USD,
    createdAtA);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `WithdrawResultDto` | `Assert.IsType<WithdrawResultDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.TransactionId` | `5000000002L` | `Assert.Equal(5000000002L, dto.TransactionId)` |
| 6 | `dto.AccountId` | `4000000002L` | `Assert.Equal(4000000002L, dto.AccountId)` |
| 7 | `dto.AmountDelta` | `125.25m` | `Assert.Equal(125.25m, dto.AmountDelta)` |
| 8 | `dto.BalanceBefore` | `1000.50m` | `Assert.Equal(1000.50m, dto.BalanceBefore)` |
| 9 | `dto.BalanceAfter` | `875.25m` | `Assert.Equal(875.25m, dto.BalanceAfter)` |
| 10 | `dto.Status` | `TransactionStatus.Completed` | `Assert.Equal(TransactionStatus.Completed, dto.Status)` |
| 11 | `dto.Currency` | `CurrencyCode.USD` | `Assert.Equal(CurrencyCode.USD, dto.Currency)` |
| 12 | `dto.CreatedAt` | `createdAtA` | `Assert.Equal(createdAtA, dto.CreatedAt)` |
| 13 | `dto.CreatedAt.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.CreatedAt.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-DTOWITHDRAW-002：InsufficientBalance による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.WithdrawResultDto` |
| テスト対象メソッド | `Failure(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定されたエラーコード・メッセージ、全業務項目の既定値及び日時の Kind を確認する。 |
| 対応テストコード | `DTOs/WithdrawResultDtoTests.cs` / `WithdrawResultDtoTests` / `Failure_InsufficientBalance_ReturnsFailureState` |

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
var dto = WithdrawResultDto.Failure((int)TransactionErrorCode.InsufficientBalance, "Insufficient account balance.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `WithdrawResultDto` | `Assert.IsType<WithdrawResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `3011` | `Assert.Equal(3011, dto.Code)` |
| 4 | `dto.Message` | `"Insufficient account balance."` | `Assert.Equal("Insufficient account balance.", dto.Message)` |
| 5 | `dto.TransactionId` | `0L` | `Assert.Equal(0L, dto.TransactionId)` |
| 6 | `dto.AccountId` | `0L` | `Assert.Equal(0L, dto.AccountId)` |
| 7 | `dto.AmountDelta` | `0m` | `Assert.Equal(0m, dto.AmountDelta)` |
| 8 | `dto.BalanceBefore` | `0m` | `Assert.Equal(0m, dto.BalanceBefore)` |
| 9 | `dto.BalanceAfter` | `0m` | `Assert.Equal(0m, dto.BalanceAfter)` |
| 10 | `dto.Status` | `TransactionStatus.Pending` | `Assert.Equal(TransactionStatus.Pending, dto.Status)` |
| 11 | `dto.Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, dto.Currency)` |
| 12 | `dto.CreatedAt` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, dto.CreatedAt)` |
| 13 | `dto.CreatedAt.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, dto.CreatedAt.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-DTOWITHDRAW-003：UnableToOperateDb による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.WithdrawResultDto` |
| テスト対象メソッド | `Failure(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定されたエラーコード・メッセージ、全業務項目の既定値及び日時の Kind を確認する。 |
| 対応テストコード | `DTOs/WithdrawResultDtoTests.cs` / `WithdrawResultDtoTests` / `Failure_UnableToOperateDb_ReturnsFailureState` |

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
var dto = WithdrawResultDto.Failure((int)TransactionErrorCode.UnableToOperateDb, "A database error occurred during the operation.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `WithdrawResultDto` | `Assert.IsType<WithdrawResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `3099` | `Assert.Equal(3099, dto.Code)` |
| 4 | `dto.Message` | `"A database error occurred during the operation."` | `Assert.Equal("A database error occurred during the operation.", dto.Message)` |
| 5 | `dto.TransactionId` | `0L` | `Assert.Equal(0L, dto.TransactionId)` |
| 6 | `dto.AccountId` | `0L` | `Assert.Equal(0L, dto.AccountId)` |
| 7 | `dto.AmountDelta` | `0m` | `Assert.Equal(0m, dto.AmountDelta)` |
| 8 | `dto.BalanceBefore` | `0m` | `Assert.Equal(0m, dto.BalanceBefore)` |
| 9 | `dto.BalanceAfter` | `0m` | `Assert.Equal(0m, dto.BalanceAfter)` |
| 10 | `dto.Status` | `TransactionStatus.Pending` | `Assert.Equal(TransactionStatus.Pending, dto.Status)` |
| 11 | `dto.Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, dto.Currency)` |
| 12 | `dto.CreatedAt` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, dto.CreatedAt)` |
| 13 | `dto.CreatedAt.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, dto.CreatedAt.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-DTOWITHDRAW-004：複数回呼出し結果の独立性

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.WithdrawResultDto` |
| テスト対象メソッド | `SuccessDto / Failure` |
| テスト観点 | 正常系（インスタンス独立性） |
| 検証目的・仕様根拠 | 成功・失敗を交互に生成し、全結果が独立していることを確認する。各 ID、金額、残高、列挙値、固定日時を変更し、固定値代入や取違えを検出する。2件目の成功結果で使用する Failed は引数保持検証用の合成データであり、業務上の成功と Failed の組合せを認める仕様ではない。 |
| 対応テストコード | `DTOs/WithdrawResultDtoTests.cs` / `WithdrawResultDtoTests` / `Factories_MultipleCalls_ReturnIndependentResults` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var createdAtA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);

var createdAtB = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var s1 = WithdrawResultDto.SuccessDto(
    5000000002L,
    4000000002L,
    125.25m,
    1000.50m,
    875.25m,
    TransactionStatus.Completed,
    CurrencyCode.USD,
    createdAtA);
var f1 = WithdrawResultDto.Failure((int)TransactionErrorCode.InsufficientBalance, "Insufficient account balance.");
var s2 = WithdrawResultDto.SuccessDto(
    5000000012L,
    4000000012L,
    72.34m,
    987.65m,
    915.31m,
    TransactionStatus.Failed,
    CurrencyCode.EUR,
    createdAtB);
var f2 = WithdrawResultDto.Failure((int)TransactionErrorCode.UnableToOperateDb, "A database error occurred during the operation.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `s1 / f1 のインスタンス` | 異なるインスタンス | `Assert.NotSame(s1, f1)` |
| 2 | `s1 / s2 のインスタンス` | 異なるインスタンス | `Assert.NotSame(s1, s2)` |
| 3 | `s1 / f2 のインスタンス` | 異なるインスタンス | `Assert.NotSame(s1, f2)` |
| 4 | `f1 / s2 のインスタンス` | 異なるインスタンス | `Assert.NotSame(f1, s2)` |
| 5 | `f1 / f2 のインスタンス` | 異なるインスタンス | `Assert.NotSame(f1, f2)` |
| 6 | `s2 / f2 のインスタンス` | 異なるインスタンス | `Assert.NotSame(s2, f2)` |
| 7 | `s1 の戻り値型` | `WithdrawResultDto` | `Assert.IsType<WithdrawResultDto>(s1)` |
| 8 | `s1.Success` | `true` | `Assert.True(s1.Success)` |
| 9 | `s1.Code` | `0` | `Assert.Equal(0, s1.Code)` |
| 10 | `s1.Message` | `null` | `Assert.Null(s1.Message)` |
| 11 | `s1.TransactionId` | `5000000002L` | `Assert.Equal(5000000002L, s1.TransactionId)` |
| 12 | `s1.AccountId` | `4000000002L` | `Assert.Equal(4000000002L, s1.AccountId)` |
| 13 | `s1.AmountDelta` | `125.25m` | `Assert.Equal(125.25m, s1.AmountDelta)` |
| 14 | `s1.BalanceBefore` | `1000.50m` | `Assert.Equal(1000.50m, s1.BalanceBefore)` |
| 15 | `s1.BalanceAfter` | `875.25m` | `Assert.Equal(875.25m, s1.BalanceAfter)` |
| 16 | `s1.Status` | `TransactionStatus.Completed` | `Assert.Equal(TransactionStatus.Completed, s1.Status)` |
| 17 | `s1.Currency` | `CurrencyCode.USD` | `Assert.Equal(CurrencyCode.USD, s1.Currency)` |
| 18 | `s1.CreatedAt` | `createdAtA` | `Assert.Equal(createdAtA, s1.CreatedAt)` |
| 19 | `s1.CreatedAt.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.CreatedAt.Kind)` |
| 20 | `f1 の戻り値型` | `WithdrawResultDto` | `Assert.IsType<WithdrawResultDto>(f1)` |
| 21 | `f1.Success` | `false` | `Assert.False(f1.Success)` |
| 22 | `f1.Code` | `3011` | `Assert.Equal(3011, f1.Code)` |
| 23 | `f1.Message` | `"Insufficient account balance."` | `Assert.Equal("Insufficient account balance.", f1.Message)` |
| 24 | `f1.TransactionId` | `0L` | `Assert.Equal(0L, f1.TransactionId)` |
| 25 | `f1.AccountId` | `0L` | `Assert.Equal(0L, f1.AccountId)` |
| 26 | `f1.AmountDelta` | `0m` | `Assert.Equal(0m, f1.AmountDelta)` |
| 27 | `f1.BalanceBefore` | `0m` | `Assert.Equal(0m, f1.BalanceBefore)` |
| 28 | `f1.BalanceAfter` | `0m` | `Assert.Equal(0m, f1.BalanceAfter)` |
| 29 | `f1.Status` | `TransactionStatus.Pending` | `Assert.Equal(TransactionStatus.Pending, f1.Status)` |
| 30 | `f1.Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, f1.Currency)` |
| 31 | `f1.CreatedAt` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, f1.CreatedAt)` |
| 32 | `f1.CreatedAt.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, f1.CreatedAt.Kind)` |
| 33 | `s2 の戻り値型` | `WithdrawResultDto` | `Assert.IsType<WithdrawResultDto>(s2)` |
| 34 | `s2.Success` | `true` | `Assert.True(s2.Success)` |
| 35 | `s2.Code` | `0` | `Assert.Equal(0, s2.Code)` |
| 36 | `s2.Message` | `null` | `Assert.Null(s2.Message)` |
| 37 | `s2.TransactionId` | `5000000012L` | `Assert.Equal(5000000012L, s2.TransactionId)` |
| 38 | `s2.AccountId` | `4000000012L` | `Assert.Equal(4000000012L, s2.AccountId)` |
| 39 | `s2.AmountDelta` | `72.34m` | `Assert.Equal(72.34m, s2.AmountDelta)` |
| 40 | `s2.BalanceBefore` | `987.65m` | `Assert.Equal(987.65m, s2.BalanceBefore)` |
| 41 | `s2.BalanceAfter` | `915.31m` | `Assert.Equal(915.31m, s2.BalanceAfter)` |
| 42 | `s2.Status` | `TransactionStatus.Failed` | `Assert.Equal(TransactionStatus.Failed, s2.Status)` |
| 43 | `s2.Currency` | `CurrencyCode.EUR` | `Assert.Equal(CurrencyCode.EUR, s2.Currency)` |
| 44 | `s2.CreatedAt` | `createdAtB` | `Assert.Equal(createdAtB, s2.CreatedAt)` |
| 45 | `s2.CreatedAt.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s2.CreatedAt.Kind)` |
| 46 | `f2 の戻り値型` | `WithdrawResultDto` | `Assert.IsType<WithdrawResultDto>(f2)` |
| 47 | `f2.Success` | `false` | `Assert.False(f2.Success)` |
| 48 | `f2.Code` | `3099` | `Assert.Equal(3099, f2.Code)` |
| 49 | `f2.Message` | `"A database error occurred during the operation."` | `Assert.Equal("A database error occurred during the operation.", f2.Message)` |
| 50 | `f2.TransactionId` | `0L` | `Assert.Equal(0L, f2.TransactionId)` |
| 51 | `f2.AccountId` | `0L` | `Assert.Equal(0L, f2.AccountId)` |
| 52 | `f2.AmountDelta` | `0m` | `Assert.Equal(0m, f2.AmountDelta)` |
| 53 | `f2.BalanceBefore` | `0m` | `Assert.Equal(0m, f2.BalanceBefore)` |
| 54 | `f2.BalanceAfter` | `0m` | `Assert.Equal(0m, f2.BalanceAfter)` |
| 55 | `f2.Status` | `TransactionStatus.Pending` | `Assert.Equal(TransactionStatus.Pending, f2.Status)` |
| 56 | `f2.Currency` | `CurrencyCode.JPY` | `Assert.Equal(CurrencyCode.JPY, f2.Currency)` |
| 57 | `f2.CreatedAt` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, f2.CreatedAt)` |
| 58 | `f2.CreatedAt.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, f2.CreatedAt.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（分岐対象なし） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 公開ファクトリの生成処理を対象とする。既存の除外設定を変更しない。 |

2027/01/01 に提供された第6回完了時のカバレッジ画面により、以下の実測値を確認した。

| 測定項目 | 目標値 | 実測値 | 達成判定 |
|---|---|---|---|
| 行カバレッジ | 20/20（100%） | 20/20（100%） | 達成 |
| 分岐カバレッジ | 0/0（N/A） | 0/0（N/A） | 対象外 |

個別除外・代替検証は従前の方針を維持する。カバレッジ値のみを目的とした製品コード変更は行っていない。正式測定の Evidence 及びカバレッジ報告書への記録は DTOs 全対象の UT 完了後に一括実施する。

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
| UT 実施結果 | 4/4件合格（失敗・スキップ0件） |
| 回帰結果 | 全528/528件合格（ShareProject 61件、ServerProject 467件、うち DTOs 累計139件・第6回12件）、失敗・スキップ0件 |
| 行カバレッジ | 20/20（100%）、未カバー0行 |
| 分岐カバレッジ | 0/0（N/A、対象分岐なし） |
| 対応 UT コード | `ServerProject.Tests/DTOs/WithdrawResultDtoTests.cs`（実装済み） |
| 確認根拠 | 2027/01/01 提供の Visual Studio テストエクスプローラー及びカバレッジ結果画面 |
| 正式 Evidence | DTOs 全対象 UT 完了後に一括登録・内容確認予定 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

全体のテスト実行時間は画面表示上 3.1 秒、DTOs の累計行カバレッジは 469/612（画面表示 76.6%）である。個々のアサーションの実測値はスクリーンショット上では個別表示されないため、クラス単位の全ケース合格に基づき判定した。正式 Evidence のアーカイブ及び正式実行コミットは未確認である。

実際のテスト結果及び Evidence は単体テスト結果報告書、実測カバレッジはカバレッジ報告書に DTOs 全対象 UT 完了後に一括反映する。DTOs 第6回は実施上の分割単位であり、正式な段階的品質評価は DTOs ディレクトリ全体に対し方針書 9.1 に従い実施する。利用側 UT・結合テストによる代替検証は継続管理する。