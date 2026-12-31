# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（ServiceBase） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | ServiceBase |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/31 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.4 |
| 設計基準コミット | 7172556999d87bae793573108fbfe2319daecbf7＋ SVB-01～04 ローカル改修（ビルド・UT 合格確認済み、Git 登録未確認） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/31 | 初版作成（現行契約及び設計指摘対応後の期待値を区別したテスト設計レビュー用） |
| Ver.1.0 | 2026/12/31 | 設計レビュー了承、SVB-01～04 対応、68件合格、行・分岐100%及び Evidence 確認により確定 |

## 1. 目的

ServiceBase がデータアクセスの生成、非トランザクション及びトランザクション操作、例外翻訳、Commit / Rollback と後処理を正しく制御することを確認する。複数例外発生時に元の処理結果・例外を保持すること、ログ要求及び依存先との契約を確認する。実 DB における SQL、データ永続化及びトランザクション取消しの結果は本 UT の責務としない。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID（UT-SV-SERVICEBASE-） |
|---|---|---|---|---|
| 1 | ServerProject.Common.ServiceBase | `ServiceBase(IConnectionFactory connectionFactory, ILogger rollbackLogger)` | 依存先保持、null 検証 | 001、002、003 |
| 2 | ServerProject.Common.ServiceBase | `protected virtual Task<IDataAccess> CreateConnectionAsync(bool transaction = false)` | 生成、モード、ILogger 引渡し、例外伝播 | 004、005、006、007、008、009、010 |
| 3 | ServerProject.Common.ServiceBase | `protected Task<T> ExecuteDbAsync<T>(Func<IDataAccess, Task<T>> action, string operationName = "DB operation")` | 非トランザクション制御、結果、翻訳、後処理 | 011、012、013、014、015、016、017、018、019、020、058、059、060、061、062 |
| 4 | ServerProject.Common.ServiceBase | `protected Task ExecuteDbAsync(Func<IDataAccess, Task> action, string operationName = "DB operation")` | 非ジェネリック委譲 | 021、022 |
| 5 | ServerProject.Common.ServiceBase | `protected Task<T> ExecuteInTxAsync<T>(Func<IDataAccess, Task<T>> action, string operationName = "DB transaction")` | トランザクション、例外分類、後処理 | 023、026、027、028、029、030、031、032、033、034、035、036、037、038、039、040、041、042、043、044、045、046、047、048、049、050、051、052、053、054、055、056、057、063、064、065、066、067、068 |
| 6 | ServerProject.Common.ServiceBase | `protected Task ExecuteInTxAsync(Func<IDataAccess, Task> action, string operationName = "DB transaction")` | 非ジェネリック委譲 | 024、025 |
| 7 | ServerProject.Common.ServiceBase | `private void TryRollback(IDataAccess da, string operationName)`、`private void TryDispose(IDataAccess? da, string operationName)`（ログ保護を含む） | 利用側経由の間接検証 | トランザクション異常系及び後処理失敗ケース |

対象ソース：`ServerProject/Common/Infrastructure/Services/ServiceBase.cs`。設計基準コミットと SVB-01～04 の交付改修コードを仕様根拠とする。ユーザーによるローカルビルド・全348件合格を確認した。改修後の Git 登録・実行コミットとの対応は別途確認する。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | IConnectionFactory / IDataAccess / ILogger / 外部ライブラリの内部実装 | 外部・他クラスの責務、インターフェース宣言に独自処理なし | 3、8.3.9 | モックによる呼出し・引数・回数・順序・例外の契約確認。DataAccess、ConnectionFactory の既存 UT も回帰実行。 |
| 2 | _connectionFactory、_rollbackLogger、private TryRollback とprivate TryDisposeの直接検証 | 非公開実装 | 6.1、8.3.9 | 保護メソッドの利用側及び派生テストクラスから間接検証。新規カバレッジ除外なし。 |
| 3 | 実 DB 接続、認証、SQL、Commit の確定、Rollback の取消し、分離レベル／排他／実際のデッドロック | PostgreSQL／実環境依存 | 3、6.3 | PostgreSQL 結合テスト。DB 状態・実際の SQLSTATE、ロック・ロールバック、障害時の状態を確認。CV-PENDING-005 を継続。 |
| 4 | 実スキーマの Customers、uk_email、uk_phone、uk_card_number の一致・実制約 | Git 上の条件式だけでは実際の DDL を保証できない | 3、6.3 | CV-PENDING-007：実 DDL／設定レビュー、制約違反発生時の SQLSTATE・TableName・ConstraintName を結合テストで確認。 |
| 5 | 接続プール、物理解放、同時実行・負荷、実ログ保存・出力先 | 実環境及び外部実装の責務 | 3、6.3 | 接続再利用、障害復旧、負荷／監視、ログ実出力は結合テスト・設定レビュー。 |
| 6 | Program.cs の DI 登録・ライフタイム・実設定 | 起動処理 | 8.3.7 | CV-PENDING-006 のうち ServiceBase 利用側は本 UT で確認済み、Program.cs は起動処理レビュー及び結合テストで継続。CV-PENDING-001 も継続。 |
| 7 | CustomerOperationException の構造的変更 | 既存 Exceptions モジュールの責務 | 2.1、6.3、8.3.5 | SVB-02 の新コンストラクタは別途当該クラスの既存仕様書・UT に追加済み（Ver.1.1、UT-SV-CUSTEX-003）。旧コンストラクタの Message、ErrorCode、InnerException=null と新コンストラクタの保持・既存全テストを回帰確認。本仕様書では変換側を確認。 |
| 8 | DA-01、SessionOption、JwtProvider の存続期間 | 既存別モジュールの未完了事項 | 3、6.3 | CV-PENDING-002～005 の該当管理を継続し、定めた利用側 UT／結合テストで確認。 |

### 2.3 改修契約及び設計上の留意事項

| 指摘 ID | 改修前の実装 | 改修後の契約（UT 合格確認済み） |
|---|---|---|
| SVB-01 | Rollback 例外を catch するが、ログ出力例外が元例外を上書きし得る。ログに Rollback の例外参照を渡していない。 | Rollback の例外を Error ログへ渡し、ログ失敗も外部へ送出しない。元例外／翻訳結果を保持し Dispose を試行する。 |
| SVB-02 | 重複顧客の変換時に元 PostgresException を保持しない。 | CustomerOperationException に InnerException を保持するコンストラクタを追加し、既存シグネチャと業務エラーコード・Message を維持する。 |
| SVB-03 | finally の Dispose が任意の IDataAccess 実装から例外を送出すると元の結果／例外を上書きし得る。 | Dispose を一度試行し、失敗を Error ログへ記録する。ログ失敗も含め処理結果／元例外、既定の翻訳内容を維持する。 |
| SVB-04 | factory / logger の null チェックなし。 | 両依存先を生成時に拒否し ArgumentNullException（各引数名）を送出する。接続生成より前に拒否する。 |

- SVB-01・03 のログ様式は、Rollback: `Database transaction rollback failed. Operation={Operation}`（現行テンプレート維持）、Dispose: `Database access disposal failed. Operation={Operation}`を使用する。双方 LogLevel.Error、Exception=各後処理例外、Operation=呼出し引数。改修時に文字列・構造化キーが変わる場合は仕様書の期待値を先に再レビューし、成功／失敗を後付けで調整しない。
- 非トランザクション操作は DbException と TimeoutException の共通翻訳のみ。PostgreSQL 固有分類はトランザクション側だけで行う。他の例外・取消しは再分類しない。明示的な action null 契約の追加は今回の設計変更対象外。
- 例外フィルターは SQLSTATE、TableName、ConstraintName の組合せ（現行の大小文字を区別する比較）を検証する。条件不成立は汎用 DB 例外となる。実 DDL 一致は別途検証。
- CreateConnectionAsync は現行の同期接続生成を Task で返す実装。非同期 API のシグネチャを維持する。同期送出と faulted Task いずれも await 経由で処理可能であることを確認する。
- 実 DataAccess の Commit が失敗した場合にも _tx は解除される。ServiceBase の Rollback 呼出しは試行であり、実 DB の取消し成功を保証しない。結果不明時の再試行も本クラスの契約ではない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Infrastructure/Services/ServiceBaseTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.Common.Infrastructure.Services |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及び既存除外設定（変更なし） |
| 使用ツール | xUnit v3、Moq、既存 Npgsql |
| 外部依存先の分離 | Strict `Mock<IConnectionFactory>`、Strict `Mock<IDbConnection>`、Strict `Mock<IDbTransaction>`、Strict `Mock<IDataAccess>`、記録用 ILogger、派生テストクラス。実 DB は使用しない。 |

### 3.1 共通テストデータ及び初期状態

