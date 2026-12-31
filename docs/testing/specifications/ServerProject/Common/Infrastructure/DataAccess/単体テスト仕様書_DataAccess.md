# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（DataAccess） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | DataAccess |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/31 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.4 |
| 設計基準コミット | cd8df10f762012cf197eeaf690576cc019596264 ＋ DA-02・DA-03・TODO ローカル改修（未登録、ユーザーによるビルド成功確認済み） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/31 | 初版作成（テスト設計レビュー用） |
| Ver.1.0 | 2026/12/31 | テスト設計レビュー了承、UT 36件合格、行・分岐100%及び仕様書とテストコードの対応確認により確定 |

## 1. 目的

DataAccess が接続初期化、トランザクション開始、Commit / Rollback、リソース解放及び状態遷移を正しく制御することを確認する。DA-02、DA-03 及び Commit / Rollback の TODO 修正に伴い、複数例外発生時の元の処理結果の保持、解放試行、ログ出力を検証する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | ServerProject.Common.DataAccess | `DataAccess(IDbConnection connection, ILogger logger, bool useTransaction = false, IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)` | 引数検証、Open、BeginTransaction、初期化例外保持 | UT-SV-DATAACCESS-001～011 |
| 2 | ServerProject.Common.DataAccess | `DbConnection / DbTransaction / UseTransaction` | 参照・初期値・状態（UseTransaction は既存測定除外） | UT-SV-DATAACCESS-003～005、012～036（該当ケース） |
| 3 | ServerProject.Common.DataAccess | `void Commit()` | 操作・例外、状態解除、解放、ログ、再操作 | UT-SV-DATAACCESS-012～019、027、032、034、035 |
| 4 | ServerProject.Common.DataAccess | `void Rollback()` | 操作・例外、状態解除、解放、ログ、再操作 | UT-SV-DATAACCESS-019～027、032、034、036 |
| 5 | ServerProject.Common.DataAccess | `void Dispose()` | 解放順序、状態、両資源の解放試行、冪等性 | UT-SV-DATAACCESS-019、027、028～036 |
| 6 | ServerProject.Common.DataAccess | `private void ThrowIfDisposed() / LogCleanupFailure(...)` | 公開メソッド経由の間接検証 | UT-SV-DATAACCESS-007～008、010～027、030～036（該当経路） |

対象ソース：`ServerProject/Common/Infrastructure/DataAccess/DataAccess.cs`。DA-02・DA-03・TODO 修正後のローカル版を設計根拠とする。交付時の DataAccess.cs の SHA-256 は `849377074db64ab3bdfa67a943739a34319ecef18ce4fe7021fdfc84b637d148`。ユーザーによるビルド成功確認済み。Git 登録後に実装差分との整合を確認する。ハッシュは正式実行 SHA ではない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | IDataAccess、外部 IDbConnection / IDbTransaction / ILogger の宣言・内部実装 | 独自の実行処理ではない。 | 3、8.3.9 | モック等で契約上の呼出し・引数・例外・順序を確認。 |
| 2 | _conn、_logger、_tx、_disposed、private メソッドの直接検証 | 非公開実装。独立直接検証不要。 | 6.1、8.3.9 | 公開操作・Getter で間接検証。新規測定除外なし。 |
| 3 | UseTransaction Getter の測定 | 既存 ExcludeFromCodeCoverage。 | 8.3.1 | 003～005、完了・解放後の該当ケースで実際の値を確認。 |
| 4 | 実 DB の接続・認証・分離レベル効果、実トランザクション、SQL、排他制御 | PostgreSQL 実環境依存。 | 3、6.3 | 結合テストで Commit 確定、Rollback・未完了トランザクション解放の取消し、排他・障害時動作を確認。 |
| 5 | プール・物理接続解放、リソース漏えい、負荷、同一インスタンスの並行 Dispose | 外部プロバイダー・性能・並行性の責務。並行操作は保証しない。 | 3、8.3.9 | 実 DB 結合テストで接続再利用・障害復旧、必要時に負荷試験及び監視。 |
| 6 | 実ログ保存・出力先・ログ基盤障害 | ILogger 実装・環境設定に依存。 | 3、6.3 | ログ要求を UT で確認、実出力・監視は設定レビュー及び結合テスト。 |
| 7 | ServiceBase、Program.cs の呼出し側改修 | 他クラス・起動処理。 | 2.1、6.3、8.3.7 | ServiceBase UT で接続生成・例外翻訳・トランザクション・後処理、Program.cs の ILogger<DataAccess> 解決はレビュー及び結合テスト。 |
| 8 | GC.SuppressFinalize の内部効果 | 標準ライブラリの責務。 | 8.3.9 | Dispose 全経路を実行し、ソースレビューで finally からの呼出しを確認。 |

### 2.3 現行契約及び設計上の留意事項

- DA-02：Open / BeginTransaction の例外を元の例外のまま再送出する。Connection.Dispose の例外は Error ログに記録し初期化例外を上書きしない。
- DA-03：Dispose は先に論理解放済み状態に移行し _tx を null にする。両リソース解放を試行し、解放失敗はログのみで呼出し元に伝播しない。再度 Dispose しても再試行しない。論理解放済み状態は物理解放成功を保証しない。
- Commit / Rollback：成否にかかわらず _tx を null にして解放を試行する。解放失敗によって成功を失敗にしたり元の例外を上書きしたりしない。Commit 自体が失敗してもトランザクションを再利用しない。DB 上の確定・取消し状態はモックから推定しない。
- ILogger.Log が失敗しても元の処理結果を保持する。ログ成功ではなく試行を検証する。
- Commit / Rollback は解放済み判定を優先する。解放前でトランザクションなしの場合、Commit は InvalidOperationException、Rollback は正常終了する。
- UseTransaction は生成時のモードを表す。DbConnection は解放済みでも同一参照を返すが再利用可能性は保証しない。
- null logger は Open 前に拒否する。渡された接続の解放は行わず呼出し元が所有する（現行改修契約）。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Infrastructure/DataAccess/DataAccessTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.Common.Infrastructure.DataAccess |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及び既存の個別除外設定（変更なし） |
| 使用ツール | xUnit v3、Moq（既存パッケージ） |
| 外部依存先の分離 | Strict Mock<IDbConnection>、Strict Mock<IDbTransaction>、テスト専用の ILogger 記録スタブ。実 NpgsqlConnection は使用しない。 |

