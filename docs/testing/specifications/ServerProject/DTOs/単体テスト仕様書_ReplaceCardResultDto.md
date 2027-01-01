# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（ReplaceCardResultDto） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | ReplaceCardResultDto |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/01 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 44a08a3cad000f48c7ada15b844ac64d84f46bb3 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/01 | 初版作成（DTOs 第4回、テスト設計案） |
| Ver.1.0 | 2027/01/01 | 仕様書レビュー了承、UT 実装及び 4/4 件合格、行 15/15・分岐 0/0（N/A）の画面確認によりクラス単位で確定。Evidence・両報告書は DTOs 全対象完了後に一括反映。 |

## 1. 目的

カード再発行（交換）結果を表す DTO の公開ファクトリメソッドが、共通の成功・失敗契約に従い、指定値を保持する新規オブジェクトを生成することを確認する。

本書は単体テスト方針書 Ver.0.5 に従って作成する。失敗結果 DTO の生成自体は正常系として扱い、業務上の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.DTOs.ReplaceCardResultDto` | `SuccessDto(long, CardDto)` | 成功結果と旧カード ID、新カード参照及び値の保持 | UT-SV-DTOREPLACECARD-001 |
| 2 | `ServerProject.DTOs.ReplaceCardResultDto` | `Failure(int, string)` | CardAlreadyReplaced による失敗結果生成 | UT-SV-DTOREPLACECARD-002 |
| 3 | `ServerProject.DTOs.ReplaceCardResultDto` | `Failure(int, string)` | CardNumberConflict による失敗結果生成 | UT-SV-DTOREPLACECARD-003 |
| 4 | `ServerProject.DTOs.ReplaceCardResultDto` | `SuccessDto / Failure` | 複数回呼出し結果の独立性 | UT-SV-DTOREPLACECARD-004 |

対象ソース：`ServerProject/DTOs/ReplaceCardResultDto.cs`。設計基準コミット上の現行実装、クラスの責務及び方針書 8.3.3 を仕様根拠とする。

参照箇所（設計基準コミット）：`ServerProject/Services/CardService.cs` の 994、906、1001 行及び `ShareProject/ShareProject/Common/Enums/ErrorCode/CardErrorCode.cs`。利用側の業務判定そのものは本 UT の対象ではない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Success、Code、Message、OldCardId、Card の自動実装アクセサ | 単純な読み書きで独自処理なし。既存のプロパティ単位除外を維持する。 | 8.3.1、8.3.3 | ファクトリ実行後の公開 Getter で設定値及び意味のある初期値を確認する。独自の初期化・結果生成処理は対象内。 |
| 2 | DtoBase の全状態遷移 | 基底クラスの責務として別途検証済み。 | 8.3.3 | 第1回 DtoBase UT（6/6件合格）。本書は公開ファクトリからの状態設定結果を確認する。 |
| 3 | 業務処理の成否判定・エラーコード選択・入力妥当性・実データ生成 | DTO は与えられた結果及びデータを保持する責務。 | 2.1、6.3、8.3.3 | CardService 等の利用側 UT でカード所有権・状態遷移・PIN 検証・カード番号生成及びマスキング等を責務に従い確認する。 |
| 4 | JSON・HTTP ステータス・実通信・DB マッピング | DTO ファクトリ自体の責務外。 | 3、8.3.4 | CardController UT で成功・失敗の応答分離（失敗時に有効なカード情報として返却しないこと）を確認し、Repository 利用側検証及び結合テストで実 DB・実通信を確認する。 |
| 5 | Enum 定義・未定義値の検証 | 定義は独立 UT 対象外。DTO に独自入力チェックなし。 | 8.3.9 | 定義済みコード・列挙値の引渡しを本書で確認する。 |
| 6 | Failure の0コード、非null契約への null、業務上無効な ID 等 | 独自入力検証がない。契約外入力を現行の正常仕様として固定しない。 | 7、8.3.3 | 利用側の入力検証を別途確認する。明示的に許容される既定値は本書の対象とする。 |
| 7 | CardDto の独立 UT | データ保持専用クラスとしてクラス単位で除外済み。 | 8.3.3 | 本クラスのファクトリ経由で同一参照・値保持・失敗時の初期値及びインスタンス独立性を確認する。CardService のマッピングは利用側 UT。 |

本クラスに独自条件分岐はなく、失敗結果の生成は例外発生ではない。既存のデータ契約及び除外設定を維持する。

失敗時の CardStatus.Active は列挙型の既定値であり、実カードの有効性又は業務処理成功を意味しない。 Card の初期化式によって新規 CardDto が生成される。CardType.Debit も既定値であり、カードが発行されたことを意味しない。 利用側は Success を先に判定し、失敗時に成功用データを有効なカード情報として扱わないことを CardController UT で確認する。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | DTOs/ReplaceCardResultDtoTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.DTOs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 第5章参照。固定値・合成データのみ。実在カード番号、PIN は使用しない。 |
| 共通依存先・分離方法 | 実クラスの静的ファクトリを使用する。外部依存なし、モック不要。 |
| その他の実行条件 | DB・HTTP・時計・カルチャ・テスト実行順序に依存しない。 |

各ケースは独立した [Fact] として実装済みである。正式実行及びバージョン管理は方針書 6.5 に従い、UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-DTOREPLACECARD-001 | ReplaceCardResultDto | `SuccessDto(long, CardDto)` | 正常系（結果生成・値の保持） | 成功結果と旧カード ID、新カード参照及び値の保持 | SuccessDto_ValidCard_ReturnsSuccessState |
| UT-SV-DTOREPLACECARD-002 | ReplaceCardResultDto | `Failure(int, string)` | 正常系（失敗結果生成） | CardAlreadyReplaced による失敗結果生成 | Failure_CardAlreadyReplaced_ReturnsFailureState |
| UT-SV-DTOREPLACECARD-003 | ReplaceCardResultDto | `Failure(int, string)` | 正常系（失敗結果生成） | CardNumberConflict による失敗結果生成 | Failure_CardNumberConflict_ReturnsFailureState |
| UT-SV-DTOREPLACECARD-004 | ReplaceCardResultDto | `SuccessDto / Failure` | 正常系（インスタンス独立性） | 複数回呼出し結果の独立性 | Factories_MultipleCalls_ReturnIndependentResults |

合計：4件（4件合格、失敗0件、スキップ0件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、DTOREPLACECARD を ReplaceCardResultDto のモジュール略称とする。
- テストケース ID と個別 [Fact] を1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DTOREPLACECARD-001：成功結果と旧カード ID、新カード参照及び値の保持

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ReplaceCardResultDto` |
| テスト対象メソッド | `SuccessDto(long, CardDto)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 成功状態と指定されたデータを正しく保持する。 CardDto はコピーではなく同一参照を保持し、全データ項目が変化しないことを確認する。 |
| 対応テストコード | `DTOs/ReplaceCardResultDtoTests.cs` / `ReplaceCardResultDtoTests` / `SuccessDto_ValidCard_ReturnsSuccessState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var cardA = new CardDto
{
    CardId = 3000000001L,
    AccountId = 8001L,
    MaskedCardNumber = "**** **** **** 1234",
    ExpiryYear = 2030,
    ExpiryMonth = 6,
    CardType = CardType.ATM,
    Status = CardStatus.Active
};
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = ReplaceCardResultDto.SuccessDto(4000000001L, cardA);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `ReplaceCardResultDto` | `Assert.IsType<ReplaceCardResultDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.OldCardId` | `4000000001L` | `Assert.Equal(4000000001L, dto.OldCardId)` |
| 6 | `dto.Card` | null ではない | `Assert.NotNull(dto.Card)` |
| 7 | `dto.Card / cardA のインスタンス` | 同一インスタンス | `Assert.Same(dto.Card, cardA)` |
| 8 | `dto.Card.CardId` | `3000000001L` | `Assert.Equal(3000000001L, dto.Card.CardId)` |
| 9 | `dto.Card.AccountId` | `8001L` | `Assert.Equal(8001L, dto.Card.AccountId)` |
| 10 | `dto.Card.MaskedCardNumber` | `"**** **** **** 1234"` | `Assert.Equal("**** **** **** 1234", dto.Card.MaskedCardNumber)` |
| 11 | `dto.Card.ExpiryYear` | `(short)2030` | `Assert.Equal((short)2030, dto.Card.ExpiryYear)` |
| 12 | `dto.Card.ExpiryMonth` | `(short)6` | `Assert.Equal((short)6, dto.Card.ExpiryMonth)` |
| 13 | `dto.Card.CardType` | `CardType.ATM` | `Assert.Equal(CardType.ATM, dto.Card.CardType)` |
| 14 | `dto.Card.Status` | `CardStatus.Active` | `Assert.Equal(CardStatus.Active, dto.Card.Status)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-DTOREPLACECARD-002：CardAlreadyReplaced による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ReplaceCardResultDto` |
| テスト対象メソッド | `Failure(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定したエラーコード・メッセージ及び業務データの初期状態を確認する。 |
| 対応テストコード | `DTOs/ReplaceCardResultDtoTests.cs` / `ReplaceCardResultDtoTests` / `Failure_CardAlreadyReplaced_ReturnsFailureState` |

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
var dto = ReplaceCardResultDto.Failure((int)CardErrorCode.CardAlreadyReplaced, "The card has already been replaced.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `ReplaceCardResultDto` | `Assert.IsType<ReplaceCardResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `5031` | `Assert.Equal(5031, dto.Code)` |
| 4 | `dto.Message` | `"The card has already been replaced."` | `Assert.Equal("The card has already been replaced.", dto.Message)` |
| 5 | `dto.OldCardId` | `0L` | `Assert.Equal(0L, dto.OldCardId)` |
| 6 | `dto.Card` | null ではない | `Assert.NotNull(dto.Card)` |
| 7 | `dto.Card.CardId` | `0L` | `Assert.Equal(0L, dto.Card.CardId)` |
| 8 | `dto.Card.AccountId` | `0L` | `Assert.Equal(0L, dto.Card.AccountId)` |
| 9 | `dto.Card.MaskedCardNumber` | `string.Empty` | `Assert.Equal(string.Empty, dto.Card.MaskedCardNumber)` |
| 10 | `dto.Card.ExpiryYear` | `(short)0` | `Assert.Equal((short)0, dto.Card.ExpiryYear)` |
| 11 | `dto.Card.ExpiryMonth` | `(short)0` | `Assert.Equal((short)0, dto.Card.ExpiryMonth)` |
| 12 | `dto.Card.CardType` | `CardType.Debit` | `Assert.Equal(CardType.Debit, dto.Card.CardType)` |
| 13 | `dto.Card.Status` | `CardStatus.Active` | `Assert.Equal(CardStatus.Active, dto.Card.Status)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-DTOREPLACECARD-003：CardNumberConflict による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ReplaceCardResultDto` |
| テスト対象メソッド | `Failure(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 別のエラーコード・メッセージでも失敗結果の契約が維持されることを確認する。 |
| 対応テストコード | `DTOs/ReplaceCardResultDtoTests.cs` / `ReplaceCardResultDtoTests` / `Failure_CardNumberConflict_ReturnsFailureState` |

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
var dto = ReplaceCardResultDto.Failure((int)CardErrorCode.CardNumberConflict, "The generated card number already exists.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `ReplaceCardResultDto` | `Assert.IsType<ReplaceCardResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `5013` | `Assert.Equal(5013, dto.Code)` |
| 4 | `dto.Message` | `"The generated card number already exists."` | `Assert.Equal("The generated card number already exists.", dto.Message)` |
| 5 | `dto.OldCardId` | `0L` | `Assert.Equal(0L, dto.OldCardId)` |
| 6 | `dto.Card` | null ではない | `Assert.NotNull(dto.Card)` |
| 7 | `dto.Card.CardId` | `0L` | `Assert.Equal(0L, dto.Card.CardId)` |
| 8 | `dto.Card.AccountId` | `0L` | `Assert.Equal(0L, dto.Card.AccountId)` |
| 9 | `dto.Card.MaskedCardNumber` | `string.Empty` | `Assert.Equal(string.Empty, dto.Card.MaskedCardNumber)` |
| 10 | `dto.Card.ExpiryYear` | `(short)0` | `Assert.Equal((short)0, dto.Card.ExpiryYear)` |
| 11 | `dto.Card.ExpiryMonth` | `(short)0` | `Assert.Equal((short)0, dto.Card.ExpiryMonth)` |
| 12 | `dto.Card.CardType` | `CardType.Debit` | `Assert.Equal(CardType.Debit, dto.Card.CardType)` |
| 13 | `dto.Card.Status` | `CardStatus.Active` | `Assert.Equal(CardStatus.Active, dto.Card.Status)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-DTOREPLACECARD-004：複数回呼出し結果の独立性

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ReplaceCardResultDto` |
| テスト対象メソッド | `SuccessDto / Failure` |
| テスト観点 | 正常系（インスタンス独立性） |
| 検証目的・仕様根拠 | 成功・失敗を交互に生成し、全結果の値と参照が独立していることを確認する。 失敗時の Card は各インスタンスで別々に初期化されることを確認する。 |
| 対応テストコード | `DTOs/ReplaceCardResultDtoTests.cs` / `ReplaceCardResultDtoTests` / `Factories_MultipleCalls_ReturnIndependentResults` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var cardA = new CardDto
{
    CardId = 3000000001L,
    AccountId = 8001L,
    MaskedCardNumber = "**** **** **** 1234",
    ExpiryYear = 2030,
    ExpiryMonth = 6,
    CardType = CardType.ATM,
    Status = CardStatus.Active
};

