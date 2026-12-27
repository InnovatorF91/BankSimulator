# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（CryptoRepository） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | CryptoRepository（CryptoService.cs） |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/27 |
| ステータス |確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.3 |
| 設計基準コミット | 781f8f605d1458095eaae79f57b7608e85f8130d |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/27 | 初版作成 |
| Ver.1.0 | 2026/12/27 | レビュー完了、正式版として確定 |

## 1. 目的

CryptoRepository のハッシュ生成及び照合について、プロファイル別設定、保存形式、入力の一致・不一致、不正な保存形式の処理が設計上期待される動作を行うことを確認する。

本書は「単体テスト方針書」に従って作成する。暗号アルゴリズム自体の安全性の認定を目的とするものではない。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（必要に応じて完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.Common.CryptoRepository` | `CryptoRepository(HashOption option)` | 設定値の受け渡し（Hash の実行を通じて確認） | UT-SV-CRYPTO-001～009 |
| 2 | 同上 | `Hash(string input, HashProfile? profile)` | プロファイル別の設定、Salt、保存形式、Key | UT-SV-CRYPTO-001～009 |
| 3 | 同上 | `Verify(string hash, string input)` | 一致・不一致、不正形式、現行例外動作 | UT-SV-CRYPTO-010～020 |

対象ソース：`ServerProject/Common/Security/CryptoService.cs`。設計基準コミットのソースコメント、HashOption の既定値及び現行の条件判定を根拠とする。

保存形式：`algorithm.iterations.salt.key` の4項目（Saltなしの場合は第3項目が空文字）。Keyは32バイト、Salt及びKeyはBase64形式とする。Saltなし経路ではSHA256を1回実施し、反復回数は保存形式上の値として扱う。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | `ICryptoRepository` | 独自ロジックのないインターフェース宣言。 | 8.3.9 | 実装クラスで確認する。 |
| 2 | `HashProfile` | Enum 定義自体に実行ロジックがない。 | 8.3.9 | 各プロファイルを使用する Hash の処理を確認する。 |
| 3 | `HashOption` | 設定値を保持するクラスであり、独自の処理ロジックを持たない。 | 8.3.6 | Algorithm、Iterations、SaltByte の使用結果を Hash で確認する。MemorySize、Parallelism は現行実装で未使用。実際の設定ファイルからのバインディングは結合テストで確認する。 |
| 4 | .NET 暗号ライブラリの内部処理 | プロジェクト独自の実装範囲外。 | 8.3.9 | 格納形式、入力と出力の整合性を独立した計算及び固定ベクトルで確認する。 |
| 5 | 乱数品質、性能、暗号強度 | 単体テストのみで証明できない。 | 第3章 | 必要に応じて別途セキュリティ・性能評価を実施する。 |

HashOption は独自の処理ロジックを持たない設定保持クラスであるため、クラス単位で ExcludeFromCodeCoverage を付与し、カバレッジ測定対象外とする。

単体テスト方針書 8.3.6 との記載内容の整合については、方針書の改訂時に対応する。

**レビュー結果及び対応方針：**

- Verify において、ハッシュ文字列の項目数が4項目以外の場合は false を返す。一方、反復回数の形式不正、範囲超過及びBase64形式不正の場合は例外が呼び出し元へ伝播する。
- UT-SV-CRYPTO-017～020 については、現行の例外伝播動作を本工程の正式な検証対象として採用する。
- 例外処理仕様の見直しについては別途検討するものとし、本工程では製品コードの変更を行わない。
- Salt の乱数生成自体は固定せず、生成結果のSalt長及びKeyの独立再計算により検証する。

**別途仕様確認事項：**

- profile が null かつ既定設定（Algorithm=SHA256、SaltByte=16）の場合、実際の処理はPBKDF2となり、保存されるアルゴリズム表示名との不整合が存在する。名称と実処理の整合については別途確認する。
- Verify は algorithm 項目の内容を検証せず、Salt の有無によって処理方式を判定する。未知のアルゴリズム表示名の取扱いについては別途確認する。
- 未定義の HashProfile 値、null の非Nullable引数、0以下の反復回数、不正設定及び極端な設定値の取扱いについては、仕様確定後に必要に応じて追加検証する。

上記の別途仕様確認事項は、本工程における正式20件のテスト対象には含めない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Security/CryptoRepositoryTests.cs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 第5章の架空のパスワード、PIN、トークン、固定検証ベクトル |
| 共通依存先・分離方法 | 該当なし（モック不要）。Saltを固定する目的で製品コードを変更しない。 |
| その他の実行条件 | 各ケースで HashOption と CryptoRepository を生成する。入力文字列はUTF-8として扱う。 |

HashのSaltあり経路では、結果のSaltをBase64デコードし、テスト側で静的API `Rfc2898DeriveBytes.Pbkdf2(input, salt, expectedIterations, HashAlgorithmName.SHA256, 32)` を用いて期待Keyを独立計算する。反復回数は戻り値から流用せず、仕様書の期待値を用いる。Saltなし経路の期待Key及びVerifyの正常入力ハッシュはPython 3標準ライブラリ hashlib / base64 により事前計算した固定値とし、被テストメソッドHashで生成した値をVerifyの唯一の期待根拠としない。

017～020の.NET 8 API例外根拠：
- [Int32.Parse](https://learn.microsoft.com/en-us/dotnet/api/system.int32.parse?view=net-8.0)
- [Convert.FromBase64String](https://learn.microsoft.com/en-us/dotnet/api/system.convert.frombase64string?view=net-8.0)

各テストケースは独立して実行できるものとし、実行順序に依存しない。正式な単体テストの実行及び実行バージョンの管理については、単体テスト方針書 6.5 に従う。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-CRYPTO-001 | CryptoRepository | Hash | 正常系・分岐処理 | ユーザーパスワード・既定設定 | Hash_UserPassword_DefaultOptions_ReturnsPbkdf2Hash |
| UT-SV-CRYPTO-002 | CryptoRepository | Hash | 正常系・分岐処理 | カードPIN・既定設定 | Hash_CardPin_DefaultOptions_ReturnsPbkdf2Hash |
| UT-SV-CRYPTO-003 | CryptoRepository | Hash | 正常系・分岐処理 | リフレッシュトークン・既定設定 | Hash_RefreshToken_DefaultOptions_ReturnsSha256Hash |
| UT-SV-CRYPTO-004 | CryptoRepository | Hash | 正常系・分岐処理 | パスワードリセットトークン・既定設定 | Hash_PasswordResetToken_DefaultOptions_ReturnsSha256Hash |
| UT-SV-CRYPTO-005 | CryptoRepository | Hash | 正常系・分岐処理 | profile=null・Saltあり設定 | Hash_NullProfile_WithSalt_ReturnsConfiguredPbkdf2Hash |
| UT-SV-CRYPTO-006 | CryptoRepository | Hash | 正常系・分岐処理 | profile=null・Saltなし設定 | Hash_NullProfile_WithoutSalt_ReturnsConfiguredSha256Hash |
| UT-SV-CRYPTO-007 | CryptoRepository | Hash | 正常系 | ユーザーパスワード・個別設定 | Hash_UserPassword_CustomOptions_UsesConfiguredIterationsAndSalt |
| UT-SV-CRYPTO-008 | CryptoRepository | Hash | 正常系・境界値 | カードPIN・反復回数の整数除算 | Hash_CardPin_CustomIterations_UsesTruncatedDivision |
| UT-SV-CRYPTO-009 | CryptoRepository | Hash | 正常系・境界値 | リフレッシュトークン・反復回数の整数除算 | Hash_RefreshToken_CustomIterations_UsesTruncatedDivision |
| UT-SV-CRYPTO-010 | CryptoRepository | Verify | 正常系・分岐処理 | PBKDF2・入力一致 | Verify_Pbkdf2Hash_MatchingInput_ReturnsTrue |
| UT-SV-CRYPTO-011 | CryptoRepository | Verify | 異常系・分岐処理 | PBKDF2・入力不一致 | Verify_Pbkdf2Hash_DifferentInput_ReturnsFalse |
| UT-SV-CRYPTO-012 | CryptoRepository | Verify | 正常系・分岐処理 | SHA256・入力一致 | Verify_Sha256Hash_MatchingInput_ReturnsTrue |
| UT-SV-CRYPTO-013 | CryptoRepository | Verify | 異常系・分岐処理 | SHA256・入力不一致 | Verify_Sha256Hash_DifferentInput_ReturnsFalse |
| UT-SV-CRYPTO-014 | CryptoRepository | Verify | 異常系・境界値 | ハッシュ項目不足（3項目） | Verify_ThreeParts_ReturnsFalse |
| UT-SV-CRYPTO-015 | CryptoRepository | Verify | 異常系・境界値 | ハッシュ項目超過（5項目） | Verify_FiveParts_ReturnsFalse |
| UT-SV-CRYPTO-016 | CryptoRepository | Verify | 異常系 | Key改変（有効なBase64） | Verify_TamperedSha256Key_ReturnsFalse |
| UT-SV-CRYPTO-017 | CryptoRepository | Verify | 異常系（現行例外動作） | 反復回数の形式不正 | Verify_NonNumericIterations_ThrowsFormatException |
| UT-SV-CRYPTO-018 | CryptoRepository | Verify | 異常系・境界値（現行例外動作） | 反復回数の範囲超過 | Verify_OverflowIterations_ThrowsOverflowException |
| UT-SV-CRYPTO-019 | CryptoRepository | Verify | 異常系（現行例外動作） | KeyのBase64形式不正 | Verify_InvalidKeyBase64_ThrowsFormatException |
| UT-SV-CRYPTO-020 | CryptoRepository | Verify | 異常系（現行例外動作） | SaltのBase64形式不正 | Verify_InvalidSaltBase64_ThrowsFormatException |

合計：20件（Hash 9件、Verify 11件。

### 4.1 テストケースの管理方法

- テストケース ID は、単体テスト方針書 10.4 に従って付与し、プロジェクト内で一意となるように管理する。
- テストケース ID は、原則として `UT-＜プロジェクト略称＞-＜モジュール略称＞-＜連番＞` の形式とする。
- SP は ShareProject、SV は ServerProject を表す。モジュール略称は重複しないように管理し、連番は原則として3桁とする。
- テスト観点は方針書 第7章に従い、正常系、異常系、境界値、分岐処理、状態遷移、依存先呼び出し、トランザクション制御、ログ出力等から必要なものを選択する。複数の観点を指定してもよい。
- `[Theory]` によるデータ駆動テストでは、各テストケース ID と入力データ及びテストコードとの対応を明確にする。複数の ID が同一テストメソッドに対応してもよい。
- テストケース ID は、単体テスト結果報告書、不具合管理及び再テスト管理において共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-CRYPTO-001：ユーザーパスワード・既定設定

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Hash(string input, HashProfile? profile)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 既定の反復回数と Salt サイズが反映されること。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Hash_UserPassword_DefaultOptions_ReturnsPbkdf2Hash` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `input`（string）：`"Test1234"`、`profile`（HashProfile?）：`HashProfile.UserPassword` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Hash(input, profile)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保存形式 | ピリオド区切り4項目 | `var parts = result.Split('.'); Assert.Equal(4, parts.Length);` |
| 2 | Algorithm表示名 | `"PBKDF2-SHA256"` | `Assert.Equal("PBKDF2-SHA256", parts[0])` |
| 3 | Iterations表示値 | `"10000"` | `Assert.Equal("10000", parts[1])` |
| 4 | Salt | Base64デコード後 16 bytes | `var salt = Convert.FromBase64String(parts[2]); Assert.Equal(16, salt.Length);` |
| 5 | Key | Base64デコード後 32 bytes | `Assert.Equal(32, Convert.FromBase64String(parts[3]).Length)` |
| 6 | Keyの内容 | 実際のSalt、期待反復回数 10000、入力値から独立計算したPBKDF2-SHA256値 | `var expectedKey = Rfc2898DeriveBytes.Pbkdf2(input, salt, 10000, HashAlgorithmName.SHA256, 32); Assert.Equal(Convert.ToBase64String(expectedKey), parts[3]);` |