### 3.1 共通テストデータ及び初期状態

| 記号 | 定義 |
|---|---|
| C | 新規 Strict Mock<IDbConnection> |
| T | 新規 Strict Mock<IDbTransaction>（必要時） |
| L | テスト専用 ILogger。ログ要求を記録し、指定時は記録後 E3 を送出する。 |
| E1 | 初期化又は Commit / Rollback の元例外（個別の InvalidOperationException インスタンス、例 primary failure）。 |
| E2 / E2T / E2C | 個別の解放例外（InvalidOperationException、例 cleanup failure / transaction cleanup failure / connection cleanup failure）。E1 と異なる参照。 |
| E3 | ILogger が送出する個別の InvalidOperationException（例 logging failure）。他の例外と異なる参照。 |
| N | C.Open 成功設定、new DataAccess(C.Object, L) 生成済み。DbConnection=C.Object、DbTransaction=null、UseTransaction=false を事前確認。 |
| A | C.Open 成功、C.BeginTransaction(ReadCommitted) → T.Object、new DataAccess(C.Object, L, true) 生成済み。DbConnection=C.Object、DbTransaction=T.Object、UseTransaction=true を事前確認。 |

### 3.2 隔離及び検証方法

- ケースごと独立した C、T、L、sut、例外と呼出し記録を用意する。C.Open、BeginTransaction は明示した条件のみ Setup する。C.Close、T.Commit/Rollback、Dispose 等の想定外呼出しは許可しない。
- 回数・引数は Verify、VerifyNoOtherCalls で確認する。順序は Callback 等の共通記録で確認する（矢印は順序、各要素1回）。N/A の初期化呼出しも確認する。Act 中の呼出しと混同しない。例外送出時も先に記録する。
- 解放時の DbTransaction は Callback で値を記録し、Act 後に Assert する。製品に捕捉される経路内で Assert を実行しない。想定外 Strict Mock 例外も VerifyNoOtherCalls とログ内容・件数で検出する。
- L は ILogger.Log<TState> のレベル、例外参照、構造化 State（Component、Operation、Resource、{OriginalFormat}）、順序を記録する。IsEnabled は true。BeginScope は不要。ログファイル・外部 Sink は利用しない。ログ失敗設定では記録後 E3 を送出する。
- Log(Operation, Resource, E) は LogLevel.Error、Component=DataAccess、Operation（Constructor / Commit / Rollback / Dispose）、Resource（Transaction / Connection）、Exception=E と同一参照、OriginalFormat=`Database resource cleanup failed. Component={Component} Operation={Operation} Resource={Resource}` を表す。全ログ要求の件数・内容を検証する。ログ失敗時は要求記録を検証する。
- 元例外保持は Assert.Same(E1, actual) に加え、元の送出箇所が StackTrace に含まれることを確認する。必要に応じ NoInlining のテストヘルパーを用い、完全なスタック文字列や行番号は固定しない。
- private フィールドを反射で触らない。実リソースを作らないため、未解放状態検証に無関係な暗黙の Dispose を追加しない。Act と後片付けを区別する。既存236件を含む回帰実行を実施する。

