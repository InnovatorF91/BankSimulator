# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（PasswordValidator） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | PasswordValidator |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/27 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.3 |
| 設計基準コミット | 781f8f605d1458095eaae79f57b7608e85f8130d |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/27 | 初版作成 |
| Ver.1.0 | 2026/12/27 | レビュー完了、正式版として確定 |

## 1. 目的

PasswordValidator のパスワード妥当性判定及び結果生成が設計上期待される動作を行うことを確認する。

本書は「単体テスト方針書」に従って作成する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（必要に応じて完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.Common.PasswordValidator` | `Validate(string password)` | パスワードの妥当性判定、エラーメッセージ及び判定優先順位 | UT-SV-PWD-001～018 |

対象ソース：`ServerProject/Common/Security/PasswordValidator.cs`。仕様根拠は設計基準コミットのソースコメント、判定条件及び既存の疎通確認ケースとする。

判定順序：空・空白のみ → 8文字未満 → 文字（char.IsLetter）なし → 数字（char.IsDigit）なし → 半角空白（U+0020）あり → 成功。失敗した最初の条件に対応する結果を返す。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | `IPasswordValidator` | 独自ロジックを持たないインターフェース宣言。 | 8.3.9 | 実装クラスを本書にて検証する。 |
| 2 | `PasswordValidationResult` の単独仕様 | 別モジュールの責務。 | 2.1、6.3 | 当該クラスの単体テスト仕様書。戻り値の IsValid、Message は本書でも確認する。 |
| 3 | .NET 標準ライブラリの内部処理 | プロジェクト独自の処理ではない。 | 8.3.9 | Validate の入出力を通じて判定結果を検証する。 |
| 4 | `Now_ReturnsConfiguredUtcTime` | Moq 自体の疎通確認であり、PasswordValidator の機能を検証しない。 | 5.2 | 正式テストへの移行時に削除する。 |

**別途仕様確認事項（本工程の正式テスト対象外）：**

- char.IsLetter / char.IsDigit が扱う非ASCII文字（全角英数字、漢字等）を許容するか。
- 文字と数字を含むパスワード内のタブ、改行及び全角空白（U+3000）を許容するか。現行の最終判定は U+0020 のみ。
- 長さを UTF-16 コード単位で判定する現行仕様を維持するか。
- 上限長の定義は当該クラスに存在しない。外部仕様の確認なしに上限値を設定しない。

これらは現行実装から把握した挙動であり、許容・拒否についての要求が未確認であるため、期待仕様の確定後に必要なケースを追加する。現段階では製品コードを変更しない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Security/PasswordValidatorTests.cs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 第5章のケース別入力値（すべてテスト用の架空値） |
| 共通依存先・分離方法 | 該当なし（モック不要） |
| その他の実行条件 | 各ケースで PasswordValidator のインスタンスを生成する。 |

各テストケースは独立して実行できるものとし、実行順序に依存しない。ケース固有の設定は第5章に記載する。

既存の疎通確認用ファイル `ServerProject.Tests/PasswordValidatorTests.cs` は正式テスト移行時に `Common/Security/PasswordValidatorTests.cs` へ移動し、既存の有効パスワードケースを UT-SV-PWD-001 として再利用する。旧ファイルを重複配置せず、Moq 疎通確認用メソッドのみ削除する。Moq パッケージは保持する。

正式な単体テストの実行及び実行バージョンの管理については、単体テスト方針書 6.5 に従う。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-PWD-001 | PasswordValidator | Validate | 正常系・境界値 | 既存の有効なパスワード | Validate_ValidPassword_ReturnsSuccess |
| UT-SV-PWD-002 | PasswordValidator | Validate | 正常系 | 小文字と数字のみ | Validate_LowercaseLettersAndDigit_ReturnsSuccess |
| UT-SV-PWD-003 | PasswordValidator | Validate | 正常系・境界値 | 大文字・数字・記号を含む9文字 | Validate_UppercaseDigitsAndSymbol_ReturnsSuccess |
| UT-SV-PWD-004 | PasswordValidator | Validate | 正常系・境界値 | 英字1文字・数字1文字・記号を含む8文字 | Validate_OneLetterOneDigitAndSymbols_ReturnsSuccess |
| UT-SV-PWD-005 | PasswordValidator | Validate | 異常系 | null | Validate_NullPassword_ReturnsEmptyOrWhitespaceFailure |
| UT-SV-PWD-006 | PasswordValidator | Validate | 異常系 | 空文字 | Validate_EmptyPassword_ReturnsEmptyOrWhitespaceFailure |
| UT-SV-PWD-007 | PasswordValidator | Validate | 異常系 | 半角空白のみ（8文字） | Validate_SpacesOnly_ReturnsEmptyOrWhitespaceFailure |
| UT-SV-PWD-008 | PasswordValidator | Validate | 異常系・分岐処理 | タブ・改行のみ | Validate_WhitespaceOnly_ReturnsEmptyOrWhitespaceFailure |
| UT-SV-PWD-009 | PasswordValidator | Validate | 異常系・境界値 | 最小長未満（7文字） | Validate_SevenCharacters_ReturnsMinimumLengthFailure |
| UT-SV-PWD-010 | PasswordValidator | Validate | 異常系・分岐処理 | 長さ不足かつ数字なし（1文字） | Validate_TooShortAndNoDigit_ReturnsMinimumLengthFailure |
| UT-SV-PWD-011 | PasswordValidator | Validate | 異常系・分岐処理 | 数字のみ | Validate_DigitsOnly_ReturnsMissingLetterFailure |
| UT-SV-PWD-012 | PasswordValidator | Validate | 異常系・分岐処理 | 記号のみ | Validate_SymbolsOnly_ReturnsMissingLetterFailure |
| UT-SV-PWD-013 | PasswordValidator | Validate | 異常系 | 英字のみ | Validate_LettersOnly_ReturnsMissingDigitFailure |
| UT-SV-PWD-014 | PasswordValidator | Validate | 異常系 | 英字と記号のみ | Validate_LettersAndSymbolsOnly_ReturnsMissingDigitFailure |
| UT-SV-PWD-015 | PasswordValidator | Validate | 異常系・分岐処理 | 途中に半角空白を含む | Validate_EmbeddedSpace_ReturnsSpaceFailure |
| UT-SV-PWD-016 | PasswordValidator | Validate | 異常系 | 先頭に半角空白を含む | Validate_LeadingSpace_ReturnsSpaceFailure |
| UT-SV-PWD-017 | PasswordValidator | Validate | 異常系 | 末尾に半角空白を含む | Validate_TrailingSpace_ReturnsSpaceFailure |
| UT-SV-PWD-018 | PasswordValidator | Validate | 異常系・分岐処理 | 数字なし・半角空白あり | Validate_NoDigitAndSpace_ReturnsMissingDigitFailure |

合計：18件（正常系4件、異常系14件。境界値・分岐処理の観点は重複して含む。）

### 4.1 テストケースの管理方法

- テストケース ID は、単体テスト方針書 10.4 に従って付与し、プロジェクト内で一意となるように管理する。
- テストケース ID は、原則として `UT-＜プロジェクト略称＞-＜モジュール略称＞-＜連番＞` の形式とする。
- SP は ShareProject、SV は ServerProject を表す。モジュール略称は重複しないように管理し、連番は原則として3桁とする。
- テスト観点は方針書 第7章に従い、正常系、異常系、境界値、分岐処理、状態遷移、依存先呼び出し、トランザクション制御、ログ出力等から必要なものを選択する。複数の観点を指定してもよい。
- `[Theory]` によるデータ駆動テストでは、各テストケース ID と入力データ及びテストコードとの対応を明確にする。複数の ID が同一テストメソッドに対応してもよい。
- テストケース ID は、単体テスト結果報告書、不具合管理及び再テスト管理において共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-PWD-001：既存の有効なパスワード

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 8文字で英字と数字を含み、空白を含まない。既存疎通確認用ケースを再利用する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_ValidPassword_ReturnsSuccess` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"Test1234"` |
| その他 | 既存の疎通確認ケースを再利用する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `true` | `Assert.True(result.IsValid)` |
| 3 | Message | `string.Empty` | `Assert.Equal(string.Empty, result.Message)` |

### 5.2 UT-SV-PWD-002：小文字と数字のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 大文字を必須としない。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_LowercaseLettersAndDigit_ReturnsSuccess` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"abcdefg1"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `true` | `Assert.True(result.IsValid)` |
| 3 | Message | `string.Empty` | `Assert.Equal(string.Empty, result.Message)` |