### 5.2 UT-SV-CRYPTO-002：カードPIN・既定設定

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Hash(string input, HashProfile? profile)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 反復回数を10で除算し、Saltを8バイトとすること。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Hash_CardPin_DefaultOptions_ReturnsPbkdf2Hash` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `input`（string）：`"1234"`、`profile`（HashProfile?）：`HashProfile.CardPIN` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Hash(input, profile)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保存形式 | ピリオド区切り4項目 | `var parts = result.Split('.'); Assert.Equal(4, parts.Length);` |
| 2 | Algorithm表示名 | `"PBKDF2-SHA256"` | `Assert.Equal("PBKDF2-SHA256", parts[0])` |
| 3 | Iterations表示値 | `"1000"` | `Assert.Equal("1000", parts[1])` |
| 4 | Salt | Base64デコード後 8 bytes | `var salt = Convert.FromBase64String(parts[2]); Assert.Equal(8, salt.Length);` |
| 5 | Key | Base64デコード後 32 bytes | `Assert.Equal(32, Convert.FromBase64String(parts[3]).Length)` |
| 6 | Keyの内容 | 実際のSalt、期待反復回数 1000、入力値から独立計算したPBKDF2-SHA256値 | `var expectedKey = Rfc2898DeriveBytes.Pbkdf2(input, salt, 1000, HashAlgorithmName.SHA256, 32); Assert.Equal(Convert.ToBase64String(expectedKey), parts[3]);` |

### 5.3 UT-SV-CRYPTO-003：リフレッシュトークン・既定設定

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Hash(string input, HashProfile? profile)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 反復回数の表示値を5で除算し、SaltなしのSHA256を生成すること。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Hash_RefreshToken_DefaultOptions_ReturnsSha256Hash` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `input`（string）：`"rt:refresh-token-test"`、`profile`（HashProfile?）：`HashProfile.RefreshToken` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Hash(input, profile)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保存形式 | ピリオド区切り4項目 | `var parts = result.Split('.'); Assert.Equal(4, parts.Length);` |
| 2 | Algorithm表示名 | `"SHA256"` | `Assert.Equal("SHA256", parts[0])` |
| 3 | Iterations表示値 | `"2000"` | `Assert.Equal("2000", parts[1])` |
| 4 | Salt | 空文字 | `Assert.Equal(string.Empty, parts[2])` |
| 5 | Key | Base64デコード後 32 bytes | `Assert.Equal(32, Convert.FromBase64String(parts[3]).Length)` |
| 6 | Keyの内容 | `RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=` | `Assert.Equal("RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=", parts[3])` |