正式実行の管理は単体テスト方針書 6.5 に従う。「UT工程完了時に正式実行コミットを一括確認予定」とし、設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-DATAACCESS-001 | DataAccess | Constructor | 異常系（null 接続） | ArgumentNullException。ParamName = connection。 | Constructor_NullConnection_ThrowsArgumentNullException |
| UT-SV-DATAACCESS-002 | DataAccess | Constructor | 異常系（null ロガー） | ArgumentNullException。ParamName = logger。Open、BeginTransaction、Dispose は実行されない（リソースの所有権移転前）。 | Constructor_NullLogger_ThrowsArgumentNullException |
| UT-SV-DATAACCESS-003 | DataAccess | Constructor / Getter | 正常系（非トランザクション・既定値） | DbConnection = C.Object（同一参照）、DbTransaction = null、UseTransaction = false。 | Constructor_DefaultArguments_OpensConnectionWithoutTransaction |
| UT-SV-DATAACCESS-004 | DataAccess | Constructor / Getter | 正常系（トランザクション・既定分離レベル） | DbConnection = C.Object、DbTransaction = T.Object（いずれも同一参照）、UseTransaction = true。 | Constructor_TransactionRequested_BeginsReadCommittedTransaction |
| UT-SV-DATAACCESS-005 | DataAccess | Constructor / Getter | 正常系（明示的分離レベル） | DbConnection = C.Object、DbTransaction = T.Object、UseTransaction = true。 | Constructor_CustomIsolationLevel_PassesSpecifiedLevel |
| UT-SV-DATAACCESS-006 | DataAccess | Constructor | 異常系（初期化失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。 | Constructor_OpenFails_DisposesConnectionAndRethrowsOriginal |
| UT-SV-DATAACCESS-007 | DataAccess | Constructor | 異常系（初期化・解放失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 の Error ログを確認する。 | Constructor_OpenAndDisposeFail_LogsCleanupAndRethrowsOriginal |
| UT-SV-DATAACCESS-008 | DataAccess | Constructor | 異常系（初期化・解放・ログ失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 のログ試行1回。E3 は伝播しない。 | Constructor_OpenDisposeAndLoggerFail_RethrowsOriginal |
| UT-SV-DATAACCESS-009 | DataAccess | Constructor | 異常系（初期化失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。 | Constructor_BeginTransactionFails_DisposesConnectionAndRethrowsOriginal |
| UT-SV-DATAACCESS-010 | DataAccess | Constructor | 異常系（初期化・解放失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 の Error ログを確認する。 | Constructor_BeginTransactionAndDisposeFail_LogsCleanupAndRethrowsOriginal |
| UT-SV-DATAACCESS-011 | DataAccess | Constructor | 異常系（初期化・解放・ログ失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 のログ試行1回。E3 は伝播しない。 | Constructor_BeginTransactionDisposeAndLoggerFail_RethrowsOriginal |
| UT-SV-DATAACCESS-012 | DataAccess | Commit | 異常系（トランザクションなし） | InvalidOperationException。Message = `No active transaction to commit.`。DbTransaction = null。 | Commit_WithoutTransaction_ThrowsInvalidOperationException |
| UT-SV-DATAACCESS-013 | DataAccess | Commit | 正常系（トランザクション完了） | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 | Commit_CommitSucceeds_ClearsTransaction |
| UT-SV-DATAACCESS-014 | DataAccess | Commit | 異常系（処理成功・解放失敗） | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 | Commit_CommitSucceedsAndDisposeFails_PreservesSuccess |
| UT-SV-DATAACCESS-015 | DataAccess | Commit | 異常系（処理失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 | Commit_CommitFails_RethrowsOriginal |
| UT-SV-DATAACCESS-016 | DataAccess | Commit | 異常系（処理失敗・解放失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 | Commit_CommitFailsAndDisposeFails_RethrowsOriginal |
| UT-SV-DATAACCESS-017 | DataAccess | Commit | 異常系（処理成功・解放失敗・ログ失敗） | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 | Commit_CommitSucceedsAndDisposeFailsAndLoggerFails_PreservesSuccess |
| UT-SV-DATAACCESS-018 | DataAccess | Commit | 異常系（処理失敗・解放失敗・ログ失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 | Commit_CommitFailsAndDisposeFailsAndLoggerFails_RethrowsOriginal |
| UT-SV-DATAACCESS-019 | DataAccess | Commit / Rollback | 正常系（完了後の再操作） | 初回成功、以降 DbTransaction = null。後続 Commit は InvalidOperationException（所定 Message）、Rollback は正常終了。DbConnection は C.Object、UseTransaction = true のまま。最後の Dispose は正常終了し、接続のみ解放する。 | Commit_AfterTransactionCompleted_DoesNotOperateTransactionAgain |
| UT-SV-DATAACCESS-020 | DataAccess | Rollback | 正常系（トランザクションなし） | 例外なし。DbTransaction = null。 | Rollback_WithoutTransaction_DoesNothing |
| UT-SV-DATAACCESS-021 | DataAccess | Rollback | 正常系（トランザクション完了） | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 | Rollback_RollbackSucceeds_ClearsTransaction |
| UT-SV-DATAACCESS-022 | DataAccess | Rollback | 異常系（処理成功・解放失敗） | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 | Rollback_RollbackSucceedsAndDisposeFails_PreservesSuccess |
| UT-SV-DATAACCESS-023 | DataAccess | Rollback | 異常系（処理失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 | Rollback_RollbackFails_RethrowsOriginal |
| UT-SV-DATAACCESS-024 | DataAccess | Rollback | 異常系（処理失敗・解放失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 | Rollback_RollbackFailsAndDisposeFails_RethrowsOriginal |
| UT-SV-DATAACCESS-025 | DataAccess | Rollback | 異常系（処理成功・解放失敗・ログ失敗） | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 | Rollback_RollbackSucceedsAndDisposeFailsAndLoggerFails_PreservesSuccess |
| UT-SV-DATAACCESS-026 | DataAccess | Rollback | 異常系（処理失敗・解放失敗・ログ失敗） | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 | Rollback_RollbackFailsAndDisposeFailsAndLoggerFails_RethrowsOriginal |
| UT-SV-DATAACCESS-027 | DataAccess | Rollback / Commit | 正常系（完了後の再操作） | 初回成功、以降 DbTransaction = null。後続 Commit は InvalidOperationException（所定 Message）、Rollback は正常終了。DbConnection は C.Object、UseTransaction = true のまま。最後の Dispose は正常終了し、接続のみ解放する。 | Rollback_AfterTransactionCompleted_DoesNotOperateTransactionAgain |
| UT-SV-DATAACCESS-028 | DataAccess | Dispose | 正常系（リソース解放） | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。ログ0件。 | Dispose_WithoutTransaction_ReleasesResourcesAndBecomesDisposed |
| UT-SV-DATAACCESS-029 | DataAccess | Dispose | 正常系（リソース解放） | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。ログ0件。 | Dispose_WithActiveTransaction_ReleasesResourcesAndBecomesDisposed |
| UT-SV-DATAACCESS-030 | DataAccess | Dispose | 異常系（リソース解放失敗） | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 | Dispose_TransactionDisposeFails_AttemptsCleanupAndBecomesDisposed |
| UT-SV-DATAACCESS-031 | DataAccess | Dispose | 異常系（リソース解放失敗） | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 | Dispose_ConnectionDisposeFails_AttemptsCleanupAndBecomesDisposed |
| UT-SV-DATAACCESS-032 | DataAccess | Dispose | 異常系（リソース解放失敗） | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 後続 Commit、Rollback はそれぞれ ObjectDisposedException（ObjectName = DataAccess）。 | Dispose_BothDisposalsFail_AttemptsCleanupAndBecomesDisposed |
| UT-SV-DATAACCESS-033 | DataAccess | Dispose | 異常系（リソース解放失敗） | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 | Dispose_WithoutTransactionConnectionDisposeFails_AttemptsCleanupAndBecomesDisposed |
| UT-SV-DATAACCESS-034 | DataAccess | Dispose | 異常系（リソース解放・ログ失敗） | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき ログ試行1件。 後続 Commit、Rollback はそれぞれ ObjectDisposedException（ObjectName = DataAccess）。 | Dispose_BothDisposalsAndLoggerFail_AttemptsCleanupAndBecomesDisposed |
| UT-SV-DATAACCESS-035 | DataAccess | Commit | 異常系（解放済みオブジェクト） | ObjectDisposedException。ObjectName = DataAccess。DbTransaction = null。 | Commit_AfterDispose_ThrowsObjectDisposedException |
| UT-SV-DATAACCESS-036 | DataAccess | Rollback | 異常系（解放済みオブジェクト） | ObjectDisposedException。ObjectName = DataAccess。DbTransaction = null。 | Rollback_AfterDispose_ThrowsObjectDisposedException |

