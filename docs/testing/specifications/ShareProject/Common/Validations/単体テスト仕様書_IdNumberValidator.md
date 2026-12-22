# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（IdNumberValidator） |
| 対象プロジェクト | ShareProject |
| 対象モジュール | Common / Validations / IdNumberValidator |
| バージョン | Ver.0.2 |
| 作成日 | 2026/12/22 |
| ステータス | レビュー中 |
| 参照方針書 | 単体テスト方針書 Ver.0.3 |
| 設計基準コミット（初版） | `952099ac3eb5381bcd2f97339417de6a79e89922` |
| 改訂時参照コミット | `de08e5217b4caba2ab393ded4d050a7b4aec0d5b`（追加修正前のリポジトリ版） |
| 改訂後の実行対象コミット | 未登録（修正後のソース・テストコード・本書のコミット後、正式実行時に結果報告書へ記録） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/22 | 初版作成（証明書番号の入力検証、境界値、検査文字及び仕様確認事項のテスト設計） |
| Ver.0.2 | 2026/12/23 | UT-SP-IDNUM-041～047 の正式採用、UT-SP-IDNUM-048 の追加、文字種及び末尾改行の判定仕様の明確化、private メソッドの重複空入力判定の整理及びレビュー事項の更新 |

## 1. 目的

IdNumberValidator の公開メソッド IsValid が、証明書の種類に応じて入力値の形式及び必要な検査文字を判定し、妥当な番号に対して true、不正な番号に対して false を返すことを確認する。

