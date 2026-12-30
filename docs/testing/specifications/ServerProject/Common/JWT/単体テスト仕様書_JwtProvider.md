# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（JwtProvider） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | JwtProvider |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/30 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.4 |
| 設計基準コミット | 0f80dde1a044732f4585941f195232b9a60f53c8（ローカル修正前の基準） |
| 設計対象のローカル差分 | 提供ソース JwtProvider(1).cs（2026/12/30、Git 登録未確認） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/30 | 初版作成、固定設定値のプロパティ単位除外及び冗長なフィールド初期化削除を反映 |
| Ver.1.0 | 2026/12/30 | レビュー了承、UT 10件合格及び行カバレッジ100%確認に伴い確定。代替検証の継続事項を明記 |

## 1. 目的

JwtProvider がアクセス Token の生成、更新 Token 及びパスワード再設定 Token の生成並びにそれらのハッシュ処理を正しく実行することを確認する。署名鍵、HS256、クレーム、有効期限、生成形式、依存先へ渡すプレフィックス・プロファイル及び戻り値・例外の引渡しを検証する。署名の生成契約を検証するものであり、認証・認可全体の安全性を保証するものではない。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
| --- | --- | --- | --- | --- |
| 1 | ServerProject.Common.JwtProvider | JwtProvider(string secret, ICryptoRepository cryptoRepository, ITimeProvider timeProvider) | 鍵及び依存先の保持（公開メソッド経由） | UT-SV-JWT-001～010 |
| 2 | ServerProject.Common.JwtProvider | `string CreateAccessToken(int userId, int tokenVersion)` | JWT の形式及びカスタムクレーム・有効期限及び時刻取得・HS256 署名及びコンストラクタ指定鍵・時刻取得失敗時の例外伝播 | UT-SV-JWT-001～004 |
| 3 | ServerProject.Common.JwtProvider | `string CreateRefreshToken()` | Refresh Token の生成形式 | UT-SV-JWT-005 |
| 4 | ServerProject.Common.JwtProvider | `string CreateRefreshTokenHash(string refreshToken)` | Refresh Token のハッシュ委譲・Refresh Token ハッシュ処理失敗時の例外伝播 | UT-SV-JWT-006～007 |
| 5 | ServerProject.Common.JwtProvider | `string CreatePasswordResetToken()` | Password Reset Token の生成形式 | UT-SV-JWT-008 |
| 6 | ServerProject.Common.JwtProvider | `string CreatePasswordResetTokenHash(string resetToken)` | Password Reset Token のハッシュ委譲・Password Reset Token ハッシュ処理失敗時の例外伝播 | UT-SV-JWT-009～010 |

対象ソース：`ServerProject/Common/JWT/JwtProvider.cs`。設計基準コミットに加え、2026/12/30 提供のローカル修正版 JwtProvider(1).cs を直接確認した。SHA-256：`5b248dfde89ccfeb323f1b81cd1afd8fbde299c25a207408551eceff1f5d1a84`。正式な実行コミットとは区別する。

