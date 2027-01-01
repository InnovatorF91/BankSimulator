# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（ForceCloseAccountResultDto） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | ForceCloseAccountResultDto |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/01 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 44a08a3cad000f48c7ada15b844ac64d84f46bb3 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/01 | 初版作成（DTOs 第5回、テスト設計案） |
| Ver.1.0 | 2027/01/01 | UT 実施結果確認（4/4件合格、行 16/16・100%、分岐 N/A）、確定 |

## 1. 目的

管理者による口座強制解約結果を表す DTO の公開ファクトリメソッドが、共通の成功・失敗契約に従い、指定値を保持する新規オブジェクトを生成することを確認する。

本書は単体テスト方針書 Ver.0.5 に従って作成する。失敗結果 DTO の生成自体は正常系として扱い、業務上の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.DTOs.ForceCloseAccountResultDto` | `SuccessDto(long, AccountStatus, DateTime, DateTime)` | 成功結果と全業務項目の保持 | UT-SV-DTOFORCECLOSEACCOUNT-001 |
| 2 | `ServerProject.DTOs.ForceCloseAccountResultDto` | `Failure(int, string)` | AccountBalanceNotZero による失敗結果生成 | UT-SV-DTOFORCECLOSEACCOUNT-002 |
| 3 | `ServerProject.DTOs.ForceCloseAccountResultDto` | `Failure(int, string)` | AccountStatusInvalid による失敗結果生成 | UT-SV-DTOFORCECLOSEACCOUNT-003 |
| 4 | `ServerProject.DTOs.ForceCloseAccountResultDto` | `SuccessDto / Failure` | 複数回呼出し結果の独立性 | UT-SV-DTOFORCECLOSEACCOUNT-004 |

対象ソース：`ServerProject/DTOs/ForceCloseAccountResultDto.cs`。設計基準コミット上の現行実装、クラスの責務及び方針書 8.3.3 を仕様根拠とする。

参照箇所（設計基準コミット）：`ServerProject/Services/AccountAdminService.cs` の 181、115、121 行及び `ShareProject/ShareProject/Common/Enums/ErrorCode/AccountErrorCode.cs`。列挙型の定義は ShareProject/ShareProject/Common/Enums 配下を参照する。利用側の業務判定そのものは本 UT の対象ではない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Success、Code、Message、AccountId、Status、CloseDate、UpdateDate の自動実装アクセサ | 単純な読み書きで独自処理なし。既存のプロパティ単位除外を維持する。 | 8.3.1、8.3.3 | ファクトリ実行後の公開 Getter で設定値及び意味のある初期値を確認する。結果生成処理は対象内。 |
| 2 | DtoBase の全状態遷移 | 基底クラスの責務として別途検証済み。 | 8.3.3 | 第1回 DtoBase UT（6/6件合格）。本書は公開ファクトリからの状態設定結果を確認する。 |
| 3 | 業務処理の成否判定・エラーコード選択・入力妥当性・実データ生成 | DTO は与えられた結果及びデータを保持する責務。 | 2.1、6.3、8.3.3 | AccountAdminService の UT で、認証・権限、口座種別、通貨、重複口座、残高、状態遷移、初回入金の整合性、日時の供給等を責務に応じ確認する。 |
| 4 | JSON・HTTP ステータス・実通信・DB マッピング | DTO ファクトリ自体の責務外。 | 3、8.3.4 | AccountAdminController UT で成功・失敗の応答分離（失敗時に既定値を有効な口座情報として返却しないこと）を確認し、Repository 利用側検証及び結合テストで実 DB・実通信を確認する。 |
| 5 | Enum 定義・未定義値そのものの検証 | 定義は独立 UT 対象外。DTO に独自入力チェックなし。 | 8.3.9 | 定義済みコード・列挙値の引渡し及び失敗時の0既定値を本書で確認する。 |
| 6 | Failure の0コード、非null契約への null、業務上無効な ID 等 | 独自入力検証がない。契約外入力を現行の正常仕様として固定しない。 | 7、8.3.3 | 利用側の入力検証を別途確認する。本書では業務判定とは分離して指定値の保持及び失敗時既定値を確認する。 |

本クラスに独自条件分岐はなく、失敗結果の生成は例外発生ではない。既存のデータ契約及び除外設定を維持する。

失敗時の AccountStatus の0は未定義値であり、有効な状態ではない。 日時の既定値は DateTime.MinValue（Kind = Unspecified）とする。成功時の UTC 日時は値だけでなく Kind の保持も直接確認する。失敗時の各既定値を有効な業務結果と解釈せず、利用側で Success を先に判定することを確認する。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | DTOs/ForceCloseAccountResultDtoTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.DTOs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 第5章参照。固定値・合成データのみ（long のID、decimal 金額、Kind を UTC とした固定日時）。 |
| 共通依存先・分離方法 | 実クラスの静的ファクトリを使用する。外部依存なし、モック不要。 |
| その他の実行条件 | DB・HTTP・時計・カルチャ・テスト実行順序に依存しない。 |

各ケースは独立した [Fact] として実装済みである。正式実行及びバージョン管理は方針書 6.5 に従い、UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-DTOFORCECLOSEACCOUNT-001 | ForceCloseAccountResultDto | `SuccessDto(long, AccountStatus, DateTime, DateTime)` | 正常系（結果生成・値の保持） | 成功結果と全業務項目の保持 | SuccessDto_ValidAccountData_ReturnsSuccessState |
| UT-SV-DTOFORCECLOSEACCOUNT-002 | ForceCloseAccountResultDto | `Failure(int, string)` | 正常系（失敗結果生成） | AccountBalanceNotZero による失敗結果生成 | Failure_AccountBalanceNotZero_ReturnsFailureState |
| UT-SV-DTOFORCECLOSEACCOUNT-003 | ForceCloseAccountResultDto | `Failure(int, string)` | 正常系（失敗結果生成） | AccountStatusInvalid による失敗結果生成 | Failure_AccountStatusInvalid_ReturnsFailureState |
| UT-SV-DTOFORCECLOSEACCOUNT-004 | ForceCloseAccountResultDto | `SuccessDto / Failure` | 正常系（インスタンス独立性） | 複数回呼出し結果の独立性 | Factories_MultipleCalls_ReturnIndependentResults |

合計：4件（4件合格、失敗・スキップ0件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、DTOFORCECLOSEACCOUNT を ForceCloseAccountResultDto のモジュール略称とする。
- テストケース ID と個別 [Fact] を1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DTOFORCECLOSEACCOUNT-001：成功結果と全業務項目の保持

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ForceCloseAccountResultDto` |
| テスト対象メソッド | `SuccessDto(long, AccountStatus, DateTime, DateTime)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 指定された全項目、共通成功状態、日時の値及び Kind を正しく保持する。 |
| 対応テストコード | `DTOs/ForceCloseAccountResultDtoTests.cs` / `ForceCloseAccountResultDtoTests` / `SuccessDto_ValidAccountData_ReturnsSuccessState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var closeDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
var updateDateA = new DateTime(2026, 12, 11, 10, 15, 30, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = ForceCloseAccountResultDto.SuccessDto(
    4000000001L,
    AccountStatus.Closed,
    closeDateA,
    updateDateA);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `ForceCloseAccountResultDto` | `Assert.IsType<ForceCloseAccountResultDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.AccountId` | `4000000001L` | `Assert.Equal(4000000001L, dto.AccountId)` |
| 6 | `dto.Status` | `AccountStatus.Closed` | `Assert.Equal(AccountStatus.Closed, dto.Status)` |
| 7 | `dto.CloseDate` | `closeDateA` | `Assert.Equal(closeDateA, dto.CloseDate)` |
| 8 | `dto.CloseDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.CloseDate.Kind)` |
| 9 | `dto.UpdateDate` | `updateDateA` | `Assert.Equal(updateDateA, dto.UpdateDate)` |
| 10 | `dto.UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.UpdateDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-DTOFORCECLOSEACCOUNT-002：AccountBalanceNotZero による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ForceCloseAccountResultDto` |
| テスト対象メソッド | `Failure(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定されたエラーコード・メッセージ、全業務項目の既定値及び日時の Kind を確認する。 |
| 対応テストコード | `DTOs/ForceCloseAccountResultDtoTests.cs` / `ForceCloseAccountResultDtoTests` / `Failure_AccountBalanceNotZero_ReturnsFailureState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = ForceCloseAccountResultDto.Failure((int)AccountErrorCode.AccountBalanceNotZero, "The account balance is not zero.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `ForceCloseAccountResultDto` | `Assert.IsType<ForceCloseAccountResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `2007` | `Assert.Equal(2007, dto.Code)` |
| 4 | `dto.Message` | `"The account balance is not zero."` | `Assert.Equal("The account balance is not zero.", dto.Message)` |
| 5 | `dto.AccountId` | `0L` | `Assert.Equal(0L, dto.AccountId)` |
| 6 | `dto.Status` | `(AccountStatus)0` | `Assert.Equal((AccountStatus)0, dto.Status)` |
| 7 | `dto.CloseDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, dto.CloseDate)` |
| 8 | `dto.CloseDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, dto.CloseDate.Kind)` |
| 9 | `dto.UpdateDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, dto.UpdateDate)` |
| 10 | `dto.UpdateDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-DTOFORCECLOSEACCOUNT-003：AccountStatusInvalid による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ForceCloseAccountResultDto` |
| テスト対象メソッド | `Failure(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 別のエラーコード・メッセージでも失敗結果契約及び全業務項目の既定値が維持されることを確認する。 |
| 対応テストコード | `DTOs/ForceCloseAccountResultDtoTests.cs` / `ForceCloseAccountResultDtoTests` / `Failure_AccountStatusInvalid_ReturnsFailureState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = ForceCloseAccountResultDto.Failure((int)AccountErrorCode.AccountStatusInvalid, "The account status is invalid for force closing.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `ForceCloseAccountResultDto` | `Assert.IsType<ForceCloseAccountResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `2008` | `Assert.Equal(2008, dto.Code)` |
| 4 | `dto.Message` | `"The account status is invalid for force closing."` | `Assert.Equal("The account status is invalid for force closing.", dto.Message)` |
| 5 | `dto.AccountId` | `0L` | `Assert.Equal(0L, dto.AccountId)` |
| 6 | `dto.Status` | `(AccountStatus)0` | `Assert.Equal((AccountStatus)0, dto.Status)` |
| 7 | `dto.CloseDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, dto.CloseDate)` |
| 8 | `dto.CloseDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, dto.CloseDate.Kind)` |
| 9 | `dto.UpdateDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, dto.UpdateDate)` |
| 10 | `dto.UpdateDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-DTOFORCECLOSEACCOUNT-004：複数回呼出し結果の独立性

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ForceCloseAccountResultDto` |
| テスト対象メソッド | `SuccessDto / Failure` |
| テスト観点 | 正常系（インスタンス独立性） |
| 検証目的・仕様根拠 | 成功・失敗を交互に生成し、全結果が独立していることを確認する。異なる定義済み列挙値及び相異なる固定日時・IDを指定して、固定値代入やフィールドの取違えがないことを確認する。 異なる状態等は DTO の引数保持を確認するための合成データであり、利用側業務がその組合せを許容することを意味しない。 |
| 対応テストコード | `DTOs/ForceCloseAccountResultDtoTests.cs` / `ForceCloseAccountResultDtoTests` / `Factories_MultipleCalls_ReturnIndependentResults` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var closeDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
var updateDateA = new DateTime(2026, 12, 11, 10, 15, 30, DateTimeKind.Utc);

var closeDateB = new DateTime(2026, 12, 20, 9, 15, 30, DateTimeKind.Utc);
var updateDateB = new DateTime(2026, 12, 21, 10, 15, 30, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var s1 = ForceCloseAccountResultDto.SuccessDto(
    4000000001L,
    AccountStatus.Closed,
    closeDateA,
    updateDateA);
var f1 = ForceCloseAccountResultDto.Failure((int)AccountErrorCode.AccountBalanceNotZero, "The account balance is not zero.");
var s2 = ForceCloseAccountResultDto.SuccessDto(
    4000000002L,
    AccountStatus.Frozen,
    closeDateB,
    updateDateB);
var f2 = ForceCloseAccountResultDto.Failure((int)AccountErrorCode.AccountStatusInvalid, "The account status is invalid for force closing.");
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
| 7 | `s1 の戻り値型` | `ForceCloseAccountResultDto` | `Assert.IsType<ForceCloseAccountResultDto>(s1)` |
| 8 | `s1.Success` | `true` | `Assert.True(s1.Success)` |
| 9 | `s1.Code` | `0` | `Assert.Equal(0, s1.Code)` |
| 10 | `s1.Message` | `null` | `Assert.Null(s1.Message)` |
| 11 | `s1.AccountId` | `4000000001L` | `Assert.Equal(4000000001L, s1.AccountId)` |
| 12 | `s1.Status` | `AccountStatus.Closed` | `Assert.Equal(AccountStatus.Closed, s1.Status)` |
| 13 | `s1.CloseDate` | `closeDateA` | `Assert.Equal(closeDateA, s1.CloseDate)` |
| 14 | `s1.CloseDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.CloseDate.Kind)` |
| 15 | `s1.UpdateDate` | `updateDateA` | `Assert.Equal(updateDateA, s1.UpdateDate)` |
| 16 | `s1.UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.UpdateDate.Kind)` |
| 17 | `f1 の戻り値型` | `ForceCloseAccountResultDto` | `Assert.IsType<ForceCloseAccountResultDto>(f1)` |
| 18 | `f1.Success` | `false` | `Assert.False(f1.Success)` |
| 19 | `f1.Code` | `2007` | `Assert.Equal(2007, f1.Code)` |
| 20 | `f1.Message` | `"The account balance is not zero."` | `Assert.Equal("The account balance is not zero.", f1.Message)` |
| 21 | `f1.AccountId` | `0L` | `Assert.Equal(0L, f1.AccountId)` |
| 22 | `f1.Status` | `(AccountStatus)0` | `Assert.Equal((AccountStatus)0, f1.Status)` |
| 23 | `f1.CloseDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, f1.CloseDate)` |
| 24 | `f1.CloseDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, f1.CloseDate.Kind)` |
| 25 | `f1.UpdateDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, f1.UpdateDate)` |
| 26 | `f1.UpdateDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, f1.UpdateDate.Kind)` |
| 27 | `s2 の戻り値型` | `ForceCloseAccountResultDto` | `Assert.IsType<ForceCloseAccountResultDto>(s2)` |
| 28 | `s2.Success` | `true` | `Assert.True(s2.Success)` |
| 29 | `s2.Code` | `0` | `Assert.Equal(0, s2.Code)` |
| 30 | `s2.Message` | `null` | `Assert.Null(s2.Message)` |
| 31 | `s2.AccountId` | `4000000002L` | `Assert.Equal(4000000002L, s2.AccountId)` |
| 32 | `s2.Status` | `AccountStatus.Frozen` | `Assert.Equal(AccountStatus.Frozen, s2.Status)` |
| 33 | `s2.CloseDate` | `closeDateB` | `Assert.Equal(closeDateB, s2.CloseDate)` |
| 34 | `s2.CloseDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s2.CloseDate.Kind)` |
| 35 | `s2.UpdateDate` | `updateDateB` | `Assert.Equal(updateDateB, s2.UpdateDate)` |
| 36 | `s2.UpdateDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s2.UpdateDate.Kind)` |
| 37 | `f2 の戻り値型` | `ForceCloseAccountResultDto` | `Assert.IsType<ForceCloseAccountResultDto>(f2)` |
| 38 | `f2.Success` | `false` | `Assert.False(f2.Success)` |
| 39 | `f2.Code` | `2008` | `Assert.Equal(2008, f2.Code)` |
| 40 | `f2.Message` | `"The account status is invalid for force closing."` | `Assert.Equal("The account status is invalid for force closing.", f2.Message)` |
| 41 | `f2.AccountId` | `0L` | `Assert.Equal(0L, f2.AccountId)` |
| 42 | `f2.Status` | `(AccountStatus)0` | `Assert.Equal((AccountStatus)0, f2.Status)` |
| 43 | `f2.CloseDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, f2.CloseDate)` |
| 44 | `f2.CloseDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, f2.CloseDate.Kind)` |
| 45 | `f2.UpdateDate` | `DateTime.MinValue` | `Assert.Equal(DateTime.MinValue, f2.UpdateDate)` |
| 46 | `f2.UpdateDate.Kind` | `DateTimeKind.Unspecified` | `Assert.Equal(DateTimeKind.Unspecified, f2.UpdateDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（分岐対象なし） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 公開ファクトリの生成処理を対象とする。既存の除外設定を変更しない。 |

2027/01/01 に提供された第5回完了時のカバレッジ画面により、以下の実測値を確認した。

| 測定項目 | 目標値 | 実測値 | 達成判定 |
|---|---|---|---|
| 行カバレッジ | 16/16（100%） | 16/16（100%） | 達成 |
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
| 回帰結果 | 全516/516件合格（ShareProject 61件、ServerProject 455件、うち DTOs 累計127件・第5回24件）、失敗・スキップ0件 |
| 行カバレッジ | 16/16（100%）、未カバー0行 |
| 分岐カバレッジ | 0/0（N/A、対象分岐なし） |
| 対応 UT コード | `ServerProject.Tests/DTOs/ForceCloseAccountResultDtoTests.cs`（実装済み） |
| 確認根拠 | 2027/01/01 提供の Visual Studio テストエクスプローラー及びカバレッジ結果画面 |
| 正式 Evidence | DTOs 全対象 UT 完了後に一括登録・内容確認予定 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

全体のテスト実行時間は画面表示上 3.5 秒、DTOs の累計行カバレッジは 406/612（画面表示 66.3%）である。個々のアサーションの実測値はスクリーンショット上では個別表示されないため、クラス単位の全ケース合格に基づき判定した。正式 Evidence のアーカイブ及び正式実行コミットは未確認である。

実際のテスト結果及び Evidence は単体テスト結果報告書、実測カバレッジはカバレッジ報告書に DTOs 全対象 UT 完了後に一括反映する。DTOs 第5回は実施上の分割単位であり、正式な段階的品質評価は DTOs ディレクトリ全体に対し方針書 9.1 に従い実施する。利用側 UT・結合テストによる代替検証は継続管理する。