合計：36件（正常系10件、異常系26件）。正常操作に続く解放・ログ障害は異常系に分類する。

### 4.1 テストケースの管理方法

DATAACCESS をモジュール略称とし、方針書 10.4 に従って各ケースを個別の [Fact] として実装する。ID とメソッド名は1対1対応とする。複数の操作・確認を含むケースは一連の検証として1件と数える。結果報告書、不具合及び再テスト管理で同一 ID を使用する。

## 5. テストケース詳細

### 5.1 UT-SV-DATAACCESS-001：異常系（null 接続）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（null 接続） |
| 検証目的・仕様根拠 | ArgumentNullException。ParamName = connection。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_NullConnection_ThrowsArgumentNullException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | C の代わりに null!、有効な L を渡す。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C・T は不要。L は正常モード。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(null!, L)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ArgumentNullException。ParamName = connection。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | C・T の呼出しなし。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.2 UT-SV-DATAACCESS-002：異常系（null ロガー）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（null ロガー） |
| 検証目的・仕様根拠 | ArgumentNullException。ParamName = logger。Open、BeginTransaction、Dispose は実行されない（リソースの所有権移転前）。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_NullLogger_ThrowsArgumentNullException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 有効な C と null! を渡す。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C は Setup なし。T・L は不要。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(C.Object, null!)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ArgumentNullException。ParamName = logger。Open、BeginTransaction、Dispose は実行されない（リソースの所有権移転前）。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | C の呼出しなし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.3 UT-SV-DATAACCESS-003：正常系（非トランザクション・既定値）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor / Getter |
| テスト観点 | 正常系（非トランザクション・既定値） |
| 検証目的・仕様根拠 | DbConnection = C.Object（同一参照）、DbTransaction = null、UseTransaction = false。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_DefaultArguments_OpensConnectionWithoutTransaction` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 新規 C、L。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C.Open 成功。T は未使用。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(C.Object, L)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | DbConnection = C.Object（同一参照）、DbTransaction = null、UseTransaction = false。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Open 1回。BeginTransaction・Dispose なし。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.4 UT-SV-DATAACCESS-004：正常系（トランザクション・既定分離レベル）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor / Getter |
| テスト観点 | 正常系（トランザクション・既定分離レベル） |
| 検証目的・仕様根拠 | DbConnection = C.Object、DbTransaction = T.Object（いずれも同一参照）、UseTransaction = true。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_TransactionRequested_BeginsReadCommittedTransaction` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 新規 C、T、L。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C.Open 成功、C.BeginTransaction(ReadCommitted) → T.Object。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(C.Object, L, useTransaction: true)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | DbConnection = C.Object、DbTransaction = T.Object（いずれも同一参照）、UseTransaction = true。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Open → BeginTransaction(ReadCommitted)。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.5 UT-SV-DATAACCESS-005：正常系（明示的分離レベル）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor / Getter |
| テスト観点 | 正常系（明示的分離レベル） |
| 検証目的・仕様根拠 | DbConnection = C.Object、DbTransaction = T.Object、UseTransaction = true。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_CustomIsolationLevel_PassesSpecifiedLevel` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 新規 C、T、L。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C.Open 成功、C.BeginTransaction(Serializable) → T.Object。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(C.Object, L, true, IsolationLevel.Serializable)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | DbConnection = C.Object、DbTransaction = T.Object、UseTransaction = true。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Open → BeginTransaction(Serializable)。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.6 UT-SV-DATAACCESS-006：異常系（初期化失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（初期化失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_OpenFails_DisposesConnectionAndRethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 新規 C、L。useTransaction: true。E1 を用意。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C.Open が E1 を送出。BeginTransaction は未設定。 C.Dispose 成功。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(C.Object, L, useTransaction: true)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Open → C.Dispose。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.7 UT-SV-DATAACCESS-007：異常系（初期化・解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（初期化・解放失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 の Error ログを確認する。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_OpenAndDisposeFail_LogsCleanupAndRethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 新規 C、L。useTransaction: true。E1、E2 を用意。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C.Open が E1 を送出。BeginTransaction は未設定。 C.Dispose が E2 を送出。L は正常モード。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(C.Object, L, useTransaction: true)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 の Error ログを確認する。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Open → C.Dispose → Log(Constructor, Connection, E2)。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.8 UT-SV-DATAACCESS-008：異常系（初期化・解放・ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（初期化・解放・ログ失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 のログ試行1回。E3 は伝播しない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_OpenDisposeAndLoggerFail_RethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 新規 C、L。useTransaction: true。E1、E2、E3 を用意。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C.Open が E1 を送出。BeginTransaction は未設定。 C.Dispose が E2 を送出。L は記録後 E3 を送出。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(C.Object, L, useTransaction: true)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 のログ試行1回。E3 は伝播しない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Open → C.Dispose → Log(Constructor, Connection, E2)。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.9 UT-SV-DATAACCESS-009：異常系（初期化失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（初期化失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_BeginTransactionFails_DisposesConnectionAndRethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 新規 C、L。useTransaction: true。E1 を用意。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C.Open 成功、C.BeginTransaction(ReadCommitted) が E1 を送出。 C.Dispose 成功。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(C.Object, L, useTransaction: true)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Open → BeginTransaction(ReadCommitted) → C.Dispose。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.10 UT-SV-DATAACCESS-010：異常系（初期化・解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（初期化・解放失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 の Error ログを確認する。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_BeginTransactionAndDisposeFail_LogsCleanupAndRethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 新規 C、L。useTransaction: true。E1、E2 を用意。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C.Open 成功、C.BeginTransaction(ReadCommitted) が E1 を送出。 C.Dispose が E2 を送出。L は正常モード。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(C.Object, L, useTransaction: true)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 の Error ログを確認する。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Open → BeginTransaction(ReadCommitted) → C.Dispose → Log(Constructor, Connection, E2)。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.11 UT-SV-DATAACCESS-011：異常系（初期化・解放・ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（初期化・解放・ログ失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 のログ試行1回。E3 は伝播しない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Constructor_BeginTransactionDisposeAndLoggerFail_RethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 新規 C、L。useTransaction: true。E1、E2、E3 を用意。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | C.Open 成功、C.BeginTransaction(ReadCommitted) が E1 を送出。 C.Dispose が E2 を送出。L は記録後 E3 を送出。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

new DataAccess(C.Object, L, useTransaction: true)

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。E2 のログ試行1回。E3 は伝播しない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Open → BeginTransaction(ReadCommitted) → C.Dispose → Log(Constructor, Connection, E2)。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.12 UT-SV-DATAACCESS-012：異常系（トランザクションなし）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Commit |
| テスト観点 | 異常系（トランザクションなし） |
| 検証目的・仕様根拠 | InvalidOperationException。Message = `No active transaction to commit.`。DbTransaction = null。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Commit_WithoutTransaction_ThrowsInvalidOperationException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 N（非トランザクション）。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | Act に追加 Setup なし。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Commit()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | InvalidOperationException。Message = `No active transaction to commit.`。DbTransaction = null。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Act 中 C・T 呼出しなし。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.13 UT-SV-DATAACCESS-013：正常系（トランザクション完了）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Commit |
| テスト観点 | 正常系（トランザクション完了） |
| 検証目的・仕様根拠 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Commit_CommitSucceeds_ClearsTransaction` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Commit 成功。T.Dispose 成功。L は正常モード。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Commit()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Commit → T.Dispose。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.14 UT-SV-DATAACCESS-014：異常系（処理成功・解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Commit |
| テスト観点 | 異常系（処理成功・解放失敗） |
| 検証目的・仕様根拠 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Commit_CommitSucceedsAndDisposeFails_PreservesSuccess` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。E2、必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Commit 成功。T.Dispose が E2 を送出。L は正常モード。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Commit()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Commit → T.Dispose → Log(Commit, Transaction, E2)。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.15 UT-SV-DATAACCESS-015：異常系（処理失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Commit |
| テスト観点 | 異常系（処理失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Commit_CommitFails_RethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。E1、必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Commit が E1 を送出。T.Dispose 成功。L は正常モード。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Commit()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Commit → T.Dispose。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.16 UT-SV-DATAACCESS-016：異常系（処理失敗・解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Commit |
| テスト観点 | 異常系（処理失敗・解放失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Commit_CommitFailsAndDisposeFails_RethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。E1、E2、必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Commit が E1 を送出。T.Dispose が E2 を送出。L は正常モード。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Commit()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Commit → T.Dispose → Log(Commit, Transaction, E2)。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.17 UT-SV-DATAACCESS-017：異常系（処理成功・解放失敗・ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Commit |
| テスト観点 | 異常系（処理成功・解放失敗・ログ失敗） |
| 検証目的・仕様根拠 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Commit_CommitSucceedsAndDisposeFailsAndLoggerFails_PreservesSuccess` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。E2、E3、必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Commit 成功。T.Dispose が E2 を送出。L は記録後 E3 を送出。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Commit()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Commit → T.Dispose → Log(Commit, Transaction, E2)。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.18 UT-SV-DATAACCESS-018：異常系（処理失敗・解放失敗・ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Commit |
| テスト観点 | 異常系（処理失敗・解放失敗・ログ失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Commit_CommitFailsAndDisposeFailsAndLoggerFails_RethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。E1、E2、E3、必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Commit が E1 を送出。T.Dispose が E2 を送出。L は記録後 E3 を送出。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Commit()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Commit → T.Dispose → Log(Commit, Transaction, E2)。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.19 UT-SV-DATAACCESS-019：正常系（完了後の再操作）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Commit / Rollback |
| テスト観点 | 正常系（完了後の再操作） |
| 検証目的・仕様根拠 | 初回成功、以降 DbTransaction = null。後続 Commit は InvalidOperationException（所定 Message）、Rollback は正常終了。DbConnection は C.Object、UseTransaction = true のまま。最後の Dispose は正常終了し、トランザクションを再解放せず接続のみ解放する。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Commit_AfterTransactionCompleted_DoesNotOperateTransactionAgain` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Commit 成功、T.Dispose 成功。C.Dispose 成功。L は正常モード。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Commit() を1回実行後、Commit() と Rollback() をそれぞれ実行する。その後 sut.Dispose() を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 初回成功、以降 DbTransaction = null。後続 Commit は InvalidOperationException（所定 Message）、Rollback は正常終了。DbConnection は C.Object、UseTransaction = true のまま。最後の Dispose は正常終了し、トランザクションを再解放せず接続のみ解放する。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | 初回 T.Commit → T.Dispose のみ。後続 Commit/Rollback は C・T 呼出しなし。最後の Dispose は C.Dispose 1回のみ。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.20 UT-SV-DATAACCESS-020：正常系（トランザクションなし）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Rollback |
| テスト観点 | 正常系（トランザクションなし） |
| 検証目的・仕様根拠 | 例外なし。DbTransaction = null。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Rollback_WithoutTransaction_DoesNothing` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 N（非トランザクション）。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | Act に追加 Setup なし。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Rollback()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 例外なし。DbTransaction = null。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Act 中 C・T 呼出しなし。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.21 UT-SV-DATAACCESS-021：正常系（トランザクション完了）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Rollback |
| テスト観点 | 正常系（トランザクション完了） |
| 検証目的・仕様根拠 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Rollback_RollbackSucceeds_ClearsTransaction` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Rollback 成功。T.Dispose 成功。L は正常モード。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Rollback()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Rollback → T.Dispose。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.22 UT-SV-DATAACCESS-022：異常系（処理成功・解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Rollback |
| テスト観点 | 異常系（処理成功・解放失敗） |
| 検証目的・仕様根拠 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Rollback_RollbackSucceedsAndDisposeFails_PreservesSuccess` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。E2、必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Rollback 成功。T.Dispose が E2 を送出。L は正常モード。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Rollback()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Rollback → T.Dispose → Log(Rollback, Transaction, E2)。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.23 UT-SV-DATAACCESS-023：異常系（処理失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Rollback |
| テスト観点 | 異常系（処理失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Rollback_RollbackFails_RethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。E1、必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Rollback が E1 を送出。T.Dispose 成功。L は正常モード。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Rollback()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 ログ0件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Rollback → T.Dispose。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.24 UT-SV-DATAACCESS-024：異常系（処理失敗・解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Rollback |
| テスト観点 | 異常系（処理失敗・解放失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Rollback_RollbackFailsAndDisposeFails_RethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。E1、E2、必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Rollback が E1 を送出。T.Dispose が E2 を送出。L は正常モード。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Rollback()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 の Error ログ1件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Rollback → T.Dispose → Log(Rollback, Transaction, E2)。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.25 UT-SV-DATAACCESS-025：異常系（処理成功・解放失敗・ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Rollback |
| テスト観点 | 異常系（処理成功・解放失敗・ログ失敗） |
| 検証目的・仕様根拠 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Rollback_RollbackSucceedsAndDisposeFailsAndLoggerFails_PreservesSuccess` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。E2、E3、必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Rollback 成功。T.Dispose が E2 を送出。L は記録後 E3 を送出。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Rollback()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 例外なし。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Rollback → T.Dispose → Log(Rollback, Transaction, E2)。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.26 UT-SV-DATAACCESS-026：異常系（処理失敗・解放失敗・ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Rollback |
| テスト観点 | 異常系（処理失敗・解放失敗・ログ失敗） |
| 検証目的・仕様根拠 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Rollback_RollbackFailsAndDisposeFailsAndLoggerFails_RethrowsOriginal` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A（活動中トランザクション）。E1、E2、E3、必要な例外を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Rollback が E1 を送出。T.Dispose が E2 を送出。L は記録後 E3 を送出。 T.Dispose の Callback で DbTransaction が既に null であることを記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Rollback()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | E1 と同一の例外が伝播し、元の送出箇所が保持される。 DbTransaction = null、DbConnection は C.Object のまま、UseTransaction = true のまま。解放時点でも DbTransaction = null。 E2 のログ試行1回、E3 は伝播しない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | T.Rollback → T.Dispose → Log(Rollback, Transaction, E2)。C.Dispose なし。他トランザクション操作なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.27 UT-SV-DATAACCESS-027：正常系（完了後の再操作）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Rollback / Commit |
| テスト観点 | 正常系（完了後の再操作） |
| 検証目的・仕様根拠 | 初回成功、以降 DbTransaction = null。後続 Commit は InvalidOperationException（所定 Message）、Rollback は正常終了。DbConnection は C.Object、UseTransaction = true のまま。最後の Dispose は正常終了し、トランザクションを再解放せず接続のみ解放する。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Rollback_AfterTransactionCompleted_DoesNotOperateTransactionAgain` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Rollback 成功、T.Dispose 成功。C.Dispose 成功。L は正常モード。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Rollback() を1回実行後、Commit() と Rollback() をそれぞれ実行する。その後 sut.Dispose() を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 初回成功、以降 DbTransaction = null。後続 Commit は InvalidOperationException（所定 Message）、Rollback は正常終了。DbConnection は C.Object、UseTransaction = true のまま。最後の Dispose は正常終了し、トランザクションを再解放せず接続のみ解放する。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | 初回 T.Rollback → T.Dispose のみ。後続 Commit/Rollback は C・T 呼出しなし。最後の Dispose は C.Dispose 1回のみ。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.28 UT-SV-DATAACCESS-028：正常系（リソース解放）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Dispose |
| テスト観点 | 正常系（リソース解放） |
| 検証目的・仕様根拠 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。ログ0件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Dispose_WithoutTransaction_ReleasesResourcesAndBecomesDisposed` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 N。必要に応じ E2T、E2C、E3 を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T は未使用。C.Dispose 成功。L は正常モード。 各 Dispose の Callback で DbTransaction = null を記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Dispose() を実行し、再度 sut.Dispose() を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。ログ0件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | 初回 C.Dispose。2回目・後続操作で C・T・L 呼出しなし。Commit/Rollback の自動実行なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.29 UT-SV-DATAACCESS-029：正常系（リソース解放）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Dispose |
| テスト観点 | 正常系（リソース解放） |
| 検証目的・仕様根拠 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。ログ0件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Dispose_WithActiveTransaction_ReleasesResourcesAndBecomesDisposed` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A。必要に応じ E2T、E2C、E3 を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Dispose 成功。C.Dispose 成功。L は正常モード。 各 Dispose の Callback で DbTransaction = null を記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Dispose() を実行し、再度 sut.Dispose() を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。ログ0件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | 初回 T.Dispose → C.Dispose。2回目・後続操作で C・T・L 呼出しなし。Commit/Rollback の自動実行なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.30 UT-SV-DATAACCESS-030：異常系（リソース解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Dispose |
| テスト観点 | 異常系（リソース解放失敗） |
| 検証目的・仕様根拠 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Dispose_TransactionDisposeFails_AttemptsCleanupAndBecomesDisposed` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A。必要に応じ E2T、E2C、E3 を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Dispose が E2T を送出。C.Dispose 成功。L は正常モード。 各 Dispose の Callback で DbTransaction = null を記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Dispose() を実行し、再度 sut.Dispose() を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | 初回 T.Dispose → Log(Dispose, Transaction, E2T) → C.Dispose。2回目・後続操作で C・T・L 呼出しなし。Commit/Rollback の自動実行なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.31 UT-SV-DATAACCESS-031：異常系（リソース解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Dispose |
| テスト観点 | 異常系（リソース解放失敗） |
| 検証目的・仕様根拠 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Dispose_ConnectionDisposeFails_AttemptsCleanupAndBecomesDisposed` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A。必要に応じ E2T、E2C、E3 を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Dispose 成功。C.Dispose が E2C を送出。L は正常モード。 各 Dispose の Callback で DbTransaction = null を記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Dispose() を実行し、再度 sut.Dispose() を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | 初回 T.Dispose → C.Dispose → Log(Dispose, Connection, E2C)。2回目・後続操作で C・T・L 呼出しなし。Commit/Rollback の自動実行なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.32 UT-SV-DATAACCESS-032：異常系（リソース解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Dispose |
| テスト観点 | 異常系（リソース解放失敗） |
| 検証目的・仕様根拠 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 後続 Commit、Rollback はそれぞれ ObjectDisposedException（ObjectName = DataAccess）。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Dispose_BothDisposalsFail_AttemptsCleanupAndBecomesDisposed` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A。必要に応じ E2T、E2C、E3 を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Dispose が E2T を送出。C.Dispose が E2C を送出。L は正常モード。 各 Dispose の Callback で DbTransaction = null を記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Dispose() を実行し、再度 sut.Dispose() を実行する。 さらに Commit() と Rollback() を個別に実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 後続 Commit、Rollback はそれぞれ ObjectDisposedException（ObjectName = DataAccess）。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | 初回 T.Dispose → Log(Dispose, Transaction, E2T) → C.Dispose → Log(Dispose, Connection, E2C)。2回目・後続操作で C・T・L 呼出しなし。Commit/Rollback の自動実行なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.33 UT-SV-DATAACCESS-033：異常系（リソース解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Dispose |
| テスト観点 | 異常系（リソース解放失敗） |
| 検証目的・仕様根拠 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Dispose_WithoutTransactionConnectionDisposeFails_AttemptsCleanupAndBecomesDisposed` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 N。必要に応じ E2T、E2C、E3 を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T は未使用。C.Dispose が E2C を送出。L は正常モード。 各 Dispose の Callback で DbTransaction = null を記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Dispose() を実行し、再度 sut.Dispose() を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき Error ログ1件。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | 初回 C.Dispose → Log(Dispose, Connection, E2C)。2回目・後続操作で C・T・L 呼出しなし。Commit/Rollback の自動実行なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.34 UT-SV-DATAACCESS-034：異常系（リソース解放・ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Dispose |
| テスト観点 | 異常系（リソース解放・ログ失敗） |
| 検証目的・仕様根拠 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき ログ試行1件。 後続 Commit、Rollback はそれぞれ ObjectDisposedException（ObjectName = DataAccess）。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Dispose_BothDisposalsAndLoggerFail_AttemptsCleanupAndBecomesDisposed` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A。必要に応じ E2T、E2C、E3 を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | T.Dispose が E2T を送出。C.Dispose が E2C を送出。L は各記録後 E3 を送出。 各 Dispose の Callback で DbTransaction = null を記録する。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Dispose() を実行し、再度 sut.Dispose() を実行する。 さらに Commit() と Rollback() を個別に実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 初回・2回目とも例外なし。DbTransaction = null（各解放時点も null）、DbConnection は C.Object のまま、UseTransaction は初期値のまま。失敗した各リソースにつき ログ試行1件。 後続 Commit、Rollback はそれぞれ ObjectDisposedException（ObjectName = DataAccess）。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | 初回 T.Dispose → Log(Dispose, Transaction, E2T) → C.Dispose → Log(Dispose, Connection, E2C)。2回目・後続操作で C・T・L 呼出しなし。Commit/Rollback の自動実行なし。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.35 UT-SV-DATAACCESS-035：異常系（解放済みオブジェクト）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Commit |
| テスト観点 | 異常系（解放済みオブジェクト） |
| 検証目的・仕様根拠 | ObjectDisposedException。ObjectName = DataAccess。DbTransaction = null。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Commit_AfterDispose_ThrowsObjectDisposedException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A。T.Dispose、C.Dispose を成功設定し sut.Dispose() を実行済み。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | Act用追加 Setup なし。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Commit()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ObjectDisposedException。ObjectName = DataAccess。DbTransaction = null。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Act 中 C・T 呼出しなし。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.36 UT-SV-DATAACCESS-036：異常系（解放済みオブジェクト）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.DataAccess |
| テスト対象メソッド | Rollback |
| テスト観点 | 異常系（解放済みオブジェクト） |
| 検証目的・仕様根拠 | ObjectDisposedException。ObjectName = DataAccess。DbTransaction = null。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/DataAccessTests.cs` / `DataAccessTests` / `Rollback_AfterDispose_ThrowsObjectDisposedException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通条件 A。T.Dispose、C.Dispose を成功設定し sut.Dispose() を実行済み。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| C / T / L（ケース固有） | Act用追加 Setup なし。 | 特記のない依存先呼出しは許可しない。 |

