# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（TransactionRepository） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | Repositories / TransactionRepository |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/02 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | be2536a779da3555e4c15d5e900069147bd5c81e（TR-01 改修前の基準。下記のローカル改修を含む） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/02 | 初版作成（TR-01 改修反映、Moq + ADO.NET Fake によるテスト設計） |
| Ver.1.0 | 2027/01/02 | テスト設計レビュー了承、全44件及び全617件回帰合格、行82/82・分岐2/2、Moq + ADO.NET Fake の Reader/Scalar 経路、TR-01 利用側18件及び Evidence 確認により確定（UT コード警告2件の対応方針は仕様・期待値に影響なし） |

## 1. 目的

`TransactionRepository` のデータアクセス処理について、SQL ファイルの選択、Dapper への引数及びトランザクションの受け渡し、戻り値、例外伝播、ログ出力並びにログ出力失敗時の業務処理への影響防止が設計どおりであることを確認する。

本書は「単体テスト方針書 Ver.0.5」に従って作成する。

### 1.1 製品コード改修の取扱い

| 管理 ID | 対象・方針 |
|---|---|
| TR-01 | 全6メソッドの開始・終了ログ（計12箇所）を `RepositoryBase.TryWriteLog(Action)` で保護する。ログ例外により DB 処理の実行、戻り値又は元の例外が変更されないことを確認する。 |
| TR-02 | `GetAmountDeltaByTransactionId` の現行仕様を維持する。取得対象の取引 ID が存在することは呼出元の前提であり、スカラー結果なしを検出するための製品コード改修は行わない。結果なしの場合は現行の Dapper の既定値 0m が返ることを確認する。 |
| TR-03 | `transacionId` から `transactionId` への名称修正済み。修正後の名前で引数の受け渡しを検証する。 |

設計対象は上記基準コミットに対する TR-01 のローカル改修版
（TransactionRepository.cs の SHA-256: `386e89d70ed26008f697f55e55341c9391e59ae37f8925f17e957364b3c4a348`）とする。
当該改修はローカルでビルド成功の報告を受けている。正式実行コミットは UT 工程完了時に一括確認予定とする。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

対象ソース：`ServerProject/Repositories/TransactionRepository.cs`

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | TransactionRepository | TransactionRepository(IDataAccess, ILogger&lt;TransactionRepository&gt;) | 依存先の使用（公開メソッドを介した間接確認） | UT-SV-TXREPO-001 ～ UT-SV-TXREPO-044 |
| 2 | TransactionRepository | GetTransactionById(long transactionId) | 単一レコード、0件、複数件、例外、ログ | UT-SV-TXREPO-001 ～ UT-SV-TXREPO-007 |
| 3 | TransactionRepository | InsertTransaction(TransactionEntity transaction) | 登録ID、正負・0・結果なし、例外、ログ | UT-SV-TXREPO-008 ～ UT-SV-TXREPO-015 |
| 4 | TransactionRepository | GetAmountDeltaByTransactionId(long transactionId) | 金額変化、正負・0・結果なし、例外、ログ | UT-SV-TXREPO-016 ～ UT-SV-TXREPO-023 |
| 5 | TransactionRepository | GetTransactionByIdAndAccountId(long transactionId, long accountId) | 単一レコード、0件、複数件、例外、ログ | UT-SV-TXREPO-024 ～ UT-SV-TXREPO-030 |
| 6 | TransactionRepository | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) | 検索条件、リスト、例外、ログ | UT-SV-TXREPO-031 ～ UT-SV-TXREPO-037 |
| 7 | TransactionRepository | GetTransactionsByGroupId(Guid groupId) | グループ検索、リスト、例外、ログ | UT-SV-TXREPO-038 ～ UT-SV-TXREPO-043 |
| 8 | TransactionRepository | DataAccess（継承プロパティ） | ITransactionRepository 経由での差し替え後の依存先使用 | UT-SV-TXREPO-044 |

完全修飾名：`ServerProject.Repositories.TransactionRepository`。コンストラクタ及び継承された依存先の設定は公開メソッド経由で確認する。基底クラスの独自ロジックは既存仕様書（RepositoryBase Ver.1.1）で検証済みである。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | PostgreSQL での実 SQL の構文・実行結果 | DB 環境、データ、Npgsql に依存する | 第3章、6.3 | 結合テスト：ID 検索、口座との一致、INSERT RETURNING、永続化、金額取得、NULL 検索条件、日時の下限（含む）・上限（含まない）、絞り込み、並び順及び同一時刻の ID 順 |
| 2 | PostgreSQL トランザクションの実動作、制約、排他制御 | 実 DB が必要。Repository は既存トランザクションを受け渡すだけである | 第3章、6.3 | 結合テストでコミット・ロールバック、整合性、制約及び必要な同時実行制御を確認。Service のトランザクション制御は Service UT で確認 |
| 3 | PostgreSQL の列名・型、実際の snake_case マッピング及び NULL 型推論 | PostgreSQL、Npgsql、起動設定への依存がある | 第3章、6.3 | 結合テストで実テーブルの全項目、型、NULL、日時を確認。`DefaultTypeMap.MatchNamesWithUnderscores` の起動設定は Program.cs の別途評価に引き継ぐ |
| 4 | Entity の単純保持、Dapper 等の外部ライブラリ自体の網羅、ITransactionRepository の宣言のみ | 既存の除外条件又は製品独自実行ロジックがない | 8.2、8.3.2 | Entity へのデータマッピング及び公開インターフェース経由の呼び出しは本 UT で確認 |
| 5 | 実際のログ出力先・ファイル・永続化 | ログプロバイダの動作に依存する | 第3章、6.3 | 必要な環境でログ出力先の実動作を確認。UT は ILogger への出力要求を検証 |

Fake によるテストは SQL の選択、コマンド、パラメータ、トランザクション、Dapper の戻り値及び製品コードの振る舞いを確認するものであり、SQL の実行結果や並び替えの正しさを保証するものではない。
上記の別途検証事項はカバレッジ報告書の既存代替検証管理表に反映し、既存項目を削除しない。TransactionRepository の個別カバレッジ除外は追加しない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠（xUnit v3、Moq、Coverlet、ReportGenerator） |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Repositories/TransactionRepositoryTests.cs |
| 共通テスト支援コード | Repositories/TestSupport/（既存5ファイル） |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及び既存の個別除外設定 |
| 共通テストデータ | 3.2 及び 3.3 に定義する |
| 共通依存先・分離方法 | 3.1 に定義する Moq + ADO.NET Fake。Dapper の拡張メソッドは実際に呼び出す |
| その他の実行条件 | 実 PostgreSQL 接続なし。テストケースごとに依存オブジェクトを新規生成し、実行順序・外部時刻に依存しない |