### 5.4 UT-SV-CRYPTO-004：パスワードリセットトークン・既定設定

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Hash(string input, HashProfile? profile)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | リセットトークン用分岐でもSaltなしのSHA256となること。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Hash_PasswordResetToken_DefaultOptions_ReturnsSha256Hash` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `input`（string）：`"prt:reset-token-test"`、`profile`（HashProfile?）：`HashProfile.PasswordResetToken` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Hash(input, profile)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保存形式 | ピリオド区切り4項目 | `var parts = result.Split('.'); Assert.Equal(4, parts.Length);` |
| 2 | Algorithm表示名 | `"SHA256"` | `Assert.Equal("SHA256", parts[0])` |
| 3 | Iterations表示値 | `"2000"` | `Assert.Equal("2000", parts[1])` |
| 4 | Salt | 空文字 | `Assert.Equal(string.Empty, parts[2])` |
| 5 | Key | Base64デコード後 32 bytes | `Assert.Equal(32, Convert.FromBase64String(parts[3]).Length)` |
| 6 | Keyの内容 | `0TWQIr8dcIdBRnk2M28eZRQUQZUx60FnKlt3ZYll6PI=` | `Assert.Equal("0TWQIr8dcIdBRnk2M28eZRQUQZUx60FnKlt3ZYll6PI=", parts[3])` |

### 5.5 UT-SV-CRYPTO-005：profile=null・Saltあり設定

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Hash(string input, HashProfile? profile)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | profile未指定時、明示的に整合した設定値が使用されること。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Hash_NullProfile_WithSalt_ReturnsConfiguredPbkdf2Hash` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption { Algorithm = "PBKDF2-SHA256", Iterations = 1200, SaltByte = 12 };`、`var repository = new CryptoRepository(option);` |
| 入力値 | `input`（string）：`"Test1234"`、`profile`（HashProfile?）：`null` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Hash(input, profile)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保存形式 | ピリオド区切り4項目 | `var parts = result.Split('.'); Assert.Equal(4, parts.Length);` |
| 2 | Algorithm表示名 | `"PBKDF2-SHA256"` | `Assert.Equal("PBKDF2-SHA256", parts[0])` |
| 3 | Iterations表示値 | `"1200"` | `Assert.Equal("1200", parts[1])` |
| 4 | Salt | Base64デコード後 12 bytes | `var salt = Convert.FromBase64String(parts[2]); Assert.Equal(12, salt.Length);` |
| 5 | Key | Base64デコード後 32 bytes | `Assert.Equal(32, Convert.FromBase64String(parts[3]).Length)` |
| 6 | Keyの内容 | 実際のSalt、期待反復回数 1200、入力値から独立計算したPBKDF2-SHA256値 | `var expectedKey = Rfc2898DeriveBytes.Pbkdf2(input, salt, 1200, HashAlgorithmName.SHA256, 32); Assert.Equal(Convert.ToBase64String(expectedKey), parts[3]);` |

### 5.6 UT-SV-CRYPTO-006：profile=null・Saltなし設定

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Hash(string input, HashProfile? profile)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | profile未指定時の既定アルゴリズム表示値・反復回数及びSaltなし処理を確認する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Hash_NullProfile_WithoutSalt_ReturnsConfiguredSha256Hash` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption { SaltByte = 0 };`、`var repository = new CryptoRepository(option);` |
| 入力値 | `input`（string）：`"fallback-token"`、`profile`（HashProfile?）：`null` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Hash(input, profile)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保存形式 | ピリオド区切り4項目 | `var parts = result.Split('.'); Assert.Equal(4, parts.Length);` |
| 2 | Algorithm表示名 | `"SHA256"` | `Assert.Equal("SHA256", parts[0])` |
| 3 | Iterations表示値 | `"10000"` | `Assert.Equal("10000", parts[1])` |
| 4 | Salt | 空文字 | `Assert.Equal(string.Empty, parts[2])` |
| 5 | Key | Base64デコード後 32 bytes | `Assert.Equal(32, Convert.FromBase64String(parts[3]).Length)` |
| 6 | Keyの内容 | `qezhT388frtv8T/bJvyrpUSdEb3a6wYQQXWPb8Rqvao=` | `Assert.Equal("qezhT388frtv8T/bJvyrpUSdEb3a6wYQQXWPb8Rqvao=", parts[3])` |

### 5.7 UT-SV-CRYPTO-007：ユーザーパスワード・個別設定

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Hash(string input, HashProfile? profile)` |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 独自設定の反復回数・Saltサイズが反映されること。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Hash_UserPassword_CustomOptions_UsesConfiguredIterationsAndSalt` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption { Iterations = 1200, SaltByte = 12 };`、`var repository = new CryptoRepository(option);` |
| 入力値 | `input`（string）：`"Test1234"`、`profile`（HashProfile?）：`HashProfile.UserPassword` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Hash(input, profile)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保存形式 | ピリオド区切り4項目 | `var parts = result.Split('.'); Assert.Equal(4, parts.Length);` |
| 2 | Algorithm表示名 | `"PBKDF2-SHA256"` | `Assert.Equal("PBKDF2-SHA256", parts[0])` |
| 3 | Iterations表示値 | `"1200"` | `Assert.Equal("1200", parts[1])` |
| 4 | Salt | Base64デコード後 12 bytes | `var salt = Convert.FromBase64String(parts[2]); Assert.Equal(12, salt.Length);` |
| 5 | Key | Base64デコード後 32 bytes | `Assert.Equal(32, Convert.FromBase64String(parts[3]).Length)` |
| 6 | Keyの内容 | 実際のSalt、期待反復回数 1200、入力値から独立計算したPBKDF2-SHA256値 | `var expectedKey = Rfc2898DeriveBytes.Pbkdf2(input, salt, 1200, HashAlgorithmName.SHA256, 32); Assert.Equal(Convert.ToBase64String(expectedKey), parts[3]);` |

