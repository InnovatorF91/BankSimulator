# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（Totp） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | Totp |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/30 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.4 |
| 設計基準コミット | db40227e3830f70b84f3ed84173f6c50697b7d79（製品コード修正前の基準） |
| 設計対象ソース | ServerProject/Common/Totp/Totp.cs（2026/12/30 修正、Git 登録未確認） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/30 | 初版作成。Base32 定数化、到達不能な防御分岐・不要な文字列処理削除、ASCII 数字限定、URI と検証処理の引数契約統一を反映 |
| Ver.1.0 | 2026/12/31 | UT 68件及び全222件合格、行94/94・分岐44/44を確認し確定（実施日2026/12/30） |

## 1. 目的

Totp の TOTP URI 構築及び HMAC-SHA1 に基づく TOTP コード照合を検証する。Base64 から Base32 への変換、パディングのない secret、URI エスケープ、既定値・明示指定値、必須引数及び設定値の検証、コード形式、固定時刻・時間境界・許容ドリフト、シークレット不一致時の拒否を確認する。RFC の既知の期待値により、単に自実装の出力を照合する循環的検証を避ける。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | ServerProject.Common.Totp | `BuildTotpUri(string issuer, string accountName, string base64Secret, int digits = 6, int period = 30, string algorithm = "SHA1")` | URI、Base32、エスケープ、既定値、引数検証 | UT-SV-TOTP-001～027 |
| 2 | ServerProject.Common.Totp | `VerifyCodeFromBase64Secret(string base64Secret, string code, DateTime now, int periodSeconds = 30, int digits = 6, int allowedDriftSteps = 1)` | TOTP の照合、時間・桁数・形式・入力契約及び例外 | UT-SV-TOTP-028～068 |
| 3 | ServerProject.Common.Totp | `Base32Encode(byte[] data)`（private） | 公開メソッド経由でバイト追加・ビット抽出・端数ビット処理、アルファベット使用 | UT-SV-TOTP-001～008 |
| 4 | ServerProject.Common.Totp | `ValidateDigits(int digits)`（private） | 両公開メソッド経由で6・8を許可し5・7・9を拒否 | 各公開メソッドの該当ケース |
| 5 | ServerProject.Common.Totp | `ComputeTotp(byte[] key, long timestep, int digits)`（private） | 公開検証メソッド経由で HMAC-SHA1、カウンタ・動的切詰め・ゼロ埋め | RFC ベクトル及び時間窓・不一致の各ケース |

対象ソース：`ServerProject/Common/Totp/Totp.cs`。設計基準コミットは修正前の Git 状態であり、正式実行コミットではない。修正後ソースとの Git 照合はアップロード後に確認する。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Base32Alphabet の const 宣言 | 実行可能な独自処理を持たない定数宣言 | 8.3.9 | Base32 を使用する URI の固定期待値で確認。定数自体の反射検証なし |
| 2 | private メソッドの直接呼出し | 公開契約を通じ実行可能 | 6.2、6.3、8.3.9 | 公開メソッド経由の正常・異常・境界値で検証。測定対象から除外しない |
| 3 | Base32Encode に対する null・空配列の直接投入 | 唯一の呼出し元は空白のシークレットを拒否し、Base64 デコード成功後の非空配列を渡す | 7、8.3.9 | 公開引数の null・空文字・空白・不正Base64を確認。private に到達不能な状態を人工的に作らない |
| 4 | Convert、Uri、HMACSHA1、DateTimeOffset 等のライブラリ内部 | 標準ライブラリの内部処理 | 8.3.9 | 固定期待値及び例外型により自プロジェクトの入力・出力契約を確認 |
| 5 | AuthService の認証成立・2FA 登録・QR 表示・実認証アプリとの相互運用、再利用防止・試行回数制限 | Totp 単体の責務外 | 6.3、7 | AuthService 等の利用側 UT 及び結合テストで確認。コード再利用の拒否を本クラスの仕様として仮定しない |
| 6 | DateTime の Local/Unspecified、Unix epoch 前の時刻 | 実利用側が UTC 現在時刻を渡す前提。歴史的負カウンタは非業務範囲 | 7 | 利用側 UTC 契約を確認。必要時は日時契約を別途定義 |
| 7 | 極大の許容ドリフト・期間及び外部からの設定値制御 | 本実装に上限検証なし。極大ドリフトを実行すると著しい時間を要する | 7、8.3.9 | 利用側で入力制御及び既定値の適用を確認。上限ポリシーは別途検討 |

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Totp/TotpTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.Common.Totp |
| 実行方法 | Run-UnitTests.ps1（方針書6.4） |
| カバレッジ設定 | coverage.runsettings（新規除外なし） |
| 依存先・分離方法 | 静的クラス・引数指定による独立処理。モック不要。HMACSHA1・Base64・URI は実ライブラリを使用 |
| その他の実行条件 | 実現在時刻・乱数・DB・HTTP・実顧客データを使用しない。時刻は固定、カルチャ非依存の固定文字列を比較する |

### 3.1 共通テストデータ及び確認方法

- URI の既定入力：issuer = `"BankSimulator"`、accountName = `"alice@example.com"`、base64Secret = `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="`。digits・period・algorithm は省略（6・30・SHA1）。
- TOTP 検証の既定入力：base64Secret = `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="`（公開 RFC 6238 SHA1 テスト用 ASCII シークレット 20 バイト）、code = `"287082"`、now = `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime`、periodSeconds・digits・allowedDriftSteps は省略（30・6・1）。
- テスト用名前空間末尾の Totp と製品型 Totp の名前衝突を避けるため、`using TotpUnderTest = ServerProject.Common.Totp;` の型エイリアスを使用する。
- 各ケースは下記詳細の指定値のみを置き換える。now の指定は Unix 秒から `DateTimeOffset.FromUnixTimeSeconds(指定値).UtcDateTime` に変換し、必ず UTC を使用する。引数省略と明示指定を区別する。
- URI は全体文字列を完全一致で確認する。期待値は RFC 4648 の Base32 既知値（URI 用に末尾の = を除去）及び明示したエスケープ結果を使用し、製品の Base32Encode を期待値生成に再利用しない。
- TOTP の期待値は RFC 6238 Appendix B の HMAC-SHA1 固定ベクトル及び RFC 4226 Appendix D の HOTP 固定ベクトル（TOTP の各タイムステップをカウンタとする）を利用する。以下に固定の値を記載する。UT コード側で対象実装を複製して期待値を計算しない。
- 例外型の一致は Assert.Throws、ParamName がある引数例外はその引数名も一致を確認する。実装では xUnit v3 の Assert.Throws<T>(paramName, Action) により例外型と ParamName を1回の Assert で検証した（各ケース記載の個別確認と等価）。標準ライブラリのローカライズされた例外メッセージは固定しない。
- null は仕様確認のため `null!` で明示的に入力する（コンパイラ警告を回避）。各ケースは [Fact] 1件とし、モック設定はなし。

