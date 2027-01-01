# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（CustomerDto） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | CustomerDto |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/01 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 44a08a3cad000f48c7ada15b844ac64d84f46bb3 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/01 | 初版作成（DTOs 第3回、テスト設計案） |
| Ver.1.0 | 2027/01/01 | 仕様書レビュー了承、UT 実装及び 6/6 件合格、行 33/33・分岐 0/0（N/A）の画面確認によりクラス単位で確定。Evidence・両報告書は DTOs 全対象完了後に一括反映。 |

## 1. 目的

顧客情報取得結果を表す DTO の公開ファクトリメソッドが、共通の成功・失敗契約に従い、指定値を保持する新規オブジェクトを生成することを確認する。

本書は単体テスト方針書 Ver.0.5 に従って作成する。失敗結果 DTO の生成自体は正常系として扱い、業務上の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.DTOs.CustomerDto` | `SuccessDto(int, string, DateTime, Gender?, IDType?, string?, string?, string?, string?, KYCStatus?, DateTime?, DateTime?, DateTime?, bool, string?)` | 全項目指定時のマッピング | UT-SV-DTOCUSTOMER-001 |
| 2 | `ServerProject.DTOs.CustomerDto` | `SuccessDto(int, string, DateTime, Gender?, IDType?, string?, string?, string?, string?, KYCStatus?, DateTime?, DateTime?, DateTime?, bool, string?)` | 任意引数省略時の既定値 | UT-SV-DTOCUSTOMER-002 |
| 3 | `ServerProject.DTOs.CustomerDto` | `SuccessDto(int, string, DateTime, Gender?, IDType?, string?, string?, string?, string?, KYCStatus?, DateTime?, DateTime?, DateTime?, bool, string?)` | 明示 null と空文字の区別 | UT-SV-DTOCUSTOMER-003 |
| 4 | `ServerProject.DTOs.CustomerDto` | `Fail(int, string)` | InvalidCustomerData による失敗結果生成 | UT-SV-DTOCUSTOMER-004 |
| 5 | `ServerProject.DTOs.CustomerDto` | `Fail(int, string)` | CustomerNotFound による失敗結果生成 | UT-SV-DTOCUSTOMER-005 |
| 6 | `ServerProject.DTOs.CustomerDto` | `SuccessDto / Fail` | 複数回呼出し結果の独立性 | UT-SV-DTOCUSTOMER-006 |

対象ソース：`ServerProject/DTOs/CustomerDto.cs`。設計基準コミット上の現行実装、クラスの責務及び方針書 8.3.3 を仕様根拠とする。

参照箇所（設計基準コミット）：`ServerProject/Services/CustomerService.cs`。詳細：CustomerService.cs 129～186 行（特に 133、150、162～177 行）、CustomerErrorCode.cs、Gender.cs、IDType.cs、KYCStatus.cs。列挙型の定義は `ShareProject/ShareProject/Common/Enums/` 配下を参照する。利用側の業務判定そのものは本 UT の対象ではない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Success、Code、Message、CustomerId、Name、BirthDate、Gender、IDType、IDNumber、Address、Phone、Email、KYCStatus、CreatedAt、UpdateAt、DeletedAt、IsDeleted、DeletedReason の自動実装アクセサ | 単純な読み書きで独自処理なし。既存のプロパティ単位除外を維持する。 | 8.3.1、8.3.3 | ファクトリ実行後の公開 Getter で設定値及び意味のある初期値を確認する。独自の初期化・結果生成処理は対象内。 |
| 2 | DtoBase の全状態遷移 | 基底クラスの責務として別途検証済み。 | 8.3.3 | 第1回 DtoBase UT（6/6件合格）。本書は公開ファクトリからの状態設定結果を確認する。 |
| 3 | 業務処理の成否判定・エラーコード選択・入力妥当性・実データ生成 | DTO は与えられた結果及びデータを保持する責務。 | 2.1、6.3、8.3.3 | CustomerService 等の利用側 UT で確認する。 |
| 4 | JSON・HTTP ステータス・実通信・DB マッピング | DTO ファクトリ自体の責務外。 | 3、8.3.4 | Controller UT、Repository の利用側検証及び結合テストにて確認する。 |
| 5 | Enum 定義・未定義値の検証 | 定義は独立 UT 対象外。DTO に独自入力チェックなし。 | 8.3.9 | 定義済みコード・列挙値の引渡しを本書で確認する。 |
| 6 | Fail の0コード、非null契約への null、業務上無効なID等 | 独自入力検証がない。契約外入力を現行の正常仕様として固定しない。 | 7、8.3.3 | 利用側の入力検証を別途確認する。明示的に許容される null・既定値は本書の対象とする。 |

本クラスに独自条件分岐はなく、失敗結果の生成は例外発生ではない。既存のデータ契約及び除外設定を維持する。

SuccessDto は15個の値を対応するプロパティにマッピングする。省略可能な引数の既定値は null（IsDeleted のみ false）であり、Fail のコンストラクタ既定値（Name・IDNumber・Address・Phone・Email・DeletedReason は string.Empty、BirthDate は default(DateTime)）とは区別する。引数の明示 null と空文字を変換しないことも確認する。削除済み顧客を利用側が拒否する判定は CustomerService の責務であり、全項目マッピング検証の削除済みデータ（IsDeleted=true）は DTO 単体の確認用である。実在顧客情報は使用しない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | DTOs/CustomerDtoTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.DTOs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 第5章参照。固定値・合成データのみ（日時は DateTimeKind.Utc、トークン・秘密鍵はテスト専用値）。 |
| 共通依存先・分離方法 | 実クラスの静的ファクトリを使用する。外部依存なし、モック不要。 |
| その他の実行条件 | DB・HTTP・時計・カルチャ・テスト実行順序に依存しない。 |

各ケースは独立した [Fact] として実装済みである。正式実行及びバージョン管理は方針書 6.5 に従い、UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-DTOCUSTOMER-001 | CustomerDto | `SuccessDto(int, string, DateTime, Gender?, IDType?, string?, string?, string?, string?, KYCStatus?, DateTime?, DateTime?, DateTime?, bool, string?)` | 正常系（結果生成・値の保持） | 全項目指定時のマッピング | SuccessDto_AllValues_ReturnsMappedSuccessState |
| UT-SV-DTOCUSTOMER-002 | CustomerDto | `SuccessDto(int, string, DateTime, Gender?, IDType?, string?, string?, string?, string?, KYCStatus?, DateTime?, DateTime?, DateTime?, bool, string?)` | 正常系（結果生成・値の保持） | 任意引数省略時の既定値 | SuccessDto_OptionalArgumentsOmitted_ReturnsDefaultOptionalValues |
| UT-SV-DTOCUSTOMER-003 | CustomerDto | `SuccessDto(int, string, DateTime, Gender?, IDType?, string?, string?, string?, string?, KYCStatus?, DateTime?, DateTime?, DateTime?, bool, string?)` | 正常系（結果生成・値の保持） | 明示 null と空文字の区別 | SuccessDto_ExplicitNullAndEmptyValues_PreservesValues |
| UT-SV-DTOCUSTOMER-004 | CustomerDto | `Fail(int, string)` | 正常系（失敗結果生成） | InvalidCustomerData による失敗結果生成 | Fail_InvalidCustomerData_ReturnsFailureState |
| UT-SV-DTOCUSTOMER-005 | CustomerDto | `Fail(int, string)` | 正常系（失敗結果生成） | CustomerNotFound による失敗結果生成 | Fail_CustomerNotFound_ReturnsFailureState |
| UT-SV-DTOCUSTOMER-006 | CustomerDto | `SuccessDto / Fail` | 正常系（インスタンス独立性） | 複数回呼出し結果の独立性 | Factories_MultipleCalls_ReturnIndependentResults |

合計：6件（6件合格、失敗0件、スキップ0件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、DTOCUSTOMER を CustomerDto のモジュール略称とする。
- テストケース ID と個別 [Fact] を1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DTOCUSTOMER-001：全項目指定時のマッピング

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.CustomerDto` |
| テスト対象メソッド | `SuccessDto(int, string, DateTime, Gender?, IDType?, string?, string?, string?, string?, KYCStatus?, DateTime?, DateTime?, DateTime?, bool, string?)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 15項目が対応するプロパティにそのまま設定され、特に作成・更新・削除日が取り違えられないことを確認する。 |
| 対応テストコード | `DTOs/CustomerDtoTests.cs` / `CustomerDtoTests` / `SuccessDto_AllValues_ReturnsMappedSuccessState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var birthDate1 = new DateTime(1990, 3, 11, 0, 0, 0, DateTimeKind.Utc);
var createdAt = new DateTime(2025, 3, 1, 9, 0, 0, DateTimeKind.Utc);
var updatedAt = new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);
var deletedAt = new DateTime(2026, 12, 1, 16, 0, 0, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = CustomerDto.SuccessDto(
    101,
    "Test Customer A",
    birthDate1,
    Gender.female,
    IDType.Passport,
    "TEST-PASSPORT-A",
    "Test Address A",
    "000-0000-0001",
    "customer-a@example.test",
    KYCStatus.Passed,
    createdAt,
    updatedAt,
    deletedAt,
    true,
    "Test removal reason");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `CustomerDto` | `Assert.IsType<CustomerDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.CustomerId` | `101` | `Assert.Equal(101, dto.CustomerId)` |
| 6 | `dto.Name` | `"Test Customer A"` | `Assert.Equal("Test Customer A", dto.Name)` |
| 7 | `dto.BirthDate` | `birthDate1` | `Assert.Equal(birthDate1, dto.BirthDate)` |
| 8 | `dto.Gender` | `Gender.female` | `Assert.Equal(Gender.female, dto.Gender)` |
| 9 | `dto.IDType` | `IDType.Passport` | `Assert.Equal(IDType.Passport, dto.IDType)` |
| 10 | `dto.IDNumber` | `"TEST-PASSPORT-A"` | `Assert.Equal("TEST-PASSPORT-A", dto.IDNumber)` |
| 11 | `dto.Address` | `"Test Address A"` | `Assert.Equal("Test Address A", dto.Address)` |
| 12 | `dto.Phone` | `"000-0000-0001"` | `Assert.Equal("000-0000-0001", dto.Phone)` |
| 13 | `dto.Email` | `"customer-a@example.test"` | `Assert.Equal("customer-a@example.test", dto.Email)` |
| 14 | `dto.KYCStatus` | `KYCStatus.Passed` | `Assert.Equal(KYCStatus.Passed, dto.KYCStatus)` |
| 15 | `dto.CreatedAt` | `createdAt` | `Assert.Equal(createdAt, dto.CreatedAt)` |
| 16 | `dto.UpdateAt` | `updatedAt` | `Assert.Equal(updatedAt, dto.UpdateAt)` |
| 17 | `dto.DeletedAt` | `deletedAt` | `Assert.Equal(deletedAt, dto.DeletedAt)` |
| 18 | `dto.IsDeleted` | `true` | `Assert.True(dto.IsDeleted)` |
| 19 | `dto.DeletedReason` | `"Test removal reason"` | `Assert.Equal("Test removal reason", dto.DeletedReason)` |
| 20 | `dto.BirthDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.BirthDate.Kind)` |
| 21 | `dto.CreatedAt?.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.CreatedAt?.Kind)` |
| 22 | `dto.UpdateAt?.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.UpdateAt?.Kind)` |
| 23 | `dto.DeletedAt?.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.DeletedAt?.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-DTOCUSTOMER-002：任意引数省略時の既定値

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.CustomerDto` |
| テスト対象メソッド | `SuccessDto(int, string, DateTime, Gender?, IDType?, string?, string?, string?, string?, KYCStatus?, DateTime?, DateTime?, DateTime?, bool, string?)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 必須3項目を保持し、任意項目は null（IsDeleted は false）となることを確認する。 |
| 対応テストコード | `DTOs/CustomerDtoTests.cs` / `CustomerDtoTests` / `SuccessDto_OptionalArgumentsOmitted_ReturnsDefaultOptionalValues` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var birthDate2 = new DateTime(1995, 6, 12, 0, 0, 0, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = CustomerDto.SuccessDto(202, "Test Customer B", birthDate2);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `CustomerDto` | `Assert.IsType<CustomerDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.CustomerId` | `202` | `Assert.Equal(202, dto.CustomerId)` |
| 6 | `dto.Name` | `"Test Customer B"` | `Assert.Equal("Test Customer B", dto.Name)` |
| 7 | `dto.BirthDate` | `birthDate2` | `Assert.Equal(birthDate2, dto.BirthDate)` |
| 8 | `dto.Gender` | `null` | `Assert.Null(dto.Gender)` |
| 9 | `dto.IDType` | `null` | `Assert.Null(dto.IDType)` |
| 10 | `dto.IDNumber` | `null` | `Assert.Null(dto.IDNumber)` |
| 11 | `dto.Address` | `null` | `Assert.Null(dto.Address)` |
| 12 | `dto.Phone` | `null` | `Assert.Null(dto.Phone)` |
| 13 | `dto.Email` | `null` | `Assert.Null(dto.Email)` |
| 14 | `dto.KYCStatus` | `null` | `Assert.Null(dto.KYCStatus)` |
| 15 | `dto.CreatedAt` | `null` | `Assert.Null(dto.CreatedAt)` |
| 16 | `dto.UpdateAt` | `null` | `Assert.Null(dto.UpdateAt)` |
| 17 | `dto.DeletedAt` | `null` | `Assert.Null(dto.DeletedAt)` |
| 18 | `dto.IsDeleted` | `false` | `Assert.False(dto.IsDeleted)` |
| 19 | `dto.DeletedReason` | `null` | `Assert.Null(dto.DeletedReason)` |
| 20 | `dto.BirthDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.BirthDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-DTOCUSTOMER-003：明示 null と空文字の区別

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.CustomerDto` |
| テスト対象メソッド | `SuccessDto(int, string, DateTime, Gender?, IDType?, string?, string?, string?, string?, KYCStatus?, DateTime?, DateTime?, DateTime?, bool, string?)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 任意引数に明示した null、空文字及び列挙値を混同せず保持することを確認する。 |
| 対応テストコード | `DTOs/CustomerDtoTests.cs` / `CustomerDtoTests` / `SuccessDto_ExplicitNullAndEmptyValues_PreservesValues` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var birthDate3 = new DateTime(1998, 7, 15, 0, 0, 0, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = CustomerDto.SuccessDto(303, "Test Customer C", birthDate3,
    gender: Gender.male, idType: null, idNumber: string.Empty,
    address: null, phone: string.Empty, email: null,
    kycStatus: KYCStatus.Unreviewed, createdAt: null, updateAt: null,
    deletedAt: null, isDeleted: false, deletedReason: string.Empty);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `CustomerDto` | `Assert.IsType<CustomerDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.CustomerId` | `303` | `Assert.Equal(303, dto.CustomerId)` |
| 6 | `dto.Name` | `"Test Customer C"` | `Assert.Equal("Test Customer C", dto.Name)` |
| 7 | `dto.BirthDate` | `birthDate3` | `Assert.Equal(birthDate3, dto.BirthDate)` |
| 8 | `dto.Gender` | `Gender.male` | `Assert.Equal(Gender.male, dto.Gender)` |
| 9 | `dto.IDType` | `null` | `Assert.Null(dto.IDType)` |
| 10 | `dto.IDNumber` | `string.Empty` | `Assert.Equal(string.Empty, dto.IDNumber)` |
| 11 | `dto.Address` | `null` | `Assert.Null(dto.Address)` |
| 12 | `dto.Phone` | `string.Empty` | `Assert.Equal(string.Empty, dto.Phone)` |
| 13 | `dto.Email` | `null` | `Assert.Null(dto.Email)` |
| 14 | `dto.KYCStatus` | `KYCStatus.Unreviewed` | `Assert.Equal(KYCStatus.Unreviewed, dto.KYCStatus)` |
| 15 | `dto.CreatedAt` | `null` | `Assert.Null(dto.CreatedAt)` |
| 16 | `dto.UpdateAt` | `null` | `Assert.Null(dto.UpdateAt)` |
| 17 | `dto.DeletedAt` | `null` | `Assert.Null(dto.DeletedAt)` |
| 18 | `dto.IsDeleted` | `false` | `Assert.False(dto.IsDeleted)` |
| 19 | `dto.DeletedReason` | `string.Empty` | `Assert.Equal(string.Empty, dto.DeletedReason)` |
| 20 | `dto.BirthDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, dto.BirthDate.Kind)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-DTOCUSTOMER-004：InvalidCustomerData による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.CustomerDto` |
| テスト対象メソッド | `Fail(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定エラーコード・メッセージを保持し、成功時専用の値を既定状態に保つことを確認する。 |
| 対応テストコード | `DTOs/CustomerDtoTests.cs` / `CustomerDtoTests` / `Fail_InvalidCustomerData_ReturnsFailureState` |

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
var dto = CustomerDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Customer ID must be a positive integer.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `CustomerDto` | `Assert.IsType<CustomerDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `1002` | `Assert.Equal(1002, dto.Code)` |
| 4 | `dto.Message` | `"Customer ID must be a positive integer."` | `Assert.Equal("Customer ID must be a positive integer.", dto.Message)` |
| 5 | `dto.CustomerId` | `0` | `Assert.Equal(0, dto.CustomerId)` |
| 6 | `dto.Name` | `string.Empty` | `Assert.Equal(string.Empty, dto.Name)` |
| 7 | `dto.BirthDate` | `default(DateTime)` | `Assert.Equal(default(DateTime), dto.BirthDate)` |
| 8 | `dto.Gender` | `null` | `Assert.Null(dto.Gender)` |
| 9 | `dto.IDType` | `null` | `Assert.Null(dto.IDType)` |
| 10 | `dto.IDNumber` | `string.Empty` | `Assert.Equal(string.Empty, dto.IDNumber)` |
| 11 | `dto.Address` | `string.Empty` | `Assert.Equal(string.Empty, dto.Address)` |
| 12 | `dto.Phone` | `string.Empty` | `Assert.Equal(string.Empty, dto.Phone)` |
| 13 | `dto.Email` | `string.Empty` | `Assert.Equal(string.Empty, dto.Email)` |
| 14 | `dto.KYCStatus` | `null` | `Assert.Null(dto.KYCStatus)` |
| 15 | `dto.CreatedAt` | `null` | `Assert.Null(dto.CreatedAt)` |
| 16 | `dto.UpdateAt` | `null` | `Assert.Null(dto.UpdateAt)` |
| 17 | `dto.DeletedAt` | `null` | `Assert.Null(dto.DeletedAt)` |
| 18 | `dto.IsDeleted` | `false` | `Assert.False(dto.IsDeleted)` |
| 19 | `dto.DeletedReason` | `string.Empty` | `Assert.Equal(string.Empty, dto.DeletedReason)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.5 UT-SV-DTOCUSTOMER-005：CustomerNotFound による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.CustomerDto` |
| テスト対象メソッド | `Fail(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定エラーコード・メッセージを保持し、成功時専用の値を既定状態に保つことを確認する。 |
| 対応テストコード | `DTOs/CustomerDtoTests.cs` / `CustomerDtoTests` / `Fail_CustomerNotFound_ReturnsFailureState` |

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
var dto = CustomerDto.Fail((int)CustomerErrorCode.CustomerNotFound, "Invalid Customer ID.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `CustomerDto` | `Assert.IsType<CustomerDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `1001` | `Assert.Equal(1001, dto.Code)` |
| 4 | `dto.Message` | `"Invalid Customer ID."` | `Assert.Equal("Invalid Customer ID.", dto.Message)` |
| 5 | `dto.CustomerId` | `0` | `Assert.Equal(0, dto.CustomerId)` |
| 6 | `dto.Name` | `string.Empty` | `Assert.Equal(string.Empty, dto.Name)` |
| 7 | `dto.BirthDate` | `default(DateTime)` | `Assert.Equal(default(DateTime), dto.BirthDate)` |
| 8 | `dto.Gender` | `null` | `Assert.Null(dto.Gender)` |
| 9 | `dto.IDType` | `null` | `Assert.Null(dto.IDType)` |
| 10 | `dto.IDNumber` | `string.Empty` | `Assert.Equal(string.Empty, dto.IDNumber)` |
| 11 | `dto.Address` | `string.Empty` | `Assert.Equal(string.Empty, dto.Address)` |
| 12 | `dto.Phone` | `string.Empty` | `Assert.Equal(string.Empty, dto.Phone)` |
| 13 | `dto.Email` | `string.Empty` | `Assert.Equal(string.Empty, dto.Email)` |
| 14 | `dto.KYCStatus` | `null` | `Assert.Null(dto.KYCStatus)` |
| 15 | `dto.CreatedAt` | `null` | `Assert.Null(dto.CreatedAt)` |
| 16 | `dto.UpdateAt` | `null` | `Assert.Null(dto.UpdateAt)` |
| 17 | `dto.DeletedAt` | `null` | `Assert.Null(dto.DeletedAt)` |
| 18 | `dto.IsDeleted` | `false` | `Assert.False(dto.IsDeleted)` |
| 19 | `dto.DeletedReason` | `string.Empty` | `Assert.Equal(string.Empty, dto.DeletedReason)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.6 UT-SV-DTOCUSTOMER-006：複数回呼出し結果の独立性

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.CustomerDto` |
| テスト対象メソッド | `SuccessDto / Fail` |
| テスト観点 | 正常系（インスタンス独立性） |
| 検証目的・仕様根拠 | 全項目指定と任意項目省略の成功結果、異なる失敗結果が相互に影響しないことを確認する。 |
| 対応テストコード | `DTOs/CustomerDtoTests.cs` / `CustomerDtoTests` / `Factories_MultipleCalls_ReturnIndependentResults` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var birthDate1 = new DateTime(1990, 3, 11, 0, 0, 0, DateTimeKind.Utc);
var createdAt = new DateTime(2025, 3, 1, 9, 0, 0, DateTimeKind.Utc);
var updatedAt = new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);
var deletedAt = new DateTime(2026, 12, 1, 16, 0, 0, DateTimeKind.Utc);
var birthDate2 = new DateTime(1995, 6, 12, 0, 0, 0, DateTimeKind.Utc);
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var s1 = CustomerDto.SuccessDto(
    101,
    "Test Customer A",
    birthDate1,
    Gender.female,
    IDType.Passport,
    "TEST-PASSPORT-A",
    "Test Address A",
    "000-0000-0001",
    "customer-a@example.test",
    KYCStatus.Passed,
    createdAt,
    updatedAt,
    deletedAt,
    true,
    "Test removal reason");
var f1 = CustomerDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Customer ID must be a positive integer.");
var s2 = CustomerDto.SuccessDto(202, "Test Customer B", birthDate2);
var f2 = CustomerDto.Fail((int)CustomerErrorCode.CustomerNotFound, "Invalid Customer ID.");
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
| 7 | `s1 の戻り値型` | `CustomerDto` | `Assert.IsType<CustomerDto>(s1)` |
| 8 | `s1.Success` | `true` | `Assert.True(s1.Success)` |
| 9 | `s1.Code` | `0` | `Assert.Equal(0, s1.Code)` |
| 10 | `s1.Message` | `null` | `Assert.Null(s1.Message)` |
| 11 | `s1.CustomerId` | `101` | `Assert.Equal(101, s1.CustomerId)` |
| 12 | `s1.Name` | `"Test Customer A"` | `Assert.Equal("Test Customer A", s1.Name)` |
| 13 | `s1.BirthDate` | `birthDate1` | `Assert.Equal(birthDate1, s1.BirthDate)` |
| 14 | `s1.Gender` | `Gender.female` | `Assert.Equal(Gender.female, s1.Gender)` |
| 15 | `s1.IDType` | `IDType.Passport` | `Assert.Equal(IDType.Passport, s1.IDType)` |
| 16 | `s1.IDNumber` | `"TEST-PASSPORT-A"` | `Assert.Equal("TEST-PASSPORT-A", s1.IDNumber)` |
| 17 | `s1.Address` | `"Test Address A"` | `Assert.Equal("Test Address A", s1.Address)` |
| 18 | `s1.Phone` | `"000-0000-0001"` | `Assert.Equal("000-0000-0001", s1.Phone)` |
| 19 | `s1.Email` | `"customer-a@example.test"` | `Assert.Equal("customer-a@example.test", s1.Email)` |
| 20 | `s1.KYCStatus` | `KYCStatus.Passed` | `Assert.Equal(KYCStatus.Passed, s1.KYCStatus)` |
| 21 | `s1.CreatedAt` | `createdAt` | `Assert.Equal(createdAt, s1.CreatedAt)` |
| 22 | `s1.UpdateAt` | `updatedAt` | `Assert.Equal(updatedAt, s1.UpdateAt)` |
| 23 | `s1.DeletedAt` | `deletedAt` | `Assert.Equal(deletedAt, s1.DeletedAt)` |
| 24 | `s1.IsDeleted` | `true` | `Assert.True(s1.IsDeleted)` |
| 25 | `s1.DeletedReason` | `"Test removal reason"` | `Assert.Equal("Test removal reason", s1.DeletedReason)` |
| 26 | `s1.BirthDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.BirthDate.Kind)` |
| 27 | `s1.CreatedAt?.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.CreatedAt?.Kind)` |
| 28 | `s1.UpdateAt?.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.UpdateAt?.Kind)` |
| 29 | `s1.DeletedAt?.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s1.DeletedAt?.Kind)` |
| 30 | `f1 の戻り値型` | `CustomerDto` | `Assert.IsType<CustomerDto>(f1)` |
| 31 | `f1.Success` | `false` | `Assert.False(f1.Success)` |
| 32 | `f1.Code` | `1002` | `Assert.Equal(1002, f1.Code)` |
| 33 | `f1.Message` | `"Customer ID must be a positive integer."` | `Assert.Equal("Customer ID must be a positive integer.", f1.Message)` |
| 34 | `f1.CustomerId` | `0` | `Assert.Equal(0, f1.CustomerId)` |
| 35 | `f1.Name` | `string.Empty` | `Assert.Equal(string.Empty, f1.Name)` |
| 36 | `f1.BirthDate` | `default(DateTime)` | `Assert.Equal(default(DateTime), f1.BirthDate)` |
| 37 | `f1.Gender` | `null` | `Assert.Null(f1.Gender)` |
| 38 | `f1.IDType` | `null` | `Assert.Null(f1.IDType)` |
| 39 | `f1.IDNumber` | `string.Empty` | `Assert.Equal(string.Empty, f1.IDNumber)` |
| 40 | `f1.Address` | `string.Empty` | `Assert.Equal(string.Empty, f1.Address)` |
| 41 | `f1.Phone` | `string.Empty` | `Assert.Equal(string.Empty, f1.Phone)` |
| 42 | `f1.Email` | `string.Empty` | `Assert.Equal(string.Empty, f1.Email)` |
| 43 | `f1.KYCStatus` | `null` | `Assert.Null(f1.KYCStatus)` |
| 44 | `f1.CreatedAt` | `null` | `Assert.Null(f1.CreatedAt)` |
| 45 | `f1.UpdateAt` | `null` | `Assert.Null(f1.UpdateAt)` |
| 46 | `f1.DeletedAt` | `null` | `Assert.Null(f1.DeletedAt)` |
| 47 | `f1.IsDeleted` | `false` | `Assert.False(f1.IsDeleted)` |
| 48 | `f1.DeletedReason` | `string.Empty` | `Assert.Equal(string.Empty, f1.DeletedReason)` |
| 49 | `s2 の戻り値型` | `CustomerDto` | `Assert.IsType<CustomerDto>(s2)` |
| 50 | `s2.Success` | `true` | `Assert.True(s2.Success)` |
| 51 | `s2.Code` | `0` | `Assert.Equal(0, s2.Code)` |
| 52 | `s2.Message` | `null` | `Assert.Null(s2.Message)` |
| 53 | `s2.CustomerId` | `202` | `Assert.Equal(202, s2.CustomerId)` |
| 54 | `s2.Name` | `"Test Customer B"` | `Assert.Equal("Test Customer B", s2.Name)` |
| 55 | `s2.BirthDate` | `birthDate2` | `Assert.Equal(birthDate2, s2.BirthDate)` |
| 56 | `s2.Gender` | `null` | `Assert.Null(s2.Gender)` |
| 57 | `s2.IDType` | `null` | `Assert.Null(s2.IDType)` |
| 58 | `s2.IDNumber` | `null` | `Assert.Null(s2.IDNumber)` |
| 59 | `s2.Address` | `null` | `Assert.Null(s2.Address)` |
| 60 | `s2.Phone` | `null` | `Assert.Null(s2.Phone)` |
| 61 | `s2.Email` | `null` | `Assert.Null(s2.Email)` |
| 62 | `s2.KYCStatus` | `null` | `Assert.Null(s2.KYCStatus)` |
| 63 | `s2.CreatedAt` | `null` | `Assert.Null(s2.CreatedAt)` |
| 64 | `s2.UpdateAt` | `null` | `Assert.Null(s2.UpdateAt)` |
| 65 | `s2.DeletedAt` | `null` | `Assert.Null(s2.DeletedAt)` |
| 66 | `s2.IsDeleted` | `false` | `Assert.False(s2.IsDeleted)` |
| 67 | `s2.DeletedReason` | `null` | `Assert.Null(s2.DeletedReason)` |
| 68 | `s2.BirthDate.Kind` | `DateTimeKind.Utc` | `Assert.Equal(DateTimeKind.Utc, s2.BirthDate.Kind)` |
| 69 | `f2 の戻り値型` | `CustomerDto` | `Assert.IsType<CustomerDto>(f2)` |
| 70 | `f2.Success` | `false` | `Assert.False(f2.Success)` |
| 71 | `f2.Code` | `1001` | `Assert.Equal(1001, f2.Code)` |
| 72 | `f2.Message` | `"Invalid Customer ID."` | `Assert.Equal("Invalid Customer ID.", f2.Message)` |
| 73 | `f2.CustomerId` | `0` | `Assert.Equal(0, f2.CustomerId)` |
| 74 | `f2.Name` | `string.Empty` | `Assert.Equal(string.Empty, f2.Name)` |
| 75 | `f2.BirthDate` | `default(DateTime)` | `Assert.Equal(default(DateTime), f2.BirthDate)` |
| 76 | `f2.Gender` | `null` | `Assert.Null(f2.Gender)` |
| 77 | `f2.IDType` | `null` | `Assert.Null(f2.IDType)` |
| 78 | `f2.IDNumber` | `string.Empty` | `Assert.Equal(string.Empty, f2.IDNumber)` |
| 79 | `f2.Address` | `string.Empty` | `Assert.Equal(string.Empty, f2.Address)` |
| 80 | `f2.Phone` | `string.Empty` | `Assert.Equal(string.Empty, f2.Phone)` |
| 81 | `f2.Email` | `string.Empty` | `Assert.Equal(string.Empty, f2.Email)` |
| 82 | `f2.KYCStatus` | `null` | `Assert.Null(f2.KYCStatus)` |
| 83 | `f2.CreatedAt` | `null` | `Assert.Null(f2.CreatedAt)` |
| 84 | `f2.UpdateAt` | `null` | `Assert.Null(f2.UpdateAt)` |
| 85 | `f2.DeletedAt` | `null` | `Assert.Null(f2.DeletedAt)` |
| 86 | `f2.IsDeleted` | `false` | `Assert.False(f2.IsDeleted)` |
| 87 | `f2.DeletedReason` | `string.Empty` | `Assert.Equal(string.Empty, f2.DeletedReason)` |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（分岐対象なし） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 公開ファクトリの生成処理及び測定対象初期化式を対象とする。既存のプロパティ単位除外を変更しない。 |

事前測定は 2026/12/31 23:25:50～23:25:57 の提供済み統合 HTML に基づく。実装後の提供カバレッジ結果画面で以下の実測値を確認した。

| 測定項目 | 実測値 | 達成判定 |
|---|---|---|
| 行カバレッジ | 33/33（100%、未実行0行） | 達成 |
| 分岐カバレッジ | 0/0（N/A） | 対象分岐なし |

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

設計レビュー了承及び実施結果の確認により、本仕様書をクラス単位で Ver.1.0（確定）とする。DTOs 全体の段階的品質評価及び正式 Evidence の確認は今回の確定範囲に含めない。

### 7.1 確定結果

| 項目 | 内容 |
|---|---|
| 確定日 | 2027/01/01 |
| UT 実施結果 | 6/6件合格、失敗・スキップ0件 |
| 回帰結果 | 全476/476件合格（ShareProject 61件、ServerProject 415件、うち DTOs 累計87件・第3回24件）、失敗・スキップ0件 |
| 行カバレッジ | 33/33（100%） |
| 分岐カバレッジ | 0/0（N/A、対象分岐なし） |
| 対応 UT コード | `ServerProject.Tests/DTOs/CustomerDtoTests.cs` |
| 確認根拠 | ユーザー提供の Visual Studio テストエクスプローラー及びカバレッジ結果画面（クラス別集計） |
| 正式 Evidence | DTOs 全対象 UT 完了後に一括登録・内容確認予定 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

テストエクスプローラーで全476件合格（失敗0、スキップ0、全体所要3.5秒）、本クラスのテストグループ全6件合格を確認した。カバレッジ結果画面では本クラスの行 33/33、分岐 0/0 を確認した。個別 Assert の実測値、正式測定実行 ID、Evidence ZIP の内容、テスト実行と測定の同一性及び Git 登録は未確認であり、DTOs 全対象 UT 完了後の Evidence 確認及び正式実行コミット確認で管理する。

実際のテスト結果及び Evidence は単体テスト結果報告書、実測カバレッジはカバレッジ報告書に DTOs 全対象 UT 完了後に一括反映する。DTOs 第3回は実施上の分割単位であり、正式な段階的品質評価は DTOs ディレクトリ全体に対し方針書 9.1 に従い実施する。利用側 UT・結合テストによる代替検証は継続管理する。