var cardB = new CardDto
{
    CardId = 3000000002L,
    AccountId = 8002L,
    MaskedCardNumber = "**** **** **** 5678",
    ExpiryYear = 2031,
    ExpiryMonth = 12,
    CardType = CardType.Debit,
    Status = CardStatus.Active
};
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var s1 = ReplaceCardResultDto.SuccessDto(4000000001L, cardA);
var f1 = ReplaceCardResultDto.Failure((int)CardErrorCode.CardAlreadyReplaced, "The card has already been replaced.");
var s2 = ReplaceCardResultDto.SuccessDto(4000000002L, cardB);
var f2 = ReplaceCardResultDto.Failure((int)CardErrorCode.CardNumberConflict, "The generated card number already exists.");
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
| 7 | `s1.Card / f1.Card のインスタンス` | 異なるインスタンス | `Assert.NotSame(s1.Card, f1.Card)` |
| 8 | `s1.Card / s2.Card のインスタンス` | 異なるインスタンス | `Assert.NotSame(s1.Card, s2.Card)` |
| 9 | `s1.Card / f2.Card のインスタンス` | 異なるインスタンス | `Assert.NotSame(s1.Card, f2.Card)` |
| 10 | `f1.Card / s2.Card のインスタンス` | 異なるインスタンス | `Assert.NotSame(f1.Card, s2.Card)` |
| 11 | `f1.Card / f2.Card のインスタンス` | 異なるインスタンス | `Assert.NotSame(f1.Card, f2.Card)` |
| 12 | `s2.Card / f2.Card のインスタンス` | 異なるインスタンス | `Assert.NotSame(s2.Card, f2.Card)` |
| 13 | `s1 の戻り値型` | `ReplaceCardResultDto` | `Assert.IsType<ReplaceCardResultDto>(s1)` |
| 14 | `s1.Success` | `true` | `Assert.True(s1.Success)` |
| 15 | `s1.Code` | `0` | `Assert.Equal(0, s1.Code)` |
| 16 | `s1.Message` | `null` | `Assert.Null(s1.Message)` |
| 17 | `s1.OldCardId` | `4000000001L` | `Assert.Equal(4000000001L, s1.OldCardId)` |
| 18 | `s1.Card` | null ではない | `Assert.NotNull(s1.Card)` |
| 19 | `s1.Card / cardA のインスタンス` | 同一インスタンス | `Assert.Same(s1.Card, cardA)` |
| 20 | `s1.Card.CardId` | `3000000001L` | `Assert.Equal(3000000001L, s1.Card.CardId)` |
| 21 | `s1.Card.AccountId` | `8001L` | `Assert.Equal(8001L, s1.Card.AccountId)` |
| 22 | `s1.Card.MaskedCardNumber` | `"**** **** **** 1234"` | `Assert.Equal("**** **** **** 1234", s1.Card.MaskedCardNumber)` |
| 23 | `s1.Card.ExpiryYear` | `(short)2030` | `Assert.Equal((short)2030, s1.Card.ExpiryYear)` |
| 24 | `s1.Card.ExpiryMonth` | `(short)6` | `Assert.Equal((short)6, s1.Card.ExpiryMonth)` |
| 25 | `s1.Card.CardType` | `CardType.ATM` | `Assert.Equal(CardType.ATM, s1.Card.CardType)` |
| 26 | `s1.Card.Status` | `CardStatus.Active` | `Assert.Equal(CardStatus.Active, s1.Card.Status)` |
| 27 | `f1 の戻り値型` | `ReplaceCardResultDto` | `Assert.IsType<ReplaceCardResultDto>(f1)` |
| 28 | `f1.Success` | `false` | `Assert.False(f1.Success)` |
| 29 | `f1.Code` | `5031` | `Assert.Equal(5031, f1.Code)` |
| 30 | `f1.Message` | `"The card has already been replaced."` | `Assert.Equal("The card has already been replaced.", f1.Message)` |
| 31 | `f1.OldCardId` | `0L` | `Assert.Equal(0L, f1.OldCardId)` |
| 32 | `f1.Card` | null ではない | `Assert.NotNull(f1.Card)` |
| 33 | `f1.Card.CardId` | `0L` | `Assert.Equal(0L, f1.Card.CardId)` |
| 34 | `f1.Card.AccountId` | `0L` | `Assert.Equal(0L, f1.Card.AccountId)` |
| 35 | `f1.Card.MaskedCardNumber` | `string.Empty` | `Assert.Equal(string.Empty, f1.Card.MaskedCardNumber)` |
| 36 | `f1.Card.ExpiryYear` | `(short)0` | `Assert.Equal((short)0, f1.Card.ExpiryYear)` |
| 37 | `f1.Card.ExpiryMonth` | `(short)0` | `Assert.Equal((short)0, f1.Card.ExpiryMonth)` |
| 38 | `f1.Card.CardType` | `CardType.Debit` | `Assert.Equal(CardType.Debit, f1.Card.CardType)` |
| 39 | `f1.Card.Status` | `CardStatus.Active` | `Assert.Equal(CardStatus.Active, f1.Card.Status)` |
| 40 | `s2 の戻り値型` | `ReplaceCardResultDto` | `Assert.IsType<ReplaceCardResultDto>(s2)` |
| 41 | `s2.Success` | `true` | `Assert.True(s2.Success)` |
| 42 | `s2.Code` | `0` | `Assert.Equal(0, s2.Code)` |
| 43 | `s2.Message` | `null` | `Assert.Null(s2.Message)` |
| 44 | `s2.OldCardId` | `4000000002L` | `Assert.Equal(4000000002L, s2.OldCardId)` |
| 45 | `s2.Card` | null ではない | `Assert.NotNull(s2.Card)` |
| 46 | `s2.Card / cardB のインスタンス` | 同一インスタンス | `Assert.Same(s2.Card, cardB)` |
| 47 | `s2.Card.CardId` | `3000000002L` | `Assert.Equal(3000000002L, s2.Card.CardId)` |
| 48 | `s2.Card.AccountId` | `8002L` | `Assert.Equal(8002L, s2.Card.AccountId)` |
| 49 | `s2.Card.MaskedCardNumber` | `"**** **** **** 5678"` | `Assert.Equal("**** **** **** 5678", s2.Card.MaskedCardNumber)` |
| 50 | `s2.Card.ExpiryYear` | `(short)2031` | `Assert.Equal((short)2031, s2.Card.ExpiryYear)` |
| 51 | `s2.Card.ExpiryMonth` | `(short)12` | `Assert.Equal((short)12, s2.Card.ExpiryMonth)` |
| 52 | `s2.Card.CardType` | `CardType.Debit` | `Assert.Equal(CardType.Debit, s2.Card.CardType)` |
| 53 | `s2.Card.Status` | `CardStatus.Active` | `Assert.Equal(CardStatus.Active, s2.Card.Status)` |
| 54 | `f2 の戻り値型` | `ReplaceCardResultDto` | `Assert.IsType<ReplaceCardResultDto>(f2)` |
| 55 | `f2.Success` | `false` | `Assert.False(f2.Success)` |
| 56 | `f2.Code` | `5013` | `Assert.Equal(5013, f2.Code)` |
| 57 | `f2.Message` | `"The generated card number already exists."` | `Assert.Equal("The generated card number already exists.", f2.Message)` |
| 58 | `f2.OldCardId` | `0L` | `Assert.Equal(0L, f2.OldCardId)` |
| 59 | `f2.Card` | null ではない | `Assert.NotNull(f2.Card)` |
| 60 | `f2.Card.CardId` | `0L` | `Assert.Equal(0L, f2.Card.CardId)` |
| 61 | `f2.Card.AccountId` | `0L` | `Assert.Equal(0L, f2.Card.AccountId)` |
| 62 | `f2.Card.MaskedCardNumber` | `string.Empty` | `Assert.Equal(string.Empty, f2.Card.MaskedCardNumber)` |
| 63 | `f2.Card.ExpiryYear` | `(short)0` | `Assert.Equal((short)0, f2.Card.ExpiryYear)` |
| 64 | `f2.Card.ExpiryMonth` | `(short)0` | `Assert.Equal((short)0, f2.Card.ExpiryMonth)` |
| 65 | `f2.Card.CardType` | `CardType.Debit` | `Assert.Equal(CardType.Debit, f2.Card.CardType)` |
| 66 | `f2.Card.Status` | `CardStatus.Active` | `Assert.Equal(CardStatus.Active, f2.Card.Status)` |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（分岐対象なし） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 公開ファクトリの生成処理及び測定対象初期化式を対象とする。既存の除外設定を変更しない。 |