#### Act：実行内容

sut.Rollback()

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ObjectDisposedException。ObjectName = DataAccess。DbTransaction = null。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Act 中 C・T 呼出しなし。ログ0件。 | 呼出し回数・引数・順序、ログ内容、VerifyNoOtherCalls（3.2）。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | UseTransaction の既存属性を維持し、その他の Getter、private ヘルパー、例外・finally 経路を測定対象とする。新規除外なし。改修前測定値を流用しない。 |

### 6.1 主な処理経路とテストケースの対応

| 条件・処理経路 | 確認ケース（UT-SV-DATAACCESS-） |
|---|---|
| 接続・ロガー null / 非 null | 001、002 / 003～011 |
| useTransaction false / true、分離レベル | 003 / 004、005 |
| Open / BeginTransaction 失敗、解放・ログ失敗 | 006～008 / 009～011 |
| Commit：トランザクションなし / あり、処理・解放・ログ異常 | 012、019、027 / 013～018 |
| Rollback：トランザクションなし / あり、処理・解放・ログ異常 | 020、019、027 / 021～026 |
| Dispose：初回 / 再実行、_tx null / 非 null | 028～034（初回 / 再実行）、028・033 / 029～032、034 |
| Dispose：解放・ログ失敗 | 030～034 |
| ThrowIfDisposed：解放前 / 解放後（成功及び失敗） | 012～027 / 032、034～036 |
| LogCleanupFailure：ログ成功 / 失敗 | 007、010、014、016、022、024、030～033 / 008、011、017、018、025、026、034 |