| 記号 | 定義 |
|---|---|
| F / C / TX / DA | ケースごとの新規 Strict `Mock<IConnectionFactory>` / IDbConnection / IDbTransaction / IDataAccess の各 Object。 |
| L | 記録用 ILogger。指定時は記録後に ELog を送出。 |
| sut | ServiceBase を継承したテスト専用クラス。保護メソッドを公開ラッパー経由で呼び出す。基底 CreateConnectionAsync を直接呼ぶ経路と override で制御する経路を分離。 |
| Create(false/true) | override CreateConnectionAsync の呼出し、引数と回数を記録。DA を返す、または指定の例外を送出する。 |
| R / Action | R は固有参照型の戻り値。Action は受け取った DA の参照・呼出し回数を記録し、指定結果・例外を返す `Func<IDataAccess, Task<R>>` または `Func<IDataAccess, Task>`。 |
| EDb | テスト専用 DbException 派生型の個別インスタンス。 |
| ETimeout / EOther | 個別 TimeoutException / InvalidOperationException。 |
| ECancel | 取消し済みの CancellationToken に対応する OperationCanceledException。 |
| EDeadlock | PostgresException、SqlState=PostgresErrorCodes.DeadlockDetected（40P01）、TableName/ConstraintName は未指定。 |
| ECard | PostgresException、SqlState=UniqueViolation（23505）、TableName=Cards、ConstraintName=uk_card_number。 |
| EEmail / EPhone | PostgresException、SqlState=UniqueViolation、TableName=Customers、ConstraintName=uk_email / uk_phone。 |
| ERollback / EDispose / ELog | 互いに異なる InvalidOperationException（rollback failure / disposal failure / logging failure）。 |
| UT query / UT write | 任意指定の operationName。既定値は DB operation / DB transaction。 |

### 3.2 隔離及び検証方法

- ケースごとに全依存先・例外・呼出し記録を新規生成。テスト用派生型で本体の保護メソッドを呼ぶ。CreateConnectionAsync 自体は基底実装を呼ぶ経路で検証し、操作制御は override による DA の注入で検証する。override 使用時の F.GetConnection は0回。
- モックの特記のない呼出しは禁止。矢印は操作順序、各要素は特記のない限り1回。例外送出の前に呼出しを記録する。Verify / VerifyNoOtherCalls と全ログ記録で想定外呼出しを検出する。製品に捕捉される Callback 内で Assert を実行せず、Act 後に検証する。
- L は LogLevel、Exception 参照、構造化 State の Operation / {OriginalFormat}、回数、順序を記録する。DataAccess のログは既存 Component/Resource も確認する。IsEnabled=true。ログ例外設定では実際の保存成功ではなく試行記録を検証。外部 Sink 不使用。
- Log(Rollback/Dispose, E, OP) は2.3 の所定の Error ログを意味する。元例外保持は Assert.Same、翻訳は Assert.IsType と Message 完全一致、InnerException の参照一致、業務 ErrorCode を確認。再送出の StackTrace は元送出箇所を確認し行番号の完全一致は要求しない。取消しでは Xunit の派生例外型差を考慮し CancellationToken と取消し結果を検証する（実 Task による正規化は許容）。
- TCS は RunContinuationsAsynchronously を用いる。Action の開始を別の完了通知で待機し、未完了時の Commit/Dispose が0回であることを順序記録で確認。固定待機時間は使わない。待機はテストが停止しないよう上限を設け、finally で TCS を完了させる。
- 実 DataAccess 生成ケースは戻り値の状態を確認後に後片付けを行い、後片付け呼出しと Act 中の呼出しを区別する。通常時に追加の Dispose/Rollback を行わない。実 DB・実運用接続文字列・リフレクションは使用しない。
- 非同期テストは async Task とし、.Result / .Wait() は使用しない。既存279件を含む全348件の回帰合格を確認した（SVB-02 の追加1件は Exceptions 側に計上）。モジュール内自己完結及びテスト順序非依存を維持する。