事前測定に基づく目標値及びユーザー提供のカバレッジ結果画面で確認した実測値は以下のとおり。

| 測定項目 | 目標値 | 実測値 | 達成判定 |
|---|---|---|---|
| 行カバレッジ | 15/15（100%） | 15/15（100%、未実行0行） | 達成 |
| 分岐カバレッジ | 0/0（N/A） | 0/0（N/A） | 対象分岐なし |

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
| UT 実施結果 | 4/4件合格、失敗・スキップ0件 |
| 回帰結果 | DTOs 累計103/103件合格（第4回16件）、ShareProject.Tests 61件合格を画面確認。全工程492件は累計予定数であり、今回提示画面では全体集計未確認。 |
| 行カバレッジ | 15/15（100%） |
| 分岐カバレッジ | 0/0（N/A、対象分岐なし） |
| 対応 UT コード | `ServerProject.Tests/DTOs/ReplaceCardResultDtoTests.cs` |
| 確認根拠 | ユーザー提供の Visual Studio テストエクスプローラー及びカバレッジ結果画面（クラス別集計） |
| 正式 Evidence | DTOs 全対象 UT 完了後に一括登録・内容確認予定 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

テストエクスプローラーにて DTOs 103件及び本クラス4件の合格表示を確認した。カバレッジ結果画面では本クラスの行 15/15、分岐 0/0、DTOs 全体の行 304/612（画面表示49.6%）を確認した。全テスト集計、個別 Assert の実測値、正式測定実行 ID、Evidence ZIP の内容、実行と測定の同一性及び Git 登録は未確認であり、DTOs 全対象 UT 完了後の Evidence 確認及び正式実行コミット確認で管理する。

実際のテスト結果及び Evidence は単体テスト結果報告書、実測カバレッジはカバレッジ報告書に DTOs 全対象 UT 完了後に一括反映する。DTOs 第4回は実施上の分割単位であり、正式な段階的品質評価は DTOs ディレクトリ全体に対し方針書 9.1 に従い実施する。利用側 UT・結合テストによる代替検証は継続管理する。