上表は論理経路を示す。外部ライブラリ内部の分岐及び例外処理を製品コードの測定分岐数と同一視しない。対象行数・分岐数及び達成状況は原始 XML と統合レポートで確認する。目標未達の場合、原因と必要な追加検証を確認し、数値のみを目的とする製品コード変更・除外・リフレクションによる直接呼出しは行わない。

### 6.2 実測結果

| 対象 | 行カバレッジ（実行済み / 対象） | 分岐カバレッジ（実行済み / 対象） |
|---|---|---|
| DataAccess | 100%（113/113） | 100%（16/16） |

| 対象メソッド | 実行済み行数 / 対象行数 | 行カバレッジ | 実行済み分岐数 / 対象分岐数 | 分岐カバレッジ |
|---|---|---|---|---|
| get_DbConnection | 1/1 | 100% | 0/0 | N/A |
| get_DbTransaction | 1/1 | 100% | 0/0 | N/A |
| .ctor | 29/29 | 100% | 6/6 | 100% |
| Commit | 20/20 | 100% | 2/2 | 100% |
| Rollback | 19/19 | 100% | 2/2 | 100% |
| Dispose | 26/26 | 100% | 4/4 | 100% |
| LogCleanupFailure | 13/13 | 100% | 0/0 | N/A |
| ThrowIfDisposed | 4/4 | 100% | 2/2 | 100% |
| 合計 | 113/113 | 100% | 16/16 | 100% |