### 3.1 共通依存先及び分離方法

| 依存先 | 設定・使用方法 |
|---|---|
| IDataAccess | `RepositoryTestHelper.CreateDataAccessMock`（Strict）。DbConnection、DbTransaction、UseTransaction を設定。通常ケースは指定した接続1個を使用する |
| DbConnection / DbCommand / DbParameter / DbParameterCollection | 既存の `FakeDbConnection`、`FakeDbCommand`、`FakeDbParameter`、`FakeDbParameterCollection`。初期状態 Open |
| DbTransaction | あり：`RepositoryTestHelper.CreateTransactionMock(connection).Object`。なし：null |
| ILogger&lt;TransactionRepository&gt; | `RepositoryTestHelper.CreateLoggerMock&lt;TransactionRepository&gt;()`（Loose）。実ロガーは使用しない |
| SQL | 出力ディレクトリ `Sql/Transaction/{メソッド名}.sql` の実ファイルを使用。RepositoryTestHelper.ReadSql("Transaction", メソッド名) で期待 SQL を取得 |
| Reader 結果 | `EnqueueReader(DataTable)`。0行の場合も同一スキーマを使用 |
| Scalar 結果 | `EnqueueScalar(value)`。結果なしは null |
| DB 実行例外 | `EnqueueException(FakeDbOperation.Reader または Scalar, dbException)`。dbException はケースごとに生成する TimeoutException("Simulated DB failure.") |
| ログ例外 | ILogger.Log の対象 START 又は END の呼び出しだけで InvalidOperationException を発生させる。DB例外とは別インスタンス。その他のログ呼び出しは成功させる |

Dapper の静的拡張メソッドを Moq で直接置換することはしない。既存 Fake に対する Dapper の Reader/Scalar 経路は本 UT 44件の合格により確認した。既存 Fake のソースがビルドできることと、Dapper の実行経路が動作することは区別する。必要な Fake の改修は対象クラスのコード変更とは分離し、レビューする。

### 3.2 共通テストデータ（Reader）

F = 2026/12/01 00:00:00 UTC、U = 2026/12/04 00:00:00 UTC。
G1 = `11111111-2222-3333-4444-555555555555`（Guid）。
D1 = 2026/12/01 09:00:00 UTC、D2 = 2026/12/02 09:00:00 UTC、D3 = 2026/12/03 09:00:00 UTC。

| プロパティ（CLR 型） | T1 | T2 | T3 | T4 |
|---|---|---|---|---|
| TransactionId (long) | 1001L | 1002L | 1003L | 1004L |
| AccountId (long) | 2001L | 2001L | 2001L | 2002L |
| TransactionType (TransactionType) | Deposit | Deposit | Transfer | Transfer |
| AmountDelta (decimal) | 5000m | 2000m | -1500m | 1500m |
| RelatedAccount (long?) | null | null | 2002L | 2001L |
| CreateAt (DateTime) | D1 | D2 | D3 | D3 |
| Status (TransactionStatus) | Completed | Completed | Completed | Completed |
| GroupId (Guid?) | null | null | G1 | G1 |
| Note (string?) | "deposit" | null | "transfer out" | "transfer in" |
| Currency (string) | JPY | JPY | JPY | JPY |
| BalanceBefore (decimal) | 10000m | 15000m | 17000m | 5000m |
| BalanceAfter (decimal) | 15000m | 17000m | 15500m | 6500m |

DataTable の列名は CLR プロパティ名と同じとする。enum 列は enum の基底型（int）、nullable 列は非 nullable の基底型及び `DBNull.Value` を使用する。CreateAt 列は UTC の DateTime として設定する。Reader の列名を CLR 名に揃え、Dapper のグローバルマッピング設定をテストから変更しない。実 DB の snake_case マッピングは 2.2 の別途検証対象とする。行の全項目を個別に比較する。

### 3.3 共通テストデータ（登録入力及びパラメータ）

I1：T1 と同じプロパティ値、ただし TransactionId=0L。
I3：T3 と同じプロパティ値、ただし TransactionId=0L。

InsertTransaction.sql のパラメータは次の11項目とする。Dapper は SQL が参照しない TransactionId を送信しないことを確認する。enum は DB コマンド上で基底値、nullable の null は DBNull.Value として検証する。

| パラメータ | I1 | I3 |
|---|---|---|
| AccountId | 2001L | 2001L |
| TransactionType | Deposit の基底値 | Transfer の基底値 |
| AmountDelta | 5000m | -1500m |
| RelatedAccount | DBNull.Value | 2002L |
| CreateAt | D1 | D3 |
| Status | Completed の基底値 | Completed の基底値 |
| Note | "deposit" | "transfer out" |
| GroupId | DBNull.Value | G1 |
| Currency | JPY | JPY |
| BalanceBefore | 10000m | 17000m |
| BalanceAfter | 15000m | 15500m |

### 3.4 共通 Assert（全ケースに適用）

| ID | 確認項目 | 期待結果・確認方法 |
|---|---|---|
| A-01 | SQL | FakeDbExecution.CommandText と対象 SQL ファイルの内容が一致（Assert.Equal）。CommandType.Text |
| A-02 | パラメータ | 名称と値の全組が期待どおり。欠落・余分なパラメータなし。順序には依存しない。null と DBNull.Value、enum 基底値に留意する |
| A-03 | DB 実行・回数 | Reader 又は Scalar の指定操作を1回実行。Executions.Count=1、PendingCount=0、OpenCount=0、CloseCount=0 |
| A-04 | データアクセス及びトランザクション | 指定した IDataAccess の DbConnection と DbTransaction を各1回取得（VerifyGet）。コマンドの Transaction は指定オブジェクトと同一又は null（Assert.Same / Assert.Null）。Commit、Rollback、Dispose、他の IDataAccess 呼び出しなし（VerifyNoOtherCalls）。Repository でのトランザクション生成・確定・破棄を行わない |
| A-05 | 開始ログ | Debug の ILogger.Log を1回呼び出す。構造化ログの {OriginalFormat} = START {Operation}、Operation は実際の対象メソッド名 |
| A-06 | 終了ログ | Debug の ILogger.Log を1回呼び出す。{OriginalFormat} = END {Operation} {Outcome} ElapsedMilliseconds={ElapsedMilliseconds} ErrorCode={ErrorCode}、Operation は対象メソッド名、Outcome はケース指定値、ElapsedMilliseconds は long かつ 0 以上、ErrorCode=null |
| A-07 | 実行順序・ログ例外 | START 呼出時点で Fake の DB 実行履歴0件、END 呼出時点で1件。START → DB → END の順序。ILogger.Log の呼び出しは計2回で、再試行や追加ログなし。ログが例外を送出する場合も出力の試行を記録して同様に検証する |
| A-08 | 登録入力の非変更 | InsertTransaction の場合のみ、呼び出し前に保持した値と入力の全12プロパティが一致する。TransactionId を含め入力オブジェクトを変更しない |
| A-09 | 例外伝播 | DB例外ケースは Assert.ThrowsAsync&lt;TimeoutException&gt; 及び Assert.Same(dbException, actual)。複数行ケースでは Dapper による InvalidOperationException の伝播を確認し、メッセージ文言は固定しない |