### 5.8 UT-SV-CRYPTO-008：カードPIN・反復回数の整数除算

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Hash(string input, HashProfile? profile)` |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 1234 / 10 の整数除算及び固定Saltサイズが適用されること。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Hash_CardPin_CustomIterations_UsesTruncatedDivision` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption { Iterations = 1234, SaltByte = 12 };`、`var repository = new CryptoRepository(option);` |
| 入力値 | `input`（string）：`"1234"`、`profile`（HashProfile?）：`HashProfile.CardPIN` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Hash(input, profile)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保存形式 | ピリオド区切り4項目 | `var parts = result.Split('.'); Assert.Equal(4, parts.Length);` |
| 2 | Algorithm表示名 | `"PBKDF2-SHA256"` | `Assert.Equal("PBKDF2-SHA256", parts[0])` |
| 3 | Iterations表示値 | `"123"` | `Assert.Equal("123", parts[1])` |
| 4 | Salt | Base64デコード後 8 bytes | `var salt = Convert.FromBase64String(parts[2]); Assert.Equal(8, salt.Length);` |
| 5 | Key | Base64デコード後 32 bytes | `Assert.Equal(32, Convert.FromBase64String(parts[3]).Length)` |
| 6 | Keyの内容 | 実際のSalt、期待反復回数 123、入力値から独立計算したPBKDF2-SHA256値 | `var expectedKey = Rfc2898DeriveBytes.Pbkdf2(input, salt, 123, HashAlgorithmName.SHA256, 32); Assert.Equal(Convert.ToBase64String(expectedKey), parts[3]);` |

### 5.9 UT-SV-CRYPTO-009：リフレッシュトークン・反復回数の整数除算

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Hash(string input, HashProfile? profile)` |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 1234 / 5 の表示値への反映及びSHA256結果が反復回数に依存しないこと。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Hash_RefreshToken_CustomIterations_UsesTruncatedDivision` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption { Iterations = 1234, SaltByte = 12 };`、`var repository = new CryptoRepository(option);` |
| 入力値 | `input`（string）：`"rt:refresh-token-test"`、`profile`（HashProfile?）：`HashProfile.RefreshToken` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Hash(input, profile)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保存形式 | ピリオド区切り4項目 | `var parts = result.Split('.'); Assert.Equal(4, parts.Length);` |
| 2 | Algorithm表示名 | `"SHA256"` | `Assert.Equal("SHA256", parts[0])` |
| 3 | Iterations表示値 | `"246"` | `Assert.Equal("246", parts[1])` |
| 4 | Salt | 空文字 | `Assert.Equal(string.Empty, parts[2])` |
| 5 | Key | Base64デコード後 32 bytes | `Assert.Equal(32, Convert.FromBase64String(parts[3]).Length)` |
| 6 | Keyの内容 | `RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=` | `Assert.Equal("RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=", parts[3])` |