正式実行の管理は単体テスト方針書 6.5 に従う。「UT工程完了時に正式実行コミットを一括確認予定」とし、設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-SERVICEBASE-001 | ServiceBase | Constructor | 正常系（依存先保持） | 生成成功。派生テストクラスから参照できる _connectionFactory は F と同一。 生成時点では F.GetConnection、ログ要求なし。L の実利用は007で間接検証。 | Constructor_ValidDependencies_UsesProvidedFactoryAndLogger |
| UT-SV-SERVICEBASE-002 | ServiceBase | Constructor | 異常系（null factory） | ArgumentNullException、ParamName=connectionFactory。 ログ要求なし。 【改修確認：SVB-04】 | Constructor_NullFactory_ThrowsArgumentNullException |
| UT-SV-SERVICEBASE-003 | ServiceBase | Constructor | 異常系（null logger） | ArgumentNullException、ParamName=rollbackLogger。 F.GetConnection 0回。 【改修確認：SVB-04】 | Constructor_NullLogger_ThrowsArgumentNullException |
| UT-SV-SERVICEBASE-004 | ServiceBase | CreateConnectionAsync | 正常系（既定値） | DataAccess 実型、DbConnection=C 同一参照、UseTransaction=false、DbTransaction=null。 F.GetConnection→C.Open。各1回。生成時 Commit/Rollback/Dispose 0回。検証後に別途解放。 | CreateConnectionAsync_Default_CreatesNonTransactionalDataAccess |
| UT-SV-SERVICEBASE-005 | ServiceBase | CreateConnectionAsync | 正常系（明示 false） | DataAccess 実型、DbConnection=C 同一参照、UseTransaction=false、DbTransaction=null。 F.GetConnection→C.Open。各1回。生成時 Commit/Rollback/Dispose 0回。検証後に別途解放。 | CreateConnectionAsync_False_CreatesNonTransactionalDataAccess |
| UT-SV-SERVICEBASE-006 | ServiceBase | CreateConnectionAsync | 正常系（明示 true） | DataAccess 実型、DbConnection=C 同一参照、UseTransaction=true、DbTransaction=TX 同一参照。 F.GetConnection→C.Open→C.BeginTransaction(ReadCommitted)。各1回。生成時 Commit/Rollback/Dispose 0回。検証後に別途解放。 | CreateConnectionAsync_True_CreatesTransactionalDataAccess |
| UT-SV-SERVICEBASE-007 | ServiceBase | CreateConnectionAsync | 正常系（ILogger 引渡し） | 生成成功、Dispose 正常終了。L に DataAccess の既存 cleanup log が記録される。 F.GetConnection→C.Open→C.Dispose→L.Log。Error、Exception=EDispose、Component=DataAccess、Operation=Dispose、Resource=Connection、OriginalFormat は既存 DataAccess 契約。 | CreateConnectionAsync_ConnectionCleanupFails_UsesProvidedLogger |
| UT-SV-SERVICEBASE-008 | ServiceBase | CreateConnectionAsync | 異常系（接続工場） | EOther と同一例外参照。 F.GetConnection 1回。接続未取得、C.Open/Dispose、ログ要求なし。 | CreateConnectionAsync_FactoryThrows_PropagatesOriginal |
| UT-SV-SERVICEBASE-009 | ServiceBase | CreateConnectionAsync | 異常系（Open 失敗） | EDb と同一参照。 F.GetConnection→C.Open→C.Dispose。BeginTransaction、ログ要求なし。 | CreateConnectionAsync_OpenFails_PropagatesOriginal |
| UT-SV-SERVICEBASE-010 | ServiceBase | CreateConnectionAsync | 異常系（BeginTransaction 失敗） | EDb と同一参照。 F.GetConnection→C.Open→C.BeginTransaction(ReadCommitted)→C.Dispose。ログ要求なし。 | CreateConnectionAsync_BeginTransactionFails_PropagatesOriginal |
| UT-SV-SERVICEBASE-011 | ServiceBase | `ExecuteDbAsync<T>` | 正常系（結果・非同期完了待ち） | R と同一参照。Action 完了前に戻らない。 Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | ExecuteDbAsync_ActionCompletes_ReturnsResultAndDisposes |
| UT-SV-SERVICEBASE-012 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（Action / Db） | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | ExecuteDbAsync_ActionDbFailure_TranslatesException |
| UT-SV-SERVICEBASE-013 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（Action / Timeout） | UnableToOperateDBException、Message=UT query timed out.、InnerException=ETimeout と同一。 Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | ExecuteDbAsync_ActionTimeoutFailure_TranslatesException |
| UT-SV-SERVICEBASE-014 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（Action / Other） | EOther と同一参照、元の送出箇所を StackTrace で確認。 Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | ExecuteDbAsync_ActionOtherFailure_PropagatesOriginal |
| UT-SV-SERVICEBASE-015 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（Action / Cancellation） | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | ExecuteDbAsync_ActionCancellationFailure_PropagatesOriginal |
| UT-SV-SERVICEBASE-016 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（Creation / Db） | UnableToOperateDBException、Message=DB operation failed.、InnerException=EDb と同一。 Create(false) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | ExecuteDbAsync_CreationDbFailure_TranslatesException |
| UT-SV-SERVICEBASE-017 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（Creation / Timeout） | UnableToOperateDBException、Message=DB operation timed out.、InnerException=ETimeout と同一。 Create(false) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | ExecuteDbAsync_CreationTimeoutFailure_TranslatesException |
| UT-SV-SERVICEBASE-018 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（Creation / Other） | EOther と同一参照、元の送出箇所を StackTrace で確認。 Create(false) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | ExecuteDbAsync_CreationOtherFailure_PropagatesOriginal |
| UT-SV-SERVICEBASE-019 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（Creation / Cancellation） | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 Create(false) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | ExecuteDbAsync_CreationCancellationFailure_PropagatesOriginal |
| UT-SV-SERVICEBASE-020 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（非トランザクションの PostgreSQL 固有例外） | UnableToOperateDBException、Message=UT query failed.、InnerException=EDeadlock（DbDeadlockException に変換しない）。 Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | ExecuteDbAsync_PostgresDeadlock_TranslatesToGenericDbException |
| UT-SV-SERVICEBASE-021 | ServiceBase | ExecuteDbAsync（非ジェネリック） | 正常系（戻り値なし） | 正常終了。 Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | ExecuteDbAsync_VoidAction_SucceedsAndDisposes |
| UT-SV-SERVICEBASE-022 | ServiceBase | ExecuteDbAsync（非ジェネリック） | 異常系（戻り値なし・名前伝達） | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | ExecuteDbAsync_VoidActionDbFailure_TranslatesWithCustomName |
| UT-SV-SERVICEBASE-023 | ServiceBase | `ExecuteInTxAsync<T>` | 正常系（結果・非同期完了待ち） | R と同一参照。Action 完了前に Commit しない。 Create(true)→Action(DA)→Commit→Dispose、Rollback 0回、ログ0件。 | ExecuteInTxAsync_ActionCompletes_CommitsThenReturnsResult |
| UT-SV-SERVICEBASE-024 | ServiceBase | ExecuteInTxAsync（非ジェネリック） | 正常系（戻り値なし） | 正常終了。 Create(true)→Action(DA)→Commit→Dispose。Rollback 0回、ログ0件。 | ExecuteInTxAsync_VoidAction_CommitsAndDisposes |
| UT-SV-SERVICEBASE-025 | ServiceBase | ExecuteInTxAsync（非ジェネリック） | 異常系（戻り値なし・名前伝達） | UnableToOperateDBException、Message=UT write timed out.、InnerException=ETimeout と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_VoidActionTimeout_RollsBackAndTranslates |
| UT-SV-SERVICEBASE-026 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Action / Deadlock） | DbDeadlockException、Message=UT write failed due to a database deadlock.、InnerException=EDeadlock と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_ActionDeadlockFailure_TranslatesException |
| UT-SV-SERVICEBASE-027 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Action / Card） | CardNumberConflictException、Message=The generated card number already exists.、InnerException=ECard と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_ActionCardFailure_TranslatesException |
| UT-SV-SERVICEBASE-028 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Action / Email） | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EEmail と同一（SVB-02 修正後）。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 【改修確認：SVB-02】 | ExecuteInTxAsync_ActionEmailFailure_TranslatesException |
| UT-SV-SERVICEBASE-029 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Action / Phone） | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EPhone と同一（SVB-02 修正後）。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 【改修確認：SVB-02】 | ExecuteInTxAsync_ActionPhoneFailure_TranslatesException |
| UT-SV-SERVICEBASE-030 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Action / Db） | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_ActionDbFailure_TranslatesException |
| UT-SV-SERVICEBASE-031 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Action / Timeout） | UnableToOperateDBException、Message=UT write timed out.、InnerException=ETimeout と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_ActionTimeoutFailure_TranslatesException |
| UT-SV-SERVICEBASE-032 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Action / Other） | EOther と同一参照、元の送出箇所を StackTrace で確認。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_ActionOtherFailure_PropagatesOriginal |
| UT-SV-SERVICEBASE-033 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Action / Cancellation） | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_ActionCancellationFailure_PropagatesOriginal |
| UT-SV-SERVICEBASE-034 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Creation / Deadlock） | DbDeadlockException、Message=DB transaction failed due to a database deadlock.、InnerException=EDeadlock と同一。 Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | ExecuteInTxAsync_CreationDeadlockFailure_TranslatesException |
| UT-SV-SERVICEBASE-035 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Creation / Card） | CardNumberConflictException、Message=The generated card number already exists.、InnerException=ECard と同一。 Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | ExecuteInTxAsync_CreationCardFailure_TranslatesException |
| UT-SV-SERVICEBASE-036 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Creation / Email） | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EEmail と同一（SVB-02 修正後）。 Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 【改修確認：SVB-02】 | ExecuteInTxAsync_CreationEmailFailure_TranslatesException |
| UT-SV-SERVICEBASE-037 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Creation / Phone） | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EPhone と同一（SVB-02 修正後）。 Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 【改修確認：SVB-02】 | ExecuteInTxAsync_CreationPhoneFailure_TranslatesException |
| UT-SV-SERVICEBASE-038 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Creation / Db） | UnableToOperateDBException、Message=DB transaction failed.、InnerException=EDb と同一。 Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | ExecuteInTxAsync_CreationDbFailure_TranslatesException |
| UT-SV-SERVICEBASE-039 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Creation / Timeout） | UnableToOperateDBException、Message=DB transaction timed out.、InnerException=ETimeout と同一。 Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | ExecuteInTxAsync_CreationTimeoutFailure_TranslatesException |
| UT-SV-SERVICEBASE-040 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Creation / Other） | EOther と同一参照、元の送出箇所を StackTrace で確認。 Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | ExecuteInTxAsync_CreationOtherFailure_PropagatesOriginal |
| UT-SV-SERVICEBASE-041 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Creation / Cancellation） | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | ExecuteInTxAsync_CreationCancellationFailure_PropagatesOriginal |
| UT-SV-SERVICEBASE-042 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（例外フィルター不成立） | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_DifferentCustomerTable_TranslatesToGenericDbException |
| UT-SV-SERVICEBASE-043 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（例外フィルター不成立） | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_IncorrectCustomerTableCase_TranslatesToGenericDbException |
| UT-SV-SERVICEBASE-044 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（例外フィルター不成立） | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_UnknownCustomerConstraint_TranslatesToGenericDbException |
| UT-SV-SERVICEBASE-045 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（例外フィルター不成立） | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_UnrelatedUniqueViolation_TranslatesToGenericDbException |
| UT-SV-SERVICEBASE-046 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（例外フィルター不成立） | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_CardConstraintWrongSqlState_TranslatesToGenericDbException |
| UT-SV-SERVICEBASE-047 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（例外フィルター不成立） | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | ExecuteInTxAsync_CustomerConstraintWrongSqlState_TranslatesToGenericDbException |
| UT-SV-SERVICEBASE-048 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Commit / Db） | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 R は返さない。 Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | ExecuteInTxAsync_CommitDbFailure_RollsBackAndPreservesFailure |
| UT-SV-SERVICEBASE-049 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Commit / Timeout） | UnableToOperateDBException、Message=UT write timed out.、InnerException=ETimeout と同一。 R は返さない。 Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | ExecuteInTxAsync_CommitTimeoutFailure_RollsBackAndPreservesFailure |
| UT-SV-SERVICEBASE-050 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Commit / Other） | EOther と同一参照、元の送出箇所を StackTrace で確認。 R は返さない。 Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | ExecuteInTxAsync_CommitOtherFailure_RollsBackAndPreservesFailure |
| UT-SV-SERVICEBASE-051 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Commit / Deadlock） | DbDeadlockException、Message=UT write failed due to a database deadlock.、InnerException=EDeadlock と同一。 R は返さない。 Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | ExecuteInTxAsync_CommitDeadlockFailure_RollsBackAndPreservesFailure |
| UT-SV-SERVICEBASE-052 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Commit / Card） | CardNumberConflictException、Message=The generated card number already exists.、InnerException=ECard と同一。 R は返さない。 Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | ExecuteInTxAsync_CommitCardFailure_RollsBackAndPreservesFailure |
| UT-SV-SERVICEBASE-053 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Commit / Email） | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EEmail と同一（SVB-02 修正後）。 R は返さない。 Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 【改修確認：SVB-02】 | ExecuteInTxAsync_CommitEmailFailure_RollsBackAndPreservesFailure |
| UT-SV-SERVICEBASE-054 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Rollback 失敗） | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 ERollback/ELog に置換されない。 Create(true)→Action(DA)→Rollback→L.Log(Rollback, ERollback, UT write)→Dispose。Commit 0回、ログ要求1件。 【改修確認：SVB-01】 | ExecuteInTxAsync_DbActionRollbackFailure_PreservesPrimaryException |
| UT-SV-SERVICEBASE-055 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Rollback 失敗＋ログ失敗） | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 ERollback/ELog に置換されない。 Create(true)→Action(DA)→Rollback→L.Log(Rollback, ERollback, UT write)→Dispose。Commit 0回、ログ要求1件。 【改修確認：SVB-01】 | ExecuteInTxAsync_DbActionRollbackAndLoggerFailure_PreservesPrimaryException |
| UT-SV-SERVICEBASE-056 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Rollback 失敗） | EOther と同一参照、元の送出箇所を StackTrace で確認。 ERollback/ELog に置換されない。 Create(true)→Action(DA)→Rollback→L.Log(Rollback, ERollback, UT write)→Dispose。Commit 0回、ログ要求1件。 【改修確認：SVB-01】 | ExecuteInTxAsync_OtherActionRollbackFailure_PreservesPrimaryException |
| UT-SV-SERVICEBASE-057 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Rollback 失敗＋ログ失敗） | EOther と同一参照、元の送出箇所を StackTrace で確認。 ERollback/ELog に置換されない。 Create(true)→Action(DA)→Rollback→L.Log(Rollback, ERollback, UT write)→Dispose。Commit 0回、ログ要求1件。 【改修確認：SVB-01】 | ExecuteInTxAsync_OtherActionRollbackAndLoggerFailure_PreservesPrimaryException |
| UT-SV-SERVICEBASE-058 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（Success / Dispose 失敗） | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 Create(false)→Action(DA)→Dispose→L.Log(Dispose, EDispose, UT query)。Commit/Rollback 0回。ログ要求1件。 【改修確認：SVB-03】 | ExecuteDbAsync_SuccessDisposeFailure_PreservesOutcome |
| UT-SV-SERVICEBASE-059 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（Success / Dispose 失敗＋ログ失敗） | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 Create(false)→Action(DA)→Dispose→L.Log(Dispose, EDispose, UT query)。Commit/Rollback 0回。ログ要求1件。 【改修確認：SVB-03】 | ExecuteDbAsync_SuccessDisposeAndLoggerFailure_PreservesOutcome |
| UT-SV-SERVICEBASE-060 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（DbFailure / Dispose 失敗） | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 Create(false)→Action(DA)→Dispose→L.Log(Dispose, EDispose, UT query)。Commit/Rollback 0回。ログ要求1件。 【改修確認：SVB-03】 | ExecuteDbAsync_DbFailureDisposeFailure_PreservesOutcome |
| UT-SV-SERVICEBASE-061 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（DbFailure / Dispose 失敗＋ログ失敗） | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 Create(false)→Action(DA)→Dispose→L.Log(Dispose, EDispose, UT query)。Commit/Rollback 0回。ログ要求1件。 【改修確認：SVB-03】 | ExecuteDbAsync_DbFailureDisposeAndLoggerFailure_PreservesOutcome |
| UT-SV-SERVICEBASE-062 | ServiceBase | `ExecuteDbAsync<T>` | 異常系（OtherFailure / Dispose 失敗） | EOther と同一参照、元の送出箇所を StackTrace で確認。 Dispose/ログ例外に置換されない。 Create(false)→Action(DA)→Dispose→L.Log(Dispose, EDispose, UT query)。Commit/Rollback 0回。ログ要求1件。 【改修確認：SVB-03】 | ExecuteDbAsync_OtherFailureDisposeFailure_PreservesOutcome |
| UT-SV-SERVICEBASE-063 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Success / Dispose 失敗） | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 Create(true)→Action(DA)→Commit→Dispose→L.Log(Dispose, EDispose, UT write)。Rollback 0回。ログ要求1件。 【改修確認：SVB-03】 | ExecuteInTxAsync_SuccessDisposeFailure_PreservesOutcome |
| UT-SV-SERVICEBASE-064 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（Success / Dispose 失敗＋ログ失敗） | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 Create(true)→Action(DA)→Commit→Dispose→L.Log(Dispose, EDispose, UT write)。Rollback 0回。ログ要求1件。 【改修確認：SVB-03】 | ExecuteInTxAsync_SuccessDisposeAndLoggerFailure_PreservesOutcome |
| UT-SV-SERVICEBASE-065 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（DbFailure / Dispose 失敗） | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 Create(true)→Action(DA)→Rollback→Dispose→L.Log(Dispose, EDispose, UT write)。Commit 0回。ログ要求1件。 【改修確認：SVB-03】 | ExecuteInTxAsync_DbFailureDisposeFailure_PreservesOutcome |
| UT-SV-SERVICEBASE-066 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（DbFailure / Dispose 失敗＋ログ失敗） | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 Create(true)→Action(DA)→Rollback→Dispose→L.Log(Dispose, EDispose, UT write)。Commit 0回。ログ要求1件。 【改修確認：SVB-03】 | ExecuteInTxAsync_DbFailureDisposeAndLoggerFailure_PreservesOutcome |
| UT-SV-SERVICEBASE-067 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（OtherFailure / Dispose 失敗） | EOther と同一参照、元の送出箇所を StackTrace で確認。 Dispose/ログ例外に置換されない。 Create(true)→Action(DA)→Rollback→Dispose→L.Log(Dispose, EDispose, UT write)。Commit 0回。ログ要求1件。 【改修確認：SVB-03】 | ExecuteInTxAsync_OtherFailureDisposeFailure_PreservesOutcome |
| UT-SV-SERVICEBASE-068 | ServiceBase | `ExecuteInTxAsync<T>` | 異常系（複合後処理失敗） | DbDeadlockException、Message=UT write failed due to a database deadlock.、InnerException=EDeadlock と同一。 後処理例外に置換されない。 Create(true)→Action(DA)→Rollback→L.Log(Rollback, ERollback, UT write)→Dispose→L.Log(Dispose, EDispose, UT write)。Commit 0回、ログ要求2件。 【改修確認：SVB-01・SVB-03】 | ExecuteInTxAsync_RollbackDisposeAndLoggerFail_PreservesPrimaryException |

