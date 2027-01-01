# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（DtoBase） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | DtoBase |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/31 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 44a08a3cad000f48c7ada15b844ac64d84f46bb3 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/31 | 初版作成（DTOs 第1回、テスト設計案） |
| Ver.1.0 | 2027/01/01 | 仕様書レビュー了承、UT 実装及び 6/6 件合格、行 13/13・分岐 0/0（N/A）の画面確認によりクラス単位で確定。Evidence・両報告書は DTOs 全対象完了後に一括反映。 |

## 1. 目的

DTO 共通基底クラスの初期状態及び成功・失敗状態の設定と上書き動作を確認する。

本書は単体テスト方針書 Ver.0.5 に従って作成する。失敗結果 DTO の生成自体は正常系として扱い、業務上の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.DTOs.DtoBase` | `DtoBase()` | 新規インスタンスの初期状態 | UT-SV-DTOBASE-001 |
| 2 | `ServerProject.DTOs.DtoBase` | `MarkSuccess()` | 既定引数による成功設定 | UT-SV-DTOBASE-002 |
| 3 | `ServerProject.DTOs.DtoBase` | `MarkSuccess(int, string?)` | メッセージ付き成功設定 | UT-SV-DTOBASE-003 |
| 4 | `ServerProject.DTOs.DtoBase` | `MarkFail(int, string)` | 指定エラーコード・メッセージの設定 | UT-SV-DTOBASE-004 |
| 5 | `ServerProject.DTOs.DtoBase` | `MarkFail(int, string) → MarkSuccess()` | 失敗から成功への状態上書き | UT-SV-DTOBASE-005 |
| 6 | `ServerProject.DTOs.DtoBase` | `MarkSuccess(int, string?) → MarkFail(int, string)` | 成功から失敗への状態上書き | UT-SV-DTOBASE-006 |

対象ソース：`ServerProject/DTOs/DtoBase.cs`。設計基準コミット上の現行実装、クラスの責務及び方針書 8.3.3 を仕様根拠とする。

テスト専用の private sealed class TestDto : DtoBase を用い、`SetSuccess()` → `MarkSuccess()`、`SetSuccess(int code, string? message)` → `MarkSuccess(code, message)`、`SetFailure(int code, string message)` → `MarkFail(code, message)` の単純委譲を行う。製品クラスのアクセス修飾子は変更しない。各委譲メソッドには独自処理を実装しない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | Success、Code、Message の自動実装アクセサ | DtoBase の既存のプロパティ単位除外を維持する。単純な読み書きに独自処理なし。 | 8.3.1、8.3.3 | MarkSuccess / MarkFail 実行後の公開 Getter により状態を確認する。 |
| 2 | 派生 DTO の個別ファクトリ | 個別クラスの責務として別途検証する。 | 8.3.3 | 各派生 DTO の個別仕様書でファクトリの結果を確認する。 |
| 3 | 業務処理の成否判定・エラーコード選択・実メッセージの決定 | DTO は結果を保持し生成する責務のみ。 | 2.1、6.3、8.3.3 | AuthService 等の利用側 UT にて確認する。 |
| 4 | API の JSON、HTTP ステータス及び実通信 | DTO 自体の責務ではない。 | 3、8.3.4 | Controller の UT 及び結合テストにて確認する。 |
| 5 | Enum の定義自体及び未定義値の検証 | 定義自体は独立 UT 対象外。DTO に独自バリデーションなし。 | 8.3.9 | 定義済みの業務コードの引渡しを本書で確認する。 |
| 6 | MarkSuccess の非0コード、MarkFail の0コード・null等 | 業務上の成否とコードの整合を保証する独自入力検証はない。非null引数への契約外入力は本件で仕様化しない。 | 7、8.3.3 | 業務上有効なコード・メッセージ選択を利用側 UT で確認する。契約変更が決まった場合は別途再設計する。 |

**仕様確認事項（DTO-BASE-01）：** `MarkSuccess` は非0の code も受け取れる現行実装だが、Code のコメント上は0が成功を表す。現時点で非0成功／0失敗を正当な業務契約とは定義せず、今回のテストは成功0・失敗非0に限定する。エラー判定の厳格化やメソッド変更は別途合意が必要。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | DTOs/DtoBaseTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.DTOs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 各ケースの第5章参照。固定文字列、定義済み AuthErrorCode を使用。 |
| 共通依存先・分離方法 | テスト専用派生クラスを使用する。外部依存なし、モック不要。 |
| その他の実行条件 | DB・HTTP・時計・カルチャ・テスト実行順序に依存しない。 |

各ケースは独立した [Fact] として実装済みである。正式実行及びバージョン管理は方針書 6.5 に従い、UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-DTOBASE-001 | DtoBase | `DtoBase()` | 正常系（初期状態） | 新規インスタンスの初期状態 | Constructor_NewInstance_HasDefaultState |
| UT-SV-DTOBASE-002 | DtoBase | `MarkSuccess()` | 正常系（既定引数） | 既定引数による成功設定 | MarkSuccess_DefaultArguments_SetsSuccessState |
| UT-SV-DTOBASE-003 | DtoBase | `MarkSuccess(int, string?)` | 正常系（明示引数） | メッセージ付き成功設定 | MarkSuccess_ExplicitMessage_SetsSuccessState |
| UT-SV-DTOBASE-004 | DtoBase | `MarkFail(int, string)` | 正常系（失敗結果生成） | 指定エラーコード・メッセージの設定 | MarkFail_ValidError_SetsFailureState |
| UT-SV-DTOBASE-005 | DtoBase | `MarkFail(int, string) → MarkSuccess()` | 状態遷移 | 失敗から成功への状態上書き | MarkSuccess_AfterFailure_OverwritesPreviousState |
| UT-SV-DTOBASE-006 | DtoBase | `MarkSuccess(int, string?) → MarkFail(int, string)` | 状態遷移 | 成功から失敗への状態上書き | MarkFail_AfterSuccess_OverwritesPreviousState |

合計：6件（実施済み、6件合格、失敗・スキップ0件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、DTOBASE を DtoBase のモジュール略称とする。
- テストケース ID と個別 [Fact] を1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DTOBASE-001：新規インスタンスの初期状態

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.DtoBase` |
| テスト対象メソッド | `DtoBase()` |
| テスト観点 | 正常系（初期状態） |
| 検証目的・仕様根拠 | 基底クラス生成直後の未設定状態を確認する。Success=false と Code=0 の組合せは未設定状態であり、業務上の失敗結果ではない。 |
| 対応テストコード | `DTOs/DtoBaseTests.cs` / `DtoBaseTests` / `Constructor_NewInstance_HasDefaultState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | なし（テスト専用派生クラスを生成する）。 |
| 入力値 | 引数なし |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = new TestDto();
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 2 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 3 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-DTOBASE-002：既定引数による成功設定

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.DtoBase` |
| テスト対象メソッド | `MarkSuccess()` |
| テスト観点 | 正常系（既定引数） |
| 検証目的・仕様根拠 | 既定引数（code=0、message=null）を使用した成功状態の設定を確認する。 |
| 対応テストコード | `DTOs/DtoBaseTests.cs` / `DtoBaseTests` / `MarkSuccess_DefaultArguments_SetsSuccessState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 新規 TestDto。 |
| 入力値 | 引数なし（製品の MarkSuccess() を直接呼び出す委譲メソッド）。 |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = new TestDto();
dto.SetSuccess();
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 2 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 3 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-DTOBASE-003：メッセージ付き成功設定

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.DtoBase` |
| テスト対象メソッド | `MarkSuccess(int, string?)` |
| テスト観点 | 正常系（明示引数） |
| 検証目的・仕様根拠 | 正常結果コード 0 と指定メッセージを保持する。 |
| 対応テストコード | `DTOs/DtoBaseTests.cs` / `DtoBaseTests` / `MarkSuccess_ExplicitMessage_SetsSuccessState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 新規 TestDto。 |
| 入力値 | code = 0、message = "Accepted." |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = new TestDto();
dto.SetSuccess(0, "Accepted.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 2 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 3 | `dto.Message` | `"Accepted."` | `Assert.Equal("Accepted.", dto.Message)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-DTOBASE-004：指定エラーコード・メッセージの設定

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.DtoBase` |
| テスト対象メソッド | `MarkFail(int, string)` |
| テスト観点 | 正常系（失敗結果生成） |
| 検証目的・仕様根拠 | 指定された非0の業務エラーコードとメッセージを変更せず保持する。 |
| 対応テストコード | `DTOs/DtoBaseTests.cs` / `DtoBaseTests` / `MarkFail_ValidError_SetsFailureState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 新規 TestDto。 |
| 入力値 | code = (int)AuthErrorCode.LogoutUserNotFound（1201）、message = "User not found." |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = new TestDto();
dto.SetFailure((int)AuthErrorCode.LogoutUserNotFound, "User not found.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 2 | `dto.Code` | `1201` | `Assert.Equal(1201, dto.Code)` |
| 3 | `dto.Message` | `"User not found."` | `Assert.Equal("User not found.", dto.Message)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.5 UT-SV-DTOBASE-005：失敗から成功への状態上書き

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.DtoBase` |
| テスト対象メソッド | `MarkFail(int, string) → MarkSuccess()` |
| テスト観点 | 状態遷移 |
| 検証目的・仕様根拠 | 既存の失敗コード及びメッセージが既定の成功状態に上書きされる。 |
| 対応テストコード | `DTOs/DtoBaseTests.cs` / `DtoBaseTests` / `MarkSuccess_AfterFailure_OverwritesPreviousState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | TestDto に失敗状態を設定する。 |
| 入力値 | 初期: code=1201、message="User not found."。再設定: 引数なし。 |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = new TestDto();
dto.SetFailure((int)AuthErrorCode.LogoutUserNotFound, "User not found.");
// Arrange 時点の失敗状態を確認してから Act
Assert.False(dto.Success);
Assert.Equal(1201, dto.Code);
Assert.Equal("User not found.", dto.Message);
dto.SetSuccess();
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto.Success` | `true` | `Assert.True(dto.Success)` |
| 2 | `dto.Code` | `0` | `Assert.Equal(0, dto.Code)` |
| 3 | `dto.Message` | `null` | `Assert.Null(dto.Message)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.6 UT-SV-DTOBASE-006：成功から失敗への状態上書き

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.DTOs.DtoBase` |
| テスト対象メソッド | `MarkSuccess(int, string?) → MarkFail(int, string)` |
| テスト観点 | 状態遷移 |
| 検証目的・仕様根拠 | 既存の成功フラグ、コード及びメッセージが失敗状態で上書きされる。 |
| 対応テストコード | `DTOs/DtoBaseTests.cs` / `DtoBaseTests` / `MarkFail_AfterSuccess_OverwritesPreviousState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | TestDto に成功状態（0、"Accepted."）を設定する。 |
| 入力値 | 再設定: code=(int)AuthErrorCode.UnableToOperateDb（1999）、message="Database error."。 |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

```csharp
var dto = new TestDto();
dto.SetSuccess(0, "Accepted.");
// Arrange 時点の成功状態を確認してから Act
Assert.True(dto.Success);
Assert.Equal(0, dto.Code);
Assert.Equal("Accepted.", dto.Message);
dto.SetFailure((int)AuthErrorCode.UnableToOperateDb, "Database error.");
```

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | `dto.Success` | `false` | `Assert.False(dto.Success)` |
| 2 | `dto.Code` | `1999` | `Assert.Equal(1999, dto.Code)` |
| 3 | `dto.Message` | `"Database error."` | `Assert.Equal("Database error.", dto.Message)` |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（分岐対象なし） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 既存の自動実装プロパティの個別除外を維持し、コンストラクタ、MarkSuccess、MarkFail の処理を測定する。 |

事前測定は 2026/12/31 23:25:50～23:25:57 の提供済み統合 HTML に基づく。実装後の提供カバレッジ結果画面で以下の実測値を確認した。

| 測定項目 | 実測値 | 達成判定 |
|---|---|---|
| 行カバレッジ | 13/13（100%、未実行0行） | 達成 |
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
| 回帰結果 | 全420/420件合格（ShareProject 61件、ServerProject 359件、うち DTOs 第1回 31件）、失敗・スキップ0件 |
| 行カバレッジ | 13/13（100%） |
| 分岐カバレッジ | 0/0（N/A、対象分岐なし） |
| 対応 UT コード | `ServerProject.Tests/DTOs/DtoBaseTests.cs` |
| 確認根拠 | ユーザー提供の Visual Studio テストエクスプローラー及びカバレッジ結果画面（クラス別集計） |
| 正式 Evidence | DTOs 全対象 UT 完了後に一括登録・内容確認予定 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

テストエクスプローラーで全420件合格（失敗0、スキップ0、全体所要2.9秒）、本クラスのテストグループ全6件合格を確認した。カバレッジ結果画面では本クラスの行 13/13、分岐 0/0 を確認した。個別 Assert の実測値、正式測定実行 ID、Evidence ZIP の内容、テスト実行と測定の同一性及び Git 登録は未確認であり、DTOs 全対象 UT 完了後の Evidence 確認及び正式実行コミット確認で管理する。

実際のテスト結果及び Evidence は単体テスト結果報告書、実測カバレッジはカバレッジ報告書に DTOs 全対象 UT 完了後に一括反映する。DTOs 第1回は実施上の分割単位であり、正式な段階的品質評価は DTOs ディレクトリ全体に対し方針書 9.1 に従い実施する。利用側 UT・結合テストによる代替検証は継続管理する。