本書は「単体テスト方針書 Ver.0.3」に従って作成する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（必要に応じて完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ShareProject.Common.IdNumberValidator` | `public static bool IsValid(IDType idType, string? idNumber)` | 空入力、証明種別の分岐及び判定結果 | UT-SP-IDNUM-001 ～ UT-SP-IDNUM-048 |
| 2 | 同上 | `private static bool IsValidIdCard(string idNumber)` | 18文字の形式、日付、検査文字、大文字化 | UT-SP-IDNUM-005 ～ UT-SP-IDNUM-016、UT-SP-IDNUM-041、UT-SP-IDNUM-047 ～ UT-SP-IDNUM-048 |
| 3 | 同上 | `private static bool IsValidPassport(string idNumber)` | 大文字英数字及び6～9文字の長さ | UT-SP-IDNUM-017 ～ UT-SP-IDNUM-026、UT-SP-IDNUM-042 |
| 4 | 同上 | `private static bool IsValidResidenceCard(string idNumber)` | 大文字英字2文字＋数字8文字 | UT-SP-IDNUM-027 ～ UT-SP-IDNUM-034、UT-SP-IDNUM-043、UT-SP-IDNUM-045 |
| 5 | 同上 | `private static bool IsValidDriverLicense(string idNumber)` | 数字12文字 | UT-SP-IDNUM-035 ～ UT-SP-IDNUM-040、UT-SP-IDNUM-044、UT-SP-IDNUM-046 |

非公開メソッドは公開メソッド IsValid を介して検証する。リフレクションによる直接呼出しは行わない。

設計根拠（設計基準コミット時点）：

- [IdNumberValidator.cs](https://github.com/InnovatorF91/BankSimulator/blob/952099ac3eb5381bcd2f97339417de6a79e89922/ShareProject/ShareProject/Common/Validations/IdNumberValidator.cs)：入力判定、分岐、正規表現、日付及び検査文字の処理。
- [IDType.cs](https://github.com/InnovatorF91/BankSimulator/blob/952099ac3eb5381bcd2f97339417de6a79e89922/ShareProject/ShareProject/Common/Enums/IDType.cs)：証明書種別の列挙値。
- 現行コードに基づくプロジェクト内の入力検証仕様を対象とし、実在する国・地域の公的な証明書発行規則への適合性は本書では保証しない。特に Passport と ResidenceCard は現行の形式を基準とする。
- Ver.0.2 では形式判定を文字列全体に適用し、末尾改行を拒否する。数字は ASCII の半角数字（0～9）に限定する。IDCard の末尾は半角数字又は X／x とし、小文字 x は従来どおり許容する。日付及び検査文字の検証仕様は変更しない。

| 証明書種別 | 修正後の形式判定 |
|---|---|
| IDCard（大文字化後） | `^[0-9]{17}[0-9X]\z` |
| Passport | `^[A-Z0-9]{6,9}\z` |
| ResidenceCard | `^[A-Z]{2}[0-9]{8}\z` |
| DriverLicense | `^[0-9]{12}\z` |

- 初版の設計基準コミットは履歴として保持する。本改訂は開発環境の修正版ソースに基づく。実行対象の SHA は正式実行時に確定する。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | 実在性・本人性、発行機関による照会、住所コードの実在性 | 本クラスは入力形式等の判定を行い、外部照会を行わない。 | 2.2、3 | 必要な場合は別途業務仕様及び結合テストで確認する。 |
| 2 | private メソッドへの空入力の直接渡し | 公開入口 IsValid で拒否されるため、非公開メソッドには渡らない。重複していた空入力判定はコードレビューにより削除済み。 | 6.1、8.1 | UT-SP-IDNUM-001～003 及び呼出し経路のコードレビューで確認する。 |

本仕様書ではカバレッジの個別除外設定は追加しない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。 |
| テストプロジェクト | ShareProject.Tests |
| テストコード配置先 | `Common/Validations/IdNumberValidatorTests.cs` |
| 実行方法 | `Run-UnitTests.ps1`（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | IDType.IDCard（0）、Passport（1）、ResidenceCard（2）、DriverLicense（3）、未定義値 (IDType)999。番号は架空データとし、IDCard の先頭6文字には架空の 000000 を使用する。 |
| 共通依存先・分離方法 | 該当なし（外部依存先のない静的メソッド、モック不要） |
| その他の実行条件 | 日付・大文字化のカルチャ依存による差異を防ぐため、テストクラスのコンストラクターで CurrentCulture を InvariantCulture に設定し、Dispose で変更前のカルチャへ復元する。 |

各テストケースは独立して実行できるものとし、実行順序に依存しない。入力文字列は C# の文字列リテラル表記とし、\n、\r、\t は実際の制御文字を意味する。

IDCard の検査文字については、有効日付の架空番号及び不正日付の架空番号に対し、先頭17桁の重み付け和と11による剰余から検査文字を独立に計算した固定値を使用する。テスト内でテスト対象の処理を呼び出して期待値を生成しない。UT-SP-IDNUM-048 では旧実装の文字コード差分計算による検査文字に一致する固定値を使用し、形式不正が検査文字不一致によって隠蔽されないことを確認する。

正式な単体テストの実行及び実行バージョンの管理については、単体テスト方針書 6.5 に従う。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SP-IDNUM-001 | IdNumberValidator | IsValid | 異常系・分岐処理 | null の入力を拒否する：`false`（期待値） | `IsValid_NullNumber_ReturnsFalse` |
| UT-SP-IDNUM-002 | IdNumberValidator | IsValid | 異常系 | 空文字列を拒否する：`false`（期待値） | `IsValid_EmptyNumber_ReturnsFalse` |
| UT-SP-IDNUM-003 | IdNumberValidator | IsValid | 異常系 | 空白文字のみの入力を拒否する：`false`（期待値） | `IsValid_WhitespaceNumber_ReturnsFalse` |
| UT-SP-IDNUM-004 | IdNumberValidator | IsValid | 異常系・分岐処理 | 未定義の証明種別を拒否する：`false`（期待値） | `IsValid_UndefinedIdType_ReturnsFalse` |
| UT-SP-IDNUM-005 | IdNumberValidator | IsValid | 正常系・分岐処理 | 正しい日付及び数字の検査文字を持つ18桁を許可する：`true`（期待値） | `IsValid_ValidIdCardWithDigit_ReturnsTrue` |
| UT-SP-IDNUM-006 | IdNumberValidator | IsValid | 正常系 | 検査文字が大文字 X の場合を許可する：`true`（期待値） | `IsValid_ValidIdCardWithUppercaseX_ReturnsTrue` |
| UT-SP-IDNUM-007 | IdNumberValidator | IsValid | 正常系 | 検査文字が小文字 x の場合は大文字化して許可する：`true`（期待値） | `IsValid_ValidIdCardWithLowercaseX_ReturnsTrue` |
| UT-SP-IDNUM-008 | IdNumberValidator | IsValid | 正常系・境界値 | うるう年の2月29日を許可する：`true`（期待値） | `IsValid_IdCardWithValidLeapDay_ReturnsTrue` |
| UT-SP-IDNUM-009 | IdNumberValidator | IsValid | 異常系・境界値 | 17桁は18桁形式に一致しないため拒否する：`false`（期待値） | `IsValid_IdCardWith17Characters_ReturnsFalse` |
| UT-SP-IDNUM-010 | IdNumberValidator | IsValid | 異常系・境界値 | 19桁は18桁形式に一致しないため拒否する：`false`（期待値） | `IsValid_IdCardWith19Characters_ReturnsFalse` |
| UT-SP-IDNUM-011 | IdNumberValidator | IsValid | 異常系・分岐処理 | 先頭17桁に英字がある場合を拒否する：`false`（期待値） | `IsValid_IdCardWithLetterInFirst17_ReturnsFalse` |
| UT-SP-IDNUM-012 | IdNumberValidator | IsValid | 異常系 | 末尾が数字又は X 以外の場合を拒否する：`false`（期待値） | `IsValid_IdCardWithInvalidCheckCharacter_ReturnsFalse` |
| UT-SP-IDNUM-013 | IdNumberValidator | IsValid | 異常系・分岐処理 | 平年の2月29日を拒否する（検査文字は整合）：`false`（期待値） | `IsValid_IdCardWithInvalidLeapDay_ReturnsFalse` |
| UT-SP-IDNUM-014 | IdNumberValidator | IsValid | 異常系・境界値 | 13月を拒否する（検査文字は整合）：`false`（期待値） | `IsValid_IdCardWithInvalidMonth_ReturnsFalse` |
| UT-SP-IDNUM-015 | IdNumberValidator | IsValid | 異常系・境界値 | 4月31日を拒否する（検査文字は整合）：`false`（期待値） | `IsValid_IdCardWithInvalidDay_ReturnsFalse` |
| UT-SP-IDNUM-016 | IdNumberValidator | IsValid | 異常系・分岐処理 | 形式及び日付が正しくても検査文字不一致を拒否する：`false`（期待値） | `IsValid_IdCardWithWrongChecksum_ReturnsFalse` |
| UT-SP-IDNUM-017 | IdNumberValidator | IsValid | 正常系・境界値 | 最小長6文字の半角大文字英数字を許可する：`true`（期待値） | `IsValid_PassportWith6Characters_ReturnsTrue` |
| UT-SP-IDNUM-018 | IdNumberValidator | IsValid | 正常系 | 範囲内7文字の半角大文字英数字を許可する：`true`（期待値） | `IsValid_PassportWith7Characters_ReturnsTrue` |
| UT-SP-IDNUM-019 | IdNumberValidator | IsValid | 正常系・境界値 | 最大長9文字を許可する：`true`（期待値） | `IsValid_PassportWith9Characters_ReturnsTrue` |
| UT-SP-IDNUM-020 | IdNumberValidator | IsValid | 異常系・境界値 | 最小長未満の5文字を拒否する：`false`（期待値） | `IsValid_PassportWith5Characters_ReturnsFalse` |
| UT-SP-IDNUM-021 | IdNumberValidator | IsValid | 異常系・境界値 | 最大長超過の10文字を拒否する：`false`（期待値） | `IsValid_PassportWith10Characters_ReturnsFalse` |
| UT-SP-IDNUM-022 | IdNumberValidator | IsValid | 異常系 | 小文字を含む場合を拒否する（大文字化しない）：`false`（期待値） | `IsValid_PassportWithLowercase_ReturnsFalse` |
| UT-SP-IDNUM-023 | IdNumberValidator | IsValid | 異常系 | 記号を含む場合を拒否する：`false`（期待値） | `IsValid_PassportWithSymbol_ReturnsFalse` |
| UT-SP-IDNUM-024 | IdNumberValidator | IsValid | 異常系 | 内部に空白がある場合を拒否する：`false`（期待値） | `IsValid_PassportWithSpace_ReturnsFalse` |
| UT-SP-IDNUM-025 | IdNumberValidator | IsValid | 正常系 | 数字のみでも現行の英数字形式に一致する場合を許可する：`true`（期待値） | `IsValid_NumericPassport_ReturnsTrue` |
| UT-SP-IDNUM-026 | IdNumberValidator | IsValid | 正常系 | 大文字英字のみでも現行の英数字形式に一致する場合を許可する：`true`（期待値） | `IsValid_AlphabeticPassport_ReturnsTrue` |
| UT-SP-IDNUM-027 | IdNumberValidator | IsValid | 正常系・分岐処理 | 大文字英字2文字と数字8文字の形式を許可する：`true`（期待値） | `IsValid_ValidResidenceCard_ReturnsTrue` |
| UT-SP-IDNUM-028 | IdNumberValidator | IsValid | 異常系・境界値 | 英字が1文字の場合を拒否する：`false`（期待値） | `IsValid_ResidenceCardWith1Letter_ReturnsFalse` |
| UT-SP-IDNUM-029 | IdNumberValidator | IsValid | 異常系・境界値 | 英字が3文字の場合を拒否する：`false`（期待値） | `IsValid_ResidenceCardWith3Letters_ReturnsFalse` |
| UT-SP-IDNUM-030 | IdNumberValidator | IsValid | 異常系・境界値 | 数字が7文字の場合を拒否する：`false`（期待値） | `IsValid_ResidenceCardWith7Digits_ReturnsFalse` |
| UT-SP-IDNUM-031 | IdNumberValidator | IsValid | 異常系・境界値 | 数字が9文字の場合を拒否する：`false`（期待値） | `IsValid_ResidenceCardWith9Digits_ReturnsFalse` |
| UT-SP-IDNUM-032 | IdNumberValidator | IsValid | 異常系 | 英字部分の小文字を拒否する：`false`（期待値） | `IsValid_ResidenceCardWithLowercase_ReturnsFalse` |
| UT-SP-IDNUM-033 | IdNumberValidator | IsValid | 異常系 | 数字部分に英字がある場合を拒否する：`false`（期待値） | `IsValid_ResidenceCardWithLetterInDigits_ReturnsFalse` |
| UT-SP-IDNUM-034 | IdNumberValidator | IsValid | 異常系 | 英字部分に数字がある場合を拒否する：`false`（期待値） | `IsValid_ResidenceCardWithDigitInLetters_ReturnsFalse` |
| UT-SP-IDNUM-035 | IdNumberValidator | IsValid | 正常系・分岐処理 | 数字12文字の形式を許可する：`true`（期待値） | `IsValid_ValidDriverLicense_ReturnsTrue` |
| UT-SP-IDNUM-036 | IdNumberValidator | IsValid | 正常系 | 先頭が0でも12文字の数字形式を許可する：`true`（期待値） | `IsValid_DriverLicenseWithLeadingZero_ReturnsTrue` |
| UT-SP-IDNUM-037 | IdNumberValidator | IsValid | 異常系・境界値 | 11文字を拒否する：`false`（期待値） | `IsValid_DriverLicenseWith11Digits_ReturnsFalse` |
| UT-SP-IDNUM-038 | IdNumberValidator | IsValid | 異常系・境界値 | 13文字を拒否する：`false`（期待値） | `IsValid_DriverLicenseWith13Digits_ReturnsFalse` |
| UT-SP-IDNUM-039 | IdNumberValidator | IsValid | 異常系 | 英字を含む場合を拒否する：`false`（期待値） | `IsValid_DriverLicenseWithLetter_ReturnsFalse` |
| UT-SP-IDNUM-040 | IdNumberValidator | IsValid | 異常系 | 空白を含む場合を拒否する：`false`（期待値） | `IsValid_DriverLicenseWithSpace_ReturnsFalse` |
| UT-SP-IDNUM-041 | IdNumberValidator | IsValid | 異常系・厳密形式 | 末尾改行を含むため厳密な18文字の形式ではない。：`false`（期待値） | `IsValid_IdCardWithTrailingNewline_ReturnsFalse` |
| UT-SP-IDNUM-042 | IdNumberValidator | IsValid | 異常系・厳密形式 | 末尾改行を含むため英数字のみの形式ではない。：`false`（期待値） | `IsValid_PassportWithTrailingNewline_ReturnsFalse` |
| UT-SP-IDNUM-043 | IdNumberValidator | IsValid | 異常系・厳密形式 | 末尾改行を含むため厳密な10文字の形式ではない。：`false`（期待値） | `IsValid_ResidenceCardWithTrailingNewline_ReturnsFalse` |
| UT-SP-IDNUM-044 | IdNumberValidator | IsValid | 異常系・厳密形式 | 末尾改行を含むため厳密な12文字の形式ではない。：`false`（期待値） | `IsValid_DriverLicenseWithTrailingNewline_ReturnsFalse` |
| UT-SP-IDNUM-045 | IdNumberValidator | IsValid | 異常系・厳密形式 | 全角数字を拒否する。：`false`（期待値） | `IsValid_ResidenceCardWithFullwidthDigits_ReturnsFalse` |
| UT-SP-IDNUM-046 | IdNumberValidator | IsValid | 異常系・厳密形式 | 全角数字を拒否する。：`false`（期待値） | `IsValid_DriverLicenseWithFullwidthDigits_ReturnsFalse` |
| UT-SP-IDNUM-047 | IdNumberValidator | IsValid | 異常系・厳密形式 | 全角数字を拒否する。：`false`（期待値） | `IsValid_IdCardWithFullwidthDigit_ReturnsFalse` |
| UT-SP-IDNUM-048 | IdNumberValidator | IsValid | 異常系・厳密形式・回帰確認 | 旧実装の検査文字計算で整合する場合でも全角数字を含む IDCard を拒否する：`false`（期待値） | `IsValid_IdCardWithFullwidthDigitAndMatchingChecksum_ReturnsFalse` |

### 4.1 テストケースの管理方法

- ID は `UT-SP-IDNUM-001` ～ `UT-SP-IDNUM-048` とし、プロジェクト内で一意に管理する。
- 基本ケース40件（正常系 12件、異常系 28件）。内訳は共通4件、IDCard 12件、Passport 10件、ResidenceCard 8件、DriverLicense 6件。
- 追加ケース8件（041～048、すべて異常系）を実施対象とする。041～047 は初版の追加候補から正式採用し、048 は全角数字検証のレビューにより追加する。
- 合計48件（正常系12件、異常系36件）。内訳は共通4件、IDCard 15件、Passport 11件、ResidenceCard 10件、DriverLicense 8件。
- 1ケースにつき1つの `[Fact]` を対応させる。`[Theory]` を用いる場合は各ケース ID とデータ行との対応を明示し、本書を更新する。
- false は不正値を拒否するという期待どおりの動作であり、テスト失敗を意味しない。
- ID は単体テスト結果報告書、不具合管理及び再テスト管理で共通利用する。

## 5. テストケース詳細

各ケースは AAA パターンに従って記載する。テストコードの配置及びメソッド名は対応する実装に基づく。

### 5.1 UT-SP-IDNUM-001：null の入力を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | null の入力を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_NullNumber_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`null` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.2 UT-SP-IDNUM-002：空文字列を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 空文字列を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_EmptyNumber_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`""` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.3 UT-SP-IDNUM-003：空白文字のみの入力を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 空白文字のみの入力を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_WhitespaceNumber_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`" \t\r\n"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.4 UT-SP-IDNUM-004：未定義の証明種別を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 未定義の証明種別を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_UndefinedIdType_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`(IDType)999`、`idNumber`（string?）：`"AB1234"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.5 UT-SP-IDNUM-005：正しい日付及び数字の検査文字を持つ18桁を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 正しい日付及び数字の検査文字を持つ18桁を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ValidIdCardWithDigit_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"000000199001010018"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.6 UT-SP-IDNUM-006：検査文字が大文字 X の場合を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 検査文字が大文字 X の場合を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ValidIdCardWithUppercaseX_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"00000019900101019X"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.7 UT-SP-IDNUM-007：検査文字が小文字 x の場合は大文字化して許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 検査文字が小文字 x の場合は大文字化して許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ValidIdCardWithLowercaseX_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"00000019900101019x"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.8 UT-SP-IDNUM-008：うるう年の2月29日を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | うるう年の2月29日を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWithValidLeapDay_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"000000200002290010"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.9 UT-SP-IDNUM-009：17桁は18桁形式に一致しないため拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 17桁は18桁形式に一致しないため拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWith17Characters_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"00000019900101001"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.10 UT-SP-IDNUM-010：19桁は18桁形式に一致しないため拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 19桁は18桁形式に一致しないため拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWith19Characters_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"0000001990010100188"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.11 UT-SP-IDNUM-011：先頭17桁に英字がある場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 先頭17桁に英字がある場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWithLetterInFirst17_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"A00000199001010018"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.12 UT-SP-IDNUM-012：末尾が数字又は X 以外の場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 末尾が数字又は X 以外の場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWithInvalidCheckCharacter_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"00000019900101001A"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.13 UT-SP-IDNUM-013：平年の2月29日を拒否する（検査文字は整合）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 平年の2月29日を拒否する（検査文字は整合）。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWithInvalidLeapDay_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"000000200102290018"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.14 UT-SP-IDNUM-014：13月を拒否する（検査文字は整合）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 13月を拒否する（検査文字は整合）。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWithInvalidMonth_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"000000200013010010"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.15 UT-SP-IDNUM-015：4月31日を拒否する（検査文字は整合）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 4月31日を拒否する（検査文字は整合）。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWithInvalidDay_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"000000200004310011"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.16 UT-SP-IDNUM-016：形式及び日付が正しくても検査文字不一致を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 形式及び日付が正しくても検査文字不一致を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWithWrongChecksum_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"000000199001010019"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.17 UT-SP-IDNUM-017：最小長6文字の半角大文字英数字を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 最小長6文字の半角大文字英数字を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_PassportWith6Characters_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"AB1234"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.18 UT-SP-IDNUM-018：範囲内7文字の半角大文字英数字を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 範囲内7文字の半角大文字英数字を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_PassportWith7Characters_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"AB12345"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.19 UT-SP-IDNUM-019：最大長9文字を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 最大長9文字を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_PassportWith9Characters_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"AB1234567"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.20 UT-SP-IDNUM-020：最小長未満の5文字を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 最小長未満の5文字を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_PassportWith5Characters_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"AB123"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.21 UT-SP-IDNUM-021：最大長超過の10文字を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 最大長超過の10文字を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_PassportWith10Characters_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"AB12345678"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.22 UT-SP-IDNUM-022：小文字を含む場合を拒否する（大文字化しない）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 小文字を含む場合を拒否する（大文字化しない）。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_PassportWithLowercase_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"ab1234"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.23 UT-SP-IDNUM-023：記号を含む場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 記号を含む場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_PassportWithSymbol_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"AB-123"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.24 UT-SP-IDNUM-024：内部に空白がある場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 内部に空白がある場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_PassportWithSpace_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"AB 123"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.25 UT-SP-IDNUM-025：数字のみでも現行の英数字形式に一致する場合を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 数字のみでも現行の英数字形式に一致する場合を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_NumericPassport_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"123456"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.26 UT-SP-IDNUM-026：大文字英字のみでも現行の英数字形式に一致する場合を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 大文字英字のみでも現行の英数字形式に一致する場合を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_AlphabeticPassport_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"ABCDEF"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.27 UT-SP-IDNUM-027：大文字英字2文字と数字8文字の形式を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 大文字英字2文字と数字8文字の形式を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ValidResidenceCard_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.ResidenceCard`、`idNumber`（string?）：`"AB12345678"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.28 UT-SP-IDNUM-028：英字が1文字の場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 英字が1文字の場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ResidenceCardWith1Letter_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.ResidenceCard`、`idNumber`（string?）：`"A12345678"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.29 UT-SP-IDNUM-029：英字が3文字の場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 英字が3文字の場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ResidenceCardWith3Letters_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.ResidenceCard`、`idNumber`（string?）：`"ABC12345678"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.30 UT-SP-IDNUM-030：数字が7文字の場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 数字が7文字の場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ResidenceCardWith7Digits_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.ResidenceCard`、`idNumber`（string?）：`"AB1234567"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.31 UT-SP-IDNUM-031：数字が9文字の場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 数字が9文字の場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ResidenceCardWith9Digits_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.ResidenceCard`、`idNumber`（string?）：`"AB123456789"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.32 UT-SP-IDNUM-032：英字部分の小文字を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 英字部分の小文字を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ResidenceCardWithLowercase_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.ResidenceCard`、`idNumber`（string?）：`"ab12345678"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.33 UT-SP-IDNUM-033：数字部分に英字がある場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 数字部分に英字がある場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ResidenceCardWithLetterInDigits_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.ResidenceCard`、`idNumber`（string?）：`"AB1234567C"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.34 UT-SP-IDNUM-034：英字部分に数字がある場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 英字部分に数字がある場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ResidenceCardWithDigitInLetters_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.ResidenceCard`、`idNumber`（string?）：`"A112345678"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.35 UT-SP-IDNUM-035：数字12文字の形式を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 数字12文字の形式を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ValidDriverLicense_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.DriverLicense`、`idNumber`（string?）：`"123456789012"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.36 UT-SP-IDNUM-036：先頭が0でも12文字の数字形式を許可する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 先頭が0でも12文字の数字形式を許可する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_DriverLicenseWithLeadingZero_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.DriverLicense`、`idNumber`（string?）：`"012345678901"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.37 UT-SP-IDNUM-037：11文字を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 11文字を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_DriverLicenseWith11Digits_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.DriverLicense`、`idNumber`（string?）：`"12345678901"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.38 UT-SP-IDNUM-038：13文字を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 13文字を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_DriverLicenseWith13Digits_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.DriverLicense`、`idNumber`（string?）：`"1234567890123"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.39 UT-SP-IDNUM-039：英字を含む場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 英字を含む場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_DriverLicenseWithLetter_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.DriverLicense`、`idNumber`（string?）：`"12345678901A"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.40 UT-SP-IDNUM-040：空白を含む場合を拒否する

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 空白を含む場合を拒否する。現行設計の入力判定条件に基づく。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_DriverLicenseWithSpace_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.DriverLicense`、`idNumber`（string?）：`"12345678901 "` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.41 UT-SP-IDNUM-041：末尾改行を含むため厳密な18文字の形式ではない。

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・厳密形式 |
| 検証目的・仕様根拠 | 末尾改行を含むため厳密な18文字の形式ではない。厳密な文字列全体の形式判定仕様に基づく（第6章参照）。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWithTrailingNewline_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"000000199001010018\n"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.42 UT-SP-IDNUM-042：末尾改行を含むため英数字のみの形式ではない。

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・厳密形式 |
| 検証目的・仕様根拠 | 末尾改行を含むため英数字のみの形式ではない。厳密な文字列全体の形式判定仕様に基づく（第6章参照）。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_PassportWithTrailingNewline_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.Passport`、`idNumber`（string?）：`"AB1234\n"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.43 UT-SP-IDNUM-043：末尾改行を含むため厳密な10文字の形式ではない。

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・厳密形式 |
| 検証目的・仕様根拠 | 末尾改行を含むため厳密な10文字の形式ではない。厳密な文字列全体の形式判定仕様に基づく（第6章参照）。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ResidenceCardWithTrailingNewline_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.ResidenceCard`、`idNumber`（string?）：`"AB12345678\n"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.44 UT-SP-IDNUM-044：末尾改行を含むため厳密な12文字の形式ではない。

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・厳密形式 |
| 検証目的・仕様根拠 | 末尾改行を含むため厳密な12文字の形式ではない。厳密な文字列全体の形式判定仕様に基づく（第6章参照）。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_DriverLicenseWithTrailingNewline_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.DriverLicense`、`idNumber`（string?）：`"123456789012\n"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.45 UT-SP-IDNUM-045：全角数字を拒否する。

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・厳密形式 |
| 検証目的・仕様根拠 | 全角数字を拒否する。厳密な文字列全体の形式判定仕様に基づく（第6章参照）。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_ResidenceCardWithFullwidthDigits_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.ResidenceCard`、`idNumber`（string?）：`"AB１２３４５６７８"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.46 UT-SP-IDNUM-046：全角数字を拒否する。

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・厳密形式 |
| 検証目的・仕様根拠 | 全角数字を拒否する。厳密な文字列全体の形式判定仕様に基づく（第6章参照）。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_DriverLicenseWithFullwidthDigits_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.DriverLicense`、`idNumber`（string?）：`"１２３４５６７８９０１２"` |
| その他 | 共通条件に準拠する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.47 UT-SP-IDNUM-047：全角数字を拒否する。

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・厳密形式 |
| 検証目的・仕様根拠 | 全角数字を拒否する。厳密な文字列全体の形式判定仕様に基づく（第6章参照）。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWithFullwidthDigit_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"０00000199001010018"` |
| その他 | 先頭文字は全角数字「０」（U+FF10）。旧実装では検査文字不一致でも false となり得るため、形式判定の独立した確認は UT-SP-IDNUM-048 と組み合わせて行う。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.48 UT-SP-IDNUM-048：旧実装の検査文字計算で整合しても、全角数字を含む IDCard を拒否する。

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.IdNumberValidator` |
| テスト対象メソッド | `IsValid(IDType idType, string? idNumber)` |
| テスト観点 | 異常系・厳密形式・回帰確認 |
| 検証目的・仕様根拠 | 全角数字を含む IDCard は、日付及び旧実装の検査文字計算が整合しても拒否する。047 では検査文字の不一致によって形式判定の不具合が隠蔽され得るため、旧実装の検査文字に一致する入力を追加し、形式判定そのものを確認する。 |
| 対応テストコード | `Common/Validations/IdNumberValidatorTests.cs` / `IdNumberValidatorTests` / `IsValid_IdCardWithFullwidthDigitAndMatchingChecksum_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `idType`（IDType）：`IDType.IDCard`、`idNumber`（string?）：`"０00000199001010013"` |
| その他 | 先頭文字は全角数字「０」（U+FF10）、残りは半角数字。全18文字、日付部分は 19900101。旧実装の文字コード差分による重み付け和は 456817、11 による剰余は 9、対応する検査文字は 3。期待値はこの計算結果にかかわらず false とする。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`IdNumberValidator.IsValid(idType, idNumber)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 入口判定、switch の全定義済み種別及び既定分岐、各形式判定、日付判定、検査文字一致・不一致及び重み付け計算ループの実行・終了を確認する。空入力判定は公開入口に集約し、private メソッドの重複判定は削除済み。全48件で有効・無効判定及び修正箇所の回帰を確認する。 |

### 6.1 カバレッジ及び仕様確認事項

| 管理 ID | 対象 | 確認事項 | 対応案 | 状態 |
|---|---|---|---|---|
| IDNUM-REVIEW-001 | 4つの private メソッド | IsValid の入口で null・空文字・空白のみの入力を拒否するため、private メソッド内の同一条件の true 分岐及び return false は到達不能であった。 | コードレビューで不要な重複処理と判断し、4箇所の判定を削除した。公開入口の判定は維持し、UT-SP-IDNUM-001～003 を含む全ケースで回帰確認する。カバレッジ除外は行わない。 | 対応済み |
| IDNUM-REVIEW-002 | 全4種の正規表現 | .NET の正規表現の `$` は終端改行の直前にも一致し得る。 | 末尾改行を拒否する仕様とし、終端アンカーを `\z` に修正した。UT-SP-IDNUM-041～044 を採用し、回帰確認する。 | 対応済み |
| IDNUM-REVIEW-003 | IDCard・ResidenceCard・DriverLicense | `\d` は Unicode 十進数字にも一致し得る。一方 IDCard の検査文字計算は ASCII の '0' との差分を利用するため、047 のみでは形式判定不具合を検出できない場合がある。 | 半角数字に限定する仕様とし、該当正規表現を `[0-9]` に修正した。IDCard の検査文字も半角数字又は X に限定する。UT-SP-IDNUM-045～047 を採用し、旧実装で検査文字が整合する048を追加する。 | 対応済み |
| IDNUM-REVIEW-004 | IDCard の日付及び大文字化 | TryParseExact の provider が null、ToUpper がカルチャ依存である。 | テスト共通条件では InvariantCulture を使用し、実行前のカルチャを復元する。実運用上もカルチャ非依存とすべきかは別途設計確認とし、今回の修正対象には含めない。 | テスト条件対応済み／実運用仕様は別途確認 |

IDNUM-REVIEW-001 は製造時の重複処理に対するコードレビュー指摘として扱い、単にカバレッジ目標を達成するための変更とは区別する。到達不能分岐を数値のみの目的で非公開メソッドへ直接入力すること、又は合理的理由なく除外することは行わない。IDNUM-REVIEW-002・003 に関連する判定不具合は単体テスト結果報告書に記録する。変更後の全48件及びカバレッジは正式実行対象コミットで再確認し、実測結果は各報告書で管理する。

目標未達箇所及び個別除外の理由、対応方針、代替検証方法等はカバレッジ報告書に記載する。

## 7. 仕様書レビュー及び確定条件

- [ ] 対象クラス及びメソッドの範囲が明確である。
- [ ] 対象外の理由及び必要な代替検証方法が明確である。
- [ ] 必要な正常系・異常系・境界値及び分岐等が検討されている。
- [ ] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [ ] テストケース ID が重複していない。
- [ ] テストケース ID とテストコードの対応を確認できる。
- [ ] 設計基準コミット及び仕様根拠が明確である。
- [ ] 単体テスト方針書との整合性が確認されている。
- [ ] IDNUM-REVIEW-001～003 の対応内容、IDNUM-REVIEW-004 のテスト条件及び別途確認事項が明確である。
- [ ] UT-SP-IDNUM-041～048 の採用、期待値及び修正後のソース・テストコードとの整合性が確認されている。

レビュー項目は未確認の場合は [ ]、確認済みの場合は [x] として管理する。本改訂版はレビュー中とし、仕様書のレビュー及び指摘事項への対応が完了した後、ステータスを「確定」とする。正式実行の SHA は対象版のコミット後に結果報告書へ登録する。

仕様書の確定後にテスト設計の変更又はテストケースの追加が発生した場合は、本書及び改訂履歴に反映し、必要なレビューを実施する。

正式な単体テストの実行については、単体テスト方針書 6.5 に従う。

実際のテスト結果（実施日、実行コミット、実際の結果、合否、エビデンス、不具合及び再テスト結果）は単体テスト結果報告書に記録し、実測カバレッジはカバレッジ報告書に記録する。

モジュール単位の完了判定は単体テスト方針書 9.1 に従い、単体テスト工程全体の完了判定は 9.2 に従う。