ログ検証は拡張メソッドの直接 Mock ではなく ILogger.Log&lt;TState&gt; の構造化データ（Invocations 又は Callback）を使用する。ログ例外ケースは当該ログの呼び出し試行及び他方のログを確認し、実際のログ出力成功を要求しない。経過時間の厳密な値は検証しない。

各テストケースは独立して実行する。正式実行及びバージョン管理は方針書 6.5 に従う。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-TXREPO-001 | TransactionRepository | GetTransactionById | 正常系 | 1件取得 | GetTransactionById_SingleRow_ReturnsMappedEntity |
| UT-SV-TXREPO-002 | TransactionRepository | GetTransactionById | 正常系・境界値 | 0件取得 | GetTransactionById_NoRows_ReturnsNull |
| UT-SV-TXREPO-003 | TransactionRepository | GetTransactionById | 異常系 | 複数件取得 | GetTransactionById_MultipleRows_ThrowsInvalidOperationException |
| UT-SV-TXREPO-004 | TransactionRepository | GetTransactionById | 異常系 | DB実行例外 | GetTransactionById_DatabaseThrows_PropagatesOriginalException |
| UT-SV-TXREPO-005 | TransactionRepository | GetTransactionById | 異常系・ログ出力 | 開始ログ例外・DB成功（TR-01） | GetTransactionById_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-006 | TransactionRepository | GetTransactionById | 異常系・ログ出力 | 終了ログ例外・DB成功（TR-01） | GetTransactionById_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-007 | TransactionRepository | GetTransactionById | 異常系・ログ出力 | 終了ログ例外・DB失敗（TR-01） | GetTransactionById_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-TXREPO-008 | TransactionRepository | InsertTransaction | 正常系・分岐処理 | 正のID | InsertTransaction_PositiveId_ReturnsIdAndLogsCompleted |
| UT-SV-TXREPO-009 | TransactionRepository | InsertTransaction | 境界値・分岐処理 | ID=0 | InsertTransaction_ZeroId_ReturnsZeroAndLogsFailed |
| UT-SV-TXREPO-010 | TransactionRepository | InsertTransaction | 境界値・分岐処理 | 負のID | InsertTransaction_NegativeId_ReturnsNegativeIdAndLogsFailed |
| UT-SV-TXREPO-011 | TransactionRepository | InsertTransaction | 境界値・分岐処理 | スカラー結果なし | InsertTransaction_NoScalarResult_ReturnsZeroAndLogsFailed |
| UT-SV-TXREPO-012 | TransactionRepository | InsertTransaction | 異常系 | DB実行例外 | InsertTransaction_DatabaseThrows_PropagatesOriginalException |
| UT-SV-TXREPO-013 | TransactionRepository | InsertTransaction | 異常系・ログ出力 | 開始ログ例外・DB成功（TR-01） | InsertTransaction_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-014 | TransactionRepository | InsertTransaction | 異常系・ログ出力 | 終了ログ例外・DB成功（TR-01） | InsertTransaction_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-015 | TransactionRepository | InsertTransaction | 異常系・ログ出力 | 終了ログ例外・DB失敗（TR-01） | InsertTransaction_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-TXREPO-016 | TransactionRepository | GetAmountDeltaByTransactionId | 正常系 | 正の金額変化 | GetAmountDeltaByTransactionId_PositiveAmount_ReturnsAmount |
| UT-SV-TXREPO-017 | TransactionRepository | GetAmountDeltaByTransactionId | 正常系 | 負の金額変化 | GetAmountDeltaByTransactionId_NegativeAmount_ReturnsAmount |
| UT-SV-TXREPO-018 | TransactionRepository | GetAmountDeltaByTransactionId | 境界値 | 金額変化=0 | GetAmountDeltaByTransactionId_ZeroAmount_ReturnsZero |
| UT-SV-TXREPO-019 | TransactionRepository | GetAmountDeltaByTransactionId | 境界値 | スカラー結果なし（TR-02） | GetAmountDeltaByTransactionId_NoScalarResult_ReturnsZero |
| UT-SV-TXREPO-020 | TransactionRepository | GetAmountDeltaByTransactionId | 異常系 | DB実行例外 | GetAmountDeltaByTransactionId_DatabaseThrows_PropagatesOriginalException |
| UT-SV-TXREPO-021 | TransactionRepository | GetAmountDeltaByTransactionId | 異常系・ログ出力 | 開始ログ例外・DB成功（TR-01） | GetAmountDeltaByTransactionId_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-022 | TransactionRepository | GetAmountDeltaByTransactionId | 異常系・ログ出力 | 終了ログ例外・DB成功（TR-01） | GetAmountDeltaByTransactionId_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-023 | TransactionRepository | GetAmountDeltaByTransactionId | 異常系・ログ出力 | 終了ログ例外・DB失敗（TR-01） | GetAmountDeltaByTransactionId_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-TXREPO-024 | TransactionRepository | GetTransactionByIdAndAccountId | 正常系 | 1件取得 | GetTransactionByIdAndAccountId_SingleRow_ReturnsMappedEntity |
| UT-SV-TXREPO-025 | TransactionRepository | GetTransactionByIdAndAccountId | 正常系・境界値 | 0件取得 | GetTransactionByIdAndAccountId_NoRows_ReturnsNull |
| UT-SV-TXREPO-026 | TransactionRepository | GetTransactionByIdAndAccountId | 異常系 | 複数件取得 | GetTransactionByIdAndAccountId_MultipleRows_ThrowsInvalidOperationException |
| UT-SV-TXREPO-027 | TransactionRepository | GetTransactionByIdAndAccountId | 異常系 | DB実行例外 | GetTransactionByIdAndAccountId_DatabaseThrows_PropagatesOriginalException |
| UT-SV-TXREPO-028 | TransactionRepository | GetTransactionByIdAndAccountId | 異常系・ログ出力 | 開始ログ例外・DB成功（TR-01） | GetTransactionByIdAndAccountId_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-029 | TransactionRepository | GetTransactionByIdAndAccountId | 異常系・ログ出力 | 終了ログ例外・DB成功（TR-01） | GetTransactionByIdAndAccountId_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-030 | TransactionRepository | GetTransactionByIdAndAccountId | 異常系・ログ出力 | 終了ログ例外・DB失敗（TR-01） | GetTransactionByIdAndAccountId_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-TXREPO-031 | TransactionRepository | GetTransactionsByAccountId | 正常系・依存先呼び出し | 全検索条件あり・複数件取得 | GetTransactionsByAccountId_AllFilters_MultipleRows_ReturnsMappedList |
| UT-SV-TXREPO-032 | TransactionRepository | GetTransactionsByAccountId | 正常系・境界値 | 全任意条件なし・0件取得 | GetTransactionsByAccountId_NoFilters_NoRows_ReturnsEmptyList |
| UT-SV-TXREPO-033 | TransactionRepository | GetTransactionsByAccountId | 正常系・依存先呼び出し | 一部検索条件なし・1件取得 | GetTransactionsByAccountId_MixedFilters_SingleRow_ReturnsMappedList |
| UT-SV-TXREPO-034 | TransactionRepository | GetTransactionsByAccountId | 異常系 | DB実行例外 | GetTransactionsByAccountId_DatabaseThrows_PropagatesOriginalException |
| UT-SV-TXREPO-035 | TransactionRepository | GetTransactionsByAccountId | 異常系・ログ出力 | 開始ログ例外・DB成功（TR-01） | GetTransactionsByAccountId_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-036 | TransactionRepository | GetTransactionsByAccountId | 異常系・ログ出力 | 終了ログ例外・DB成功（TR-01） | GetTransactionsByAccountId_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-037 | TransactionRepository | GetTransactionsByAccountId | 異常系・ログ出力 | 終了ログ例外・DB失敗（TR-01） | GetTransactionsByAccountId_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-TXREPO-038 | TransactionRepository | GetTransactionsByGroupId | 正常系 | 複数件取得 | GetTransactionsByGroupId_MultipleRows_ReturnsMappedList |
| UT-SV-TXREPO-039 | TransactionRepository | GetTransactionsByGroupId | 正常系・境界値 | 0件取得 | GetTransactionsByGroupId_NoRows_ReturnsEmptyList |
| UT-SV-TXREPO-040 | TransactionRepository | GetTransactionsByGroupId | 異常系 | DB実行例外 | GetTransactionsByGroupId_DatabaseThrows_PropagatesOriginalException |
| UT-SV-TXREPO-041 | TransactionRepository | GetTransactionsByGroupId | 異常系・ログ出力 | 開始ログ例外・DB成功（TR-01） | GetTransactionsByGroupId_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-042 | TransactionRepository | GetTransactionsByGroupId | 異常系・ログ出力 | 終了ログ例外・DB成功（TR-01） | GetTransactionsByGroupId_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-TXREPO-043 | TransactionRepository | GetTransactionsByGroupId | 異常系・ログ出力 | 終了ログ例外・DB失敗（TR-01） | GetTransactionsByGroupId_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-TXREPO-044 | TransactionRepository | DataAccess（継承プロパティ） | 依存先呼び出し・状態遷移 | IDataAccess の差し替え | DataAccess_Reassigned_UsesNewConnectionAndTransaction |

