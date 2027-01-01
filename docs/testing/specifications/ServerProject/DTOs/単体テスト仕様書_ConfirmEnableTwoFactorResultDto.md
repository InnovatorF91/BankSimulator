# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（ConfirmEnableTwoFactorResultDto） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | ConfirmEnableTwoFactorResultDto |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/01 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 44a08a3cad000f48c7ada15b844ac64d84f46bb3 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/01 | 初版作成（DTOs 第2回、テスト設計案） |
| Ver.1.0 | 2027/01/01 | 仕様書レビュー了承、UT 実装及び 4/4 件合格、行 10/10・分岐 0/0（N/A）の画面確認によりクラス単位で確定。Evidence・両報告書は DTOs 全対象完了後に一括反映。 |

## 1. 目的

二要素認証の有効化確定結果を表す DTO のファクトリメソッドが、共通の成功・失敗契約に従い、指定された値を保持する新規オブジェクトを生成することを確認する。

本書は単体テスト方針書 Ver.0.5 に従って作成する。失敗結果 DTO の生成自体は正常系として扱い、業務上の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.DTOs.ConfirmEnableTwoFactorResultDto` | `SuccessDto()` | 成功結果生成 | UT-SV-DTOCONFIRM2FA-001 |
| 2 | `ServerProject.DTOs.ConfirmEnableTwoFactorResultDto` | `Fail(int, string)` | TwoFactorConfirmInvalidState による失敗結果生成 | UT-SV-DTOCONFIRM2FA-002 |
| 3 | `ServerProject.DTOs.ConfirmEnableTwoFactorResultDto` | `Fail(int, string)` | TwoFactorConfirmCodeInvalid による失敗結果生成 | UT-SV-DTOCONFIRM2FA-003 |
| 4 | `ServerProject.DTOs.ConfirmEnableTwoFactorResultDto` | `SuccessDto / Fail` | 連続呼出し時のインスタンス及び結果の独立性 | UT-SV-DTOCONFIRM2FA-004 |

対象ソース：`ServerProject/DTOs/ConfirmEnableTwoFactorResultDto.cs`。設計基準コミット上の現行実装、クラスの責務及び方針書 8.3.3 を仕様根拠とする。

AuthService の利用例及び ShareProject.Common.AuthErrorCode の定義を参照して具体的なテスト入力を設定する。

参照箇所（設計基準コミット）：`ServerProject/Services/AuthService.cs` の 537 行・549 行、`ShareProject/ShareProject/Common/Enums/ErrorCode/AuthErrorCode.cs`。利用側のエラー判定そのものは本 UT の対象ではない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Success、Code、Message の自動実装アクセサ | DtoBase の既存のプロパティ単位除外を維持する。単純な読み書きに独自処理なし。 | 8.3.1、8.3.3 | ファクトリ実行後の公開 Getter により設定結果を確認する。 |
| 2 | DtoBase の全状態遷移 | 個別クラスの責務として別途検証する。 | 8.3.3 | 第1回の DtoBase 個別 UT（6/6件合格）にて検証済み。本書では公開ファクトリからの設定結果を検証する。 |
| 3 | 業務処理の成否判定・エラーコード選択・実メッセージの決定 | DTO は結果を保持し生成する責務のみ。 | 2.1、6.3、8.3.3 | AuthService 等の利用側 UT にて確認する。 |
| 4 | API の JSON、HTTP ステータス及び実通信 | DTO 自体の責務ではない。 | 3、8.3.4 | Controller の UT 及び結合テストにて確認する。 |
| 5 | Enum の定義自体及び未定義値の検証 | 定義自体は独立 UT 対象外。DTO に独自バリデーションなし。 | 8.3.9 | 定義済みの業務コードの引渡しを本書で確認する。 |
| 6 | Fail の0コード・nullメッセージ等の契約外入力 | 業務上の成否とコードの整合を保証する独自入力検証はない。非null引数への契約外入力は本件で仕様化しない。 | 7、8.3.3 | 業務上有効なコード・メッセージ選択を利用側 UT で確認する。契約変更が決まった場合は別途再設計する。 |

本クラスに独自条件分岐はなく、失敗結果の生成は例外発生ではない。任意のエラーコード・メッセージに対する入力検証機能を本件で新設しない。

**利用側の修正予定事項：** 設計基準コミットの AuthService.cs 128 行（BeginTwoFactor）及び 502 行（ConfirmEnableTwoFactor）で、リクエストが null 又は CustomerId が 0 以下の場合に `AuthErrorCode.ChangePasswordUserNotFound`（1501）が使用されている。AuthService の UT 実施時にエラーコード選択を見直し、製品コードを修正する方針を了承済みである。修正候補は `AuthErrorCode.ValidationFailed`（2000）とし、具体的な契約は同クラスのテスト観点レビューで確定する。AuthController 側の HTTP ステータスとの対応も別途確認・検証する。本 DTO の契約は変更せず、今回の確定範囲とは区別する。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | DTOs/ConfirmEnableTwoFactorResultDtoTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.DTOs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 各ケースの第5章参照。固定文字列、定義済み AuthErrorCode を使用。 |
| 共通依存先・分離方法 | 実クラスの静的ファクトリを使用する。外部依存なし、モック不要。 |
| その他の実行条件 | DB・HTTP・時計・カルチャ・テスト実行順序に依存しない。 |

各ケースは独立した [Fact] として実装済みである。正式実行及びバージョン管理は方針書 6.5 に従い、UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-DTOCONFIRM2FA-001 | ConfirmEnableTwoFactorResultDto | `SuccessDto()` | 正常系（成功結果生成） | 成功結果生成 | SuccessDto_NoArguments_ReturnsSuccessState |
| UT-SV-DTOCONFIRM2FA-002 | ConfirmEnableTwoFactorResultDto | `Fail(int, string)` | 正常系（失敗結果生成） | TwoFactorConfirmInvalidState による失敗結果生成 | Fail_TwoFactorConfirmInvalidState_ReturnsFailureState |
| UT-SV-DTOCONFIRM2FA-003 | ConfirmEnableTwoFactorResultDto | `Fail(int, string)` | 正常系（失敗結果生成） | TwoFactorConfirmCodeInvalid による失敗結果生成 | Fail_TwoFactorConfirmCodeInvalid_ReturnsFailureState |
| UT-SV-DTOCONFIRM2FA-004 | ConfirmEnableTwoFactorResultDto | `SuccessDto / Fail` | 正常系（インスタンス独立性） | 連続呼出し時のインスタンス及び結果の独立性 | Factories_MultipleCalls_ReturnIndependentResults |

合計：4件（4件合格、失敗0件、スキップ0件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、DTOCONFIRM2FA を ConfirmEnableTwoFactorResultDto のモジュール略称とする。
- テストケース ID と個別 [Fact] を1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DTOCONFIRM2FA-001：成功結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ConfirmEnableTwoFactorResultDto` |
| テスト対象メソッド | `SuccessDto()` |
| テスト観点 | 正常系（成功結果生成） |
| 検証目的・仕様根拠 | 成功フラグ、結果コード0、メッセージnullの共通成功契約を確認する。 |
| 対応テストコード | `DTOs/ConfirmEnableTwoFactorResultDtoTests.cs` / `ConfirmEnableTwoFactorResultDtoTests` / `SuccessDto_NoArguments_ReturnsSuccessState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。 |
| 入力値 | 引数なし |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = ConfirmEnableTwoFactorResultDto.SuccessDto();
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `戻り値型` | `ConfirmEnableTwoFactorResultDto` | `Assert.IsType<ConfirmEnableTwoFactorResultDto>(dto)` |
| 2 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 3 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 4 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-DTOCONFIRM2FA-002：TwoFactorConfirmInvalidState による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ConfirmEnableTwoFactorResultDto` |
| テスト対象メソッド | `Fail(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定された業務エラーコードとメッセージを取り違えず保持することを確認する。失敗条件そのものは利用側の責務。 |
| 対応テストコード | `DTOs/ConfirmEnableTwoFactorResultDtoTests.cs` / `ConfirmEnableTwoFactorResultDtoTests` / `Fail_TwoFactorConfirmInvalidState_ReturnsFailureState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。 |
| 入力値 | code=(int)AuthErrorCode.TwoFactorConfirmInvalidState（1102）、message="Invalid state for confirming two-factor authentication." |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = ConfirmEnableTwoFactorResultDto.Fail((int)AuthErrorCode.TwoFactorConfirmInvalidState, "Invalid state for confirming two-factor authentication.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `戻り値型` | `ConfirmEnableTwoFactorResultDto` | `Assert.IsType<ConfirmEnableTwoFactorResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `1102` | `Assert.Equal(1102, dto.Code)` |
| 4 | `dto.Message` | `"Invalid state for confirming two-factor authentication."` | `Assert.Equal("Invalid state for confirming two-factor authentication.", dto.Message)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-DTOCONFIRM2FA-003：TwoFactorConfirmCodeInvalid による失敗結果生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ConfirmEnableTwoFactorResultDto` |
| テスト対象メソッド | `Fail(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定された業務エラーコードとメッセージを取り違えず保持することを確認する。失敗条件そのものは利用側の責務。 |
| 対応テストコード | `DTOs/ConfirmEnableTwoFactorResultDtoTests.cs` / `ConfirmEnableTwoFactorResultDtoTests` / `Fail_TwoFactorConfirmCodeInvalid_ReturnsFailureState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 対象の静的ファクトリを呼び出す。 |
| 入力値 | code=(int)AuthErrorCode.TwoFactorConfirmCodeInvalid（1103）、message="Invalid two-factor authentication code." |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = ConfirmEnableTwoFactorResultDto.Fail((int)AuthErrorCode.TwoFactorConfirmCodeInvalid, "Invalid two-factor authentication code.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `戻り値型` | `ConfirmEnableTwoFactorResultDto` | `Assert.IsType<ConfirmEnableTwoFactorResultDto>(dto)` |
| 2 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 3 | `dto.Code` | `1103` | `Assert.Equal(1103, dto.Code)` |
| 4 | `dto.Message` | `"Invalid two-factor authentication code."` | `Assert.Equal("Invalid two-factor authentication code.", dto.Message)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-DTOCONFIRM2FA-004：連続呼出し時のインスタンス及び結果の独立性

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.ConfirmEnableTwoFactorResultDto` |
| テスト対象メソッド | `SuccessDto / Fail` |
| テスト観点 | 正常系（インスタンス独立性） |
| 検証目的・仕様根拠 | 成功・失敗の各呼出しが独立した新規インスタンスを返し、後の呼出しで以前の結果が上書きされないことを確認する。 |
| 対応テストコード | `DTOs/ConfirmEnableTwoFactorResultDtoTests.cs` / `ConfirmEnableTwoFactorResultDtoTests` / `Factories_MultipleCalls_ReturnIndependentResults` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 事前インスタンス不要。 |
| 入力値 | 成功2回（引数なし）、失敗2回（上記2種類のエラーコードと対応メッセージ）。 |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var s1 = ConfirmEnableTwoFactorResultDto.SuccessDto();
var f1 = ConfirmEnableTwoFactorResultDto.Fail((int)AuthErrorCode.TwoFactorConfirmInvalidState, "Invalid state for confirming two-factor authentication.");
var s2 = ConfirmEnableTwoFactorResultDto.SuccessDto();
var f2 = ConfirmEnableTwoFactorResultDto.Fail((int)AuthErrorCode.TwoFactorConfirmCodeInvalid, "Invalid two-factor authentication code.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `成功結果のインスタンス独立性` | `s1 と s2 は異なる` | `Assert.NotSame(s1, s2)` |
| 2 | `失敗結果のインスタンス独立性` | `f1 と f2 は異なる` | `Assert.NotSame(f1, f2)` |
| 3 | `s1 / f1 のインスタンス独立性` | `異なる` | `Assert.NotSame(s1, f1)` |
| 4 | `s1 / f2 のインスタンス独立性` | `異なる` | `Assert.NotSame(s1, f2)` |
| 5 | `s2 / f1 のインスタンス独立性` | `異なる` | `Assert.NotSame(s2, f1)` |
| 6 | `s2 / f2 のインスタンス独立性` | `異なる` | `Assert.NotSame(s2, f2)` |
| 7 | `s1.Success` | `true` | `Assert.True(s1.Success)` |
| 8 | `s1.Code` | `0` | `Assert.Equal(0, s1.Code)` |
| 9 | `s1.Message` | `null` | `Assert.Null(s1.Message)` |
| 10 | `s2.Success` | `true` | `Assert.True(s2.Success)` |
| 11 | `s2.Code` | `0` | `Assert.Equal(0, s2.Code)` |
| 12 | `s2.Message` | `null` | `Assert.Null(s2.Message)` |
| 13 | `f1.Success` | `false` | `Assert.False(f1.Success)` |
| 14 | `f1.Code` | `1102` | `Assert.Equal(1102, f1.Code)` |
| 15 | `f1.Message` | `"Invalid state for confirming two-factor authentication."` | `Assert.Equal("Invalid state for confirming two-factor authentication.", f1.Message)` |
| 16 | `f2.Success` | `false` | `Assert.False(f2.Success)` |
| 17 | `f2.Code` | `1103` | `Assert.Equal(1103, f2.Code)` |
| 18 | `f2.Message` | `"Invalid two-factor authentication code."` | `Assert.Equal("Invalid two-factor authentication code.", f2.Message)` |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（分岐対象なし） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 公開ファクトリの生成処理を測定する。DtoBase のプロパティ単位除外を変更しない。 |

事前測定は 2026/12/31 23:25:50～23:25:57 の提供済み統合 HTML に基づく。実装後の提供カバレッジ結果画面で以下の実測値を確認した。

| 測定項目 | 実測値 | 達成判定 |
|---|---|---|
| 行カバレッジ | 10/10（100%、未実行0行） | 達成 |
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
| 回帰結果 | 全452/452件合格（ShareProject 61件、ServerProject 391件、うち DTOs 累計63件・第2回32件）、失敗・スキップ0件 |
| 行カバレッジ | 10/10（100%） |
| 分岐カバレッジ | 0/0（N/A、対象分岐なし） |
| 対応 UT コード | `ServerProject.Tests/DTOs/ConfirmEnableTwoFactorResultDtoTests.cs` |
| 確認根拠 | ユーザー提供の Visual Studio テストエクスプローラー及びカバレッジ結果画面（クラス別集計） |
| 正式 Evidence | DTOs 全対象 UT 完了後に一括登録・内容確認予定 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

テストエクスプローラーで全452件合格（失敗0、スキップ0、全体所要3.1秒）、本クラスのテストグループ全4件合格を確認した。カバレッジ結果画面では本クラスの行 10/10、分岐 0/0 を確認した。個別 Assert の実測値、正式測定実行 ID、Evidence ZIP の内容、テスト実行と測定の同一性及び Git 登録は未確認であり、DTOs 全対象 UT 完了後の Evidence 確認及び正式実行コミット確認で管理する。

実際のテスト結果及び Evidence は単体テスト結果報告書、実測カバレッジはカバレッジ報告書に DTOs 全対象 UT 完了後に一括反映する。DTOs 第2回は実施上の分割単位であり、正式な段階的品質評価は DTOs ディレクトリ全体に対し方針書 9.1 に従い実施する。利用側 UT・結合テストによる代替検証は継続管理する。