### 5.3 UT-SV-PWD-003：大文字・数字・記号を含む9文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 8文字を超え、大文字・数字・記号を含む。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_UppercaseDigitsAndSymbol_ReturnsSuccess` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"ABCDEF12!"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `true` | `Assert.True(result.IsValid)` |
| 3 | Message | `string.Empty` | `Assert.Equal(string.Empty, result.Message)` |

### 5.4 UT-SV-PWD-004：英字1文字・数字1文字・記号を含む8文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 英字・数字はそれぞれ1文字で条件を満たし、記号の使用は許可される。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_OneLetterOneDigitAndSymbols_ReturnsSuccess` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"a1!@#$%^"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `true` | `Assert.True(result.IsValid)` |
| 3 | Message | `string.Empty` | `Assert.Equal(string.Empty, result.Message)` |

### 5.5 UT-SV-PWD-005：null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 非Nullableの引数に対する実行時のnullを代表値として検証する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_NullPassword_ReturnsEmptyOrWhitespaceFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`null!`（null の実行時入力を検証するため、Nullable 警告のみ抑制） |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password cannot be empty or whitespace.` | `Assert.Equal("Password cannot be empty or whitespace.", result.Message)` |

### 5.6 UT-SV-PWD-006：空文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 空文字を拒否する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_EmptyPassword_ReturnsEmptyOrWhitespaceFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`""` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password cannot be empty or whitespace.` | `Assert.Equal("Password cannot be empty or whitespace.", result.Message)` |