EV-SV-DATAACCESS-001 の原始 XML と個別 HTML、提供画面を照合した。未実行0行・0分岐。UseTransaction Getter の既存除外を維持し代入処理・公開操作は測定。 新規除外なし。

## 7. 仕様書レビュー及び確定条件

- [x] 対象クラス及びメソッドの範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 正常系・異常系・境界値・状態遷移・依存先制御等の観点が適切である。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複していない。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 設計基準コミット及び仕様根拠が明確である。
- [x] 単体テスト方針書との整合性が確認されている。

### 7.1 レビュー時の確認事項

| No. | 確認事項 | 現時点の対応方針 | 状態 |
|---|---|---|---|
| 1 | DA-02 | 元例外保持・接続解放・ログ失敗の優先順位を006～011で確認。 | 006～011 合格（修正後） |
| 2 | DA-03 | 両資源解放試行、状態クリア、再実行及び後続操作を028～036で確認。 | 028～036 合格（修正後） |
| 3 | Commit / Rollback TODO | 成功・失敗双方の解放異常及びログ異常を確認。 | 013～018・021～026 合格（修正後） |
| 4 | 既存測定除外 | UseTransaction は属性維持、値は検証。他は間接検証。 | UseTransaction Getter は XML 非掲載、意味上の値は該当 UT 合格 |
| 5 | ローカル改修の追跡 | Git 登録後に改修差分・仕様書・Evidence の整合を確認。 | 改修後のビルド・実測確認済み、Git 登録後照合予定 |
| 6 | 代替検証 | DB 効果、物理解放、DI、実ログを2.2の確認先で確認。 | 確認先明確化済み（実環境・利用側の検証は未実施） |