コンストラクタは測定対象に含める。非公開フィールドのリフレクション検証は行わず、UT-SV-JWT-002（時刻）、003（署名鍵）、006・009（ハッシュ依存先）によって引渡しを確認する。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
| --- | --- | --- | --- | --- |
| 1 | IJwtProvider の宣言 | 実行処理のないインターフェース | 8.3.9 | 実クラスを IJwtProvider として利用する |
| 2 | AccessTokenLifetime の独立 Getter | 固定設定値30分の提供のみ。プロパティ単位の ExcludeFromCodeCoverage を適用 | 8.3.6 の設定値取扱い、8.3.9 | UT-SV-JWT-002 で実際の exp = Mock 時刻 + 30分を確認 |
| 3 | RefreshTokenLifetime の独立 Getter | 固定値14日の提供のみ。同属性を適用 | 8.3.6 の設定値取扱い、8.3.9 | AuthService 等の利用側 UT で実 JwtProvider の14日を使用した有効期限の設定・判定を確認。モック値のみで完了としない |
| 4 | PasswordResetTokenLifetime の独立 Getter | 固定値30分の提供のみ。同属性を適用 | 8.3.6 の設定値取扱い、8.3.9 | AuthService 等の利用側 UT で実 JwtProvider の30分を使用した期限の設定・判定を確認。モック値のみで完了としない |
| 5 | _secret / _crypto / _timeProvider の独立検証 | 非公開フィールドへの単純保持であり独立した外部契約なし | 8.3.9 | コンストラクタ自体は対象。公開メソッドで鍵、時刻及び依存先の引渡しを確認 |
| 6 | JWT・暗号・乱数ライブラリの内部実装 | 外部ライブラリの内部処理 | 8.3.9 | 生成結果、署名、出力形式及び引数契約を確認。乱数の分布・一意性・暗号強度の保証は行わない |
| 7 | null / 空文字の鍵、不正な鍵長、null 依存先、無効な ID・Token 入力 | 本クラスに独自入力検証や例外変換はなく、業務入力制約・鍵検証の責務は利用側又は構成側 | 7、8.3.7、8.3.9 | 利用側の UT・結合テストで実際の入力制約、設定、DI、鍵長等を検証。本クラスでは依存失敗の伝播を検証 |
| 8 | 認証時の署名検証、期限切れ拒否、Token Version 照合、失効・再利用判定、永続化 | 生成クラス以外の責務 | 6.3、7、8.3.9 | 認証・AuthService・Repository 等の UT 及び結合テストで検証 |

固定値プロパティは自動実装プロパティではない。単純設定値を提供するだけで独自の計算・入力検証・状態遷移を持たないことを理由に、設定値の扱い（8.3.6）及び個別判断（8.3.9）に従ってプロパティ単位の除外を採用する。意味のある設定値そのものの検証を省略しない。RefreshTokenLifetime と PasswordResetTokenLifetime の代替検証は今後実施する未完了事項としてカバレッジ報告書に記録する。

本クラスには独自の条件分岐がない。依存先の例外を変換しない現行契約を異常系で確認する。ID の業務上の境界や JWT ライブラリの内部的な入力境界については独立ケースを設定しない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠。.NET 8.0 / xUnit v3 3.2.2 / Moq 4.21.0 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/JWT/JwtProviderTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.Common.JWT |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings、該当3プロパティの個別除外設定 |
| 依存先・分離方法 | ICryptoRepository、ITimeProvider をケースごとに Strict モック化する。実 DB、実鍵、実認証環境は使用しない |
| その他の実行条件 | ケース間の状態共有なし、実行順序に依存しない。時間の期待値は固定した Mock 時刻を基準に計算する |

### 3.1 共通テストデータ及び確認方法

- テスト用の固定 ASCII 鍵：`const string TestSecret = "0123456789abcdef0123456789abcdef";`（UTF-8 32バイト。テスト専用で製品の秘密鍵を使用しない）。
- `var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);`、`var time = new Mock<ITimeProvider>(MockBehavior.Strict);` を各ケースで用意し、必要な依存先だけ Setup する。`IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);` を生成する。
- アクセストークン正常系では Arrange で `var mockNow = DateTime.UtcNow.Date.AddDays(1).AddHours(12);` を1回だけ計算し、`time.Setup(x => x.Now()).Returns(mockNow);` とする。UTC の秒精度に固定し、JWT ライブラリが実行時の時刻を既定 nbf / iat に設定する場合に exp が過去になることを避ける。絶対日付を合否条件にせず、Act 後に実時刻と比較しない。exp は `mockNow.AddMinutes(30)` と厳密比較する。nbf / iat の具体値及び署名済み Token 全体の固定文字列比較は対象外。
- JWT は実際に生成し、JwtSecurityTokenHandler.ReadJwtToken で読み取る。これは署名検証ではないため、署名は別ケースでヘッダ・ペイロードから独立に HMAC-SHA256 を計算して照合する。
- Hash のモックシグネチャは `Hash(string input, HashProfile? profile)`。指定入力及び Enum 値に完全一致する Setup / Verify を使用し、Times.Once と VerifyNoOtherCalls で余分な依存呼出しを許容しない。
- 乱数を使用する2メソッドは出力形式・長さのみを評価し、期待する具体値や異なる2値の偶然の不一致を合否条件としない。
- 各ケースは独立した [Fact] として AAA パターンで実装する。テスト用の例外は同一インスタンスの伝播を確認し、製品ログや標準ライブラリ固有の例外メッセージには依存しない。