### 5.10 UT-SV-CRYPTO-010：PBKDF2・入力一致

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 独立計算済みの固定Salt・Keyに対し、一致する入力を許可する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_Pbkdf2Hash_MatchingInput_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"PBKDF2-SHA256.10000.AAECAwQFBgcICQoLDA0ODw==.4cbs0mLQ5kx29HDX+tzf1XVQc0j1X1xSxmbkcRseIBo="`、`input`（string）：`"Test1234"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | `true` | `Assert.True(result)` |

### 5.11 UT-SV-CRYPTO-011：PBKDF2・入力不一致

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 異なる入力を拒否する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_Pbkdf2Hash_DifferentInput_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"PBKDF2-SHA256.10000.AAECAwQFBgcICQoLDA0ODw==.4cbs0mLQ5kx29HDX+tzf1XVQc0j1X1xSxmbkcRseIBo="`、`input`（string）：`"Wrong1234"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | `false` | `Assert.False(result)` |

### 5.12 UT-SV-CRYPTO-012：SHA256・入力一致

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 固定SHA256値と一致する入力を許可する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_Sha256Hash_MatchingInput_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"SHA256.2000..RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4="`、`input`（string）：`"rt:refresh-token-test"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | `true` | `Assert.True(result)` |

### 5.13 UT-SV-CRYPTO-013：SHA256・入力不一致

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 異なる入力を拒否する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_Sha256Hash_DifferentInput_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"SHA256.2000..RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4="`、`input`（string）：`"rt:other-token"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | `false` | `Assert.False(result)` |