### 5.7 UT-SV-PWD-007：半角空白のみ（8文字）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 長さ条件を満たしていても空白のみの場合は最初の判定で拒否する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_SpacesOnly_ReturnsEmptyOrWhitespaceFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"        "`（半角空白8文字） |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password cannot be empty or whitespace.` | `Assert.Equal("Password cannot be empty or whitespace.", result.Message)` |

### 5.8 UT-SV-PWD-008：タブ・改行のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 空白文字のみの場合は長さ判定より先に拒否する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_WhitespaceOnly_ReturnsEmptyOrWhitespaceFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"\t\r\n"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password cannot be empty or whitespace.` | `Assert.Equal("Password cannot be empty or whitespace.", result.Message)` |

### 5.9 UT-SV-PWD-009：最小長未満（7文字）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 文字種条件を満たしても8文字未満は拒否する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_SevenCharacters_ReturnsMinimumLengthFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"Abc1234"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password must be at least 8 characters long.` | `Assert.Equal("Password must be at least 8 characters long.", result.Message)` |

### 5.10 UT-SV-PWD-010：長さ不足かつ数字なし（1文字）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 長さ不足と数字不足が重複しても長さのエラーを優先する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_TooShortAndNoDigit_ReturnsMinimumLengthFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"A"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password must be at least 8 characters long.` | `Assert.Equal("Password must be at least 8 characters long.", result.Message)` |

### 5.11 UT-SV-PWD-011：数字のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 英字等の文字を含まない場合は拒否する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_DigitsOnly_ReturnsMissingLetterFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"12345678"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password must contain at least one letter.` | `Assert.Equal("Password must contain at least one letter.", result.Message)` |