正式な単体テスト実行及び実行バージョン管理は方針書6.5に従う。UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
| --- | --- | --- | --- | --- | --- |
| UT-SV-JWT-001 | JwtProvider | CreateAccessToken | 正常系（トークン生成・データ契約） | JWT の形式及びカスタムクレーム | CreateAccessToken_ValidArguments_ReturnsJwtWithExpectedClaims |
| UT-SV-JWT-002 | JwtProvider | CreateAccessToken | 正常系（設定値利用・時刻依存） | 有効期限及び時刻取得 | CreateAccessToken_MockedUtcTime_ExpiresAfterThirtyMinutes |
| UT-SV-JWT-003 | JwtProvider | CreateAccessToken | 正常系（署名・依存データ利用） | HS256 署名及びコンストラクタ指定鍵 | CreateAccessToken_ValidSecret_SignsUsingHmacSha256 |
| UT-SV-JWT-004 | JwtProvider | CreateAccessToken | 異常系（依存先例外） | 時刻取得失敗時の例外伝播 | CreateAccessToken_TimeProviderThrows_PropagatesException |
| UT-SV-JWT-005 | JwtProvider | CreateRefreshToken | 正常系（出力形式） | Refresh Token の生成形式 | CreateRefreshToken_NoArguments_ReturnsBase64Encoded32Bytes |
| UT-SV-JWT-006 | JwtProvider | CreateRefreshTokenHash | 正常系（依存先呼び出し・戻り値） | Refresh Token のハッシュ委譲 | CreateRefreshTokenHash_ValidToken_DelegatesWithRefreshProfile |
| UT-SV-JWT-007 | JwtProvider | CreateRefreshTokenHash | 異常系（依存先例外） | Refresh Token ハッシュ処理失敗時の例外伝播 | CreateRefreshTokenHash_CryptoThrows_PropagatesException |
| UT-SV-JWT-008 | JwtProvider | CreatePasswordResetToken | 正常系（出力形式） | Password Reset Token の生成形式 | CreatePasswordResetToken_NoArguments_ReturnsBase64Encoded32Bytes |
| UT-SV-JWT-009 | JwtProvider | CreatePasswordResetTokenHash | 正常系（依存先呼び出し・戻り値） | Password Reset Token のハッシュ委譲 | CreatePasswordResetTokenHash_ValidToken_DelegatesWithPasswordResetProfile |
| UT-SV-JWT-010 | JwtProvider | CreatePasswordResetTokenHash | 異常系（依存先例外） | Password Reset Token ハッシュ処理失敗時の例外伝播 | CreatePasswordResetTokenHash_CryptoThrows_PropagatesException |

合計：10件（正常系7件、異常系3件）。

### 4.1 テストケースの管理方法

- 方針書10.4に従い、全 ID はプロジェクト内で一意とする。
- SV は ServerProject、JWT は JwtProvider を表す。連番は3桁とする。
- テストケース ID、[Fact] のテストメソッド、結果報告書、不具合・再テスト管理を1対1で対応させる。

## 5. テストケース詳細

### 5.1 UT-SV-JWT-001：JWT の形式及びカスタムクレーム

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.JwtProvider |
| テスト対象メソッド | `string CreateAccessToken(int userId, int tokenVersion)` |
| テスト観点 | 正常系（トークン生成・データ契約） |
| 検証目的・仕様根拠 | 入力のユーザー ID とトークンバージョンを JWT の uid / ver に正しく設定する。 |
| 対応テストコード | `Common/JWT/JwtProviderTests.cs` / `JwtProviderTests` / `CreateAccessToken_ValidArguments_ReturnsJwtWithExpectedClaims` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 のテスト用固定鍵と Strict モックで新規 sut を生成する。 |
| 入力値 | userId = 42、tokenVersion = 7 |
| その他 | テスト毎にモック・実インスタンスを分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| ITimeProvider | Now() | mockNow を返す（3.1） |
| ICryptoRepository | 全メソッド | Setup なし。呼出しなし |

