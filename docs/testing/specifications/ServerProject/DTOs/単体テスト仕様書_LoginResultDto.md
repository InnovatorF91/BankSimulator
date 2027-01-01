# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（LoginResultDto） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | LoginResultDto |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/01 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 44a08a3cad000f48c7ada15b844ac64d84f46bb3 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/01 | 初版作成（DTOs 第3回、テスト設計案） |
| Ver.1.0 | 2027/01/01 | 仕様書レビュー了承、UT 実装及び 6/6 件合格、行 24/24・分岐 0/0（N/A）の画面確認によりクラス単位で確定。Evidence・両報告書は DTOs 全対象完了後に一括反映。 |

## 1. 目的

ログイン結果を表す DTO の公開ファクトリメソッドが、共通の成功・失敗契約に従い、指定値を保持する新規オブジェクトを生成することを確認する。

本書は単体テスト方針書 Ver.0.5 に従って作成する。失敗結果 DTO の生成自体は正常系として扱い、業務上の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.DTOs.LoginResultDto` | `Fail(int, string)` | PasswordInvalid による失敗結果生成 | UT-SV-DTOLOGIN-001 |
| 2 | `ServerProject.DTOs.LoginResultDto` | `Fail(int, string)` | UnableToOperateDb による失敗結果生成 | UT-SV-DTOLOGIN-002 |
| 3 | `ServerProject.DTOs.LoginResultDto` | `RequireTwoFactor(int)` | 二要素認証要求結果生成 | UT-SV-DTOLOGIN-003 |
| 4 | `ServerProject.DTOs.LoginResultDto` | `SuccessWithSession(Guid)` | Session 認証成功結果生成 | UT-SV-DTOLOGIN-004 |
| 5 | `ServerProject.DTOs.LoginResultDto` | `SuccessWithJwt(string, string)` | JWT 認証成功結果生成 | UT-SV-DTOLOGIN-005 |
| 6 | `ServerProject.DTOs.LoginResultDto` | `Fail / RequireTwoFactor / SuccessWithSession / SuccessWithJwt` | 各認証結果の独立性 | UT-SV-DTOLOGIN-006 |

対象ソース：`ServerProject/DTOs/LoginResultDto.cs`。設計基準コミット上の現行実装、クラスの責務及び方針書 8.3.3 を仕様根拠とする。

参照箇所（設計基準コミット）：`ServerProject/Services/AuthService.cs`。詳細：AuthService.cs 804、813、862、899、920 行及び AuthErrorCode.cs。列挙型の定義は `ShareProject/ShareProject/Common/Enums/` 配下を参照する。利用側の業務判定そのものは本 UT の対象ではない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Success、Code、Message、NeedTwoFactor、SessionId、AccessToken、RefreshToken の自動実装アクセサ | 単純な読み書きで独自処理なし。既存のプロパティ単位除外を維持する。 | 8.3.1、8.3.3 | ファクトリ実行後の公開 Getter で設定値及び意味のある初期値を確認する。独自の初期化・結果生成処理は対象内。 |
| 2 | DtoBase の全状態遷移 | 基底クラスの責務として別途検証済み。 | 8.3.3 | 第1回 DtoBase UT（6/6件合格）。本書は公開ファクトリからの状態設定結果を確認する。 |
| 3 | 業務処理の成否判定・エラーコード選択・入力妥当性・実データ生成 | DTO は与えられた結果及びデータを保持する責務。 | 2.1、6.3、8.3.3 | AuthService 等の利用側 UT で確認する。 |
| 4 | JSON・HTTP ステータス・実通信・DB マッピング | DTO ファクトリ自体の責務外。 | 3、8.3.4 | Controller UT、Repository の利用側検証及び結合テストにて確認する。 |
| 5 | Enum 定義・未定義値の検証 | 定義は独立 UT 対象外。DTO に独自入力チェックなし。 | 8.3.9 | 定義済みコード・列挙値の引渡しを本書で確認する。 |
| 6 | Fail の0コード、非null契約への null、業務上無効なID等 | 独自入力検証がない。契約外入力を現行の正常仕様として固定しない。 | 7、8.3.3 | 利用側の入力検証を別途確認する。明示的に許容される null・既定値は本書の対象とする。 |

本クラスに独自条件分岐はなく、失敗結果の生成は例外発生ではない。既存のデータ契約及び除外設定を維持する。

RequireTwoFactor はログイン成功ではなく Success=false、NeedTwoFactor=true、指定コード及び固定メッセージを返す。Session と JWT は排他的な結果であり、未使用の認証情報を null に保つことを確認する。認証判定・JWT/Session 生成・期限・TOTP 検証は利用側の責務である。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | DTOs/LoginResultDtoTests.cs |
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
| UT-SV-DTOLOGIN-001 | LoginResultDto | `Fail(int, string)` | 正常系（失敗結果生成） | PasswordInvalid による失敗結果生成 | Fail_PasswordInvalid_ReturnsFailureState |
| UT-SV-DTOLOGIN-002 | LoginResultDto | `Fail(int, string)` | 正常系（失敗結果生成） | UnableToOperateDb による失敗結果生成 | Fail_UnableToOperateDb_ReturnsFailureState |
| UT-SV-DTOLOGIN-003 | LoginResultDto | `RequireTwoFactor(int)` | 正常系（結果生成・値の保持） | 二要素認証要求結果生成 | RequireTwoFactor_TwoFactorRequired_ReturnsPendingState |
| UT-SV-DTOLOGIN-004 | LoginResultDto | `SuccessWithSession(Guid)` | 正常系（結果生成・値の保持） | Session 認証成功結果生成 | SuccessWithSession_ValidSessionId_ReturnsSessionState |
| UT-SV-DTOLOGIN-005 | LoginResultDto | `SuccessWithJwt(string, string)` | 正常系（結果生成・値の保持） | JWT 認証成功結果生成 | SuccessWithJwt_ValidTokens_ReturnsJwtState |
| UT-SV-DTOLOGIN-006 | LoginResultDto | `Fail / RequireTwoFactor / SuccessWithSession / SuccessWithJwt` | 正常系（インスタンス独立性） | 各認証結果の独立性 | Factories_MultipleCalls_ReturnIndependentResults |

合計：6件（6件合格、失敗0件、スキップ0件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、DTOLOGIN を LoginResultDto のモジュール略称とする。
- テストケース ID と個別 [Fact] を1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DTOLOGIN-001：PasswordInvalid による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.LoginResultDto` |
| テスト対象メソッド | `Fail(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定エラーコード・メッセージを保持し、成功時専用の値を既定状態に保つことを確認する。 |
| 対応テストコード | `DTOs/LoginResultDtoTests.cs` / `LoginResultDtoTests` / `Fail_PasswordInvalid_ReturnsFailureState` |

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
var dto = LoginResultDto.Fail((int)AuthErrorCode.PasswordInvalid, "Invalid password.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `LoginResultDto` | `Assert.IsType<LoginResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `1003` | `Assert.Equal(1003, dto.Code)` |
| 4 | `dto.Message` | `"Invalid password."` | `Assert.Equal("Invalid password.", dto.Message)` |
| 5 | `dto.NeedTwoFactor` | `false` | `Assert.False(dto.NeedTwoFactor)` |
| 6 | `dto.SessionId` | `null` | `Assert.Null(dto.SessionId)` |
| 7 | `dto.AccessToken` | `null` | `Assert.Null(dto.AccessToken)` |
| 8 | `dto.RefreshToken` | `null` | `Assert.Null(dto.RefreshToken)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-DTOLOGIN-002：UnableToOperateDb による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.LoginResultDto` |
| テスト対象メソッド | `Fail(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定エラーコード・メッセージを保持し、成功時専用の値を既定状態に保つことを確認する。 |
| 対応テストコード | `DTOs/LoginResultDtoTests.cs` / `LoginResultDtoTests` / `Fail_UnableToOperateDb_ReturnsFailureState` |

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
var dto = LoginResultDto.Fail((int)AuthErrorCode.UnableToOperateDb, "Login failed due to a database error.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `LoginResultDto` | `Assert.IsType<LoginResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `1999` | `Assert.Equal(1999, dto.Code)` |
| 4 | `dto.Message` | `"Login failed due to a database error."` | `Assert.Equal("Login failed due to a database error.", dto.Message)` |
| 5 | `dto.NeedTwoFactor` | `false` | `Assert.False(dto.NeedTwoFactor)` |
| 6 | `dto.SessionId` | `null` | `Assert.Null(dto.SessionId)` |
| 7 | `dto.AccessToken` | `null` | `Assert.Null(dto.AccessToken)` |
| 8 | `dto.RefreshToken` | `null` | `Assert.Null(dto.RefreshToken)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-DTOLOGIN-003：二要素認証要求結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.LoginResultDto` |
| テスト対象メソッド | `RequireTwoFactor(int)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 二要素認証要求フラグ、固定メッセージ及び認証情報未発行を確認する。 |
| 対応テストコード | `DTOs/LoginResultDtoTests.cs` / `LoginResultDtoTests` / `RequireTwoFactor_TwoFactorRequired_ReturnsPendingState` |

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
var dto = LoginResultDto.RequireTwoFactor((int)AuthErrorCode.TwoFactorRequired);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `LoginResultDto` | `Assert.IsType<LoginResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `1006` | `Assert.Equal(1006, dto.Code)` |
| 4 | `dto.Message` | `"Two-step verification required"` | `Assert.Equal("Two-step verification required", dto.Message)` |
| 5 | `dto.NeedTwoFactor` | `true` | `Assert.True(dto.NeedTwoFactor)` |
| 6 | `dto.SessionId` | `null` | `Assert.Null(dto.SessionId)` |
| 7 | `dto.AccessToken` | `null` | `Assert.Null(dto.AccessToken)` |
| 8 | `dto.RefreshToken` | `null` | `Assert.Null(dto.RefreshToken)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-DTOLOGIN-004：Session 認証成功結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.LoginResultDto` |
| テスト対象メソッド | `SuccessWithSession(Guid)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 指定 SessionId を保持し、JWT 及び二要素認証要求が設定されないことを確認する。 |
| 対応テストコード | `DTOs/LoginResultDtoTests.cs` / `LoginResultDtoTests` / `SuccessWithSession_ValidSessionId_ReturnsSessionState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var sessionId = Guid.Parse("596d9c54-3d10-4e9a-882b-7d604b9a00a1");
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = LoginResultDto.SuccessWithSession(sessionId);
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `LoginResultDto` | `Assert.IsType<LoginResultDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.NeedTwoFactor` | `false` | `Assert.False(dto.NeedTwoFactor)` |
| 6 | `dto.SessionId` | `sessionId` | `Assert.Equal(sessionId, dto.SessionId)` |
| 7 | `dto.AccessToken` | `null` | `Assert.Null(dto.AccessToken)` |
| 8 | `dto.RefreshToken` | `null` | `Assert.Null(dto.RefreshToken)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.5 UT-SV-DTOLOGIN-005：JWT 認証成功結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.LoginResultDto` |
| テスト対象メソッド | `SuccessWithJwt(string, string)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | AccessToken と RefreshToken を区別して保持し、SessionId 及び二要素認証要求が設定されないことを確認する。 |
| 対応テストコード | `DTOs/LoginResultDtoTests.cs` / `LoginResultDtoTests` / `SuccessWithJwt_ValidTokens_ReturnsJwtState` |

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
var dto = LoginResultDto.SuccessWithJwt("access-test-A", "refresh-test-A");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `LoginResultDto` | `Assert.IsType<LoginResultDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.NeedTwoFactor` | `false` | `Assert.False(dto.NeedTwoFactor)` |
| 6 | `dto.SessionId` | `null` | `Assert.Null(dto.SessionId)` |
| 7 | `dto.AccessToken` | `"access-test-A"` | `Assert.Equal("access-test-A", dto.AccessToken)` |
| 8 | `dto.RefreshToken` | `"refresh-test-A"` | `Assert.Equal("refresh-test-A", dto.RefreshToken)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.6 UT-SV-DTOLOGIN-006：各認証結果の独立性

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.LoginResultDto` |
| テスト対象メソッド | `Fail / RequireTwoFactor / SuccessWithSession / SuccessWithJwt` |
| テスト観点 | 正常系（インスタンス独立性） |
| 検証目的・仕様根拠 | 異なる認証方式・二要素認証要求・失敗結果が独立し、繰返し JWT 生成でも値が上書きされないことを確認する。 |
| 対応テストコード | `DTOs/LoginResultDtoTests.cs` / `LoginResultDtoTests` / `Factories_MultipleCalls_ReturnIndependentResults` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。外部状態は使用しない。 |
| 入力値 | 下記固定値及び Act の引数。 |
| その他 | 該当なし |

```csharp
var sessionId = Guid.Parse("596d9c54-3d10-4e9a-882b-7d604b9a00a1");
```

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var j1 = LoginResultDto.SuccessWithJwt("access-test-A", "refresh-test-A");
var t = LoginResultDto.RequireTwoFactor((int)AuthErrorCode.TwoFactorRequired);
var s = LoginResultDto.SuccessWithSession(sessionId);
var f = LoginResultDto.Fail((int)AuthErrorCode.PasswordInvalid, "Invalid password.");
var j2 = LoginResultDto.SuccessWithJwt("access-test-B", "refresh-test-B");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `j1 / t のインスタンス` | `異なるインスタンス` | `Assert.NotSame(j1, t)` |
| 2 | `j1 / s のインスタンス` | `異なるインスタンス` | `Assert.NotSame(j1, s)` |
| 3 | `j1 / f のインスタンス` | `異なるインスタンス` | `Assert.NotSame(j1, f)` |
| 4 | `j1 / j2 のインスタンス` | `異なるインスタンス` | `Assert.NotSame(j1, j2)` |
| 5 | `t / s のインスタンス` | `異なるインスタンス` | `Assert.NotSame(t, s)` |
| 6 | `t / f のインスタンス` | `異なるインスタンス` | `Assert.NotSame(t, f)` |
| 7 | `t / j2 のインスタンス` | `異なるインスタンス` | `Assert.NotSame(t, j2)` |
| 8 | `s / f のインスタンス` | `異なるインスタンス` | `Assert.NotSame(s, f)` |
| 9 | `s / j2 のインスタンス` | `異なるインスタンス` | `Assert.NotSame(s, j2)` |
| 10 | `f / j2 のインスタンス` | `異なるインスタンス` | `Assert.NotSame(f, j2)` |
| 11 | `j1 の戻り値型` | `LoginResultDto` | `Assert.IsType<LoginResultDto>(j1)` |
| 12 | `j1.Success` | `true` | `Assert.True(j1.Success)` |
| 13 | `j1.Code` | `0` | `Assert.Equal(0, j1.Code)` |
| 14 | `j1.Message` | `null` | `Assert.Null(j1.Message)` |
| 15 | `j1.NeedTwoFactor` | `false` | `Assert.False(j1.NeedTwoFactor)` |
| 16 | `j1.SessionId` | `null` | `Assert.Null(j1.SessionId)` |
| 17 | `j1.AccessToken` | `"access-test-A"` | `Assert.Equal("access-test-A", j1.AccessToken)` |
| 18 | `j1.RefreshToken` | `"refresh-test-A"` | `Assert.Equal("refresh-test-A", j1.RefreshToken)` |
| 19 | `t の戻り値型` | `LoginResultDto` | `Assert.IsType<LoginResultDto>(t)` |
| 20 | `t.Success` | `false` | `Assert.False(t.Success)` |
| 21 | `t.Code` | `1006` | `Assert.Equal(1006, t.Code)` |
| 22 | `t.Message` | `"Two-step verification required"` | `Assert.Equal("Two-step verification required", t.Message)` |
| 23 | `t.NeedTwoFactor` | `true` | `Assert.True(t.NeedTwoFactor)` |
| 24 | `t.SessionId` | `null` | `Assert.Null(t.SessionId)` |
| 25 | `t.AccessToken` | `null` | `Assert.Null(t.AccessToken)` |
| 26 | `t.RefreshToken` | `null` | `Assert.Null(t.RefreshToken)` |
| 27 | `s の戻り値型` | `LoginResultDto` | `Assert.IsType<LoginResultDto>(s)` |
| 28 | `s.Success` | `true` | `Assert.True(s.Success)` |
| 29 | `s.Code` | `0` | `Assert.Equal(0, s.Code)` |
| 30 | `s.Message` | `null` | `Assert.Null(s.Message)` |
| 31 | `s.NeedTwoFactor` | `false` | `Assert.False(s.NeedTwoFactor)` |
| 32 | `s.SessionId` | `sessionId` | `Assert.Equal(sessionId, s.SessionId)` |
| 33 | `s.AccessToken` | `null` | `Assert.Null(s.AccessToken)` |
| 34 | `s.RefreshToken` | `null` | `Assert.Null(s.RefreshToken)` |
| 35 | `f の戻り値型` | `LoginResultDto` | `Assert.IsType<LoginResultDto>(f)` |
| 36 | `f.Success` | `false` | `Assert.False(f.Success)` |
| 37 | `f.Code` | `1003` | `Assert.Equal(1003, f.Code)` |
| 38 | `f.Message` | `"Invalid password."` | `Assert.Equal("Invalid password.", f.Message)` |
| 39 | `f.NeedTwoFactor` | `false` | `Assert.False(f.NeedTwoFactor)` |
| 40 | `f.SessionId` | `null` | `Assert.Null(f.SessionId)` |
| 41 | `f.AccessToken` | `null` | `Assert.Null(f.AccessToken)` |
| 42 | `f.RefreshToken` | `null` | `Assert.Null(f.RefreshToken)` |
| 43 | `j2 の戻り値型` | `LoginResultDto` | `Assert.IsType<LoginResultDto>(j2)` |
| 44 | `j2.Success` | `true` | `Assert.True(j2.Success)` |
| 45 | `j2.Code` | `0` | `Assert.Equal(0, j2.Code)` |
| 46 | `j2.Message` | `null` | `Assert.Null(j2.Message)` |
| 47 | `j2.NeedTwoFactor` | `false` | `Assert.False(j2.NeedTwoFactor)` |
| 48 | `j2.SessionId` | `null` | `Assert.Null(j2.SessionId)` |
| 49 | `j2.AccessToken` | `"access-test-B"` | `Assert.Equal("access-test-B", j2.AccessToken)` |
| 50 | `j2.RefreshToken` | `"refresh-test-B"` | `Assert.Equal("refresh-test-B", j2.RefreshToken)` |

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
| 行カバレッジ | 24/24（100%、未実行0行） | 達成 |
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
| 行カバレッジ | 24/24（100%） |
| 分岐カバレッジ | 0/0（N/A、対象分岐なし） |
| 対応 UT コード | `ServerProject.Tests/DTOs/LoginResultDtoTests.cs` |
| 確認根拠 | ユーザー提供の Visual Studio テストエクスプローラー及びカバレッジ結果画面（クラス別集計） |
| 正式 Evidence | DTOs 全対象 UT 完了後に一括登録・内容確認予定 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

テストエクスプローラーで全476件合格（失敗0、スキップ0、全体所要3.5秒）、本クラスのテストグループ全6件合格を確認した。カバレッジ結果画面では本クラスの行 24/24、分岐 0/0 を確認した。個別 Assert の実測値、正式測定実行 ID、Evidence ZIP の内容、テスト実行と測定の同一性及び Git 登録は未確認であり、DTOs 全対象 UT 完了後の Evidence 確認及び正式実行コミット確認で管理する。

実際のテスト結果及び Evidence は単体テスト結果報告書、実測カバレッジはカバレッジ報告書に DTOs 全対象 UT 完了後に一括反映する。DTOs 第3回は実施上の分割単位であり、正式な段階的品質評価は DTOs ディレクトリ全体に対し方針書 9.1 に従い実施する。利用側 UT・結合テストによる代替検証は継続管理する。