| Unix 時間ステップ（30秒） | 6桁コード（テストシークレット） |
|---|---|
| 0 | 755224 |
| 1 | 287082 |
| 2 | 359152 |
| 3 | 969429 |
| 4 | 338314 |
| 5 | 254676 |

時刻90秒（ステップ3）の既定許容窓は、ステップ2・3・4に対応する。RFC ベクトルは UT-SV-TOTP-028～033 で確認する。誤りコード及び異なるシークレットの値は許容窓で一致しないことを独立計算で確認した。

参考仕様（テスト値の根拠）：
- [RFC 4648 §10 — Test Vectors](https://www.rfc-editor.org/rfc/rfc4648.html#section-10)
- [RFC 4226 Appendix D — HOTP Algorithm: Test Values](https://www.rfc-editor.org/rfc/rfc4226.html#appendix-D)
- [RFC 6238 Appendix B — Test Vectors](https://www.rfc-editor.org/rfc/rfc6238.html#appendix-B)

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-TOTP-001 | Totp | BuildTotpUri | 正常系（URI生成・エンコード） | RFC 4648 Base32 ベクトル（1バイト） | BuildTotpUri_Rfc4648_1ByteSecret_ReturnsUnpaddedBase32Uri |
| UT-SV-TOTP-002 | Totp | BuildTotpUri | 正常系（URI生成・エンコード） | RFC 4648 Base32 ベクトル（2バイト） | BuildTotpUri_Rfc4648_2ByteSecret_ReturnsUnpaddedBase32Uri |
| UT-SV-TOTP-003 | Totp | BuildTotpUri | 正常系（URI生成・エンコード） | RFC 4648 Base32 ベクトル（3バイト） | BuildTotpUri_Rfc4648_3ByteSecret_ReturnsUnpaddedBase32Uri |
| UT-SV-TOTP-004 | Totp | BuildTotpUri | 正常系（URI生成・エンコード） | RFC 4648 Base32 ベクトル（4バイト） | BuildTotpUri_Rfc4648_4ByteSecret_ReturnsUnpaddedBase32Uri |
| UT-SV-TOTP-005 | Totp | BuildTotpUri | 正常系（URI生成・エンコード） | RFC 4648 Base32 ベクトル（5バイト） | BuildTotpUri_Rfc4648_5ByteSecret_ReturnsUnpaddedBase32Uri |
| UT-SV-TOTP-006 | Totp | BuildTotpUri | 正常系（URI生成・エンコード） | RFC 4648 Base32 ベクトル（6バイト） | BuildTotpUri_Rfc4648_6ByteSecret_ReturnsUnpaddedBase32Uri |
| UT-SV-TOTP-007 | Totp | BuildTotpUri | 正常系（URI生成・エンコード） | バイナリシークレット・URI エスケープ | BuildTotpUri_BinarySecretAndSpecialCharacters_ReturnsEscapedUri |
| UT-SV-TOTP-008 | Totp | BuildTotpUri | 正常系（URI生成・エンコード） | 8桁・最小有効期間・小文字アルゴリズム | BuildTotpUri_EightDigitsOneSecondLowercaseSha1_ReturnsCanonicalUri |
| UT-SV-TOTP-009 | Totp | BuildTotpUri | 異常系（引数検証） | issuer が null | BuildTotpUri_IssuerNull_ThrowsArgumentException |
| UT-SV-TOTP-010 | Totp | BuildTotpUri | 異常系（引数検証） | issuer が 空文字 | BuildTotpUri_IssuerEmpty_ThrowsArgumentException |
| UT-SV-TOTP-011 | Totp | BuildTotpUri | 異常系（引数検証） | issuer が 空白のみ | BuildTotpUri_IssuerWhitespace_ThrowsArgumentException |
| UT-SV-TOTP-012 | Totp | BuildTotpUri | 異常系（引数検証） | accountName が null | BuildTotpUri_AccountNameNull_ThrowsArgumentException |
| UT-SV-TOTP-013 | Totp | BuildTotpUri | 異常系（引数検証） | accountName が 空文字 | BuildTotpUri_AccountNameEmpty_ThrowsArgumentException |
| UT-SV-TOTP-014 | Totp | BuildTotpUri | 異常系（引数検証） | accountName が 空白のみ | BuildTotpUri_AccountNameWhitespace_ThrowsArgumentException |
| UT-SV-TOTP-015 | Totp | BuildTotpUri | 異常系（引数検証） | base64Secret が null | BuildTotpUri_Base64SecretNull_ThrowsArgumentException |
| UT-SV-TOTP-016 | Totp | BuildTotpUri | 異常系（引数検証） | base64Secret が 空文字 | BuildTotpUri_Base64SecretEmpty_ThrowsArgumentException |
| UT-SV-TOTP-017 | Totp | BuildTotpUri | 異常系（引数検証） | base64Secret が 空白のみ | BuildTotpUri_Base64SecretWhitespace_ThrowsArgumentException |
| UT-SV-TOTP-018 | Totp | BuildTotpUri | 異常系（引数検証） | 不正 Base64 | BuildTotpUri_MalformedSecret_ThrowsFormatException |
| UT-SV-TOTP-019 | Totp | BuildTotpUri | 異常系（引数検証） | 未対応桁数（5） | BuildTotpUri_DigitsBelowSix_ThrowsArgumentOutOfRangeException |
| UT-SV-TOTP-020 | Totp | BuildTotpUri | 異常系（引数検証） | 未対応桁数（7） | BuildTotpUri_DigitsBetweenSixAndEight_ThrowsArgumentOutOfRangeException |
| UT-SV-TOTP-021 | Totp | BuildTotpUri | 異常系（引数検証） | 未対応桁数（9） | BuildTotpUri_DigitsAboveEight_ThrowsArgumentOutOfRangeException |
| UT-SV-TOTP-022 | Totp | BuildTotpUri | 異常系（引数検証） | 無効な有効期間（0） | BuildTotpUri_PeriodZero_ThrowsArgumentOutOfRangeException |
| UT-SV-TOTP-023 | Totp | BuildTotpUri | 異常系（引数検証） | 無効な有効期間（-1） | BuildTotpUri_PeriodNegative_ThrowsArgumentOutOfRangeException |
| UT-SV-TOTP-024 | Totp | BuildTotpUri | 異常系（引数検証） | 未対応アルゴリズム SHA256 | BuildTotpUri_AlgorithmUnsupported_ThrowsArgumentException |
| UT-SV-TOTP-025 | Totp | BuildTotpUri | 異常系（引数検証） | algorithm が null | BuildTotpUri_AlgorithmNull_ThrowsArgumentException |
| UT-SV-TOTP-026 | Totp | BuildTotpUri | 異常系（引数検証） | algorithm が空文字 | BuildTotpUri_AlgorithmEmpty_ThrowsArgumentException |
| UT-SV-TOTP-027 | Totp | BuildTotpUri | 異常系（引数検証） | algorithm が空白のみ | BuildTotpUri_AlgorithmWhitespace_ThrowsArgumentException |
| UT-SV-TOTP-028 | Totp | VerifyCodeFromBase64Secret | 正常系（TOTP 検証） | RFC 6238 SHA1 ベクトル（Unix秒 59） | VerifyCodeFromBase64Secret_Rfc6238Sha1At59_ReturnsTrue |
| UT-SV-TOTP-029 | Totp | VerifyCodeFromBase64Secret | 正常系（TOTP 検証） | RFC 6238 SHA1 ベクトル（Unix秒 1111111109） | VerifyCodeFromBase64Secret_Rfc6238Sha1At1111111109_ReturnsTrue |
| UT-SV-TOTP-030 | Totp | VerifyCodeFromBase64Secret | 正常系（TOTP 検証） | RFC 6238 SHA1 ベクトル（Unix秒 1111111111） | VerifyCodeFromBase64Secret_Rfc6238Sha1At1111111111_ReturnsTrue |
| UT-SV-TOTP-031 | Totp | VerifyCodeFromBase64Secret | 正常系（TOTP 検証） | RFC 6238 SHA1 ベクトル（Unix秒 1234567890） | VerifyCodeFromBase64Secret_Rfc6238Sha1At1234567890_ReturnsTrue |
| UT-SV-TOTP-032 | Totp | VerifyCodeFromBase64Secret | 正常系（TOTP 検証） | RFC 6238 SHA1 ベクトル（Unix秒 2000000000） | VerifyCodeFromBase64Secret_Rfc6238Sha1At2000000000_ReturnsTrue |
| UT-SV-TOTP-033 | Totp | VerifyCodeFromBase64Secret | 正常系（TOTP 検証） | RFC 6238 SHA1 ベクトル（Unix秒 20000000000） | VerifyCodeFromBase64Secret_Rfc6238Sha1At20000000000_ReturnsTrue |
| UT-SV-TOTP-034 | Totp | VerifyCodeFromBase64Secret | 正常系（TOTP 検証） | 6桁・先頭ゼロ | VerifyCodeFromBase64Secret_SixDigitsWithLeadingZero_ReturnsTrue |
| UT-SV-TOTP-035 | Totp | VerifyCodeFromBase64Secret | 正常系（TOTP 検証） | 既定パラメータ・現在ステップ | VerifyCodeFromBase64Secret_DefaultArgumentsCurrentStep_ReturnsTrue |
| UT-SV-TOTP-036 | Totp | VerifyCodeFromBase64Secret | 境界値（時間ドリフト） | 許容範囲内の過去1ステップ | VerifyCodeFromBase64Secret_PreviousStepWithinDefaultDrift_ReturnsTrue |
| UT-SV-TOTP-037 | Totp | VerifyCodeFromBase64Secret | 境界値（時間ドリフト） | 許容範囲内の未来1ステップ | VerifyCodeFromBase64Secret_NextStepWithinDefaultDrift_ReturnsTrue |
| UT-SV-TOTP-038 | Totp | VerifyCodeFromBase64Secret | 境界値（時間ドリフト） | 許容範囲外の過去2ステップ | VerifyCodeFromBase64Secret_PreviousStepOutsideDefaultDrift_ReturnsFalse |
| UT-SV-TOTP-039 | Totp | VerifyCodeFromBase64Secret | 境界値（時間ドリフト） | 許容範囲外の未来2ステップ | VerifyCodeFromBase64Secret_NextStepOutsideDefaultDrift_ReturnsFalse |
| UT-SV-TOTP-040 | Totp | VerifyCodeFromBase64Secret | 境界値（時間ドリフト） | 許容ドリフト0・前ステップ拒否 | VerifyCodeFromBase64Secret_ZeroDriftPreviousStep_ReturnsFalse |
| UT-SV-TOTP-041 | Totp | VerifyCodeFromBase64Secret | 境界値（時間ドリフト） | 許容ドリフト2・過去2ステップ受理 | VerifyCodeFromBase64Secret_TwoDriftStepsPreviousSecondStep_ReturnsTrue |
| UT-SV-TOTP-042 | Totp | VerifyCodeFromBase64Secret | 境界値（時間ステップ） | 有効期間切替直前（59秒） | VerifyCodeFromBase64Secret_ImmediatelyBeforeStepBoundary_ReturnsTrue |
| UT-SV-TOTP-043 | Totp | VerifyCodeFromBase64Secret | 境界値（時間ステップ） | 有効期間切替直後（60秒） | VerifyCodeFromBase64Secret_AtStepBoundaryCurrentCode_ReturnsTrue |
| UT-SV-TOTP-044 | Totp | VerifyCodeFromBase64Secret | 境界値（時間ステップ） | 切替後に前期間コードを拒否 | VerifyCodeFromBase64Secret_AtStepBoundaryOldCode_ReturnsFalse |
| UT-SV-TOTP-045 | Totp | VerifyCodeFromBase64Secret | 境界値（有効期間） | 最小有効期間1秒 | VerifyCodeFromBase64Secret_OneSecondPeriod_ReturnsTrue |
| UT-SV-TOTP-046 | Totp | VerifyCodeFromBase64Secret | 異常系（TOTP 拒否） | 不一致の6桁コード | VerifyCodeFromBase64Secret_IncorrectSixDigitCode_ReturnsFalse |
| UT-SV-TOTP-047 | Totp | VerifyCodeFromBase64Secret | 異常系（TOTP 拒否） | 異なるシークレット | VerifyCodeFromBase64Secret_DifferentSecret_ReturnsFalse |
| UT-SV-TOTP-048 | Totp | VerifyCodeFromBase64Secret | 異常系（TOTP 拒否） | シークレット が null | VerifyCodeFromBase64Secret_Base64SecretNull_ReturnsFalse |
| UT-SV-TOTP-049 | Totp | VerifyCodeFromBase64Secret | 異常系（TOTP 拒否） | シークレット が 空文字 | VerifyCodeFromBase64Secret_Base64SecretEmpty_ReturnsFalse |
| UT-SV-TOTP-050 | Totp | VerifyCodeFromBase64Secret | 異常系（TOTP 拒否） | シークレット が 空白のみ | VerifyCodeFromBase64Secret_Base64SecretWhitespace_ReturnsFalse |
| UT-SV-TOTP-051 | Totp | VerifyCodeFromBase64Secret | 異常系（TOTP 拒否） | コード が null | VerifyCodeFromBase64Secret_CodeNull_ReturnsFalse |
| UT-SV-TOTP-052 | Totp | VerifyCodeFromBase64Secret | 異常系（TOTP 拒否） | コード が 空文字 | VerifyCodeFromBase64Secret_CodeEmpty_ReturnsFalse |
| UT-SV-TOTP-053 | Totp | VerifyCodeFromBase64Secret | 異常系（TOTP 拒否） | コード が 空白のみ | VerifyCodeFromBase64Secret_CodeWhitespace_ReturnsFalse |
| UT-SV-TOTP-054 | Totp | VerifyCodeFromBase64Secret | 異常系（コード形式） | 5桁コード | VerifyCodeFromBase64Secret_TooShortCode_ReturnsFalse |
| UT-SV-TOTP-055 | Totp | VerifyCodeFromBase64Secret | 異常系（コード形式） | 7桁コード | VerifyCodeFromBase64Secret_TooLongCode_ReturnsFalse |
| UT-SV-TOTP-056 | Totp | VerifyCodeFromBase64Secret | 異常系（コード形式） | ASCII数字未満の文字 | VerifyCodeFromBase64Secret_AsciiBelowZero_ReturnsFalse |
| UT-SV-TOTP-057 | Totp | VerifyCodeFromBase64Secret | 異常系（コード形式） | ASCII数字超過の文字 | VerifyCodeFromBase64Secret_AsciiAboveNine_ReturnsFalse |
| UT-SV-TOTP-058 | Totp | VerifyCodeFromBase64Secret | 異常系（コード形式） | 全角数字 | VerifyCodeFromBase64Secret_FullwidthDigits_ReturnsFalse |
| UT-SV-TOTP-059 | Totp | VerifyCodeFromBase64Secret | 異常系（コード形式） | 区切り文字入りの有効コード | VerifyCodeFromBase64Secret_EmbeddedSeparator_ReturnsFalse |
| UT-SV-TOTP-060 | Totp | VerifyCodeFromBase64Secret | 異常系（コード形式） | 先頭空白付きの有効コード | VerifyCodeFromBase64Secret_LeadingWhitespace_ReturnsFalse |
| UT-SV-TOTP-061 | Totp | VerifyCodeFromBase64Secret | 異常系（コード形式） | 英字付きの有効コード | VerifyCodeFromBase64Secret_AppendedLetter_ReturnsFalse |
| UT-SV-TOTP-062 | Totp | VerifyCodeFromBase64Secret | 異常系（引数検証） | 不正 Base64（有効なコード形式） | VerifyCodeFromBase64Secret_MalformedSecret_ThrowsFormatException |
| UT-SV-TOTP-063 | Totp | VerifyCodeFromBase64Secret | 異常系（引数検証） | 未対応桁数（5） | VerifyCodeFromBase64Secret_DigitsBelowSix_ThrowsArgumentOutOfRangeException |
| UT-SV-TOTP-064 | Totp | VerifyCodeFromBase64Secret | 異常系（引数検証） | 未対応桁数（7） | VerifyCodeFromBase64Secret_DigitsBetweenSixAndEight_ThrowsArgumentOutOfRangeException |
| UT-SV-TOTP-065 | Totp | VerifyCodeFromBase64Secret | 異常系（引数検証） | 未対応桁数（9） | VerifyCodeFromBase64Secret_DigitsAboveEight_ThrowsArgumentOutOfRangeException |
| UT-SV-TOTP-066 | Totp | VerifyCodeFromBase64Secret | 異常系（引数検証） | 無効な有効期間（0） | VerifyCodeFromBase64Secret_PeriodZero_ThrowsArgumentOutOfRangeException |
| UT-SV-TOTP-067 | Totp | VerifyCodeFromBase64Secret | 異常系（引数検証） | 無効な有効期間（-1） | VerifyCodeFromBase64Secret_PeriodNegative_ThrowsArgumentOutOfRangeException |
| UT-SV-TOTP-068 | Totp | VerifyCodeFromBase64Secret | 異常系（引数検証） | 負の許容ドリフト | VerifyCodeFromBase64Secret_NegativeDrift_ThrowsArgumentOutOfRangeException |

合計：68件（正常・受理系22件、異常・拒否系46件。境界値は期待結果に応じて集計）。URI 構築27件（正常8件・異常19件）、コード照合41件（受理14件・拒否/例外27件）。既存154件に本68件を追加し、全222件合格を確認した。

### 4.1 テストケースの管理方法

- 方針書10.4に準拠。SV は ServerProject、TOTP は Totp を表し、連番は3桁。
- テストケース ID、[Fact] のメソッド名、結果報告書、不具合・再テスト管理を1対1に対応させる。

## 5. テストケース詳細

### 5.1 UT-SV-TOTP-001：RFC 4648 Base32 ベクトル（1バイト）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 正常系（URI生成・エンコード） |
| 検証目的・仕様根拠 | RFC 4648 §10 の 1 バイト入力の Base32 出力からパディングを除いた値と既定 URI パラメータを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_Rfc4648_1ByteSecret_ReturnsUnpaddedBase32Uri` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"Zg=="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.BuildTotpUri(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | URI 全体 | `otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MY&issuer=BankSimulator&algorithm=SHA1&digits=6&period=30` | Assert.Equal(expectedUri, actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-TOTP-002：RFC 4648 Base32 ベクトル（2バイト）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 正常系（URI生成・エンコード） |
| 検証目的・仕様根拠 | RFC 4648 §10 の 2 バイト入力の Base32 出力からパディングを除いた値と既定 URI パラメータを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_Rfc4648_2ByteSecret_ReturnsUnpaddedBase32Uri` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"Zm8="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.BuildTotpUri(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | URI 全体 | `otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MZXQ&issuer=BankSimulator&algorithm=SHA1&digits=6&period=30` | Assert.Equal(expectedUri, actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-TOTP-003：RFC 4648 Base32 ベクトル（3バイト）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 正常系（URI生成・エンコード） |
| 検証目的・仕様根拠 | RFC 4648 §10 の 3 バイト入力の Base32 出力からパディングを除いた値と既定 URI パラメータを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_Rfc4648_3ByteSecret_ReturnsUnpaddedBase32Uri` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"Zm9v"` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.BuildTotpUri(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | URI 全体 | `otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MZXW6&issuer=BankSimulator&algorithm=SHA1&digits=6&period=30` | Assert.Equal(expectedUri, actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-TOTP-004：RFC 4648 Base32 ベクトル（4バイト）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 正常系（URI生成・エンコード） |
| 検証目的・仕様根拠 | RFC 4648 §10 の 4 バイト入力の Base32 出力からパディングを除いた値と既定 URI パラメータを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_Rfc4648_4ByteSecret_ReturnsUnpaddedBase32Uri` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"Zm9vYg=="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.BuildTotpUri(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | URI 全体 | `otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MZXW6YQ&issuer=BankSimulator&algorithm=SHA1&digits=6&period=30` | Assert.Equal(expectedUri, actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.5 UT-SV-TOTP-005：RFC 4648 Base32 ベクトル（5バイト）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 正常系（URI生成・エンコード） |
| 検証目的・仕様根拠 | RFC 4648 §10 の 5 バイト入力の Base32 出力からパディングを除いた値と既定 URI パラメータを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_Rfc4648_5ByteSecret_ReturnsUnpaddedBase32Uri` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"Zm9vYmE="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.BuildTotpUri(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | URI 全体 | `otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MZXW6YTB&issuer=BankSimulator&algorithm=SHA1&digits=6&period=30` | Assert.Equal(expectedUri, actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.6 UT-SV-TOTP-006：RFC 4648 Base32 ベクトル（6バイト）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 正常系（URI生成・エンコード） |
| 検証目的・仕様根拠 | RFC 4648 §10 の 6 バイト入力の Base32 出力からパディングを除いた値と既定 URI パラメータを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_Rfc4648_6ByteSecret_ReturnsUnpaddedBase32Uri` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"Zm9vYmFy"` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.BuildTotpUri(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | URI 全体 | `otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MZXW6YTBOI&issuer=BankSimulator&algorithm=SHA1&digits=6&period=30` | Assert.Equal(expectedUri, actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.7 UT-SV-TOTP-007：バイナリシークレット・URI エスケープ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 正常系（URI生成・エンコード） |
| 検証目的・仕様根拠 | 上位ビットを含むバイト列、予約文字・空白・非 ASCII 文字のラベルと issuer のエスケープを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_BinarySecretAndSpecialCharacters_ReturnsEscapedUri` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"Bank & 東京"` |
| accountName | `"alice+test@example.com"` |
| base64Secret | `"/wCAfwH+"` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.BuildTotpUri(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | URI 全体 | `otpauth://totp/Bank%20%26%20%E6%9D%B1%E4%BA%AC%3Aalice%2Btest%40example.com?secret=74AIA7YB7Y&issuer=Bank%20%26%20%E6%9D%B1%E4%BA%AC&algorithm=SHA1&digits=6&period=30` | Assert.Equal(expectedUri, actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.8 UT-SV-TOTP-008：8桁・最小有効期間・小文字アルゴリズム

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 正常系（URI生成・エンコード） |
| 検証目的・仕様根拠 | 有効な非既定値、period の下限 1、大小文字を区別しない SHA1 の受理と正規化を確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_EightDigitsOneSecondLowercaseSha1_ReturnsCanonicalUri` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | `8` |
| period | `1` |
| algorithm | `"sha1"` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.BuildTotpUri(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | URI 全体 | `otpauth://totp/BankSimulator%3Aalice%40example.com?secret=GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ&issuer=BankSimulator&algorithm=SHA1&digits=8&period=1` | Assert.Equal(expectedUri, actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.9 UT-SV-TOTP-009：issuer が null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 必須引数が未指定の場合に URI を返さず、対象引数名を持つ例外を送出する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_IssuerNull_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `null!` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"issuer"` | Assert.Equal("issuer", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.10 UT-SV-TOTP-010：issuer が 空文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 必須引数が未指定の場合に URI を返さず、対象引数名を持つ例外を送出する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_IssuerEmpty_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `""` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"issuer"` | Assert.Equal("issuer", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.11 UT-SV-TOTP-011：issuer が 空白のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 必須引数が未指定の場合に URI を返さず、対象引数名を持つ例外を送出する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_IssuerWhitespace_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `" \t"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"issuer"` | Assert.Equal("issuer", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.12 UT-SV-TOTP-012：accountName が null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 必須引数が未指定の場合に URI を返さず、対象引数名を持つ例外を送出する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_AccountNameNull_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `null!` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"accountName"` | Assert.Equal("accountName", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.13 UT-SV-TOTP-013：accountName が 空文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 必須引数が未指定の場合に URI を返さず、対象引数名を持つ例外を送出する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_AccountNameEmpty_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `""` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"accountName"` | Assert.Equal("accountName", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.14 UT-SV-TOTP-014：accountName が 空白のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 必須引数が未指定の場合に URI を返さず、対象引数名を持つ例外を送出する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_AccountNameWhitespace_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `" \t"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"accountName"` | Assert.Equal("accountName", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.15 UT-SV-TOTP-015：base64Secret が null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 必須引数が未指定の場合に URI を返さず、対象引数名を持つ例外を送出する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_Base64SecretNull_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `null!` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"base64Secret"` | Assert.Equal("base64Secret", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.16 UT-SV-TOTP-016：base64Secret が 空文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 必須引数が未指定の場合に URI を返さず、対象引数名を持つ例外を送出する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_Base64SecretEmpty_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `""` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"base64Secret"` | Assert.Equal("base64Secret", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.17 UT-SV-TOTP-017：base64Secret が 空白のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 必須引数が未指定の場合に URI を返さず、対象引数名を持つ例外を送出する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_Base64SecretWhitespace_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `" \t"` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"base64Secret"` | Assert.Equal("base64Secret", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.18 UT-SV-TOTP-018：不正 Base64

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 空白ではない不正 Base64 のデコード例外が伝播する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_MalformedSecret_ThrowsFormatException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"%%%"` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<FormatException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | FormatException | Assert.Throws<FormatException>(...) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.19 UT-SV-TOTP-019：未対応桁数（5）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 許容値 6・8 の外側及び間の値を拒否し、単なる範囲指定ではないことを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_DigitsBelowSix_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | `5` |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"digits"` | Assert.Equal("digits", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.20 UT-SV-TOTP-020：未対応桁数（7）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 許容値 6・8 の外側及び間の値を拒否し、単なる範囲指定ではないことを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_DigitsBetweenSixAndEight_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | `7` |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"digits"` | Assert.Equal("digits", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.21 UT-SV-TOTP-021：未対応桁数（9）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 許容値 6・8 の外側及び間の値を拒否し、単なる範囲指定ではないことを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_DigitsAboveEight_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | `9` |
| period | 省略（既定値 `30`） |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"digits"` | Assert.Equal("digits", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.22 UT-SV-TOTP-022：無効な有効期間（0）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 有効期間の下限 1 未満を拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_PeriodZero_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | `0` |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"period"` | Assert.Equal("period", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.23 UT-SV-TOTP-023：無効な有効期間（-1）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 有効期間の下限 1 未満を拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_PeriodNegative_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | `-1` |
| algorithm | 省略（既定値 `"SHA1"`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"period"` | Assert.Equal("period", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.24 UT-SV-TOTP-024：未対応アルゴリズム SHA256

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | HMACSHA1 による検証と一致しないアルゴリズム指定を拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_AlgorithmUnsupported_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | `"SHA256"` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"algorithm"` | Assert.Equal("algorithm", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.25 UT-SV-TOTP-025：algorithm が null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | HMACSHA1 による検証と一致しないアルゴリズム指定を拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_AlgorithmNull_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | `null!` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"algorithm"` | Assert.Equal("algorithm", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.26 UT-SV-TOTP-026：algorithm が空文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | HMACSHA1 による検証と一致しないアルゴリズム指定を拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_AlgorithmEmpty_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | `""` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"algorithm"` | Assert.Equal("algorithm", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.27 UT-SV-TOTP-027：algorithm が空白のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `BuildTotpUri` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | HMACSHA1 による検証と一致しないアルゴリズム指定を拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `BuildTotpUri_AlgorithmWhitespace_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| issuer | `"BankSimulator"` |
| accountName | `"alice@example.com"` |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| digits | 省略（既定値 `6`） |
| period | 省略（既定値 `30`） |
| algorithm | `" "` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.BuildTotpUri(...)` を1回実行し、
`Assert.Throws<ArgumentException>(() => TotpUnderTest.BuildTotpUri(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException | Assert.Throws<ArgumentException>(...) |
| 2 | ParamName | `"algorithm"` | Assert.Equal("algorithm", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.28 UT-SV-TOTP-028：RFC 6238 SHA1 ベクトル（Unix秒 59）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 正常系（TOTP 検証） |
| 検証目的・仕様根拠 | RFC 6238 Appendix B の固定期待値で検証する。現在ステップのみに限定し、先頭ゼロ及び2038年以降の日時も含む。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_Rfc6238Sha1At59_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"94287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | `8` |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.29 UT-SV-TOTP-029：RFC 6238 SHA1 ベクトル（Unix秒 1111111109）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 正常系（TOTP 検証） |
| 検証目的・仕様根拠 | RFC 6238 Appendix B の固定期待値で検証する。現在ステップのみに限定し、先頭ゼロ及び2038年以降の日時も含む。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_Rfc6238Sha1At1111111109_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"07081804"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(1111111109).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | `8` |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.30 UT-SV-TOTP-030：RFC 6238 SHA1 ベクトル（Unix秒 1111111111）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 正常系（TOTP 検証） |
| 検証目的・仕様根拠 | RFC 6238 Appendix B の固定期待値で検証する。現在ステップのみに限定し、先頭ゼロ及び2038年以降の日時も含む。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_Rfc6238Sha1At1111111111_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"14050471"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(1111111111).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | `8` |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.31 UT-SV-TOTP-031：RFC 6238 SHA1 ベクトル（Unix秒 1234567890）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 正常系（TOTP 検証） |
| 検証目的・仕様根拠 | RFC 6238 Appendix B の固定期待値で検証する。現在ステップのみに限定し、先頭ゼロ及び2038年以降の日時も含む。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_Rfc6238Sha1At1234567890_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"89005924"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(1234567890).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | `8` |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.32 UT-SV-TOTP-032：RFC 6238 SHA1 ベクトル（Unix秒 2000000000）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 正常系（TOTP 検証） |
| 検証目的・仕様根拠 | RFC 6238 Appendix B の固定期待値で検証する。現在ステップのみに限定し、先頭ゼロ及び2038年以降の日時も含む。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_Rfc6238Sha1At2000000000_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"69279037"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(2000000000).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | `8` |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.33 UT-SV-TOTP-033：RFC 6238 SHA1 ベクトル（Unix秒 20000000000）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 正常系（TOTP 検証） |
| 検証目的・仕様根拠 | RFC 6238 Appendix B の固定期待値で検証する。現在ステップのみに限定し、先頭ゼロ及び2038年以降の日時も含む。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_Rfc6238Sha1At20000000000_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"65353130"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(20000000000).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | `8` |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.34 UT-SV-TOTP-034：6桁・先頭ゼロ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 正常系（TOTP 検証） |
| 検証目的・仕様根拠 | RFC 6238 の 07081804 を10^6で縮小した 081804。数値化により桁を失わないことを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_SixDigitsWithLeadingZero_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"081804"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(1111111109).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.35 UT-SV-TOTP-035：既定パラメータ・現在ステップ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 正常系（TOTP 検証） |
| 検証目的・仕様根拠 | 既定の30秒・6桁・±1ステップにて現在のコードを受理する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_DefaultArgumentsCurrentStep_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.36 UT-SV-TOTP-036：許容範囲内の過去1ステップ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 境界値（時間ドリフト） |
| 検証目的・仕様根拠 | 時刻90秒では現在ステップ3。既定の許容窓はステップ2～4であり、境界内外を左右対称に検証する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_PreviousStepWithinDefaultDrift_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"359152"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.37 UT-SV-TOTP-037：許容範囲内の未来1ステップ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 境界値（時間ドリフト） |
| 検証目的・仕様根拠 | 時刻90秒では現在ステップ3。既定の許容窓はステップ2～4であり、境界内外を左右対称に検証する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_NextStepWithinDefaultDrift_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"338314"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.38 UT-SV-TOTP-038：許容範囲外の過去2ステップ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 境界値（時間ドリフト） |
| 検証目的・仕様根拠 | 時刻90秒では現在ステップ3。既定の許容窓はステップ2～4であり、境界内外を左右対称に検証する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_PreviousStepOutsideDefaultDrift_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.39 UT-SV-TOTP-039：許容範囲外の未来2ステップ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 境界値（時間ドリフト） |
| 検証目的・仕様根拠 | 時刻90秒では現在ステップ3。既定の許容窓はステップ2～4であり、境界内外を左右対称に検証する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_NextStepOutsideDefaultDrift_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"254676"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.40 UT-SV-TOTP-040：許容ドリフト0・前ステップ拒否

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 境界値（時間ドリフト） |
| 検証目的・仕様根拠 | 許容ドリフト0では現在ステップ以外は拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_ZeroDriftPreviousStep_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"359152"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.41 UT-SV-TOTP-041：許容ドリフト2・過去2ステップ受理

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 境界値（時間ドリフト） |
| 検証目的・仕様根拠 | 既定値以外のドリフト指定がループ範囲に反映されることを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_TwoDriftStepsPreviousSecondStep_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | `2` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.42 UT-SV-TOTP-042：有効期間切替直前（59秒）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 境界値（時間ステップ） |
| 検証目的・仕様根拠 | 時刻59秒ではステップ1（30～59秒）。現在ステップのみでも287082を受理する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_ImmediatelyBeforeStepBoundary_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.43 UT-SV-TOTP-043：有効期間切替直後（60秒）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 境界値（時間ステップ） |
| 検証目的・仕様根拠 | 時刻60秒からステップ2に切り替わることを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_AtStepBoundaryCurrentCode_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"359152"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(60).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.44 UT-SV-TOTP-044：切替後に前期間コードを拒否

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 境界値（時間ステップ） |
| 検証目的・仕様根拠 | 時刻60秒に旧ステップ1の287082を拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_AtStepBoundaryOldCode_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(60).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.45 UT-SV-TOTP-045：最小有効期間1秒

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 境界値（有効期間） |
| 検証目的・仕様根拠 | periodSeconds=1 の時刻1秒はステップ1であり、既定期間の固定使用でないことを確認する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_OneSecondPeriod_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(1).UtcDateTime` |
| periodSeconds | `1` |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | `0` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | true | Assert.True(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.46 UT-SV-TOTP-046：不一致の6桁コード

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（TOTP 拒否） |
| 検証目的・仕様根拠 | 形式が正しいが、許容窓内の全候補と一致しないコードは拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_IncorrectSixDigitCode_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"000000"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.47 UT-SV-TOTP-047：異なるシークレット

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（TOTP 拒否） |
| 検証目的・仕様根拠 | 同じ時刻とコードでも異なるシークレットに対して検証が失敗する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_DifferentSecret_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTE="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.48 UT-SV-TOTP-048：シークレット が null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（TOTP 拒否） |
| 検証目的・仕様根拠 | 必須の照合データが欠落する場合は例外ではなく false を返す。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_Base64SecretNull_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `null!` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.49 UT-SV-TOTP-049：シークレット が 空文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（TOTP 拒否） |
| 検証目的・仕様根拠 | 必須の照合データが欠落する場合は例外ではなく false を返す。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_Base64SecretEmpty_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `""` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.50 UT-SV-TOTP-050：シークレット が 空白のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（TOTP 拒否） |
| 検証目的・仕様根拠 | 必須の照合データが欠落する場合は例外ではなく false を返す。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_Base64SecretWhitespace_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `" \t"` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.51 UT-SV-TOTP-051：コード が null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（TOTP 拒否） |
| 検証目的・仕様根拠 | 必須の照合データが欠落する場合は例外ではなく false を返す。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_CodeNull_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `null!` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.52 UT-SV-TOTP-052：コード が 空文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（TOTP 拒否） |
| 検証目的・仕様根拠 | 必須の照合データが欠落する場合は例外ではなく false を返す。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_CodeEmpty_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `""` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.53 UT-SV-TOTP-053：コード が 空白のみ

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（TOTP 拒否） |
| 検証目的・仕様根拠 | 必須の照合データが欠落する場合は例外ではなく false を返す。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_CodeWhitespace_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `" \t"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.54 UT-SV-TOTP-054：5桁コード

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（コード形式） |
| 検証目的・仕様根拠 | 桁数の下限外を拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_TooShortCode_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"28708"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.55 UT-SV-TOTP-055：7桁コード

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（コード形式） |
| 検証目的・仕様根拠 | 既定6桁を超える数字列を拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_TooLongCode_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"2870820"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.56 UT-SV-TOTP-056：ASCII数字未満の文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（コード形式） |
| 検証目的・仕様根拠 | 文字の下側比較（'-' が '0' 未満）で拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_AsciiBelowZero_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"28708-"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.57 UT-SV-TOTP-057：ASCII数字超過の文字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（コード形式） |
| 検証目的・仕様根拠 | 文字の上側比較（A > 9）で拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_AsciiAboveNine_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"28708A"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.58 UT-SV-TOTP-058：全角数字

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（コード形式） |
| 検証目的・仕様根拠 | Unicode の数字でも ASCII 数字以外は拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_FullwidthDigits_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"２８７０８２"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.59 UT-SV-TOTP-059：区切り文字入りの有効コード

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（コード形式） |
| 検証目的・仕様根拠 | 文字を除去すれば有効となる入力でも正規化せず拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_EmbeddedSeparator_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287-082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.60 UT-SV-TOTP-060：先頭空白付きの有効コード

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（コード形式） |
| 検証目的・仕様根拠 | 前後の空白を Trim して受理せず、入力そのものを拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_LeadingWhitespace_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `" 287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.61 UT-SV-TOTP-061：英字付きの有効コード

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（コード形式） |
| 検証目的・仕様根拠 | 以前の任意文字除去で受理され得た入力を拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_AppendedLetter_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082x"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

`var actual = TotpUnderTest.VerifyCodeFromBase64Secret(...);` を上記の引数で1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | false | Assert.False(actual) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.62 UT-SV-TOTP-062：不正 Base64（有効なコード形式）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | コード形式が正しい場合に到達する Base64 デコード処理の例外が伝播する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_MalformedSecret_ThrowsFormatException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"%%%"` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.VerifyCodeFromBase64Secret(...)` を1回実行し、
`Assert.Throws<FormatException>(() => TotpUnderTest.VerifyCodeFromBase64Secret(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | FormatException | Assert.Throws<FormatException>(...) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.63 UT-SV-TOTP-063：未対応桁数（5）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 照合実行前に桁数を検証する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_DigitsBelowSix_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | `5` |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.VerifyCodeFromBase64Secret(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.VerifyCodeFromBase64Secret(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"digits"` | Assert.Equal("digits", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.64 UT-SV-TOTP-064：未対応桁数（7）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 照合実行前に桁数を検証する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_DigitsBetweenSixAndEight_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | `7` |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.VerifyCodeFromBase64Secret(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.VerifyCodeFromBase64Secret(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"digits"` | Assert.Equal("digits", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.65 UT-SV-TOTP-065：未対応桁数（9）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 照合実行前に桁数を検証する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_DigitsAboveEight_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | `9` |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.VerifyCodeFromBase64Secret(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.VerifyCodeFromBase64Secret(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"digits"` | Assert.Equal("digits", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.66 UT-SV-TOTP-066：無効な有効期間（0）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 不正な除算や時間ステップ算出を防止する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_PeriodZero_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | `0` |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.VerifyCodeFromBase64Secret(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.VerifyCodeFromBase64Secret(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"periodSeconds"` | Assert.Equal("periodSeconds", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.67 UT-SV-TOTP-067：無効な有効期間（-1）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 不正な除算や時間ステップ算出を防止する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_PeriodNegative_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | `-1` |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | 省略（既定値 `1`） |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.VerifyCodeFromBase64Secret(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.VerifyCodeFromBase64Secret(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"periodSeconds"` | Assert.Equal("periodSeconds", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.68 UT-SV-TOTP-068：負の許容ドリフト

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.Totp |
| テスト対象メソッド | `VerifyCodeFromBase64Secret` |
| テスト観点 | 異常系（引数検証） |
| 検証目的・仕様根拠 | 負の許容値を入力契約違反として拒否する。 |
| 対応テストコード | `Common/Totp/TotpTests.cs` / `TotpTests` / `VerifyCodeFromBase64Secret_NegativeDrift_ThrowsArgumentOutOfRangeException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通入力。ケース固有の指定値を以下に示す。 |
| base64Secret | `"MTIzNDU2Nzg5MDEyMzQ1Njc4OTA="` |
| code | `"287082"` |
| now | `DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime` |
| periodSeconds | 省略（既定値 `30`） |
| digits | 省略（既定値 `6`） |
| allowedDriftSteps | `-1` |

#### Arrange：モック設定

なし。静的処理のためテスト入力で分離する。

#### Act：実行内容

上記の引数で `TotpUnderTest.VerifyCodeFromBase64Secret(...)` を1回実行し、
`Assert.Throws<ArgumentOutOfRangeException>(() => TotpUnderTest.VerifyCodeFromBase64Secret(...))` で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentOutOfRangeException | Assert.Throws<ArgumentOutOfRangeException>(...) |
| 2 | ParamName | `"allowedDriftSteps"` | Assert.Equal("allowedDriftSteps", exception.ParamName) |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

行・分岐カバレッジ目標はいずれも100%。提供 Evidence で行94/94・分岐44/44を確認し、両目標達成。

### 6.1 測定範囲の変更確認（修正前・UT 実施後）

- const 化は定数宣言の実行時初期化を不要とするものであり、定数使用による独自ロジックは対象（方針書8.3.9）。
- Base32Encode の null/空配列分岐削除は、唯一の呼出し元の入力契約に基づく。パディング除去と Trim の重複処理削除も反映する。
- ASCII コード検査、対応桁数・期間・ドリフト・アルゴリズムの明示的 validation を追加。固定値の除外属性を新設せず、追加・削除された実行箇所を測定する。
- 変更前：EV-SV-CURAUTH-001（20261230-230354-5541c2af）の統合 HTML。変更後：EV-SV-TOTP-001（20261230-235014-4d88f21d）の原始 XML・統合 HTML。Totp の変更前80行・32分岐、変更後94行・44分岐（14行・12分岐増）。ServerProject の測定対象9500→9514行・1375→1387分岐、全体9563→9577行・1402→1414分岐。実行済み全体262→356行・74→118分岐。 変更後かつ UT 追加前の中間測定は未提供のため、測定範囲差と UT による実行増を区別する。カバレッジ報告書 Ver.0.12 の CV-CHG-SV-009 に記録した。
- カバレッジ目標のみを目的とするコード変更・個別除外は実施しない。

変更後の公開・非公開メソッド別実測値（原始 XML、統合 HTML で100%を確認）：

| 対象メソッド | 実行済み行数 / 対象行数 | 行カバレッジ | 実行済み分岐数 / 対象分岐数 | 分岐カバレッジ |
|---|---|---|---|---|
| BuildTotpUri | 21/21 | 100% | 10/10 | 100% |
| Base32Encode | 27/27 | 100% | 8/8 | 100% |
| VerifyCodeFromBase64Secret | 23/23 | 100% | 20/20 | 100% |
| ValidateDigits | 4/4 | 100% | 4/4 | 100% |
| ComputeTotp | 19/19 | 100% | 2/2 | 100% |
| 合計 | 94/94 | 100% | 44/44 | 100% |

### 6.2 主な条件分岐とテストケースの対応

| 条件・処理経路 | 確認ケース（UT-SV-TOTP- の連番） |
|---|---|
| URI：issuer 未指定 / 指定あり | 009、010、011 / 001～008 |
| URI：accountName 未指定 / 指定あり | 012、013、014 / 001～008 |
| URI：base64Secret 未指定 / 指定あり | 015、016、017 / 001～008 |
| 共通 ValidateDigits：digits == 6 / == 8 / その他 | 001～007、既定検証 / 008、RFC 6238 の8桁各ケース / 019、020、021、063、064、065 |
| URI：period <= 0 / > 0 | 022、023 / 001～008 |
| URI：SHA1 と一致しない / 一致（大小文字含む） | 024、025、026、027 / 001～008 |
| URI：Base64 変換成功 / 失敗 | 001～008 / 018 |
| Base32Encode：while の継続と終了、bitsLeft >= 5 / < 5 | 001～008 |
| Base32Encode：データ残ありの読み込み / データ残なしの端数処理、端数なしの終了 | 002～008 / 001～004、006～007 / 005 |
| Verify：periodSeconds <= 0 / > 0 | 066、067 / RFC 及び既定・境界ケース |
| Verify：allowedDriftSteps < 0 / >= 0 | 068 / RFC 及び既定・境界ケース |
| Verify：シークレット null・空・空白 / 非空白 | 048、049、050 / RFC ベクトル |
| Verify：コード null・空・空白 / 非空白 | 051、052、053 / RFC ベクトル |
| Verify：コード長不一致 / 一致 | 054、055、059～061 / RFC ベクトル及び同桁数の不正文字 |
| Verify：digit < '0' / digit > '9' / ASCII数字 | 056 / 057、058 / RFC ベクトル |
| Verify：foreach の継続・終了 / 途中拒否 | RFC ベクトル / 056、057 |
| Verify：Base64 変換成功 / 失敗 | RFC ベクトル / 062 |
| Verify：時間窓の照合ループで一致 / 全候補不一致で終了 | 既定・ドリフト・RFC の受理ケース / 046、047、許容窓外 |
| ComputeTotp：カウンタ生成 for の継続・終了及び HMACSHA1 の計算 | RFC ベクトル及び照合ループ到達ケース |

上表はソース上の論理経路であり、Coverlet が計上する IL 分岐数とは区別する。実測 XML・HTML により測定対象行・分岐の未実行箇所が0であることを確認した。

## 7. 仕様書レビュー及び確定条件

- [x] 対象クラス及び公開メソッドの範囲が明確である。
- [x] 対象外の理由・代替検証方法が明確である。
- [x] 正常系、異常系、境界値、固定テストベクトル及び分岐の観点が十分である。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複せず、テストコードとの対応が明確である。
- [x] 設計基準コミットと対象ソースが明確である。
- [x] 方針書 Ver.0.4 と整合している。
- [x] レビュー指摘への対応が完了した。

### 7.1 レビュー時の確認事項

| No. | 確認事項 | 現時点の対応方針 | 状態 |
|---|---|---|---|
| 1 | Base32Alphabet の定数宣言 | const の独立テストなし。実装の使用結果を公開経由で確認 | 確認済み |
| 2 | 6・8桁、SHA1 のみ、正の期間、非負ドリフト | URI・照合側の共通契約として検証。既定パラメータ維持。設定値エラーは引数例外 | 確認済み |
| 3 | ASCII 数字のみ、null/空白/桁数不一致等の拒否 | 不正文字を除去せず false。非空白で不正 Base64 のデコード例外は、形式確認後に到達する場合に伝播 | 確認済み |
| 4 | 極大ドリフト及び UTC 契約、再利用・試行制限 | 本クラス外の利用側・後続工程で確認し、新たな上限や再利用判定を本 UT で仮定しない | 別途確認 |
| 5 | 修正後カバレッジ測定範囲・Git 登録 | 対象行数・分岐数は実測に基づきカバレッジ報告書の変更履歴へ反映 | 実測確認済み（Git 登録未確認） |

レビュー了承後にテストコードを実装し、全件合格及びカバレッジ目標達成を確認した。方針書9.1に従い Ver.1.0 として確定する。詳細は単体テスト結果報告書及びカバレッジ報告書 Ver.0.12 に記録。

### 7.2 確定結果

| 項目 | 内容 |
|---|---|
| 確定日 | 2026/12/31 |
| UT 実施結果 | 68/68 合格（正常・受理系22件、異常・拒否系46件、最終失敗0件・未実施0件） |
| 回帰結果 | 全222件合格（ServerProject 161件、ShareProject 61件、失敗0件・スキップ0件） |
| 行カバレッジ | 100%（94/94） |
| 分岐カバレッジ | 100%（44/44） |
| エビデンス ID | EV-SV-TOTP-001 |
| カバレッジ測定実行 ID | 20261230-235014-4d88f21d |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |
| Evidence の Git 登録 | 未確認（ローカル配置・ZIP 内容確認済み） |

SessionOption 及び JwtProvider の既存代替検証事項は継続管理する。本仕様書の確定は正式実行コミット及び利用側の別途検証事項の完了を意味しない。認証アプリとの相互運用、実際の認証成立、時刻・設定値の利用側制御及びコード再利用・試行回数制限は本クラスの UT の保証範囲外であり、利用側 UT 又は結合テストで別途評価する。 新規不具合・再テストの報告なし。テスト結果画面とカバレッジ測定の同一実行、修正後ソース及び UT コードの Git 照合は未確認。