#### Act：実行内容

`var token = sut.CreateAccessToken(42, 7);` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | JWT 形式 | 空でない、ピリオド区切り3要素かつ全要素が空でない | Assert.False(string.IsNullOrWhiteSpace(token))、Split の長さ及び各要素を確認 |
| 2 | JWT の読み取り | JwtSecurityTokenHandler.ReadJwtToken で読み取り可能 | 読み取り処理が例外なく完了 |
| 3 | uid クレーム | 1件、値は "42" | 条件指定付き Assert.Single(parsed.Claims, c => c.Type == "uid")、Assert.Equal |
| 4 | ver クレーム | 1件、値は "7" | 条件指定付き Assert.Single(parsed.Claims, c => c.Type == "ver")、Assert.Equal |
| 5 | 時刻依存先 | Now() を1回、他の呼出しなし | time.Verify(x => x.Now(), Times.Once); time.VerifyNoOtherCalls(); crypto.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-JWT-002：有効期限及び時刻取得

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.JwtProvider |
| テスト対象メソッド | `string CreateAccessToken(int userId, int tokenVersion)` |
| テスト観点 | 正常系（設定値利用・時刻依存） |
| 検証目的・仕様根拠 | コンストラクタで受け取った ITimeProvider の UTC 時刻を基準に、設定値30分を加算した exp を設定する。 |
| 対応テストコード | `Common/JWT/JwtProviderTests.cs` / `JwtProviderTests` / `CreateAccessToken_MockedUtcTime_ExpiresAfterThirtyMinutes` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 のテスト用固定鍵と Strict モックで新規 sut を生成する。 |
| 入力値 | userId = 42、tokenVersion = 7、mockNow（3.1参照） |
| その他 | テスト毎にモック・実インスタンスを分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| ITimeProvider | Now() | mockNow を返す（3.1） |
| ICryptoRepository | 全メソッド | Setup なし。呼出しなし |

#### Act：実行内容

`var token = sut.CreateAccessToken(42, 7);` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | JWT 有効期限 | mockNow.AddMinutes(30) と一致 | ReadJwtToken(token).ValidTo を Assert.Equal。expected はプロパティから計算せず、固定仕様30分から計算 |
| 2 | exp の存在 | exp クレームが存在する | 条件指定付き Assert.Single(parsed.Claims, c => c.Type == "exp") |
| 3 | 時刻依存先 | Now() を1回、他の呼出しなし | time.Verify(x => x.Now(), Times.Once); time.VerifyNoOtherCalls(); crypto.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-JWT-003：HS256 署名及びコンストラクタ指定鍵

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.JwtProvider |
| テスト対象メソッド | `string CreateAccessToken(int userId, int tokenVersion)` |
| テスト観点 | 正常系（署名・依存データ利用） |
| 検証目的・仕様根拠 | コンストラクタで指定したテスト用鍵（UTF-8）及び HS256 が JWT 署名に使用されていることを確認する。 |
| 対応テストコード | `Common/JWT/JwtProviderTests.cs` / `JwtProviderTests` / `CreateAccessToken_ValidSecret_SignsUsingHmacSha256` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 のテスト用固定鍵と Strict モックで新規 sut を生成する。 |
| 入力値 | userId = 42、tokenVersion = 7、テスト用 secret（3.1参照） |
| その他 | テスト毎にモック・実インスタンスを分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| ITimeProvider | Now() | mockNow を返す（3.1） |
| ICryptoRepository | 全メソッド | Setup なし。呼出しなし |

#### Act：実行内容