### 5.14 UT-SV-CRYPTO-014：ハッシュ項目不足（3項目）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 4項目未満の形式を拒否する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_ThreeParts_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"SHA256.2000.RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4="`、`input`（string）：`"rt:refresh-token-test"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | `false` | `Assert.False(result)` |

### 5.15 UT-SV-CRYPTO-015：ハッシュ項目超過（5項目）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 異常系・境界値 |
| 検証目的・仕様根拠 | 4項目を超える形式を拒否する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_FiveParts_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"SHA256.2000..RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=.extra"`、`input`（string）：`"rt:refresh-token-test"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | `false` | `Assert.False(result)` |

### 5.16 UT-SV-CRYPTO-016：Key改変（有効なBase64）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 長さとBase64形式が正しくても、Keyが改変された場合は拒否する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_TamperedSha256Key_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"SHA256.2000..RAdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4="`、`input`（string）：`"rt:refresh-token-test"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | `false` | `Assert.False(result)` |

### 5.17 UT-SV-CRYPTO-017：反復回数の形式不正

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 異常系（例外処理） |
| 検証目的・仕様根拠 | 反復回数が整数形式ではない場合、FormatException が呼び出し元へ伝播することを確認する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_NonNumericIterations_ThrowsFormatException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"SHA256.invalid..RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4="`、`input`（string）：`"rt:refresh-token-test"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を例外検証用のデリゲートから呼び出す。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外の型 | `FormatException` | `Assert.Throws<FormatException>(() => repository.Verify(hash, input))` |

