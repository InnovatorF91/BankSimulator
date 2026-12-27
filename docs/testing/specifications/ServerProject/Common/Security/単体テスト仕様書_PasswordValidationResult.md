# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（PasswordValidationResult） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | PasswordValidationResult |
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

PasswordValidationResult のファクトリメソッドが、パスワード検証の成功及び失敗を表す結果を設計どおり生成することを確認する。

本書は「単体テスト方針書」に従って作成する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（必要に応じて完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.Common.PasswordValidationResult` | `Success()` | 成功結果の生成及びメッセージの初期値 | UT-SV-PVR-001 |
| 2 | 同上 | `Fail(string message)` | 失敗結果の生成及び指定メッセージの引き渡し | UT-SV-PVR-002 |
| 3 | 同上 | `PasswordValidationResult(bool isValid, string message)`（private） | 生成時の各プロパティへの代入（公開ファクトリメソッド経由） | UT-SV-PVR-001～002 |

対象ソース：`ServerProject/Common/Security/PasswordValidationResult.cs`。仕様根拠は設計基準コミットの各メソッド及びプロパティの XML コメントとする。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | `IsValid` / `Message` の自動実装 Getter | 独自ロジックがなく、既存の ExcludeFromCodeCoverage により個別除外されている。 | 8.3.1、8.3.3 | 各ファクトリメソッドの戻り値として両プロパティを検証する。 |
| 2 | private コンストラクタの直接呼出し | 公開 API に含まれない。 | 6.3、8.3.3 | Success / Fail を通じて間接検証する（処理自体は測定対象）。 |
| 3 | パスワードの妥当性判定 | 本クラスの責務外。 | 2.1、6.3 | PasswordValidator の単体テストで検証する。 |

`Fail` に対する null、空文字及び空白のみのメッセージについては、エラーメッセージを受け取るというコメント上の契約に対する許容・拒否の仕様が未定義であるため、正式ケースへの追加要否はレビュー時に確認する。現行実装にはメッセージの入力チェックがない。未確定の動作を期待仕様として固定しない。

本工程では上記の未定義入力に関する追加テストは
実施せず、仕様確定後に必要に応じて検証する。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Security/PasswordValidationResultTests.cs |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 該当なし |
| 共通依存先・分離方法 | 該当なし（モック不要） |
| その他の実行条件 | 該当なし |

各テストケースは独立して実行できるものとし、実行順序に依存しない。ケース固有の設定は第5章に記載する。

正式な単体テストの実行及び実行バージョンの管理については、単体テスト方針書 6.5 に従う。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-PVR-001 | PasswordValidationResult | Success | 正常系 | IsValid が true、Message が空文字となること。 | Success_NoArguments_ReturnsValidResult |
| UT-SV-PVR-002 | PasswordValidationResult | Fail | 異常系結果生成（メソッド呼出し自体は正常系） | IsValid が false、Message が入力値と一致すること。 | Fail_WithMessage_ReturnsInvalidResult |

合計：2件（成功結果生成1件、失敗結果生成1件）。

### 4.1 テストケースの管理方法

- テストケース ID は、単体テスト方針書 10.4 に従って付与し、プロジェクト内で一意となるように管理する。
- テストケース ID は、原則として `UT-＜プロジェクト略称＞-＜モジュール略称＞-＜連番＞` の形式とする。
- SP は ShareProject、SV は ServerProject を表す。モジュール略称は重複しないように管理し、連番は原則として3桁とする。
- テスト観点は方針書 第7章に従い、正常系、異常系、境界値、分岐処理、状態遷移、依存先呼び出し、トランザクション制御、ログ出力等から必要なものを選択する。複数の観点を指定してもよい。
- `[Theory]` によるデータ駆動テストでは、各テストケース ID と入力データ及びテストコードとの対応を明確にする。複数の ID が同一テストメソッドに対応してもよい。
- テストケース ID は、単体テスト結果報告書、不具合管理及び再テスト管理において共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-PVR-001：成功結果の生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidationResult` |
| テスト対象メソッド | `Success()` |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | パスワード検証成功時、IsValid は true、Message は空文字とする。 |
| 対応テストコード | `Common/Security/PasswordValidationResultTests.cs` / `PasswordValidationResultTests` / `Success_NoArguments_ReturnsValidResult` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的ファクトリメソッド） |
| 入力値 | 該当なし（引数なし） |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`PasswordValidationResult.Success()` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `true` | `Assert.True(result.IsValid)` |
| 3 | Message | `string.Empty` | `Assert.Equal(string.Empty, result.Message)` |

### 5.2 UT-SV-PVR-002：失敗結果の生成及びエラーメッセージの引き渡し

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.PasswordValidationResult` |
| テスト対象メソッド | `Fail(string message)` |
| テスト観点 | 異常系結果生成（メソッド呼出し自体は正常系） |
| 検証目的・仕様根拠 | パスワード検証失敗時、IsValid は false、Message は指定されたエラーメッセージとする。 |
| 対応テストコード | `Common/Security/PasswordValidationResultTests.cs` / `PasswordValidationResultTests` / `Fail_WithMessage_ReturnsInvalidResult` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的ファクトリメソッド） |
| 入力値 | `message`（string）：`"Password must contain at least one digit."` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`PasswordValidationResult.Fail(message)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではないこと | `Assert.NotNull(result)` |
| 2 | IsValid | `false` | `Assert.False(result.IsValid)` |
| 3 | Message | 入力値 `message` と完全一致 | `Assert.Equal(message, result.Message)` |

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 対象分岐なしの場合は該当なし（実測にて確認） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | Success / Fail 及び private コンストラクタを測定対象とする。自動実装 Getter の既存除外設定は維持する。ソース上の条件分岐はない。 |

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