`var token = sut.CreateAccessToken(42, 7);` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | JWT 形式 | 3要素（header.payload.signature） | Split の長さ及び各要素が空でないことを確認 |
| 2 | 署名アルゴリズム | HS256 | ReadJwtToken(token).Header.Alg を Assert.Equal("HS256", ...) |
| 3 | 署名値 | header.payload をテスト用 secret の UTF-8 バイト列で HMAC-SHA256 計算し Base64Url 変換した値と一致 | HMACSHA256.HashData(Encoding.UTF8.GetBytes(TestSecret), Encoding.ASCII.GetBytes(parts[0] + "." + parts[1])) と Base64UrlEncoder.Encode を使用し parts[2] と Assert.Equal |
| 4 | 時刻依存先 | Now() を1回、他の呼出しなし | time.Verify(x => x.Now(), Times.Once); time.VerifyNoOtherCalls(); crypto.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-JWT-004：時刻取得失敗時の例外伝播

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.JwtProvider |
| テスト対象メソッド | `string CreateAccessToken(int userId, int tokenVersion)` |
| テスト観点 | 異常系（依存先例外） |
| 検証目的・仕様根拠 | 時刻取得が失敗した場合に Token を正常返却せず、発生した例外を呼出し側へ伝播することを確認する。 |
| 対応テストコード | `Common/JWT/JwtProviderTests.cs` / `JwtProviderTests` / `CreateAccessToken_TimeProviderThrows_PropagatesException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 のテスト用固定鍵と Strict モックで新規 sut を生成する。 |
| 入力値 | userId = 42、tokenVersion = 7、InvalidOperationException("Simulated clock failure.") |
| その他 | テスト毎にモック・実インスタンスを分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| ITimeProvider | Now() | expectedException = new InvalidOperationException("Simulated clock failure.") を Throws |
| ICryptoRepository | 全メソッド | Setup なし。呼出しなし |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => sut.CreateAccessToken(42, 7));` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外伝播 | 同一の設定済み例外インスタンス | Assert.Same(expectedException, actual)。正常結果を返さない |
| 2 | 時刻依存先 | Now() を1回、他の呼出しなし | time.Verify(x => x.Now(), Times.Once); time.VerifyNoOtherCalls(); crypto.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.5 UT-SV-JWT-005：Refresh Token の生成形式

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.JwtProvider |
| テスト対象メソッド | `string CreateRefreshToken()` |
| テスト観点 | 正常系（出力形式） |
| 検証目的・仕様根拠 | 32バイトの乱数を標準 Base64 に変換した Token が返ることを出力形式から確認する。 |
| 対応テストコード | `Common/JWT/JwtProviderTests.cs` / `JwtProviderTests` / `CreateRefreshToken_NoArguments_ReturnsBase64Encoded32Bytes` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 のテスト用固定鍵と Strict モックで新規 sut を生成する。 |
| 入力値 | 引数なし |
| その他 | テスト毎にモック・実インスタンスを分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| ITimeProvider | 全メソッド | Setup なし。呼出しなし |
| ICryptoRepository | 全メソッド | Setup なし。呼出しなし |

#### Act：実行内容

`var token = sut.CreateRefreshToken();` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | Token 文字列 | 空でなく44文字 | Assert.False(string.IsNullOrWhiteSpace(token))、Assert.Equal(44, token.Length) |
| 2 | Base64 形式 | 標準 Base64 でデコード可能 | Convert.FromBase64String(token) が例外なく完了 |
| 3 | デコード後の長さ | 32バイト | Assert.Equal(32, bytes.Length) |
| 4 | Base64 の正規形式 | 再エンコード結果が元の文字列と一致 | Assert.Equal(token, Convert.ToBase64String(bytes)) |
| 5 | 依存先呼出し | 両モックとも呼出しなし | time.VerifyNoOtherCalls(); crypto.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.6 UT-SV-JWT-006：Refresh Token のハッシュ委譲

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.JwtProvider |
| テスト対象メソッド | `string CreateRefreshTokenHash(string refreshToken)` |
| テスト観点 | 正常系（依存先呼び出し・戻り値） |
| 検証目的・仕様根拠 | rt: プレフィックスと RefreshToken 用プロファイルを指定して ICryptoRepository.Hash に委譲し、戻り値を変更しない。 |
| 対応テストコード | `Common/JWT/JwtProviderTests.cs` / `JwtProviderTests` / `CreateRefreshTokenHash_ValidToken_DelegatesWithRefreshProfile` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 のテスト用固定鍵と Strict モックで新規 sut を生成する。 |
| 入力値 | refreshToken = "sample-refresh-token"、hashResult = "mock-refresh-hash" |
| その他 | テスト毎にモック・実インスタンスを分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| ITimeProvider | 全メソッド | Setup なし。呼出しなし |
| ICryptoRepository | Hash("rt:sample-refresh-token", HashProfile.RefreshToken) | "mock-refresh-hash" を返す |