### 5.18 UT-SV-CRYPTO-018：反復回数の範囲超過

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 異常系・境界値（例外処理） |
| 検証目的・仕様根拠 | 反復回数が Int32.MaxValue を超過した場合、OverflowException が呼び出し元へ伝播することを確認する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_OverflowIterations_ThrowsOverflowException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"SHA256.2147483648..RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4="`、`input`（string）：`"rt:refresh-token-test"` |
| その他 | 反復回数には Int32.MaxValue + 1 の値を使用する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を例外検証用のデリゲートから呼び出す。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外の型 | `OverflowException` | `Assert.Throws<OverflowException>(() => repository.Verify(hash, input))` |

### 5.19 UT-SV-CRYPTO-019：KeyのBase64形式不正

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 異常系（例外処理） |
| 検証目的・仕様根拠 | Key のBase64デコードに失敗した場合、FormatException が呼び出し元へ伝播することを確認する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_InvalidKeyBase64_ThrowsFormatException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"SHA256.2000..***"`、`input`（string）：`"rt:refresh-token-test"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を例外検証用のデリゲートから呼び出す。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外の型 | `FormatException` | `Assert.Throws<FormatException>(() => repository.Verify(hash, input))` |

### 5.20 UT-SV-CRYPTO-020：SaltのBase64形式不正

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CryptoRepository` |
| テスト対象メソッド | `Verify(string hash, string input)` |
| テスト観点 | 異常系（例外処理） |
| 検証目的・仕様根拠 | Salt のBase64デコードに失敗した場合、FormatException が呼び出し元へ伝播することを確認する。 |
| 対応テストコード | `Common/Security/CryptoRepositoryTests.cs` / `CryptoRepositoryTests` / `Verify_InvalidSaltBase64_ThrowsFormatException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var option = new HashOption();`、`var repository = new CryptoRepository(option);` |
| 入力値 | `hash`（string）：`"PBKDF2-SHA256.10000.***.4cbs0mLQ5kx29HDX+tzf1XVQc0j1X1xSxmbkcRseIBo="`、`input`（string）：`"Test1234"` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`repository.Verify(hash, input)` を例外検証用のデリゲートから呼び出す。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外の型 | `FormatException` | `Assert.Throws<FormatException>(() => repository.Verify(hash, input))` |

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 4種類のプロファイルとnullのフォールバック、Salt有無、4項目判定の成立・不成立、照合の一致・不一致を検証する。実際のコンパイラ生成分岐を含む測定結果は正式実行後に確認する。 |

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