合計：68件（既存契約46件、指摘対応後の期待値を含む22件）。全件合格。別モジュールの CustomerOperationException 追加1件は含まない。

### 4.1 テストケースの管理方法

SERVICEBASE をモジュール略称とし、方針書 10.4 に従って個別の [Fact] を実装する。ID とメソッド名は1対1対応。各ケースの結果は結果報告書で管理する。指摘対応後の期待値は改修後のコードで検証し、全68件の合格を確認した。

## 5. テストケース詳細

### 5.1 UT-SV-SERVICEBASE-001：正常系（依存先保持）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | Constructor |
| テスト観点 | 正常系（依存先保持） |
| 検証目的・仕様根拠 | 生成成功。派生テストクラスから参照できる _connectionFactory は F と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `Constructor_ValidDependencies_UsesProvidedFactoryAndLogger` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | F、L を指定して生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | F、L を指定して生成。 特記のない呼出しは許可しない。 |

#### Act：実行内容

sut を生成する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 生成成功。派生テストクラスから参照できる _connectionFactory は F と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | 生成時点では F.GetConnection、ログ要求なし。L の実利用は007で間接検証。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.2 UT-SV-SERVICEBASE-002：異常系（null factory）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（null factory） |
| 検証目的・仕様根拠 | ArgumentNullException、ParamName=connectionFactory。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `Constructor_NullFactory_ThrowsArgumentNullException` |
| 設計状態 | 改修後 UT 合格（SVB-04） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | factory=null、L は有効。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | factory=null、L は有効。 特記のない呼出しは許可しない。 |

#### Act：実行内容

sut の生成。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ArgumentNullException、ParamName=connectionFactory。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | ログ要求なし。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.3 UT-SV-SERVICEBASE-003：異常系（null logger）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（null logger） |
| 検証目的・仕様根拠 | ArgumentNullException、ParamName=rollbackLogger。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `Constructor_NullLogger_ThrowsArgumentNullException` |
| 設計状態 | 改修後 UT 合格（SVB-04） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | F は Strict、logger=null。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | F は Strict、logger=null。 特記のない呼出しは許可しない。 |

#### Act：実行内容

sut の生成。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ArgumentNullException、ParamName=rollbackLogger。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F.GetConnection 0回。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.4 UT-SV-SERVICEBASE-004：正常系（既定値）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | CreateConnectionAsync |
| テスト観点 | 正常系（既定値） |
| 検証目的・仕様根拠 | DataAccess 実型、DbConnection=C 同一参照、UseTransaction=false、DbTransaction=null。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `CreateConnectionAsync_Default_CreatesNonTransactionalDataAccess` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 実基底メソッドを使用。F.GetConnection→C、C.Open 成功。BeginTransaction は Setup しない。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 実基底メソッドを使用。F.GetConnection→C、C.Open 成功。BeginTransaction は Setup しない。 特記のない呼出しは許可しない。 |

#### Act：実行内容

基底 CreateConnectionAsync() を呼び出し await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | DataAccess 実型、DbConnection=C 同一参照、UseTransaction=false、DbTransaction=null。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F.GetConnection→C.Open。各1回。生成時 Commit/Rollback/Dispose 0回。検証後に別途解放。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.5 UT-SV-SERVICEBASE-005：正常系（明示 false）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | CreateConnectionAsync |
| テスト観点 | 正常系（明示 false） |
| 検証目的・仕様根拠 | DataAccess 実型、DbConnection=C 同一参照、UseTransaction=false、DbTransaction=null。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `CreateConnectionAsync_False_CreatesNonTransactionalDataAccess` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 実基底メソッドを使用。F.GetConnection→C、C.Open 成功。BeginTransaction は Setup しない。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 実基底メソッドを使用。F.GetConnection→C、C.Open 成功。BeginTransaction は Setup しない。 特記のない呼出しは許可しない。 |

#### Act：実行内容

基底 CreateConnectionAsync(false) を呼び出し await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | DataAccess 実型、DbConnection=C 同一参照、UseTransaction=false、DbTransaction=null。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F.GetConnection→C.Open。各1回。生成時 Commit/Rollback/Dispose 0回。検証後に別途解放。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.6 UT-SV-SERVICEBASE-006：正常系（明示 true）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | CreateConnectionAsync |
| テスト観点 | 正常系（明示 true） |
| 検証目的・仕様根拠 | DataAccess 実型、DbConnection=C 同一参照、UseTransaction=true、DbTransaction=TX 同一参照。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `CreateConnectionAsync_True_CreatesTransactionalDataAccess` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 実基底メソッドを使用。F.GetConnection→C、C.Open 成功。C.BeginTransaction(ReadCommitted)→TX。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 実基底メソッドを使用。F.GetConnection→C、C.Open 成功。C.BeginTransaction(ReadCommitted)→TX。 特記のない呼出しは許可しない。 |