#### Act：実行内容

`var result = sut.CreateRefreshTokenHash("sample-refresh-token");` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | "mock-refresh-hash" | Assert.Equal("mock-refresh-hash", result) |
| 2 | 引数 | "rt:sample-refresh-token"、HashProfile.RefreshToken | Verify で完全一致を確認 |
| 3 | 依存先呼出し回数 | 指定した Hash のみ1回、時刻取得なし | 完全一致する crypto.Verify(..., Times.Once)、crypto.VerifyNoOtherCalls(); time.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.7 UT-SV-JWT-007：Refresh Token ハッシュ処理失敗時の例外伝播

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.JwtProvider |
| テスト対象メソッド | `string CreateRefreshTokenHash(string refreshToken)` |
| テスト観点 | 異常系（依存先例外） |
| 検証目的・仕様根拠 | ハッシュ依存先の例外を握りつぶさず、代替のハッシュ値を正常返却しないことを確認する。 |
| 対応テストコード | `Common/JWT/JwtProviderTests.cs` / `JwtProviderTests` / `CreateRefreshTokenHash_CryptoThrows_PropagatesException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 のテスト用固定鍵と Strict モックで新規 sut を生成する。 |
| 入力値 | refreshToken = "sample-refresh-token"、InvalidOperationException("Simulated refresh hash failure.") |
| その他 | テスト毎にモック・実インスタンスを分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| ITimeProvider | 全メソッド | Setup なし。呼出しなし |
| ICryptoRepository | Hash("rt:sample-refresh-token", HashProfile.RefreshToken) | expectedException = new InvalidOperationException("Simulated refresh hash failure.") を Throws |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => sut.CreateRefreshTokenHash("sample-refresh-token"));` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外伝播 | 同一の設定済み例外インスタンス | Assert.Same(expectedException, actual) |
| 2 | 引数 | "rt:sample-refresh-token"、HashProfile.RefreshToken | Verify で完全一致を確認 |
| 3 | 依存先呼出し回数 | 指定した Hash のみ1回、時刻取得なし | 完全一致する crypto.Verify(..., Times.Once)、crypto.VerifyNoOtherCalls(); time.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.8 UT-SV-JWT-008：Password Reset Token の生成形式

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.JwtProvider |
| テスト対象メソッド | `string CreatePasswordResetToken()` |
| テスト観点 | 正常系（出力形式） |
| 検証目的・仕様根拠 | Password Reset Token が32バイトの乱数を標準 Base64 に変換した形式で返ることを確認する。 |
| 対応テストコード | `Common/JWT/JwtProviderTests.cs` / `JwtProviderTests` / `CreatePasswordResetToken_NoArguments_ReturnsBase64Encoded32Bytes` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 のテスト用固定鍵と Strict モックで新規 sut を生成する。 |
| 入力値 | 引数なし |
| その他 | テスト毎にモック・実インスタンスを分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| ITimeProvider | 全メソッド | Setup なし。呼出しなし |
| ICryptoRepository | 全メソッド | Setup なし。呼出しなし |

#### Act：実行内容