**合計：44件（基本・依存先差替え26件、TR-01 ログ出力例外18件）**

### 4.1 テストケースの管理方法

- テストケース ID は単体テスト方針書 10.4 に従い、UT-SV-TXREPO-001 ～ 044 とする。
- SP は ShareProject、SV は ServerProject を表す。モジュール略称 TXREPO は TransactionRepository を表す。
- 原則として1 ID を1テストケース（1 Fact）として管理する。
- ID は単体テスト結果報告書、不具合管理及び再テスト管理で共通して使用する。

## 5. テストケース詳細

全ケースに第3章の共通条件を適用する。特記のない限り、対象クラスを指定の依存先で生成した後、テスト対象メソッドを await で実行する。

### 5.1 UT-SV-TXREPO-001：1件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionById(long transactionId) |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | GetTransactionById(long transactionId) の 1件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionById_SingleRow_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T1) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | T1 と全12プロパティが一致する非 null の TransactionEntity | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionById.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionById。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.2 UT-SV-TXREPO-002：0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionById(long transactionId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | GetTransactionById(long transactionId) の 0件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionById_NoRows_ReturnsNull |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null | Assert.Null |
| 2 | SQL 及びパラメータ | GetTransactionById.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionById。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.3 UT-SV-TXREPO-003：複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionById(long transactionId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | GetTransactionById(long transactionId) の 複数件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionById_MultipleRows_ThrowsInvalidOperationException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T1, T1) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionById を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | InvalidOperationException が伝播する | A-09（Assert.ThrowsAsync） |
| 2 | SQL 及びパラメータ | GetTransactionById.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionById。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.4 UT-SV-TXREPO-004：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionById(long transactionId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | GetTransactionById(long transactionId) の DB実行例外 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionById_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionById を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | GetTransactionById.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionById。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.5 UT-SV-TXREPO-005：開始ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionById(long transactionId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：開始ログ例外が DB 実行やその後の終了ログを妨げない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionById_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T1) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | T1 と全12プロパティが一致する非 null の TransactionEntity | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionById.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START は例外送出、他方は成功）。Operation=GetTransactionById。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.6 UT-SV-TXREPO-006：終了ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionById(long transactionId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により正常な戻り値が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionById_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T1) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | T1 と全12プロパティが一致する非 null の TransactionEntity | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionById.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=GetTransactionById。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.7 UT-SV-TXREPO-007：終了ログ例外・DB失敗（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionById(long transactionId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により元の DB 例外が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionById_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionById を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | GetTransactionById.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=GetTransactionById。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.8 UT-SV-TXREPO-008：正のID

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | InsertTransaction(TransactionEntity transaction) |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | InsertTransaction(TransactionEntity transaction) の 正のID 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / InsertTransaction_PositiveId_ReturnsIdAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transaction=I3 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(1003L) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.InsertTransaction を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 1003L | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertTransaction.sql の内容と一致。I3 の11項目（3.3参照）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=InsertTransaction。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | 入力 Entity は TransactionId=0L のまま、他の全プロパティも変更なし | A-08 |

### 5.9 UT-SV-TXREPO-009：ID=0

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | InsertTransaction(TransactionEntity transaction) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | InsertTransaction(TransactionEntity transaction) の ID=0 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / InsertTransaction_ZeroId_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transaction=I1 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Scalar | EnqueueScalar(0L) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.InsertTransaction を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 0L | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertTransaction.sql の内容と一致。I1 の11項目（3.3参照）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=InsertTransaction。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | 入力 Entity は TransactionId=0L のまま、他の全プロパティも変更なし | A-08 |

### 5.10 UT-SV-TXREPO-010：負のID

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | InsertTransaction(TransactionEntity transaction) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | InsertTransaction(TransactionEntity transaction) の 負のID 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / InsertTransaction_NegativeId_ReturnsNegativeIdAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transaction=I3 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(-1L) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.InsertTransaction を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | -1L | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertTransaction.sql の内容と一致。I3 の11項目（3.3参照）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=InsertTransaction。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | 入力 Entity は TransactionId=0L のまま、他の全プロパティも変更なし | A-08 |

### 5.11 UT-SV-TXREPO-011：スカラー結果なし

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | InsertTransaction(TransactionEntity transaction) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | InsertTransaction(TransactionEntity transaction) の スカラー結果なし 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / InsertTransaction_NoScalarResult_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transaction=I1 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Scalar | EnqueueScalar(null) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.InsertTransaction を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 0L | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertTransaction.sql の内容と一致。I1 の11項目（3.3参照）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=InsertTransaction。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | 入力 Entity は TransactionId=0L のまま、他の全プロパティも変更なし | A-08 |

### 5.12 UT-SV-TXREPO-012：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | InsertTransaction(TransactionEntity transaction) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | InsertTransaction(TransactionEntity transaction) の DB実行例外 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / InsertTransaction_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transaction=I3 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueException(FakeDbOperation.Scalar, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.InsertTransaction を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | InsertTransaction.sql の内容と一致。I3 の11項目（3.3参照）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=InsertTransaction。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | 入力 Entity は TransactionId=0L のまま、他の全プロパティも変更なし | A-08 |

### 5.13 UT-SV-TXREPO-013：開始ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | InsertTransaction(TransactionEntity transaction) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：開始ログ例外が DB 実行やその後の終了ログを妨げない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / InsertTransaction_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transaction=I3 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(1003L) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.InsertTransaction を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 1003L | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertTransaction.sql の内容と一致。I3 の11項目（3.3参照）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START は例外送出、他方は成功）。Operation=InsertTransaction。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | 入力 Entity は TransactionId=0L のまま、他の全プロパティも変更なし | A-08 |

### 5.14 UT-SV-TXREPO-014：終了ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | InsertTransaction(TransactionEntity transaction) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により正常な戻り値が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / InsertTransaction_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transaction=I3 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Scalar | EnqueueScalar(1003L) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.InsertTransaction を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 1003L | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertTransaction.sql の内容と一致。I3 の11項目（3.3参照）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=InsertTransaction。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | 入力 Entity は TransactionId=0L のまま、他の全プロパティも変更なし | A-08 |

### 5.15 UT-SV-TXREPO-015：終了ログ例外・DB失敗（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | InsertTransaction(TransactionEntity transaction) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により元の DB 例外が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / InsertTransaction_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transaction=I3 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueException(FakeDbOperation.Scalar, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.InsertTransaction を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | InsertTransaction.sql の内容と一致。I3 の11項目（3.3参照）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=InsertTransaction。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | 入力 Entity は TransactionId=0L のまま、他の全プロパティも変更なし | A-08 |

### 5.16 UT-SV-TXREPO-016：正の金額変化

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetAmountDeltaByTransactionId(long transactionId) |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | GetAmountDeltaByTransactionId(long transactionId) の 正の金額変化 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetAmountDeltaByTransactionId_PositiveAmount_ReturnsAmount |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(5000.25m) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetAmountDeltaByTransactionId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 5000.25m | Assert.Equal |
| 2 | SQL 及びパラメータ | GetAmountDeltaByTransactionId.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetAmountDeltaByTransactionId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.17 UT-SV-TXREPO-017：負の金額変化

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetAmountDeltaByTransactionId(long transactionId) |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | GetAmountDeltaByTransactionId(long transactionId) の 負の金額変化 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetAmountDeltaByTransactionId_NegativeAmount_ReturnsAmount |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Scalar | EnqueueScalar(-2000.50m) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetAmountDeltaByTransactionId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | -2000.50m | Assert.Equal |
| 2 | SQL 及びパラメータ | GetAmountDeltaByTransactionId.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetAmountDeltaByTransactionId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.18 UT-SV-TXREPO-018：金額変化=0

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetAmountDeltaByTransactionId(long transactionId) |
| テスト観点 | 境界値 |
| 検証目的・仕様根拠 | GetAmountDeltaByTransactionId(long transactionId) の 金額変化=0 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetAmountDeltaByTransactionId_ZeroAmount_ReturnsZero |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(0m) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetAmountDeltaByTransactionId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 0m | Assert.Equal |
| 2 | SQL 及びパラメータ | GetAmountDeltaByTransactionId.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetAmountDeltaByTransactionId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.19 UT-SV-TXREPO-019：スカラー結果なし（TR-02）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetAmountDeltaByTransactionId(long transactionId) |
| テスト観点 | 境界値 |
| 検証目的・仕様根拠 | GetAmountDeltaByTransactionId(long transactionId) の スカラー結果なし（TR-02） 時の現行動作を確認する。TR-02 により現行の既定値 0m を維持する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetAmountDeltaByTransactionId_NoScalarResult_ReturnsZero |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Scalar | EnqueueScalar(null) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetAmountDeltaByTransactionId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 0m（現行仕様） | Assert.Equal |
| 2 | SQL 及びパラメータ | GetAmountDeltaByTransactionId.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetAmountDeltaByTransactionId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.20 UT-SV-TXREPO-020：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetAmountDeltaByTransactionId(long transactionId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | GetAmountDeltaByTransactionId(long transactionId) の DB実行例外 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetAmountDeltaByTransactionId_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueException(FakeDbOperation.Scalar, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetAmountDeltaByTransactionId を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | GetAmountDeltaByTransactionId.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetAmountDeltaByTransactionId。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.21 UT-SV-TXREPO-021：開始ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetAmountDeltaByTransactionId(long transactionId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：開始ログ例外が DB 実行やその後の終了ログを妨げない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetAmountDeltaByTransactionId_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(5000.25m) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetAmountDeltaByTransactionId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 5000.25m | Assert.Equal |
| 2 | SQL 及びパラメータ | GetAmountDeltaByTransactionId.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START は例外送出、他方は成功）。Operation=GetAmountDeltaByTransactionId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.22 UT-SV-TXREPO-022：終了ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetAmountDeltaByTransactionId(long transactionId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により正常な戻り値が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetAmountDeltaByTransactionId_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Scalar | EnqueueScalar(5000.25m) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetAmountDeltaByTransactionId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 5000.25m | Assert.Equal |
| 2 | SQL 及びパラメータ | GetAmountDeltaByTransactionId.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=GetAmountDeltaByTransactionId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.23 UT-SV-TXREPO-023：終了ログ例外・DB失敗（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetAmountDeltaByTransactionId(long transactionId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により元の DB 例外が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetAmountDeltaByTransactionId_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueException(FakeDbOperation.Scalar, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetAmountDeltaByTransactionId を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | GetAmountDeltaByTransactionId.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=GetAmountDeltaByTransactionId。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.24 UT-SV-TXREPO-024：1件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionByIdAndAccountId(long transactionId, long accountId) |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | GetTransactionByIdAndAccountId(long transactionId, long accountId) の 1件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionByIdAndAccountId_SingleRow_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1003L、accountId=2001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T3) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionByIdAndAccountId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | T3 と全12プロパティが一致する非 null の TransactionEntity | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionByIdAndAccountId.sql の内容と一致。TransactionId=1003L、AccountId=2001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionByIdAndAccountId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.25 UT-SV-TXREPO-025：0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionByIdAndAccountId(long transactionId, long accountId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | GetTransactionByIdAndAccountId(long transactionId, long accountId) の 0件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionByIdAndAccountId_NoRows_ReturnsNull |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transactionId=1003L、accountId=2001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionByIdAndAccountId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null | Assert.Null |
| 2 | SQL 及びパラメータ | GetTransactionByIdAndAccountId.sql の内容と一致。TransactionId=1003L、AccountId=2001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionByIdAndAccountId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.26 UT-SV-TXREPO-026：複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionByIdAndAccountId(long transactionId, long accountId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | GetTransactionByIdAndAccountId(long transactionId, long accountId) の 複数件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionByIdAndAccountId_MultipleRows_ThrowsInvalidOperationException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1003L、accountId=2001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T3, T3) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionByIdAndAccountId を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | InvalidOperationException が伝播する | A-09（Assert.ThrowsAsync） |
| 2 | SQL 及びパラメータ | GetTransactionByIdAndAccountId.sql の内容と一致。TransactionId=1003L、AccountId=2001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionByIdAndAccountId。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.27 UT-SV-TXREPO-027：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionByIdAndAccountId(long transactionId, long accountId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | GetTransactionByIdAndAccountId(long transactionId, long accountId) の DB実行例外 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionByIdAndAccountId_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transactionId=1003L、accountId=2001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionByIdAndAccountId を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | GetTransactionByIdAndAccountId.sql の内容と一致。TransactionId=1003L、AccountId=2001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionByIdAndAccountId。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.28 UT-SV-TXREPO-028：開始ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionByIdAndAccountId(long transactionId, long accountId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：開始ログ例外が DB 実行やその後の終了ログを妨げない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionByIdAndAccountId_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1003L、accountId=2001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T3) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionByIdAndAccountId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | T3 と全12プロパティが一致する非 null の TransactionEntity | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionByIdAndAccountId.sql の内容と一致。TransactionId=1003L、AccountId=2001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START は例外送出、他方は成功）。Operation=GetTransactionByIdAndAccountId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.29 UT-SV-TXREPO-029：終了ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionByIdAndAccountId(long transactionId, long accountId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により正常な戻り値が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionByIdAndAccountId_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | transactionId=1003L、accountId=2001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T3) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionByIdAndAccountId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | T3 と全12プロパティが一致する非 null の TransactionEntity | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionByIdAndAccountId.sql の内容と一致。TransactionId=1003L、AccountId=2001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=GetTransactionByIdAndAccountId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.30 UT-SV-TXREPO-030：終了ログ例外・DB失敗（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionByIdAndAccountId(long transactionId, long accountId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により元の DB 例外が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionByIdAndAccountId_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | transactionId=1003L、accountId=2001L |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionByIdAndAccountId を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | GetTransactionByIdAndAccountId.sql の内容と一致。TransactionId=1003L、AccountId=2001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=GetTransactionByIdAndAccountId。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.31 UT-SV-TXREPO-031：全検索条件あり・複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) |
| テスト観点 | 正常系・依存先呼び出し |
| 検証目的・仕様根拠 | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) の 全検索条件あり・複数件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByAccountId_AllFilters_MultipleRows_ReturnsMappedList |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | accountId=2001L、from=F、to=U、transactionType=Deposit、status=Completed |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T2, T1) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionsByAccountId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | List&lt;TransactionEntity&gt;、2件、順序 T2 → T1、全12プロパティ一致 | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionsByAccountId.sql の内容と一致。AccountId=2001L、From=F、To=U、TransactionType=Deposit の基底値、Status=Completed の基底値。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionsByAccountId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.32 UT-SV-TXREPO-032：全任意条件なし・0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) の 全任意条件なし・0件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByAccountId_NoFilters_NoRows_ReturnsEmptyList |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | accountId=2001L、from=null、to=null、transactionType=null、status=null |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionsByAccountId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではない空の List&lt;TransactionEntity&gt; | Assert.NotNull / Assert.Empty |
| 2 | SQL 及びパラメータ | GetTransactionsByAccountId.sql の内容と一致。AccountId=2001L、From/To/TransactionType/Status=DBNull.Value。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionsByAccountId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.33 UT-SV-TXREPO-033：一部検索条件なし・1件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) |
| テスト観点 | 正常系・依存先呼び出し |
| 検証目的・仕様根拠 | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) の 一部検索条件なし・1件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByAccountId_MixedFilters_SingleRow_ReturnsMappedList |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | accountId=2001L、from=F、to=null、transactionType=null、status=Completed |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T1) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionsByAccountId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | List&lt;TransactionEntity&gt;、1件、T1 と全12プロパティ一致 | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionsByAccountId.sql の内容と一致。AccountId=2001L、From=F、To/TransactionType=DBNull.Value、Status=Completed の基底値。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionsByAccountId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.34 UT-SV-TXREPO-034：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) の DB実行例外 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByAccountId_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | accountId=2001L、from=F、to=U、transactionType=Deposit、status=Completed |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionsByAccountId を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | GetTransactionsByAccountId.sql の内容と一致。AccountId=2001L、From=F、To=U、TransactionType=Deposit の基底値、Status=Completed の基底値。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionsByAccountId。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.35 UT-SV-TXREPO-035：開始ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：開始ログ例外が DB 実行やその後の終了ログを妨げない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByAccountId_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | accountId=2001L、from=F、to=U、transactionType=Deposit、status=Completed |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T2, T1) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionsByAccountId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | List&lt;TransactionEntity&gt;、2件、順序 T2 → T1、全12プロパティ一致 | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionsByAccountId.sql の内容と一致。AccountId=2001L、From=F、To=U、TransactionType=Deposit の基底値、Status=Completed の基底値。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START は例外送出、他方は成功）。Operation=GetTransactionsByAccountId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.36 UT-SV-TXREPO-036：終了ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により正常な戻り値が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByAccountId_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | accountId=2001L、from=F、to=U、transactionType=Deposit、status=Completed |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T2, T1) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionsByAccountId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | List&lt;TransactionEntity&gt;、2件、順序 T2 → T1、全12プロパティ一致 | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionsByAccountId.sql の内容と一致。AccountId=2001L、From=F、To=U、TransactionType=Deposit の基底値、Status=Completed の基底値。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=GetTransactionsByAccountId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.37 UT-SV-TXREPO-037：終了ログ例外・DB失敗（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByAccountId(long accountId, DateTime? from, DateTime? to, TransactionType? transactionType, TransactionStatus? status) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により元の DB 例外が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByAccountId_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | accountId=2001L、from=F、to=U、transactionType=Deposit、status=Completed |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionsByAccountId を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | GetTransactionsByAccountId.sql の内容と一致。AccountId=2001L、From=F、To=U、TransactionType=Deposit の基底値、Status=Completed の基底値。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=GetTransactionsByAccountId。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.38 UT-SV-TXREPO-038：複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByGroupId(Guid groupId) |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | GetTransactionsByGroupId(Guid groupId) の 複数件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByGroupId_MultipleRows_ReturnsMappedList |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | groupId=G1 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T3, T4) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionsByGroupId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | List&lt;TransactionEntity&gt;、2件、順序 T3 → T4、全12プロパティ一致 | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionsByGroupId.sql の内容と一致。GroupId=G1。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionsByGroupId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.39 UT-SV-TXREPO-039：0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByGroupId(Guid groupId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | GetTransactionsByGroupId(Guid groupId) の 0件取得 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByGroupId_NoRows_ReturnsEmptyList |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | groupId=G1 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionsByGroupId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | null ではない空の List&lt;TransactionEntity&gt; | Assert.NotNull / Assert.Empty |
| 2 | SQL 及びパラメータ | GetTransactionsByGroupId.sql の内容と一致。GroupId=G1。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionsByGroupId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.40 UT-SV-TXREPO-040：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByGroupId(Guid groupId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | GetTransactionsByGroupId(Guid groupId) の DB実行例外 時の現行動作を確認する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByGroupId_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | groupId=G1 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

SUT.GetTransactionsByGroupId を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | GetTransactionsByGroupId.sql の内容と一致。GroupId=G1。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionsByGroupId。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.41 UT-SV-TXREPO-041：開始ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByGroupId(Guid groupId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：開始ログ例外が DB 実行やその後の終了ログを妨げない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByGroupId_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | groupId=G1 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T3, T4) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionsByGroupId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | List&lt;TransactionEntity&gt;、2件、順序 T3 → T4、全12プロパティ一致 | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionsByGroupId.sql の内容と一致。GroupId=G1。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START は例外送出、他方は成功）。Operation=GetTransactionsByGroupId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.42 UT-SV-TXREPO-042：終了ログ例外・DB成功（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByGroupId(Guid groupId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により正常な戻り値が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByGroupId_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | groupId=G1 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：T3, T4) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionsByGroupId を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | List&lt;TransactionEntity&gt;、2件、順序 T3 → T4、全12プロパティ一致 | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionsByGroupId.sql の内容と一致。GroupId=G1。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=GetTransactionsByGroupId。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.43 UT-SV-TXREPO-043：終了ログ例外・DB失敗（TR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | GetTransactionsByGroupId(Guid groupId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | TR-01：finally 内の終了ログ例外により元の DB 例外が上書きされない。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / GetTransactionsByGroupId_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | groupId=G1 |
| その他 | 3.2、3.3 の該当データ及び共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | END の ILogger.Log 呼び出し時のみログ例外を送出。他方は成功 |

#### Act：実行内容

SUT.GetTransactionsByGroupId を上記引数で await する。Assert.ThrowsAsync で例外を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外 | DB例外と同一インスタンスが伝播する | A-09（Assert.ThrowsAsync / Assert.Same） |
| 2 | SQL 及びパラメータ | GetTransactionsByGroupId.sql の内容と一致。GroupId=G1。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object（同一参照）。 Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END は例外送出、他方は成功）。Operation=GetTransactionsByGroupId。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.44 UT-SV-TXREPO-044：IDataAccess の差し替え

| 項目 | 内容 |
|---|---|
| テスト対象クラス | TransactionRepository |
| テスト対象メソッド | IDataAccess DataAccess { set; } → GetTransactionById(long transactionId) |
| テスト観点 | 依存先呼び出し・状態遷移 |
| 検証目的・仕様根拠 | 基底の DataAccess を差し替えた後、コンストラクタの依存先ではなく新しい依存先で DB コマンドを実行する。 |
| 対応テストコード | Repositories/TransactionRepositoryTests.cs / TransactionRepositoryTests / DataAccess_Reassigned_UsesNewConnectionAndTransaction |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 異なる Fake 接続 C1、C2 と別々の Mock&lt;IDataAccess&gt; DA1、DA2 を用意。SUT は DA1 を指定して生成。DA1 のトランザクションは null、DA2 は C2 に紐づく txMock.Object。 |
| 入力値 | DataAccess=DA2、transactionId=1001L |
| その他 | C1 には DB 結果を設定しない。C2 のみ実行結果を設定。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | DA1：C1 / null、DA2：C2 / txMock.Object |
| FakeDbConnection | Reader | C2：EnqueueReader(DataTable：T1) |
| ILogger&lt;TransactionRepository&gt; | ILogger.Log（START / END） | START/END ともに成功 |

#### Act：実行内容

ITransactionRepository 型の SUT に DA2 を設定した後、GetTransactionById(1001L) を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | T1 と全12プロパティが一致する非 null の TransactionEntity | Assert.NotNull / Assert.Equal（全項目、リストは件数・順序も確認） |
| 2 | SQL 及びパラメータ | GetTransactionById.sql の内容と一致。TransactionId=1001L。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | C2 の Reader 1回、txMock.Object と同一。C1 の実行・Open・Close は0回、DA1 の呼び出しなし。DA2 のみ各 getter 1回。 Commit / Rollback / Dispose なし | A-03 / A-04 / DA1.VerifyNoOtherCalls |
| 4 | ログ出力 | START、END 各1回（両方成功）。Operation=GetTransactionById。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |


## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠。Coverlet で測定し ReportGenerator で確認 |
| 改修前の測定対象 | 行82、分岐2（EV-SV-REPOBASE-002 の統合 HTML で確認した TR-01 利用側改修前の基準。今回の実測値とは区別） |
| 改修後の測定対象・実測値 | TR-01 のラムダ式・async 状態機械を含む統合 HTML：82/82行（100%）、2/2分岐（100%）、未実行0。改修前の基準値と分母は同じ |
| 本モジュール固有の留意事項 | InsertTransaction の transactionId > 0 の両分岐、全6メソッドの正常・異常時の finally、START/END のログ例外防止を確認する。個別除外の追加なし |

RepositoryBase.TryWriteLog の例外捕捉は RepositoryBase UT で検証済みである。本 UT では、その共通処理の各呼び出し箇所への適用及び製品処理の戻り値・例外への影響防止を確認する。分岐数が増減した場合は現行ソースと測定結果に基づいて評価する。

SQL の実 DB 動作等の別途検証は 2.2 に従う。カバレッジ報告書の既存代替検証事項及び CV-PENDING-013（Repository へのログ保護の段階的適用）を継続管理する。TransactionRepository の利用側18件は合格。残り4クラスの未対応分は完了扱いにしない（CV-PENDING-013）。実 PostgreSQL 検証は CV-PENDING-014、実ログ出力先は CV-PENDING-015 に引き継ぐ。

目標未達箇所、個別除外の理由及び対応方針はカバレッジ報告書に記載する。カバレッジ値のみを目的とする製品コード改修、テスト又は合理的理由のない除外は行わない。

## 7. 仕様書レビュー及び確定条件

- [x] 対象クラス及びメソッドの範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 必要な正常系・異常系・境界値及び分岐等が検討されている。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複していない。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 設計基準コミット及び仕様根拠が明確である。
- [x] 単体テスト方針書との整合性が確認されている。
- [x] TR-01 の各ログ呼び出し箇所の確認が網羅されている。
- [x] Moq + ADO.NET Fake の責務と結合テストの責務が明確である。

レビュー項目は未確認の場合は [ ]、確認済みの場合は [x] として管理する。
テスト設計レビューは了承済み。交付 UT コード44件の ID・メソッド名と提供された実行結果画面（表示省略は交付コードで補足）の対応を確認した。コンパイル時の CS8605 と Assert.Single 前の Where に関する xUnit 警告は修正方針を提示済み。検証条件、ケース数及び期待結果の変更はない。修正後の実ファイル及び警告0件の画面は未提供のため Git 登録後に確認する。

仕様書の確定後にテスト設計の変更又はテストケースの追加が発生した場合は、本書及び改訂履歴に反映し、必要なレビューを実施する。

正式な単体テストの実行は方針書 6.5 に従う。実行結果、合否、エビデンス、不具合及び再テスト結果は単体テスト結果報告書に記録する。実測カバレッジはカバレッジ報告書に記録する。正式実行コミットは UT 工程完了時に一括確認予定とする。

モジュール単位の完了判定は方針書 9.1 に従い、UT 工程全体の完了判定は 9.2 に従う。今回の段階評価及び Evidence 確認により Ver.1.0 として確定し、両報告書 Ver.0.19 に反映する。

### 7.1 確定結果（Ver.1.0）

| 項目 | 内容 |
|---|---|
| 確定日 | 2027/01/02 |
| UT 実施結果 | 44/44 合格（基本・依存先差替え26件、TR-01 ログ異常18件）、失敗・未実施0件 |
| 回帰結果 | 全617件合格（ServerProject 556件、ShareProject 61件、失敗・スキップ0、画面表示3.9秒） |
| 行カバレッジ | 100%（82/82） |
| 分岐カバレッジ | 100%（2/2） |
| 共通分離方式 | Moq + ADO.NET Fake で Dapper の Reader/Scalar 経路、実 SQL ファイル、パラメータ、既存トランザクション受渡し、戻り値・例外及びログ保護を確認 |
| 製品・UT コード不具合及び再テスト | 実行不合格の報告なし。UT コード警告2件は静的指摘として記録（意図的な DB・ログ例外とは区別） |
| エビデンス ID | EV-SV-TXREPO-001 |
| カバレッジ測定実行 ID | 20270102-212127-1a0bab46 |
| エビデンス保存先 | docs/testing/evidence/ServerProject/Repositories/TransactionRepository/20270102-212127-1a0bab46.zip |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |
| Git 登録 | 提供 ZIP 内容・ローカル配置画面確認済み、今回成果物の Git 登録未確認 |

TRX は含まれず、個別 Assert の実測値、テスト実行とカバレッジ測定の同一性、実行済みローカルコードと Git の同一性及び正式実行コミットは未確定。 PostgreSQL に対する SQL の実行結果・トランザクション・実ログは結合テスト等に引き継ぐ。本書の確定は単体テスト工程全体の正式完了を意味しない。