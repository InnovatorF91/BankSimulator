# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（RefreshTokenDto） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | RefreshTokenDto |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/01 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 44a08a3cad000f48c7ada15b844ac64d84f46bb3 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/01 | 初版作成（DTOs 第3回、テスト設計案） |
| Ver.1.0 | 2027/01/01 | 仕様書レビュー了承、UT 実装及び 4/4 件合格、行 14/14・分岐 0/0（N/A）の画面確認によりクラス単位で確定。Evidence・両報告書は DTOs 全対象完了後に一括反映。 |

## 1. 目的

リフレッシュトークン更新結果を表す DTO の公開ファクトリメソッドが、共通の成功・失敗契約に従い、指定値を保持する新規オブジェクトを生成することを確認する。

本書は単体テスト方針書 Ver.0.5 に従って作成する。失敗結果 DTO の生成自体は正常系として扱い、業務上の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.DTOs.RefreshTokenDto` | `SuccessDto(string, string)` | 成功結果と更新トークンの保持 | UT-SV-DTOREFRESHTOKEN-001 |
| 2 | `ServerProject.DTOs.RefreshTokenDto` | `Fail(int, string)` | RefreshTokenInvalid による失敗結果生成 | UT-SV-DTOREFRESHTOKEN-002 |
| 3 | `ServerProject.DTOs.RefreshTokenDto` | `Fail(int, string)` | RefreshTokenExpired による失敗結果生成 | UT-SV-DTOREFRESHTOKEN-003 |
| 4 | `ServerProject.DTOs.RefreshTokenDto` | `SuccessDto / Fail` | 複数回呼出し結果の独立性 | UT-SV-DTOREFRESHTOKEN-004 |

対象ソース：`ServerProject/DTOs/RefreshTokenDto.cs`。設計基準コミット上の現行実装、クラスの責務及び方針書 8.3.3 を仕様根拠とする。

参照箇所（設計基準コミット）：`ServerProject/Services/AuthService.cs`。詳細：AuthService.cs 1196、1237、1325 行及び AuthErrorCode.cs。列挙型の定義は `ShareProject/ShareProject/Common/Enums/` 配下を参照する。利用側の業務判定そのものは本 UT の対象ではない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Success、Code、Message、AccessToken、RefreshToken の自動実装アクセサ | 単純な読み書きで独自処理なし。既存のプロパティ単位除外を維持する。 | 8.3.1、8.3.3 | ファクトリ実行後の公開 Getter で設定値及び意味のある初期値を確認する。独自の初期化・結果生成処理は対象内。 |
| 2 | DtoBase の全状態遷移 | 基底クラスの責務として別途検証済み。 | 8.3.3 | 第1回 DtoBase UT（6/6件合格）。本書は公開ファクトリからの状態設定結果を確認する。 |
| 3 | 業務処理の成否判定・エラーコード選択・入力妥当性・実データ生成 | DTO は与えられた結果及びデータを保持する責務。 | 2.1、6.3、8.3.3 | AuthService 等の利用側 UT で確認する。 |
| 4 | JSON・HTTP ステータス・実通信・DB マッピング | DTO ファクトリ自体の責務外。 | 3、8.3.4 | Controller UT、Repository の利用側検証及び結合テストにて確認する。 |
| 5 | Enum 定義・未定義値の検証 | 定義は独立 UT 対象外。DTO に独自入力チェックなし。 | 8.3.9 | 定義済みコード・列挙値の引渡しを本書で確認する。 |
| 6 | Fail の0コード、非null契約への null、業務上無効なID等 | 独自入力検証がない。契約外入力を現行の正常仕様として固定しない。 | 7、8.3.3 | 利用側の入力検証を別途確認する。明示的に許容される null・既定値は本書の対象とする。 |

本クラスに独自条件分岐はなく、失敗結果の生成は例外発生ではない。既存のデータ契約及び除外設定を維持する。

失敗時はトークンが null ではなく string.Empty であることを Fail 経由で検証する（8.3.1、8.3.3）。トークンの真偽・失効・ローテーション・期限、JwtProvider.RefreshTokenLifetime 等の設定値利用は AuthService 等の利用側 UT で確認する。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | DTOs/RefreshTokenDtoTests.cs |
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
| UT-SV-DTOREFRESHTOKEN-001 | RefreshTokenDto | `SuccessDto(string, string)` | 正常系（結果生成・値の保持） | 成功結果と更新トークンの保持 | SuccessDto_ValidTokens_ReturnsSuccessState |
| UT-SV-DTOREFRESHTOKEN-002 | RefreshTokenDto | `Fail(int, string)` | 正常系（失敗結果生成） | RefreshTokenInvalid による失敗結果生成 | Fail_RefreshTokenInvalid_ReturnsFailureState |
| UT-SV-DTOREFRESHTOKEN-003 | RefreshTokenDto | `Fail(int, string)` | 正常系（失敗結果生成） | RefreshTokenExpired による失敗結果生成 | Fail_RefreshTokenExpired_ReturnsFailureState |
| UT-SV-DTOREFRESHTOKEN-004 | RefreshTokenDto | `SuccessDto / Fail` | 正常系（インスタンス独立性） | 複数回呼出し結果の独立性 | Factories_MultipleCalls_ReturnIndependentResults |

合計：4件（4件合格、失敗0件、スキップ0件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、DTOREFRESHTOKEN を RefreshTokenDto のモジュール略称とする。
- テストケース ID と個別 [Fact] を1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DTOREFRESHTOKEN-001：成功結果と更新トークンの保持

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.RefreshTokenDto` |
| テスト対象メソッド | `SuccessDto(string, string)` |
| テスト観点 | 正常系（結果生成・値の保持） |
| 検証目的・仕様根拠 | 2つのトークンの代入順序や値の取違えがないことを確認する。 |
| 対応テストコード | `DTOs/RefreshTokenDtoTests.cs` / `RefreshTokenDtoTests` / `SuccessDto_ValidTokens_ReturnsSuccessState` |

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
var dto = RefreshTokenDto.SuccessDto("new-access-A", "new-refresh-A");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `RefreshTokenDto` | `Assert.IsType<RefreshTokenDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |
| 5 | `dto.AccessToken` | `"new-access-A"` | `Assert.Equal("new-access-A", dto.AccessToken)` |
| 6 | `dto.RefreshToken` | `"new-refresh-A"` | `Assert.Equal("new-refresh-A", dto.RefreshToken)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-DTOREFRESHTOKEN-002：RefreshTokenInvalid による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.RefreshTokenDto` |
| テスト対象メソッド | `Fail(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定エラーコード・メッセージを保持し、成功時専用の値を既定状態に保つことを確認する。 |
| 対応テストコード | `DTOs/RefreshTokenDtoTests.cs` / `RefreshTokenDtoTests` / `Fail_RefreshTokenInvalid_ReturnsFailureState` |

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
var dto = RefreshTokenDto.Fail((int)AuthErrorCode.RefreshTokenInvalid, "Invalid refresh token.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `RefreshTokenDto` | `Assert.IsType<RefreshTokenDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `1401` | `Assert.Equal(1401, dto.Code)` |
| 4 | `dto.Message` | `"Invalid refresh token."` | `Assert.Equal("Invalid refresh token.", dto.Message)` |
| 5 | `dto.AccessToken` | `string.Empty` | `Assert.Equal(string.Empty, dto.AccessToken)` |
| 6 | `dto.RefreshToken` | `string.Empty` | `Assert.Equal(string.Empty, dto.RefreshToken)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-DTOREFRESHTOKEN-003：RefreshTokenExpired による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.RefreshTokenDto` |
| テスト対象メソッド | `Fail(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定エラーコード・メッセージを保持し、成功時専用の値を既定状態に保つことを確認する。 |
| 対応テストコード | `DTOs/RefreshTokenDtoTests.cs` / `RefreshTokenDtoTests` / `Fail_RefreshTokenExpired_ReturnsFailureState` |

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
var dto = RefreshTokenDto.Fail((int)AuthErrorCode.RefreshTokenExpired, "Refresh token has expired.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto の戻り値型` | `RefreshTokenDto` | `Assert.IsType<RefreshTokenDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `1403` | `Assert.Equal(1403, dto.Code)` |
| 4 | `dto.Message` | `"Refresh token has expired."` | `Assert.Equal("Refresh token has expired.", dto.Message)` |
| 5 | `dto.AccessToken` | `string.Empty` | `Assert.Equal(string.Empty, dto.AccessToken)` |
| 6 | `dto.RefreshToken` | `string.Empty` | `Assert.Equal(string.Empty, dto.RefreshToken)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-DTOREFRESHTOKEN-004：複数回呼出し結果の独立性

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.RefreshTokenDto` |
| テスト対象メソッド | `SuccessDto / Fail` |
| テスト観点 | 正常系（インスタンス独立性） |
| 検証目的・仕様根拠 | 各トークンとエラー内容を別インスタンスに保持し、失敗結果に成功時のトークンが残らないことを確認する。 |
| 対応テストコード | `DTOs/RefreshTokenDtoTests.cs` / `RefreshTokenDtoTests` / `Factories_MultipleCalls_ReturnIndependentResults` |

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
var s1 = RefreshTokenDto.SuccessDto("new-access-A", "new-refresh-A");
var f1 = RefreshTokenDto.Fail((int)AuthErrorCode.RefreshTokenInvalid, "Invalid refresh token.");
var s2 = RefreshTokenDto.SuccessDto("new-access-B", "new-refresh-B");
var f2 = RefreshTokenDto.Fail((int)AuthErrorCode.RefreshTokenExpired, "Refresh token has expired.");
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
| 7 | `s1 の戻り値型` | `RefreshTokenDto` | `Assert.IsType<RefreshTokenDto>(s1)` |
| 8 | `s1.Success` | `true` | `Assert.True(s1.Success)` |
| 9 | `s1.Code` | `0` | `Assert.Equal(0, s1.Code)` |
| 10 | `s1.Message` | `null` | `Assert.Null(s1.Message)` |
| 11 | `s1.AccessToken` | `"new-access-A"` | `Assert.Equal("new-access-A", s1.AccessToken)` |
| 12 | `s1.RefreshToken` | `"new-refresh-A"` | `Assert.Equal("new-refresh-A", s1.RefreshToken)` |
| 13 | `f1 の戻り値型` | `RefreshTokenDto` | `Assert.IsType<RefreshTokenDto>(f1)` |
| 14 | `f1.Success` | `false` | `Assert.False(f1.Success)` |
| 15 | `f1.Code` | `1401` | `Assert.Equal(1401, f1.Code)` |
| 16 | `f1.Message` | `"Invalid refresh token."` | `Assert.Equal("Invalid refresh token.", f1.Message)` |
| 17 | `f1.AccessToken` | `string.Empty` | `Assert.Equal(string.Empty, f1.AccessToken)` |
| 18 | `f1.RefreshToken` | `string.Empty` | `Assert.Equal(string.Empty, f1.RefreshToken)` |
| 19 | `s2 の戻り値型` | `RefreshTokenDto` | `Assert.IsType<RefreshTokenDto>(s2)` |
| 20 | `s2.Success` | `true` | `Assert.True(s2.Success)` |
| 21 | `s2.Code` | `0` | `Assert.Equal(0, s2.Code)` |
| 22 | `s2.Message` | `null` | `Assert.Null(s2.Message)` |
| 23 | `s2.AccessToken` | `"new-access-B"` | `Assert.Equal("new-access-B", s2.AccessToken)` |
| 24 | `s2.RefreshToken` | `"new-refresh-B"` | `Assert.Equal("new-refresh-B", s2.RefreshToken)` |
| 25 | `f2 の戻り値型` | `RefreshTokenDto` | `Assert.IsType<RefreshTokenDto>(f2)` |
| 26 | `f2.Success` | `false` | `Assert.False(f2.Success)` |
| 27 | `f2.Code` | `1403` | `Assert.Equal(1403, f2.Code)` |
| 28 | `f2.Message` | `"Refresh token has expired."` | `Assert.Equal("Refresh token has expired.", f2.Message)` |
| 29 | `f2.AccessToken` | `string.Empty` | `Assert.Equal(string.Empty, f2.AccessToken)` |
| 30 | `f2.RefreshToken` | `string.Empty` | `Assert.Equal(string.Empty, f2.RefreshToken)` |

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
| 行カバレッジ | 14/14（100%、未実行0行） | 達成 |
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
| UT 実施結果 | 4/4件合格、失敗・スキップ0件 |
| 回帰結果 | 全476/476件合格（ShareProject 61件、ServerProject 415件、うち DTOs 累計87件・第3回24件）、失敗・スキップ0件 |
| 行カバレッジ | 14/14（100%） |
| 分岐カバレッジ | 0/0（N/A、対象分岐なし） |
| 対応 UT コード | `ServerProject.Tests/DTOs/RefreshTokenDtoTests.cs` |
| 確認根拠 | ユーザー提供の Visual Studio テストエクスプローラー及びカバレッジ結果画面（クラス別集計） |
| 正式 Evidence | DTOs 全対象 UT 完了後に一括登録・内容確認予定 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

テストエクスプローラーで全476件合格（失敗0、スキップ0、全体所要3.5秒）、本クラスのテストグループ全4件合格を確認した。カバレッジ結果画面では本クラスの行 14/14、分岐 0/0 を確認した。個別 Assert の実測値、正式測定実行 ID、Evidence ZIP の内容、テスト実行と測定の同一性及び Git 登録は未確認であり、DTOs 全対象 UT 完了後の Evidence 確認及び正式実行コミット確認で管理する。

実際のテスト結果及び Evidence は単体テスト結果報告書、実測カバレッジはカバレッジ報告書に DTOs 全対象 UT 完了後に一括反映する。DTOs 第3回は実施上の分割単位であり、正式な段階的品質評価は DTOs ディレクトリ全体に対し方針書 9.1 に従い実施する。利用側 UT・結合テストによる代替検証は継続管理する。