#### Act：実行内容

基底 CreateConnectionAsync(true) を呼び出し await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | DataAccess 実型、DbConnection=C 同一参照、UseTransaction=true、DbTransaction=TX 同一参照。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F.GetConnection→C.Open→C.BeginTransaction(ReadCommitted)。各1回。生成時 Commit/Rollback/Dispose 0回。検証後に別途解放。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.7 UT-SV-SERVICEBASE-007：正常系（ILogger 引渡し）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | CreateConnectionAsync |
| テスト観点 | 正常系（ILogger 引渡し） |
| 検証目的・仕様根拠 | 生成成功、Dispose 正常終了。L に DataAccess の既存 cleanup log が記録される。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `CreateConnectionAsync_ConnectionCleanupFails_UsesProvidedLogger` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 基底実装。F.GetConnection→C、C.Open 成功、C.Dispose が EDispose を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 基底実装。F.GetConnection→C、C.Open 成功、C.Dispose が EDispose を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

基底 CreateConnectionAsync() の戻り値を取得し、戻り値.Dispose() を1回実行。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 生成成功、Dispose 正常終了。L に DataAccess の既存 cleanup log が記録される。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F.GetConnection→C.Open→C.Dispose→L.Log。Error、Exception=EDispose、Component=DataAccess、Operation=Dispose、Resource=Connection、OriginalFormat は既存 DataAccess 契約。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.8 UT-SV-SERVICEBASE-008：異常系（接続工場）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | CreateConnectionAsync |
| テスト観点 | 異常系（接続工場） |
| 検証目的・仕様根拠 | EOther と同一例外参照。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `CreateConnectionAsync_FactoryThrows_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 基底実装。F.GetConnection が EOther を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 基底実装。F.GetConnection が EOther を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

基底 CreateConnectionAsync() を呼び出し await。同期送出も捕捉できる async ラムダを使用。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EOther と同一例外参照。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F.GetConnection 1回。接続未取得、C.Open/Dispose、ログ要求なし。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.9 UT-SV-SERVICEBASE-009：異常系（Open 失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | CreateConnectionAsync |
| テスト観点 | 異常系（Open 失敗） |
| 検証目的・仕様根拠 | EDb と同一参照。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `CreateConnectionAsync_OpenFails_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | F.GetConnection→C、C.Open が EDb を送出、C.Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | F.GetConnection→C、C.Open が EDb を送出、C.Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

基底 CreateConnectionAsync(false) を呼び出し await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EDb と同一参照。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F.GetConnection→C.Open→C.Dispose。BeginTransaction、ログ要求なし。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.10 UT-SV-SERVICEBASE-010：異常系（BeginTransaction 失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | CreateConnectionAsync |
| テスト観点 | 異常系（BeginTransaction 失敗） |
| 検証目的・仕様根拠 | EDb と同一参照。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `CreateConnectionAsync_BeginTransactionFails_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | F.GetConnection→C、C.Open 成功、C.BeginTransaction(ReadCommitted) が EDb を送出、C.Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | F.GetConnection→C、C.Open 成功、C.BeginTransaction(ReadCommitted) が EDb を送出、C.Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

基底 CreateConnectionAsync(true) を呼び出し await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EDb と同一参照。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F.GetConnection→C.Open→C.BeginTransaction(ReadCommitted)→C.Dispose。ログ要求なし。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.11 UT-SV-SERVICEBASE-011：正常系（結果・非同期完了待ち）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 正常系（結果・非同期完了待ち） |
| 検証目的・仕様根拠 | R と同一参照。Action 完了前に戻らない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_ActionCompletes_ReturnsResultAndDisposes` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 置換 Create(false)→DA。Action は DA を記録し未完了 `TaskCompletionSource<R>` を返す。DA.Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 置換 Create(false)→DA。Action は DA を記録し未完了 `TaskCompletionSource<R>` を返す。DA.Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

sut の非トランザクション操作を開始。Action 開始を待機、未完了であることと後処理未実行を確認後、TCS に R を設定し await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | R と同一参照。Action 完了前に戻らない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.12 UT-SV-SERVICEBASE-012：異常系（Action / Db）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（Action / Db） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_ActionDbFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 置換 Create(false)→DA、Action が EDb を送出、Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 置換 Create(false)→DA、Action が EDb を送出、Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.13 UT-SV-SERVICEBASE-013：異常系（Action / Timeout）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（Action / Timeout） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT query timed out.、InnerException=ETimeout と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_ActionTimeoutFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 置換 Create(false)→DA、Action が ETimeout を送出、Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 置換 Create(false)→DA、Action が ETimeout を送出、Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT query timed out.、InnerException=ETimeout と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.14 UT-SV-SERVICEBASE-014：異常系（Action / Other）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（Action / Other） |
| 検証目的・仕様根拠 | EOther と同一参照、元の送出箇所を StackTrace で確認。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_ActionOtherFailure_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 置換 Create(false)→DA、Action が EOther を送出、Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 置換 Create(false)→DA、Action が EOther を送出、Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EOther と同一参照、元の送出箇所を StackTrace で確認。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.15 UT-SV-SERVICEBASE-015：異常系（Action / Cancellation）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（Action / Cancellation） |
| 検証目的・仕様根拠 | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_ActionCancellationFailure_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 置換 Create(false)→DA、Action が ECancel を送出、Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 置換 Create(false)→DA、Action が ECancel を送出、Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.16 UT-SV-SERVICEBASE-016：異常系（Creation / Db）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（Creation / Db） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=DB operation failed.、InnerException=EDb と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_CreationDbFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 置換 Create(false) が EDb を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 置換 Create(false) が EDb を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=DB operation failed.、InnerException=EDb と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.17 UT-SV-SERVICEBASE-017：異常系（Creation / Timeout）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（Creation / Timeout） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=DB operation timed out.、InnerException=ETimeout と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_CreationTimeoutFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 置換 Create(false) が ETimeout を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 置換 Create(false) が ETimeout を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=DB operation timed out.、InnerException=ETimeout と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.18 UT-SV-SERVICEBASE-018：異常系（Creation / Other）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（Creation / Other） |
| 検証目的・仕様根拠 | EOther と同一参照、元の送出箇所を StackTrace で確認。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_CreationOtherFailure_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 置換 Create(false) が EOther を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 置換 Create(false) が EOther を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EOther と同一参照、元の送出箇所を StackTrace で確認。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.19 UT-SV-SERVICEBASE-019：異常系（Creation / Cancellation）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（Creation / Cancellation） |
| 検証目的・仕様根拠 | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_CreationCancellationFailure_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 置換 Create(false) が ECancel を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | 置換 Create(false) が ECancel を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.20 UT-SV-SERVICEBASE-020：異常系（非トランザクションの PostgreSQL 固有例外）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（非トランザクションの PostgreSQL 固有例外） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT query failed.、InnerException=EDeadlock（DbDeadlockException に変換しない）。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_PostgresDeadlock_TranslatesToGenericDbException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(false)→DA、Action が EDeadlock を送出、Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(false)→DA、Action が EDeadlock を送出、Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT query failed.、InnerException=EDeadlock（DbDeadlockException に変換しない）。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.21 UT-SV-SERVICEBASE-021：正常系（戻り値なし）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | ExecuteDbAsync（非ジェネリック） |
| テスト観点 | 正常系（戻り値なし） |
| 検証目的・仕様根拠 | 正常終了。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_VoidAction_SucceedsAndDisposes` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(false)→DA、非ジェネリック Action 正常終了、Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(false)→DA、非ジェネリック Action 正常終了、Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

ExecuteDbAsync(`Func<IDataAccess, Task>`) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 正常終了。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.22 UT-SV-SERVICEBASE-022：異常系（戻り値なし・名前伝達）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | ExecuteDbAsync（非ジェネリック） |
| テスト観点 | 異常系（戻り値なし・名前伝達） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_VoidActionDbFailure_TranslatesWithCustomName` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(false)→DA、非ジェネリック Action が EDb を送出、Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(false)→DA、非ジェネリック Action が EDb を送出、Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