テスト設計レビュー了承、交付コードとの ID・メソッド名対応、提供画面と Evidence の全件合格及び実測値を確認し、仕様書を確定する。実際のテスト結果は単体テスト結果報告書、実測カバレッジはカバレッジ報告書で管理する。モジュール単位の完了判定は方針書 9.1、工程全体の完了判定は 9.2 に従う。段階的な品質評価は Common/Infrastructure/DataAccess 単位で実施する。SessionOption、JwtProvider の既存代替検証事項は別管理を継続する。

### 7.2 確定結果

| 項目 | 内容 |
|---|---|
| 確定日 | 2026/12/31 |
| UT 実施結果 | 36/36 合格（36（正常系10件、異常系26件）、失敗0件・未実施0件） |
| 回帰結果 | 全279件合格（失敗0件・スキップ0件） |
| 行・分岐カバレッジ | 行100%（113/113）、分岐100%（16/16） |
| 不具合及び再テスト | DA-02・DA-03・TODO は UT 前に修正し対象ケース合格、Analyzer 警告修正（期待値不変）、UT 不合格の報告なし |
| エビデンス ID / 実行 ID | EV-SV-DATAACCESS-001 / 20261231-192111-5ccbb942 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |
| Evidence の Git 登録 | 提供 ZIP 内容・ローカル配置確認済み、Git 登録未確認 |

引数・接続・分離レベル、Commit/Rollback の成否と解放、参照クリア、冪等性、元例外の同一参照・送出箇所の保持、構造化 Error ログとログ異常時の結果保持を確認した。DA-02・DA-03・TODO の改修後の挙動は対象 UT 全件合格。 DataAccessTests.ReadString の Assert.Single 前の Where に対する xUnit Analyzer 警告は、述語を受け取る Assert.Single のオーバーロードに変更（検証条件不変）。その後の36件合格を確認。警告はテスト不合格・製品不具合として計上しない。

提供画面の一部表示省略は交付コードで補足した。実行済みローカルコードと Git の完全一致、各 Assert の個別実測値、正式実行 SHA は未確認（TRX なし）。仕様書確定は工程全体完了又は代替検証の完了を意味しない。