`var token = sut.CreatePasswordResetToken();` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | Token 文字列 | 空でなく44文字 | Assert.False(string.IsNullOrWhiteSpace(token))、Assert.Equal(44, token.Length) |
| 2 | Base64 形式 | 標準 Base64 でデコード可能 | Convert.FromBase64String(token) が例外なく完了 |
| 3 | デコード後の長さ | 32バイト | Assert.Equal(32, bytes.Length) |
| 4 | Base64 の正規形式 | 再エンコード結果が元の文字列と一致 | Assert.Equal(token, Convert.ToBase64String(bytes)) |
| 5 | 依存先呼出し | 両モックとも呼出しなし | time.VerifyNoOtherCalls(); crypto.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.9 UT-SV-JWT-009：Password Reset Token のハッシュ委譲

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.JwtProvider |
| テスト対象メソッド | `string CreatePasswordResetTokenHash(string resetToken)` |
| テスト観点 | 正常系（依存先呼び出し・戻り値） |
| 検証目的・仕様根拠 | prt: プレフィックスと PasswordResetToken 用プロファイルを指定してハッシュ依存先へ委譲し、戻り値を変更しない。 |
| 対応テストコード | `Common/JWT/JwtProviderTests.cs` / `JwtProviderTests` / `CreatePasswordResetTokenHash_ValidToken_DelegatesWithPasswordResetProfile` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 のテスト用固定鍵と Strict モックで新規 sut を生成する。 |
| 入力値 | resetToken = "sample-reset-token"、hashResult = "mock-reset-hash" |
| その他 | テスト毎にモック・実インスタンスを分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| ITimeProvider | 全メソッド | Setup なし。呼出しなし |
| ICryptoRepository | Hash("prt:sample-reset-token", HashProfile.PasswordResetToken) | "mock-reset-hash" を返す |

#### Act：実行内容

`var result = sut.CreatePasswordResetTokenHash("sample-reset-token");` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 戻り値 | "mock-reset-hash" | Assert.Equal("mock-reset-hash", result) |
| 2 | 引数 | "prt:sample-reset-token"、HashProfile.PasswordResetToken | Verify で完全一致を確認 |
| 3 | 依存先呼出し回数 | 指定した Hash のみ1回、時刻取得なし | 完全一致する crypto.Verify(..., Times.Once)、crypto.VerifyNoOtherCalls(); time.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.10 UT-SV-JWT-010：Password Reset Token ハッシュ処理失敗時の例外伝播