非ジェネリック ExecuteDbAsync(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose。Commit/Rollback 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.23 UT-SV-SERVICEBASE-023：正常系（結果・非同期完了待ち）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 正常系（結果・非同期完了待ち） |
| 検証目的・仕様根拠 | R と同一参照。Action 完了前に Commit しない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_ActionCompletes_CommitsThenReturnsResult` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA。Action は未完了 `TCS<R>` を返す。Commit/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA。Action は未完了 `TCS<R>` を返す。Commit/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

開始後 Action 開始を待機。TCS 完了前の Commit/Dispose 未実行を確認し、R を設定して await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | R と同一参照。Action 完了前に Commit しない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Commit→Dispose、Rollback 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.24 UT-SV-SERVICEBASE-024：正常系（戻り値なし）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | ExecuteInTxAsync（非ジェネリック） |
| テスト観点 | 正常系（戻り値なし） |
| 検証目的・仕様根拠 | 正常終了。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_VoidAction_CommitsAndDisposes` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA。非ジェネリック Action、Commit、Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA。非ジェネリック Action、Commit、Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

非ジェネリック ExecuteInTxAsync(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 正常終了。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Commit→Dispose。Rollback 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.25 UT-SV-SERVICEBASE-025：異常系（戻り値なし・名前伝達）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | ExecuteInTxAsync（非ジェネリック） |
| テスト観点 | 異常系（戻り値なし・名前伝達） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write timed out.、InnerException=ETimeout と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_VoidActionTimeout_RollsBackAndTranslates` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、非ジェネリック Action が ETimeout、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、非ジェネリック Action が ETimeout、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

非ジェネリック ExecuteInTxAsync(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write timed out.、InnerException=ETimeout と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.26 UT-SV-SERVICEBASE-026：異常系（Action / Deadlock）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Action / Deadlock） |
| 検証目的・仕様根拠 | DbDeadlockException、Message=UT write failed due to a database deadlock.、InnerException=EDeadlock と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_ActionDeadlockFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EDeadlock を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EDeadlock を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | DbDeadlockException、Message=UT write failed due to a database deadlock.、InnerException=EDeadlock と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.27 UT-SV-SERVICEBASE-027：異常系（Action / Card）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Action / Card） |
| 検証目的・仕様根拠 | CardNumberConflictException、Message=The generated card number already exists.、InnerException=ECard と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_ActionCardFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が ECard を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が ECard を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | CardNumberConflictException、Message=The generated card number already exists.、InnerException=ECard と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.28 UT-SV-SERVICEBASE-028：異常系（Action / Email）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Action / Email） |
| 検証目的・仕様根拠 | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EEmail と同一（SVB-02 修正後）。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_ActionEmailFailure_TranslatesException` |
| 設計状態 | 改修後 UT 合格（SVB-02） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EEmail を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EEmail を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EEmail と同一（SVB-02 修正後）。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.29 UT-SV-SERVICEBASE-029：異常系（Action / Phone）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Action / Phone） |
| 検証目的・仕様根拠 | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EPhone と同一（SVB-02 修正後）。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_ActionPhoneFailure_TranslatesException` |
| 設計状態 | 改修後 UT 合格（SVB-02） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EPhone を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EPhone を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EPhone と同一（SVB-02 修正後）。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.30 UT-SV-SERVICEBASE-030：異常系（Action / Db）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Action / Db） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_ActionDbFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EDb を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EDb を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.31 UT-SV-SERVICEBASE-031：異常系（Action / Timeout）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Action / Timeout） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write timed out.、InnerException=ETimeout と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_ActionTimeoutFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が ETimeout を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が ETimeout を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write timed out.、InnerException=ETimeout と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.32 UT-SV-SERVICEBASE-032：異常系（Action / Other）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Action / Other） |
| 検証目的・仕様根拠 | EOther と同一参照、元の送出箇所を StackTrace で確認。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_ActionOtherFailure_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EOther を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EOther を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EOther と同一参照、元の送出箇所を StackTrace で確認。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.33 UT-SV-SERVICEBASE-033：異常系（Action / Cancellation）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Action / Cancellation） |
| 検証目的・仕様根拠 | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_ActionCancellationFailure_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が ECancel を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が ECancel を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.34 UT-SV-SERVICEBASE-034：異常系（Creation / Deadlock）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Creation / Deadlock） |
| 検証目的・仕様根拠 | DbDeadlockException、Message=DB transaction failed due to a database deadlock.、InnerException=EDeadlock と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CreationDeadlockFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true) が EDeadlock を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true) が EDeadlock を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | DbDeadlockException、Message=DB transaction failed due to a database deadlock.、InnerException=EDeadlock と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.35 UT-SV-SERVICEBASE-035：異常系（Creation / Card）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Creation / Card） |
| 検証目的・仕様根拠 | CardNumberConflictException、Message=The generated card number already exists.、InnerException=ECard と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CreationCardFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true) が ECard を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true) が ECard を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | CardNumberConflictException、Message=The generated card number already exists.、InnerException=ECard と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.36 UT-SV-SERVICEBASE-036：異常系（Creation / Email）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Creation / Email） |
| 検証目的・仕様根拠 | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EEmail と同一（SVB-02 修正後）。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CreationEmailFailure_TranslatesException` |
| 設計状態 | 改修後 UT 合格（SVB-02） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true) が EEmail を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true) が EEmail を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EEmail と同一（SVB-02 修正後）。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.37 UT-SV-SERVICEBASE-037：異常系（Creation / Phone）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Creation / Phone） |
| 検証目的・仕様根拠 | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EPhone と同一（SVB-02 修正後）。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CreationPhoneFailure_TranslatesException` |
| 設計状態 | 改修後 UT 合格（SVB-02） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true) が EPhone を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true) が EPhone を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EPhone と同一（SVB-02 修正後）。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.38 UT-SV-SERVICEBASE-038：異常系（Creation / Db）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Creation / Db） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=DB transaction failed.、InnerException=EDb と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CreationDbFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true) が EDb を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true) が EDb を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=DB transaction failed.、InnerException=EDb と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.39 UT-SV-SERVICEBASE-039：異常系（Creation / Timeout）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Creation / Timeout） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=DB transaction timed out.、InnerException=ETimeout と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CreationTimeoutFailure_TranslatesException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true) が ETimeout を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true) が ETimeout を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=DB transaction timed out.、InnerException=ETimeout と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.40 UT-SV-SERVICEBASE-040：異常系（Creation / Other）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Creation / Other） |
| 検証目的・仕様根拠 | EOther と同一参照、元の送出箇所を StackTrace で確認。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CreationOtherFailure_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true) が EOther を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true) が EOther を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EOther と同一参照、元の送出箇所を StackTrace で確認。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.41 UT-SV-SERVICEBASE-041：異常系（Creation / Cancellation）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Creation / Cancellation） |
| 検証目的・仕様根拠 | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CreationCancellationFailure_PropagatesOriginal` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true) が ECancel を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true) が ECancel を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action) を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | OperationCanceledException（ECancel）、同一 CancellationToken、取消しが分類変更されず伝播。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true) のみ。Action、Commit/Rollback/Dispose、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.42 UT-SV-SERVICEBASE-042：異常系（例外フィルター不成立）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（例外フィルター不成立） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_DifferentCustomerTable_TranslatesToGenericDbException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA。PostgresException P（SqlState=UniqueViolation、TableName=OtherTable、ConstraintName=uk_email）を Action が送出。Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA。PostgresException P（SqlState=UniqueViolation、TableName=OtherTable、ConstraintName=uk_email）を Action が送出。Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.43 UT-SV-SERVICEBASE-043：異常系（例外フィルター不成立）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（例外フィルター不成立） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_IncorrectCustomerTableCase_TranslatesToGenericDbException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA。PostgresException P（SqlState=UniqueViolation、TableName=customers、ConstraintName=uk_email）を Action が送出。Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA。PostgresException P（SqlState=UniqueViolation、TableName=customers、ConstraintName=uk_email）を Action が送出。Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.44 UT-SV-SERVICEBASE-044：異常系（例外フィルター不成立）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（例外フィルター不成立） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_UnknownCustomerConstraint_TranslatesToGenericDbException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA。PostgresException P（SqlState=UniqueViolation、TableName=Customers、ConstraintName=uk_other）を Action が送出。Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA。PostgresException P（SqlState=UniqueViolation、TableName=Customers、ConstraintName=uk_other）を Action が送出。Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.45 UT-SV-SERVICEBASE-045：異常系（例外フィルター不成立）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（例外フィルター不成立） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_UnrelatedUniqueViolation_TranslatesToGenericDbException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA。PostgresException P（SqlState=UniqueViolation、TableName=Accounts、ConstraintName=uk_account_other）を Action が送出。Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA。PostgresException P（SqlState=UniqueViolation、TableName=Accounts、ConstraintName=uk_account_other）を Action が送出。Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.46 UT-SV-SERVICEBASE-046：異常系（例外フィルター不成立）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（例外フィルター不成立） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CardConstraintWrongSqlState_TranslatesToGenericDbException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA。PostgresException P（SqlState=ForeignKeyViolation、TableName=Cards、ConstraintName=uk_card_number）を Action が送出。Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA。PostgresException P（SqlState=ForeignKeyViolation、TableName=Cards、ConstraintName=uk_card_number）を Action が送出。Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.47 UT-SV-SERVICEBASE-047：異常系（例外フィルター不成立）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（例外フィルター不成立） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CustomerConstraintWrongSqlState_TranslatesToGenericDbException` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA。PostgresException P（SqlState=ForeignKeyViolation、TableName=Customers、ConstraintName=uk_phone）を Action が送出。Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA。PostgresException P（SqlState=ForeignKeyViolation、TableName=Customers、ConstraintName=uk_phone）を Action が送出。Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=P と同一。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose。Commit 0回、ログ0件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.48 UT-SV-SERVICEBASE-048：異常系（Commit / Db）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Commit / Db） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 R は返さない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CommitDbFailure_RollsBackAndPreservesFailure` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action→R、DA.Commit が EDb を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action→R、DA.Commit が EDb を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 R は返さない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.49 UT-SV-SERVICEBASE-049：異常系（Commit / Timeout）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Commit / Timeout） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write timed out.、InnerException=ETimeout と同一。 R は返さない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CommitTimeoutFailure_RollsBackAndPreservesFailure` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action→R、DA.Commit が ETimeout を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action→R、DA.Commit が ETimeout を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write timed out.、InnerException=ETimeout と同一。 R は返さない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.50 UT-SV-SERVICEBASE-050：異常系（Commit / Other）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Commit / Other） |
| 検証目的・仕様根拠 | EOther と同一参照、元の送出箇所を StackTrace で確認。 R は返さない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CommitOtherFailure_RollsBackAndPreservesFailure` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action→R、DA.Commit が EOther を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action→R、DA.Commit が EOther を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EOther と同一参照、元の送出箇所を StackTrace で確認。 R は返さない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.51 UT-SV-SERVICEBASE-051：異常系（Commit / Deadlock）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Commit / Deadlock） |
| 検証目的・仕様根拠 | DbDeadlockException、Message=UT write failed due to a database deadlock.、InnerException=EDeadlock と同一。 R は返さない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CommitDeadlockFailure_RollsBackAndPreservesFailure` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action→R、DA.Commit が EDeadlock を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action→R、DA.Commit が EDeadlock を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | DbDeadlockException、Message=UT write failed due to a database deadlock.、InnerException=EDeadlock と同一。 R は返さない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.52 UT-SV-SERVICEBASE-052：異常系（Commit / Card）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Commit / Card） |
| 検証目的・仕様根拠 | CardNumberConflictException、Message=The generated card number already exists.、InnerException=ECard と同一。 R は返さない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CommitCardFailure_RollsBackAndPreservesFailure` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action→R、DA.Commit が ECard を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action→R、DA.Commit が ECard を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | CardNumberConflictException、Message=The generated card number already exists.、InnerException=ECard と同一。 R は返さない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.53 UT-SV-SERVICEBASE-053：異常系（Commit / Email）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Commit / Email） |
| 検証目的・仕様根拠 | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EEmail と同一（SVB-02 修正後）。 R は返さない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_CommitEmailFailure_RollsBackAndPreservesFailure` |
| 設計状態 | 改修後 UT 合格（SVB-02） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action→R、DA.Commit が EEmail を送出、Rollback/Dispose 成功。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action→R、DA.Commit が EEmail を送出、Rollback/Dispose 成功。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | CustomerOperationException、ErrorCode=DuplicateCustomer、Message=The phone number or email address is already registered.、InnerException=EEmail と同一（SVB-02 修正後）。 R は返さない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Commit→Rollback→Dispose。ログ0件。実 DB での取消し成功を意味しない。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.54 UT-SV-SERVICEBASE-054：異常系（Rollback 失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Rollback 失敗） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 ERollback/ELog に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_DbActionRollbackFailure_PreservesPrimaryException` |
| 設計状態 | 改修後 UT 合格（SVB-01） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EDb、Rollback が ERollback を送出、Dispose 成功。L は記録し正常終了。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EDb、Rollback が ERollback を送出、Dispose 成功。L は記録し正常終了。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 ERollback/ELog に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→L.Log(Rollback, ERollback, UT write)→Dispose。Commit 0回、ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.55 UT-SV-SERVICEBASE-055：異常系（Rollback 失敗＋ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Rollback 失敗＋ログ失敗） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 ERollback/ELog に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_DbActionRollbackAndLoggerFailure_PreservesPrimaryException` |
| 設計状態 | 改修後 UT 合格（SVB-01） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EDb、Rollback が ERollback を送出、Dispose 成功。L は記録後 ELog を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EDb、Rollback が ERollback を送出、Dispose 成功。L は記録後 ELog を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 ERollback/ELog に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→L.Log(Rollback, ERollback, UT write)→Dispose。Commit 0回、ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.56 UT-SV-SERVICEBASE-056：異常系（Rollback 失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Rollback 失敗） |
| 検証目的・仕様根拠 | EOther と同一参照、元の送出箇所を StackTrace で確認。 ERollback/ELog に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_OtherActionRollbackFailure_PreservesPrimaryException` |
| 設計状態 | 改修後 UT 合格（SVB-01） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EOther、Rollback が ERollback を送出、Dispose 成功。L は記録し正常終了。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EOther、Rollback が ERollback を送出、Dispose 成功。L は記録し正常終了。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EOther と同一参照、元の送出箇所を StackTrace で確認。 ERollback/ELog に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→L.Log(Rollback, ERollback, UT write)→Dispose。Commit 0回、ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.57 UT-SV-SERVICEBASE-057：異常系（Rollback 失敗＋ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Rollback 失敗＋ログ失敗） |
| 検証目的・仕様根拠 | EOther と同一参照、元の送出箇所を StackTrace で確認。 ERollback/ELog に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_OtherActionRollbackAndLoggerFailure_PreservesPrimaryException` |
| 設計状態 | 改修後 UT 合格（SVB-01） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EOther、Rollback が ERollback を送出、Dispose 成功。L は記録後 ELog を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EOther、Rollback が ERollback を送出、Dispose 成功。L は記録後 ELog を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EOther と同一参照、元の送出箇所を StackTrace で確認。 ERollback/ELog に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→L.Log(Rollback, ERollback, UT write)→Dispose。Commit 0回、ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.58 UT-SV-SERVICEBASE-058：異常系（Success / Dispose 失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（Success / Dispose 失敗） |
| 検証目的・仕様根拠 | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_SuccessDisposeFailure_PreservesOutcome` |
| 設計状態 | 改修後 UT 合格（SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(false)→DA、Action が R を返す。DA.Dispose が EDispose を送出。L は記録し正常終了。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(false)→DA、Action が R を返す。DA.Dispose が EDispose を送出。L は記録し正常終了。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose→L.Log(Dispose, EDispose, UT query)。Commit/Rollback 0回。ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.59 UT-SV-SERVICEBASE-059：異常系（Success / Dispose 失敗＋ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（Success / Dispose 失敗＋ログ失敗） |
| 検証目的・仕様根拠 | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_SuccessDisposeAndLoggerFailure_PreservesOutcome` |
| 設計状態 | 改修後 UT 合格（SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(false)→DA、Action が R を返す。DA.Dispose が EDispose を送出。L は記録後 ELog を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(false)→DA、Action が R を返す。DA.Dispose が EDispose を送出。L は記録後 ELog を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose→L.Log(Dispose, EDispose, UT query)。Commit/Rollback 0回。ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.60 UT-SV-SERVICEBASE-060：異常系（DbFailure / Dispose 失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（DbFailure / Dispose 失敗） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_DbFailureDisposeFailure_PreservesOutcome` |
| 設計状態 | 改修後 UT 合格（SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(false)→DA、Action が EDb を送出。DA.Dispose が EDispose を送出。L は記録し正常終了。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(false)→DA、Action が EDb を送出。DA.Dispose が EDispose を送出。L は記録し正常終了。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose→L.Log(Dispose, EDispose, UT query)。Commit/Rollback 0回。ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.61 UT-SV-SERVICEBASE-061：異常系（DbFailure / Dispose 失敗＋ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（DbFailure / Dispose 失敗＋ログ失敗） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_DbFailureDisposeAndLoggerFailure_PreservesOutcome` |
| 設計状態 | 改修後 UT 合格（SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(false)→DA、Action が EDb を送出。DA.Dispose が EDispose を送出。L は記録後 ELog を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(false)→DA、Action が EDb を送出。DA.Dispose が EDispose を送出。L は記録後 ELog を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT query failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose→L.Log(Dispose, EDispose, UT query)。Commit/Rollback 0回。ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.62 UT-SV-SERVICEBASE-062：異常系（OtherFailure / Dispose 失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteDbAsync<T>` |
| テスト観点 | 異常系（OtherFailure / Dispose 失敗） |
| 検証目的・仕様根拠 | EOther と同一参照、元の送出箇所を StackTrace で確認。 Dispose/ログ例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteDbAsync_OtherFailureDisposeFailure_PreservesOutcome` |
| 設計状態 | 改修後 UT 合格（SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(false)→DA、Action が EOther を送出。DA.Dispose が EDispose を送出。L は記録し正常終了。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(false)→DA、Action が EOther を送出。DA.Dispose が EDispose を送出。L は記録し正常終了。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteDbAsync<T>`(Action, "UT query") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EOther と同一参照、元の送出箇所を StackTrace で確認。 Dispose/ログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(false)→Action(DA)→Dispose→L.Log(Dispose, EDispose, UT query)。Commit/Rollback 0回。ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.63 UT-SV-SERVICEBASE-063：異常系（Success / Dispose 失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Success / Dispose 失敗） |
| 検証目的・仕様根拠 | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_SuccessDisposeFailure_PreservesOutcome` |
| 設計状態 | 改修後 UT 合格（SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が R を返す。Commit 成功。DA.Dispose が EDispose を送出。L は記録し正常終了。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が R を返す。Commit 成功。DA.Dispose が EDispose を送出。L は記録し正常終了。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Commit→Dispose→L.Log(Dispose, EDispose, UT write)。Rollback 0回。ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.64 UT-SV-SERVICEBASE-064：異常系（Success / Dispose 失敗＋ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（Success / Dispose 失敗＋ログ失敗） |
| 検証目的・仕様根拠 | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_SuccessDisposeAndLoggerFailure_PreservesOutcome` |
| 設計状態 | 改修後 UT 合格（SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が R を返す。Commit 成功。DA.Dispose が EDispose を送出。L は記録後 ELog を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が R を返す。Commit 成功。DA.Dispose が EDispose を送出。L は記録後 ELog を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | R と同一参照、正常終了。 Dispose/ログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Commit→Dispose→L.Log(Dispose, EDispose, UT write)。Rollback 0回。ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.65 UT-SV-SERVICEBASE-065：異常系（DbFailure / Dispose 失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（DbFailure / Dispose 失敗） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_DbFailureDisposeFailure_PreservesOutcome` |
| 設計状態 | 改修後 UT 合格（SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EDb を送出。Rollback 成功。DA.Dispose が EDispose を送出。L は記録し正常終了。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EDb を送出。Rollback 成功。DA.Dispose が EDispose を送出。L は記録し正常終了。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose→L.Log(Dispose, EDispose, UT write)。Commit 0回。ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.66 UT-SV-SERVICEBASE-066：異常系（DbFailure / Dispose 失敗＋ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（DbFailure / Dispose 失敗＋ログ失敗） |
| 検証目的・仕様根拠 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_DbFailureDisposeAndLoggerFailure_PreservesOutcome` |
| 設計状態 | 改修後 UT 合格（SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EDb を送出。Rollback 成功。DA.Dispose が EDispose を送出。L は記録後 ELog を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EDb を送出。Rollback 成功。DA.Dispose が EDispose を送出。L は記録後 ELog を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | UnableToOperateDBException、Message=UT write failed.、InnerException=EDb と同一。 Dispose/ログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose→L.Log(Dispose, EDispose, UT write)。Commit 0回。ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.67 UT-SV-SERVICEBASE-067：異常系（OtherFailure / Dispose 失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（OtherFailure / Dispose 失敗） |
| 検証目的・仕様根拠 | EOther と同一参照、元の送出箇所を StackTrace で確認。 Dispose/ログ例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_OtherFailureDisposeFailure_PreservesOutcome` |
| 設計状態 | 改修後 UT 合格（SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EOther を送出。Rollback 成功。DA.Dispose が EDispose を送出。L は記録し正常終了。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EOther を送出。Rollback 成功。DA.Dispose が EDispose を送出。L は記録し正常終了。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EOther と同一参照、元の送出箇所を StackTrace で確認。 Dispose/ログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→Dispose→L.Log(Dispose, EDispose, UT write)。Commit 0回。ログ要求1件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.68 UT-SV-SERVICEBASE-068：異常系（複合後処理失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ServiceBase |
| テスト対象メソッド | `ExecuteInTxAsync<T>` |
| テスト観点 | 異常系（複合後処理失敗） |
| 検証目的・仕様根拠 | DbDeadlockException、Message=UT write failed due to a database deadlock.、InnerException=EDeadlock と同一。 後処理例外に置換されない。 |
| 対応テストコード | `Common/Infrastructure/Services/ServiceBaseTests.cs` / `ServiceBaseTests` / `ExecuteInTxAsync_RollbackDisposeAndLoggerFail_PreservesPrimaryException` |
| 設計状態 | 改修後 UT 合格（SVB-01・SVB-03） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | Create(true)→DA、Action が EDeadlock、Rollback が ERollback、Dispose が EDispose を送出。L は全ログを記録後 ELog を送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ケース固有の F / C / TX / DA / Action / L | 上記準備データの呼出し条件及び下記期待順序に従う。 | Create(true)→DA、Action が EDeadlock、Rollback が ERollback、Dispose が EDispose を送出。L は全ログを記録後 ELog を送出。 特記のない呼出しは許可しない。 |

#### Act：実行内容

`ExecuteInTxAsync<T>`(Action, "UT write") を await。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | DbDeadlockException、Message=UT write failed due to a database deadlock.、InnerException=EDeadlock と同一。 後処理例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | Create(true)→Action(DA)→Rollback→L.Log(Rollback, ERollback, UT write)→Dispose→L.Log(Dispose, EDispose, UT write)。Commit 0回、ログ要求2件。 | 引数、回数、順序、ログ内容を記録及び Verify / VerifyNoOtherCalls で確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | protected / private、例外・finally、catch when の条件成立・不成立、後処理のログ失敗を利用側経由で確認する。新規除外なし。 |

### 6.1 主な処理経路とテストケースの対応

| 条件・処理経路 | 確認ケース（UT-SV-SERVICEBASE-） |
|---|---|
| 依存先 null / 非 null | 001、002、003 |
| CreateConnectionAsync：transaction false / true、失敗、ILogger 引渡し | 004、005、006、007、008、009、010 |
| 非トランザクション：正常・例外・取消し・オブジェクト未生成時の後処理 | 011、012、013、014、015、016、017、018、019、020 |
| 両非ジェネリックオーバーロード | 021、022、024、025 |
| トランザクション：正常、作成失敗、action 失敗、Commit 失敗 | 023、026、027、028、029、030、031、032、033、034、035、036、037、038、039、040、041、042、043、044、045、046、047、048、049、050、051、052、053、055、057 |
| PostgresException：フィルター不成立 | 042、043、044、045、046、047 |
| 顧客重複例外・InnerException 保存（SVB-02） | 028、029、036、037、053 |
| Rollback 例外・ログ失敗（SVB-01） | 054、055、056、057、068 |
| Dispose 例外・ログ失敗（SVB-03） | 058、059、060、061、062、063、064、065、066、067、068 |

上表は論理経路であり、例外型、フィルター条件数、非同期ステートマシンと測定分岐数を同一視しない。改修前は96対象行・16対象分岐（EV-SV-DATAACCESS-001）、改修後は122対象行・18対象分岐（EV-SV-SERVICEBASE-001）。原始 XML の非同期ステートマシンを含め統合 HTML と照合済み。測定器の集計上の条件判定がなくても機能上必要な条件組合せを省略しない。追加ケースが必要な場合は仕様書・実装を同期して更新し、数値のみを目的とする製品改修や除外は行わない。

### 6.2 実測結果

| 対象 | 行カバレッジ（実行済み / 対象） | 分岐カバレッジ（実行済み / 対象） |
|---|---|---|
| ServiceBase | 122/122（100%） | 18/18（100%） |

## 7. 仕様書レビュー及び確定条件

- [x] 対象範囲、代替検証、既存の未完了事項が明確である。
- [x] 正常系・異常系・条件組合せ、非同期制御、例外優先順位の観点が適切である。
- [x] 事前条件、入力値、モック設定、期待値が具体的である。
- [x] テストケース ID が重複せず、テストコードと1対1対応する。
- [x] 方針書、設計基準コミット、改修後の製品コードとの整合を確認した。
- [x] SVB-01～04 の改修、ビルド、依存先テストの対応を確認した。

### 7.1 レビュー時の確認事項

| No. | 確認事項 | 現時点の対応方針 | 状態 |
|---|---|---|---|
| 1 | SVB-01 | 元例外保持、Rollback の例外ログとログ失敗、Dispose 試行を確認。 | ローカル改修・UT 合格（Git 登録待ち） |
| 2 | SVB-02 | InnerException 保持、既存コンストラクタ維持、Exceptions 側の追加 UT・仕様書更新。 | ローカル改修・UT 合格（Git 登録待ち） |
| 3 | SVB-03 | Dispose 失敗／ログ失敗で結果・例外を保持、非 Tx・Tx 両方で確認。 | ローカル改修・UT 合格（Git 登録待ち） |
| 4 | SVB-04 | factory / logger の null を生成時点で拒否する。 | ローカル改修・UT 合格（Git 登録待ち） |
| 5 | 代替検証 | CV-PENDING-005/006 の実 DB、スキーマ、実ログ、Program.cs 起動／DI を別途確認。 | 継続管理 |
| 6 | 測定範囲 | 改修前96行・16分岐を改修後の値として流用しない。Exceptions 等の既存測定値も再確認。 | 122/122行・18/18分岐確認済み |
| 7 | 前回 Evidence | EV-SV-DATAACCESS-001 の Git 登録は確認済み。次回報告書更新時に反映。 | Ver.0.15 反映済み |

設計レビュー了承後、改修及び UT を実施し全348件合格、ServiceBase 68件及び CustomerOperationException 3件（追加1件を含む）を確認した。ServiceBaseTests の112・534行で CS0118（DataAccess 名前空間と型の衝突）が発生し、完全修飾型 `global::ServerProject.Common.DataAccess` に変更してビルド・UT 合格。期待値・製品コードは変更しない。実結果は両報告書 Ver.0.15 に反映する。モジュール単位の段階評価は Common/Infrastructure/Services とし、実環境の代替検証を継続する。TRX はなく、画像とカバレッジ測定が同一の実行であること、Git 登録・正式実行コミットとの対応は未確認。

### 7.2 確定結果

| 項目 | 内容 |
|---|---|
| 確定日 | 2026/12/31 |
| UT 実施結果 | 68/68 合格（失敗・スキップ0） |
| 回帰結果 | 全348件合格（ServerProject 287、ShareProject 61） |
| 行・分岐カバレッジ | 122/122行・18/18分岐確認済み |
| 不具合及び再テスト | SVB-01～04 改修確認、CS0118 2箇所修正後全件合格（テスト実行前のビルドエラー、失敗 UT なし） |
| エビデンス ID / 実行 ID | EV-SV-SERVICEBASE-001 / 20261231-201225-a14a8c9c |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |
| Evidence の Git 登録 | 提供 ZIP・ローカル配置確認済み（Git 登録未確認） |