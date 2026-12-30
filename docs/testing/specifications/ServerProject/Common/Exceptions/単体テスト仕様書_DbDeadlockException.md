# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（DbDeadlockException） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | DbDeadlockException |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/30 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.4 |
| 設計基準コミット | fda61532ce9d2eae7452dfd2cc3a54da9068dce0 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/30 | 初版作成 |
| Ver.0.2 | 2026/12/30 | 属性削除案を取り下げ、既存の個別除外設定及び初期値検証方針に復帰 |
| Ver.1.0 | 2026/12/30 | テスト設計レビュー了承、テストコードとの対応及び実施結果確認により確定 |

## 1. 目的

デッドロック例外が基底例外の契約を維持し、指定したメッセージ及び内部例外を保持することを確認する。

本書は「単体テスト方針書」に従って作成する。例外の生成は正常系として扱い、業務処理の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（必要に応じて完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.Common.DbDeadlockException` | `DbDeadlockException(string message, Exception innerException)` | デッドロック例外の生成 | UT-SV-DEADLOCKEX-001 |

対象ソース：`ServerProject/Common/Exceptions/DbDeadlockException.cs`。

設計基準コミット上の対象ソースを仕様根拠とする。2026/12/30 提供のローカルソース画面において、基底クラス UnableToOperateDBException の Result / ErrorCode の ExcludeFromCodeCoverage 属性が復元され、設計基準コミットと同じ設定であることを確認した。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | .NET 標準 Exception の内部処理 | 本プロジェクト独自の処理ではない。 | 8.3.5 | 公開プロパティによる引渡し結果を本書で確認する。 |
| 2 | 例外の発生条件、捕捉・変換、ログ及びトランザクション制御 | 例外を使用する側の責務である。 | 6.3、8.3.5 | 該当 Controller / Service / Repository 等の異常系 UT にて確認する。 |
| 3 | null メッセージ、空文字等の個別入力検証 | 独自の入力検証ロジック及び当該入力を保証する明示的な契約がない。 | 7、8.3.5 | 必要な業務上の入力制約は利用側の UT で確認する。 |
| 4 | 基底クラスの Setter の独立検証 | 基底クラス自身の責務である。 | 8.3.5 | UnableToOperateDBException の仕様書に従い、既存の個別除外を維持する。 |

本クラスに独自の条件分岐及び入力チェックはないため、独立した異常系・境界値テストは設定しない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Exceptions/DbDeadlockExceptionTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.Common.Exceptions |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及びソースコード上の個別除外設定 |
| 共通テストデータ | 各ケースの第5章参照。ケースごとに新規インスタンスを生成する。 |
| 共通依存先・分離方法 | 実インスタンスを使用。外部依存なし、モック不要。 |
| その他の実行条件 | DB 接続、時刻、カルチャ及び実行順序に依存しない。 |

各ケースを独立した [Fact] として実装する。正式実行及びバージョン管理は方針書 6.5 に従い、UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-DEADLOCKEX-001 | DbDeadlockException | コンストラクタ | 正常系（例外オブジェクト生成） | デッドロック例外の生成 | Constructor_WithInnerException_PreservesBaseExceptionContract |

合計：1件（正常系1件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、テストケース ID はプロジェクト内で一意とする。
- SV は ServerProject、DEADLOCKEX は DbDeadlockException を表す。
- テストケース ID と [Fact] のテストメソッドを1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DEADLOCKEX-001：デッドロック例外の生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.DbDeadlockException` |
| テスト対象メソッド | `DbDeadlockException(string message, Exception innerException)` |
| テスト観点 | 正常系（例外オブジェクト生成） |
| 検証目的・仕様根拠 | UnableToOperateDBException の派生型として扱え、基底クラスへ引数を渡し、基底クラスの初期状態を維持することを確認する。 |
| 対応テストコード | `Common/Exceptions/DbDeadlockExceptionTests.cs` / `DbDeadlockExceptionTests` / `Constructor_WithInnerException_PreservesBaseExceptionContract` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var innerException = new InvalidOperationException("Simulated database deadlock.");` |
| 入力値 | `message = "Database deadlock."`、`innerException = 上記インスタンス` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`var exception = new DbDeadlockException("Database deadlock.", innerException);` を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 基底型との互換性 | UnableToOperateDBException として扱えること | `Assert.IsAssignableFrom<UnableToOperateDBException>(exception)` |
| 2 | メッセージ | `"Database deadlock."` | `Assert.Equal("Database deadlock.", exception.Message)` |
| 3 | 内部例外 | 入力した innerException と同一インスタンス | `Assert.Same(innerException, exception.InnerException)` |
| 4 | Result 初期値 | false | `Assert.False(exception.Result)` |
| 5 | ErrorCode 初期値 | -1 | `Assert.Equal(-1, exception.ErrorCode)` |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（ソース上の独自条件分岐なし。実測で確認する。） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | コンストラクタを測定対象とし、追加除外は行わない。 基底クラスの初期値を検証し、基底クラスの測定値はそのクラスの仕様書と重複集計しない。 |

測定対象行数、分岐数及び達成判定は実測によって確認する。目標未達箇所、個別除外の理由及び代替検証方法はカバレッジ報告書に記録する。カバレッジ値のみを目的とした製品コード変更や合理的理由のない除外は行わない。

## 7. 仕様書レビュー及び確定条件

- [x] 対象クラス及びメソッドの範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 必要な正常系・異常系・境界値及び分岐等が検討されている。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複していない。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 設計基準コミット及び仕様根拠が明確である。
- [x] 単体テスト方針書との整合性が確認されている。

2026/12/30 にテスト設計レビューを了承し、テストケース ID、対応テストコード及びテスト実施結果との対応を確認した。本クラスの 1件は全件合格し、Exceptions 全14件及び全121件の回帰テストは合格（失敗0件、スキップ0件）。統合 HTML にて本クラスの行カバレッジ 3/3（100%）、分岐 0/0（N/A）を確認した。エビデンス ID：EV-SV-EXC-001、測定実行 ID：20261230-201718-1f6bd963。テスト結果画像とカバレッジ測定が同一の実行であることは未確定であり、UT工程完了時に正式実行コミットを一括確認予定。

基底クラスの既存除外設定を維持し、派生型の生成及び初期値を確認する設計で確定する。

レビュー項目は未確認の場合は [ ]、確認済みの場合は [x] として管理する。仕様書確定後の変更は改訂履歴に反映し、必要なレビュー及び再テストを行う。

正式な単体テストの実行は方針書 6.5 に従う。実際のテスト結果、合否、エビデンス、不具合及び再テスト結果は単体テスト結果報告書に、実測カバレッジはカバレッジ報告書に記録する。モジュール単位の完了判定は方針書 9.1、工程全体の完了判定は 9.2 に従う。