### 5.12 UT-SV-PWD-012：記号のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 文字不足と数字不足が重複しても文字のエラーを優先する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_SymbolsOnly_ReturnsMissingLetterFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"!@#$%^&*"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password must contain at least one letter.` | `Assert.Equal("Password must contain at least one letter.", result.Message)` |

### 5.13 UT-SV-PWD-013：英字のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 数字を含まない場合は拒否する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_LettersOnly_ReturnsMissingDigitFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"Abcdefgh"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password must contain at least one digit.` | `Assert.Equal("Password must contain at least one digit.", result.Message)` |

### 5.14 UT-SV-PWD-014：英字と記号のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 記号を含んでいても数字不足の場合は拒否する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_LettersAndSymbolsOnly_ReturnsMissingDigitFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"Abcdefg!"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password must contain at least one digit.` | `Assert.Equal("Password must contain at least one digit.", result.Message)` |

### 5.15 UT-SV-PWD-015：途中に半角空白を含む

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 文字と数字と長さの条件を満たしても、途中に半角空白を含む場合は拒否する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_EmbeddedSpace_ReturnsSpaceFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"Abc 1234"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password cannot contain spaces.` | `Assert.Equal("Password cannot contain spaces.", result.Message)` |

### 5.16 UT-SV-PWD-016：先頭に半角空白を含む

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 先頭の半角空白を拒否する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_LeadingSpace_ReturnsSpaceFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`" Abc1234"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password cannot contain spaces.` | `Assert.Equal("Password cannot contain spaces.", result.Message)` |

### 5.17 UT-SV-PWD-017：末尾に半角空白を含む

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 末尾の半角空白を拒否する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_TrailingSpace_ReturnsSpaceFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"Abc1234 "` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password cannot contain spaces.` | `Assert.Equal("Password cannot contain spaces.", result.Message)` |

### 5.18 UT-SV-PWD-018：数字なし・半角空白あり

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidator` |
| テスト対象メソッド | `Validate(string password)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 数字不足と半角空白を含む条件が重複した場合、数字不足のエラーを優先する。 |
| 対応テストコード | `Common/Security/PasswordValidatorTests.cs` / `PasswordValidatorTests` / `Validate_NoDigitAndSpace_ReturnsMissingDigitFailure` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var validator = new PasswordValidator();` |
| 入力値 | `password`（string）：`"Abcdefg "` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`validator.Validate(password)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | `Password must contain at least one digit.` | `Assert.Equal("Password must contain at least one digit.", result.Message)` |

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 5つの判定について成立・不成立の両方を検証し、成功結果と各エラー結果を確認する。実測値は正式テスト実行後に確認する。 |

目標未達箇所及び個別除外の理由、対応方針、代替検証方法等はカバレッジ報告書に記載する。カバレッジ値のみを目的としたテストや合理的理由のない除外は行わない。

## 7. 仕様書レビュー及び確定条件

- [x] 対象クラス及びメソッドの範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 必要な正常系・異常系・境界値及び分岐等が検討されている。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複していない。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 設計基準コミット及び仕様根拠が明確である。
- [x] 単体テスト方針書との整合性が確認されている。

レビュー項目は、未確認の場合は [ ]、確認済みの場合は [x] として管理する。

仕様書のレビュー及び指摘事項への対応が完了した後、ステータスを「確定」とし、テストコードの実装へ移行する。

仕様書の確定後にテスト設計の変更又はテストケースの追加が発生した場合は、本書及び改訂履歴に反映し、必要なレビューを実施する。

正式な単体テストの実行については、単体テスト方針書 6.5 に従う。

実際のテスト結果（実施日、実行コミット、実際の結果、合否、エビデンス、不具合及び再テスト結果）は単体テスト結果報告書に記録し、実測カバレッジはカバレッジ報告書に記録する。

モジュール単位の完了判定は単体テスト方針書 9.1 に従い、単体テスト工程全体の完了判定は 9.2 に従う。