| 項目 | 内容 |
| --- | --- |
| テスト対象クラス | ServerProject.Common.JwtProvider |
| テスト対象メソッド | `string CreatePasswordResetTokenHash(string resetToken)` |
| テスト観点 | 異常系（依存先例外） |
| 検証目的・仕様根拠 | ハッシュ依存先の例外を握りつぶさず、代替のハッシュ値を正常返却しないことを確認する。 |
| 対応テストコード | `Common/JWT/JwtProviderTests.cs` / `JwtProviderTests` / `CreatePasswordResetTokenHash_CryptoThrows_PropagatesException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
| --- | --- |
| 事前条件・初期状態 | 3.1 のテスト用固定鍵と Strict モックで新規 sut を生成する。 |
| 入力値 | resetToken = "sample-reset-token"、InvalidOperationException("Simulated reset hash failure.") |
| その他 | テスト毎にモック・実インスタンスを分離する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
| --- | --- | --- |
| ITimeProvider | 全メソッド | Setup なし。呼出しなし |
| ICryptoRepository | Hash("prt:sample-reset-token", HashProfile.PasswordResetToken) | expectedException = new InvalidOperationException("Simulated reset hash failure.") を Throws |

#### Act：実行内容

`var actual = Assert.Throws<InvalidOperationException>(() => sut.CreatePasswordResetTokenHash("sample-reset-token"));` を1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
| --- | --- | --- | --- |
| 1 | 例外伝播 | 同一の設定済み例外インスタンス | Assert.Same(expectedException, actual) |
| 2 | 引数 | "prt:sample-reset-token"、HashProfile.PasswordResetToken | Verify で完全一致を確認 |
| 3 | 依存先呼出し回数 | 指定した Hash のみ1回、時刻取得なし | 完全一致する crypto.Verify(..., Times.Once)、crypto.VerifyNoOtherCalls(); time.VerifyNoOtherCalls(); |

全ての確認項目が期待結果を満たす場合に合格とする。


## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（独自条件分岐なし。実測で確認） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠 |
| 本モジュール固有の留意事項 | コンストラクタと公開5メソッドを測定対象とする。3つの固定値プロパティのみ個別除外。アクセス Token の30分は本 UT で確認し、更新14日・再設定30分は利用側で代替検証する |

### 6.1 測定範囲の変更確認（UT 実装前）

| 測定タイミング | JwtProvider 測定対象行数 | 分岐数 | 変更理由 |
|---|---:|---:|---|
| 変更前（EV-SV-LOG-001） | 38 | 0 | 既存ソース |
| 3プロパティ除外後（index(1).html、2026/12/30 22:01:13～22:01:18） | 35 | 0 | 固定値 Getter の測定除外3行 |
| 冗長初期化削除後（index(2).html、2026/12/30 22:07:02～22:07:06） | 34 | 0 | _secret の string.Empty 初期化は唯一のコンストラクタで必ず上書きされるため削除（追加の除外ではない） |

UT 実装前の提供 HTML では JwtProvider は実行済み0/34行（未実行34行）、統合測定対象行数9562（ServerProject 9499、ShareProject 63）、適用分岐1400である。既存実行済み212行・56分岐は維持されている。正式な UT 実施結果とは区別する。再測定では JwtProvider 34/34行、0/0分岐（N/A）を確認した。

測定範囲変更の理由・影響・代替検証計画をカバレッジ報告書 Ver.0.10（CV-EX-SV-005、CV-CHG-SV-006・007、CV-PENDING-003）に反映した。今後の製品コード変更、コンストラクタ除外又はクラス一律除外は本仕様書では予定しない。

## 7. 仕様書レビュー及び確定条件

- [x] 対象クラス及びメソッドの範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 必要な正常系・異常系・境界値及び分岐等が検討されている。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複していない。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 設計基準コミットとローカル変更後の仕様根拠が明確である。
- [x] 単体テスト方針書との整合性が確認されている。
- [x] JWT の署名、クレーム、UTC 時刻、Token 生成形式、依存先の引数・例外及び固定設定値の代替検証方針が適切である。

レビュー項目は、未確認の場合は [ ]、確認済みの場合は [x] として管理する。指摘事項への対応及びレビュー了承後にテストコード実装へ移行し、対応確認後に仕様書を確定する。変更時は改訂履歴に反映する。

正式な単体テスト実行は方針書6.5に従う。実際の結果、合否、エビデンス、不具合及び再テスト結果は単体テスト結果報告書に、実測カバレッジ及び除外・代替検証はカバレッジ報告書に記録する。モジュール単位の完了判定は方針書9.1、工程全体は9.2に従う。

### 7.1 確定結果

| 項目 | 内容 |
|---|---|
| 確定日 | 2026/12/30 |
| UT 実施結果 | 10/10 合格（正常系7件・異常系3件、失敗0件・未実施0件） |
| 回帰結果 | 全136件合格（失敗0件・スキップ0件） |
| 行カバレッジ | 100%（34/34） |
| 分岐カバレッジ | N/A（0/0） |
| エビデンス ID | EV-SV-JWT-001 |
| カバレッジ測定実行 ID | 20261230-222103-72ee956c |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |
| Evidence の Git 登録 | 未確認（ローカル配置・ZIP 内容確認済み） |

UT-SV-JWT-001～010 に対応するテストコード及び実行結果を確認し、本仕様書を Ver.1.0 として確定する。独立 Getter は除外するが AccessTokenLifetime は UT-SV-JWT-002 の exp の検証で実設定値30分を確認済み。RefreshTokenLifetime（14日）及び PasswordResetTokenLifetime（30分）は、AuthService 等の利用側 UT で実際の JwtProvider を用いた期限設定・判定を検証する。モック値のみで代替検証完了としない（CV-PENDING-003）。 仕様書の確定は代替検証及び正式実行コミット確認の完了を意味しない。詳細は単体テスト結果報告書及びカバレッジ報告書 Ver.0.10 を参照する。