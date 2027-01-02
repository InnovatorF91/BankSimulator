# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（CustomerRepository） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | Repositories / CustomerRepository |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/02 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | 858154569ec8e599e7d6f75ffac6f71e74b42af3（CR-01～05 改修前の Git 基準。提供されたローカル改修を含む） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/02 | 初版作成（CR-01～05 改修反映、Moq + ADO.NET Fake によるテスト設計、79件） |
| Ver.1.0 | 2027/01/02 | 設計レビュー了承、共通 Fake の DbType 記録拡張、79件及び全696件回帰合格、行155/155・分岐12/12、Evidence 確認により確定 |

## 1. 目的

CustomerRepository のデータアクセス処理について、SQL ファイルの選択、Dapper への引数・トランザクションの受け渡し、CustomerEntity へのマッピング、登録 ID・更新件数、例外伝播、ログ出力及びログ出力失敗時の業務処理への影響防止を確認する。

本書は「単体テスト方針書 Ver.0.5」及び TransactionRepository の確定仕様書 Ver.1.0 の共通分離方式に従って作成する。

### 1.1 製品コード改修の取扱い

| 管理 ID | 対象・方針 |
|---|---|
| CR-01 | 全10メソッドの START / END ログ（計20箇所）を RepositoryBase.TryWriteLog(Action) で保護する。業務処理継続・戻り値保持・元例外保持を利用側30件で検証する（TR-01 の段階的適用）。 |
| CR-02 | GetCustomerById の匿名型パラメータを CustomerId から Id に修正。GetCustomerById.sql の @Id と一致し、Id の値が実際の DbParameter に設定されることを確認する。 |
| CR-03 | UpdateBasicProfile の DateOnly インターフェースは維持。DynamicParameters で BirthDate を DateTime（00:00:00、Kind=Unspecified）に変換し DbType.Date を指定する。Dapper 2.1.66 の DateOnly 直接バインド非対応への対処であり、ライブラリ更新は行わない。 |
| CR-04 | 顧客登録時に created_at と updated_at を同時に初期化する方針。InsertCustomer.sql に updated_at / @UpdatedAt を追加。Entity の CreatedAt / UpdatedAt の値を独立して正しく渡すことを検証する。Service で同一時刻を設定する制御は Service UT にて検証する。 |
| CR-05 | ICustomerRepository.UpdateCustomerKycStatus の XML 戻り値コメントを影響行数に修正する。実行ロジックに変更なし。改修状況はソースレビューで確認し、コメント専用の UT は追加しない。 |

設計根拠は Git 基準コミットと以下の提供ファイルである（ソースの SHA-256 は提供ファイルバイト列に対する値）。

| ファイル | SHA-256 |
|---|---|
| ServerProject/Repositories/CustomerRepository.cs | 84cae288e12a2008cc969e69f205d27d4434ec1f019a5d445b936b9791b3b80c |
| ServerProject/Sql/Customer/InsertCustomer.sql | 59ec7acd0e72b48e9fff4646c5460f52907cc207e13dc0fe030ead860a31954c |

CR-01～05 の反映を提供ファイルから確認し、ローカルでのビルド成功報告を受領済み。その他9件の SQL は Git 基準コミットに基づく。実 DB の動作及び正式実行コミットとの一致は未確認。UT 実行は79件及び全696件合格の提示画面で確認。正式実行コミットは UT 工程完了時に一括確認予定とする。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

対象ソース：`ServerProject/Repositories/CustomerRepository.cs`

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | CustomerRepository | CustomerRepository(IDataAccess, ILogger&lt;CustomerRepository&gt;) | 公開メソッド経由での依存先使用（間接確認） | UT-SV-CUSTREPO-001 ～ UT-SV-CUSTREPO-079 |
| 2 | CustomerRepository | GetCustomerById(int id) | 単件取得・0件・複数件・例外・ログ | UT-SV-CUSTREPO-001 ～ UT-SV-CUSTREPO-007 |
| 3 | CustomerRepository | InsertCustomer(CustomerEntity customer) | 登録ID・全11パラメータ・入力非変更・例外・ログ | UT-SV-CUSTREPO-008 ～ UT-SV-CUSTREPO-016 |
| 4 | CustomerRepository | GetCustomerByPhone(string phone) | 単件取得・0件・複数件・例外・ログ | UT-SV-CUSTREPO-017 ～ UT-SV-CUSTREPO-023 |
| 5 | CustomerRepository | GetCustomerByEmail(string email) | 単件取得・0件・複数件・例外・ログ | UT-SV-CUSTREPO-024 ～ UT-SV-CUSTREPO-030 |
| 6 | CustomerRepository | UpdateCustomerKycStatus(int customerId, KYCStatus status, DateTime updateAt) | KYC enum の基底値・更新件数・例外・ログ | UT-SV-CUSTREPO-031 ～ UT-SV-CUSTREPO-037 |
| 7 | CustomerRepository | UpdateBasicProfile(int customerId, string name, short? gender, DateOnly birthDate, DateTime updatedAt) | Gender の null・DateOnly → DateTime / DbType.Date・更新件数・例外・ログ | UT-SV-CUSTREPO-038 ～ UT-SV-CUSTREPO-045 |
| 8 | CustomerRepository | UpdateIdentityDocument(int customerId, short? idType, string idNumber, DateTime updatedAt) | IdType の null・更新件数・例外・ログ | UT-SV-CUSTREPO-046 ～ UT-SV-CUSTREPO-053 |
| 9 | CustomerRepository | UpdateContactInfo(int customerId, string? address, string? phone, string? email, DateTime updatedAt) | 任意入力の全あり・混在・全 null・更新件数・例外・ログ | UT-SV-CUSTREPO-054 ～ UT-SV-CUSTREPO-062 |
| 10 | CustomerRepository | RemoveCustomer(int customerId, bool isDeleted, string? deletedReason, DateTime deletedAt) | 削除フラグ・削除理由の null・更新件数・例外・ログ | UT-SV-CUSTREPO-063 ～ UT-SV-CUSTREPO-070 |
| 11 | CustomerRepository | GetCustomerByIdForUpdate(int id) | 単件取得・0件・複数件・例外・ログ・削除済み行・ロック用 SQL | UT-SV-CUSTREPO-071 ～ UT-SV-CUSTREPO-078 |
| 12 | CustomerRepository | IDataAccess DataAccess { set; } → GetCustomerById(int id) | ICustomerRepository 経由の差し替え後の依存先使用 | UT-SV-CUSTREPO-079 |

完全修飾名：ServerProject.Repositories.CustomerRepository。基底 RepositoryBase の独自ロジック及び TryWriteLog 自体は既存仕様書 Ver.1.1 で検証済み。コンストラクタ及び DataAccess は公開メソッドを介して検証する。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | PostgreSQL での実 SQL・永続化 | 実 DB、データ、Npgsql に依存 | 第3章、6.3 | 結合テスト：ID / 電話 / メール検索、論理削除行除外、各 UPDATE の条件及び更新結果、INSERT RETURNING と created_at / updated_at、RemoveCustomer の論理削除・再取得・再削除 |
| 2 | DB 制約及び排他制御 | 実 DB が必要 | 第3章、6.3 | UNIQUE、NOT NULL、FK 等の実スキーマ制約、FOR UPDATE による並行実行時のロック・待機、コミット/ロールバック・整合性を結合テスト。Service のトランザクション制御、削除済み顧客判定、isDeleted の利用側妥当性は Service UT |
| 3 | Npgsql の型推論・実列型・snake_case マッピング・日付 / NULL | Npgsql、実スキーマ及び起動設定へ依存 | 第3章、6.3 | CR-03 の PostgreSQL date 格納・再取得、nullable 型・時刻・enum、CR-04 の日時格納、SQL プレースホルダの大小文字、DB NULL と CLR 値の取り扱いを実データで確認。Program.cs の DefaultTypeMap.MatchNamesWithUnderscores は別途評価 |
| 4 | Entity の単純保持、ICustomerRepository の宣言、Dapper 等外部ライブラリ自体 | 既存除外又は製品独自の実行ロジックなし | 8.2、8.3.2 | Entity への実マッピング及び公開インターフェース経由の使用を本 UT で確認する。CR-05 はソースレビュー |
| 5 | 実ログ出力先・ファイル・永続化 | ログプロバイダへ依存 | 第3章、6.3 | 環境設定レビュー及び結合テスト。UT は ILogger への出力要求を検証 |

Fake は SQL を解析、検索、更新又はロックしない。返却行・影響行数はテストから設定する。0行や2行等の結果は実 DB の制約下で発生することを保証しない。SQL 本文の選択・引数・呼び出しを確認するが、実 SQL の意味、構文、DB 制約、永続化までは保証しない。個別カバレッジ除外の追加なし。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章準拠。xUnit v3 / Moq / Coverlet / ReportGenerator |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Repositories/CustomerRepositoryTests.cs |
| 共通支援コード | Repositories/TestSupport/（既存5ファイルを再利用） |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及び既存個別除外設定 |
| 共通データ | 3.2～3.3 |
| 分離方法 | Moq + ADO.NET Fake。Dapper の実拡張メソッドを呼び出す。実 PostgreSQL 接続なし |
| 独立性 | ケースごとに依存オブジェクトを新規生成し、実行順・外部時刻に依存しない。SQL の実ファイルは変更しない |

### 3.1 共通依存先及び分離方法

| 依存先 | 設定・使用方法 |
|---|---|
| IDataAccess | RepositoryTestHelper.CreateDataAccessMock（Strict）。DbConnection、DbTransaction、UseTransaction を設定 |
| DbConnection / DbCommand / DbParameter / DbParameterCollection | 既存 FakeDbConnection、FakeDbCommand、FakeDbParameter、FakeDbParameterCollection。初期状態 Open |
| DbTransaction | あり：RepositoryTestHelper.CreateTransactionMock(connection).Object。同一接続に紐づける。なし：null |
| ILogger&lt;CustomerRepository&gt; | RepositoryTestHelper.CreateLoggerMock&lt;CustomerRepository&gt;()（Loose）。実ログプロバイダは使用しない |
| SQL | 出力先 Sql/Customer/ の実ファイル。RepositoryTestHelper.ReadSql("Customer", SQL 名（拡張子なし）) で期待 SQL を取得。UpdateCustomerKycStatus は UpdateCustomerKyc.sql |
| Reader | EnqueueReader(DataTable)。0行の場合も同一スキーマ。単件取得は QuerySingleOrDefaultAsync |
| Scalar | EnqueueScalar(value)。結果なしは null。ExecuteScalarAsync&lt;int&gt; を通す |
| NonQuery | EnqueueNonQuery(int affectedRows)。ExecuteAsync の実経路を通す |
| DB 実行例外 | EnqueueException(FakeDbOperation.Reader / Scalar / NonQuery, dbException)。dbException = new TimeoutException("Simulated DB failure.") |
| ログ例外 | START 又は END の ILogger.Log 呼び出しのみで別インスタンスの InvalidOperationException を送出し、他方は成功させる。呼出しを記録してから送出する |

既存 Fake は TransactionRepository で Reader / Scalar 経路を確認済み。CustomerRepository の79件合格により NonQuery の実 Dapper ExecuteAsync 経路及び CR-03 の型記録を利用した検証も段階確認済み。

CR-03 に対して FakeDbConnection.cs の FakeDbParameterSnapshot に DbType を追加し、実行時の DbParameter.DbType を保存するテスト専用共通コード拡張をローカルで実施済み（利用者報告）。既存 Name / Value の検証との互換性は全696件回帰合格により段階確認。FakeDbParameter の既存プロパティを利用し、新規製品改修・除外なし。実行済みソースの Git 対応は後続確認。

### 3.2 共通テストデータ（Reader）

D1 = 2026/12/01 09:00:00 UTC、D2 = 2026/12/02 09:00:00 UTC、D3 = 2026/12/03 09:00:00 UTC。B1 = 1990/01/15 00:00:00（DateTime、Kind=Unspecified）、B2 = 2000/02/29（DateOnly、うるう日）。B3 = 1995/03/11 00:00:00（DateTime、Kind=Unspecified）。

| プロパティ（CLR 型） | C1：通常行 | C2：nullable 行 | C3：削除済み行 |
|---|---|---|---|
| CustomerId (int) | 1001 | 1002 | 1003 |
| Name (string) | "Test Customer" | "Nullable Customer" | "Deleted Customer" |
| Gender (Gender?) | female (1) | DB NULL → null | male (0) |
| BirthDate (DateTime) | B1 | B3 | B1 |
| IDType (IDType?) | Passport (1) | DB NULL → null | ResidenceCard (2) |
| IDNumber (string?) | "TEST-ID-001" | DB NULL → string.Empty | "TEST-ID-003" |
| Address (string?) | "Test Address" | DB NULL → string.Empty | "Deleted Address" |
| Phone (string?) | "09000000001" | DB NULL → string.Empty | "09000000003" |
| Email (string?) | "customer1@example.test" | DB NULL → string.Empty | "customer3@example.test" |
| KYCStatus (KYCStatus?) | Passed (1) | DB NULL → null | Refused (2) |
| CreatedAt (DateTime?) | D1 | DB NULL → null | D1 |
| UpdatedAt (DateTime?) | D2 | DB NULL → null | D2 |
| DeletedAt (DateTime?) | DB NULL → null | DB NULL → null | D3 |
| IsDeleted (bool) | false | false | true |
| DeletedReason (string?) | DB NULL → string.Empty | DB NULL → string.Empty | "withdrawal" |

DataTable 列名は CLR プロパティ名と一致させる。enum 列は基底型 int、nullable 列は非 nullable の基底型、DB NULL は DBNull.Value とする。DateTime の日付列は Unspecified、監査時刻列は UTC の DateTimeMode を設定して比較する。実 DB での列名やデータ型の違いは別途検証。全15項目を個別比較する。

Dapper 2.1.66 の既定 Settings.ApplyNullValues=false では DB NULL のプロパティへの代入が省略される。CustomerEntity の nullable 文字列（IDNumber / Address / Phone / Email / DeletedReason）は string.Empty で初期化されるため、DB NULL の場合も空文字列を期待する。nullable enum / DateTime の初期値は null。Program.cs は MatchNamesWithUnderscores を設定するが ApplyNullValues は設定していない。テストからグローバル設定を変更せず、現行契約を検証する。NULL と空文字を区別すべきかは利用側設計・実 DB 結合テストで確認し、本 UT では新規製品改修としない。C2 は ID 検索時の START ログ例外ケースの成功結果として検証し、C3 はロック用 ID 検索専用の正常ケースで検証する。

### 3.3 共通テストデータ（登録入力・パラメータ）

I1：C1 の基本属性に基づく入力。ただし CustomerId=0、CreatedAt=D1、UpdatedAt=D2（別値とし CR-04 の独立伝達を検証）、DeletedAt=null、IsDeleted=false、DeletedReason=null。  
I2：C2 の基本属性に基づく入力。ただし CustomerId=0、Gender / IDType / IDNumber / Address / Phone / Email / KYCStatus / UpdatedAt / DeletedAt / DeletedReason は明示的に null、CreatedAt=D1、IsDeleted=false。I2 の null はパラメータ転送検証を目的としたテスト入力であり、実 DB の NOT NULL 制約を満たすことを保証しない。

| DbParameter 名（Entity の CLR 名） | I1 | I2 |
|---|---|---|
| Name | "Test Customer" | "Nullable Customer" |
| Gender | 1 (int) | DBNull.Value |
| BirthDate | B1 | B3 |
| IDType | 1 (int) | DBNull.Value |
| IDNumber | "TEST-ID-001" | DBNull.Value |
| Address | "Test Address" | DBNull.Value |
| Phone | "09000000001" | DBNull.Value |
| Email | "customer1@example.test" | DBNull.Value |
| KYCStatus | 1 (int) | DBNull.Value |
| CreatedAt | D1 | D1 |
| UpdatedAt | D2 | DBNull.Value |

InsertCustomer.sql の11個の SQL プレースホルダを検証する。SQL の @IdType / @IdNumber に対して Entity のプロパティ名由来のコマンドパラメータは IDType / IDNumber を期待する（Dapper の SQL パラメータ抽出は大小文字を区別しない。Npgsql での実バインドは別途確認）。SQL が参照しない CustomerId / DeletedAt / IsDeleted / DeletedReason を送信しないことを確認する。enum は基底値、null は DBNull.Value として検証する。入力オブジェクトの全15プロパティは処理前後で変更されない。

### 3.4 共通 Assert（全ケースに適用）

| ID | 確認項目 | 期待結果・確認方法 |
|---|---|---|
| A-01 | SQL | FakeDbExecution.CommandText が対象の実 SQL ファイル内容と一致（Assert.Equal）。CommandType.Text。CR-02：実 SQL に @Id があり、@CustomerId は使用しない。CR-04：INSERT の updated_at 列と @UpdatedAt を静的に確認。GetCustomerByIdForUpdate の FOR UPDATE 及び WHERE customer_id = @Id を確認し、is_deleted=false フィルタなし（SQL 文面の確認であり実動作保証ではない） |
| A-02 | パラメータ | 指定の名称・値の全組が期待どおりであり、欠落・余分なパラメータなし。順序に依存しない。enum 基底値、DBNull.Value、値型に留意。InsertCustomer は 3.3 の11項目、GetCustomerById は Id。Assert.Single(collection, predicate) を使用 |
| A-03 | DB 実行・回数 | 指定操作（Reader / Scalar / NonQuery）を1回実行。Executions.Count=1、PendingCount=0、OpenCount=0、CloseCount=0。例外の場合も実行履歴で確認 |
| A-04 | IDataAccess・Transaction | DbConnection と DbTransaction を各1回取得（VerifyGet）。指定トランザクションと同一参照（Assert.Same）又は null。Commit / Rollback / Dispose 等の他の IDataAccess 呼び出しなし（VerifyNoOtherCalls）。Repository によるトランザクション生成・確定・破棄なし |
| A-05 | START ログ | Debug の ILogger.Log を1回呼び出す。構造化ログの {OriginalFormat}=START {Operation}、Operation は対象メソッド名 |
| A-06 | END ログ | Debug の ILogger.Log を1回呼び出す。{OriginalFormat}=END {Operation} {Outcome} ElapsedMilliseconds={ElapsedMilliseconds} ErrorCode={ErrorCode}、Operation は対象メソッド名、Outcome はケース指定値、ElapsedMilliseconds は long かつ0以上、ErrorCode=null |
| A-07 | 順序・ログ例外 | START 時点：DB 実行履歴0件、END 時点：1件。START → DB → END。ログ試行計2回、追加ログ・再試行なし。ログ例外発生時にも試行を記録し、他方のログ成功を確認 |
| A-08 | 登録入力の非変更 | InsertCustomer のみ。CustomerId を含む入力の全15プロパティが処理前後で一致する（DB例外の場合も確認） |
| A-09 | 例外伝播 | DB例外は Assert.ThrowsAsync&lt;TimeoutException&gt; と Assert.Same により元例外と同一参照。Reader の複数件は InvalidOperationException を確認し、Dapper のメッセージは固定しない |
| A-10 | Entity マッピング | 非 null の CustomerEntity に対して 3.2 の全15項目を個別比較。DB NULL の期待値は現行 Dapper の設定に従う |
| A-11 | CR-03 日付型 | UpdateBasicProfile のみ。BirthDate パラメータの値は DateTime（B2 の年月日、00:00:00、Kind=Unspecified）、記録される DbType は Date。DateOnly のまま送らない。Gender=null は DBNull.Value。実際の provider 型推論は結合テスト |

ログ例外の検証は拡張メソッドを直接 Mock せず、ILogger.Log&lt;TState&gt; の構造化データ（Invocations / Callback）による。ログが例外を送出する場合、出力試行を検証し、実際の出力成功は要求しない。記録されたログの経過時間は厳密な値で比較しない。START / END ともに例外が発生する複合条件は TryWriteLog の既存単体試験と個別の呼出し箇所検証で担保し、追加ケースとはしない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-CUSTREPO-001 | CustomerRepository | GetCustomerById | 正常系 | 1件取得 | GetCustomerById_SingleRow_ReturnsMappedEntity |
| UT-SV-CUSTREPO-002 | CustomerRepository | GetCustomerById | 正常系・境界値 | 0件取得 | GetCustomerById_NoRows_ReturnsNull |
| UT-SV-CUSTREPO-003 | CustomerRepository | GetCustomerById | 異常系 | 複数件取得 | GetCustomerById_MultipleRows_ThrowsInvalidOperationException |
| UT-SV-CUSTREPO-004 | CustomerRepository | GetCustomerById | 異常系 | DB実行例外 | GetCustomerById_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CUSTREPO-005 | CustomerRepository | GetCustomerById | 異常系・ログ出力 | 開始ログ例外・DB成功（CR-01） | GetCustomerById_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-006 | CustomerRepository | GetCustomerById | 異常系・ログ出力 | 終了ログ例外・DB成功（CR-01） | GetCustomerById_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-007 | CustomerRepository | GetCustomerById | 異常系・ログ出力 | 終了ログ例外・DB失敗（CR-01） | GetCustomerById_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CUSTREPO-008 | CustomerRepository | InsertCustomer | 正常系・分岐処理 | 正のID・全登録項目あり | InsertCustomer_PositiveId_ReturnsIdAndLogsCompleted |
| UT-SV-CUSTREPO-009 | CustomerRepository | InsertCustomer | 正常系・依存先呼び出し | nullable 登録項目が null | InsertCustomer_NullableFields_ReturnsIdAndLogsCompleted |
| UT-SV-CUSTREPO-010 | CustomerRepository | InsertCustomer | 境界値・分岐処理 | ID=0 | InsertCustomer_ZeroId_ReturnsZeroAndLogsFailed |
| UT-SV-CUSTREPO-011 | CustomerRepository | InsertCustomer | 境界値・分岐処理 | 負のID | InsertCustomer_NegativeId_ReturnsNegativeIdAndLogsFailed |
| UT-SV-CUSTREPO-012 | CustomerRepository | InsertCustomer | 境界値・分岐処理 | スカラー結果なし | InsertCustomer_NoScalarResult_ReturnsZeroAndLogsFailed |
| UT-SV-CUSTREPO-013 | CustomerRepository | InsertCustomer | 異常系 | DB実行例外 | InsertCustomer_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CUSTREPO-014 | CustomerRepository | InsertCustomer | 異常系・ログ出力 | 開始ログ例外・DB成功（CR-01） | InsertCustomer_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-015 | CustomerRepository | InsertCustomer | 異常系・ログ出力 | 終了ログ例外・DB成功（CR-01） | InsertCustomer_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-016 | CustomerRepository | InsertCustomer | 異常系・ログ出力 | 終了ログ例外・DB失敗（CR-01） | InsertCustomer_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CUSTREPO-017 | CustomerRepository | GetCustomerByPhone | 正常系 | 1件取得 | GetCustomerByPhone_SingleRow_ReturnsMappedEntity |
| UT-SV-CUSTREPO-018 | CustomerRepository | GetCustomerByPhone | 正常系・境界値 | 0件取得 | GetCustomerByPhone_NoRows_ReturnsNull |
| UT-SV-CUSTREPO-019 | CustomerRepository | GetCustomerByPhone | 異常系 | 複数件取得 | GetCustomerByPhone_MultipleRows_ThrowsInvalidOperationException |
| UT-SV-CUSTREPO-020 | CustomerRepository | GetCustomerByPhone | 異常系 | DB実行例外 | GetCustomerByPhone_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CUSTREPO-021 | CustomerRepository | GetCustomerByPhone | 異常系・ログ出力 | 開始ログ例外・DB成功（CR-01） | GetCustomerByPhone_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-022 | CustomerRepository | GetCustomerByPhone | 異常系・ログ出力 | 終了ログ例外・DB成功（CR-01） | GetCustomerByPhone_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-023 | CustomerRepository | GetCustomerByPhone | 異常系・ログ出力 | 終了ログ例外・DB失敗（CR-01） | GetCustomerByPhone_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CUSTREPO-024 | CustomerRepository | GetCustomerByEmail | 正常系 | 1件取得 | GetCustomerByEmail_SingleRow_ReturnsMappedEntity |
| UT-SV-CUSTREPO-025 | CustomerRepository | GetCustomerByEmail | 正常系・境界値 | 0件取得 | GetCustomerByEmail_NoRows_ReturnsNull |
| UT-SV-CUSTREPO-026 | CustomerRepository | GetCustomerByEmail | 異常系 | 複数件取得 | GetCustomerByEmail_MultipleRows_ThrowsInvalidOperationException |
| UT-SV-CUSTREPO-027 | CustomerRepository | GetCustomerByEmail | 異常系 | DB実行例外 | GetCustomerByEmail_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CUSTREPO-028 | CustomerRepository | GetCustomerByEmail | 異常系・ログ出力 | 開始ログ例外・DB成功（CR-01） | GetCustomerByEmail_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-029 | CustomerRepository | GetCustomerByEmail | 異常系・ログ出力 | 終了ログ例外・DB成功（CR-01） | GetCustomerByEmail_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-030 | CustomerRepository | GetCustomerByEmail | 異常系・ログ出力 | 終了ログ例外・DB失敗（CR-01） | GetCustomerByEmail_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CUSTREPO-031 | CustomerRepository | UpdateCustomerKycStatus | 正常系・分岐処理 | 更新1件 | UpdateCustomerKycStatus_OneRow_ReturnsOneAndLogsCompleted |
| UT-SV-CUSTREPO-032 | CustomerRepository | UpdateCustomerKycStatus | 境界値・分岐処理 | 更新0件 | UpdateCustomerKycStatus_ZeroRows_ReturnsZeroAndLogsFailed |
| UT-SV-CUSTREPO-033 | CustomerRepository | UpdateCustomerKycStatus | 境界値・分岐処理 | 更新2件 | UpdateCustomerKycStatus_MultipleRows_ReturnsCountAndLogsFailed |
| UT-SV-CUSTREPO-034 | CustomerRepository | UpdateCustomerKycStatus | 異常系 | DB実行例外 | UpdateCustomerKycStatus_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CUSTREPO-035 | CustomerRepository | UpdateCustomerKycStatus | 異常系・ログ出力 | 開始ログ例外・DB成功（CR-01） | UpdateCustomerKycStatus_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-036 | CustomerRepository | UpdateCustomerKycStatus | 異常系・ログ出力 | 終了ログ例外・DB成功（CR-01） | UpdateCustomerKycStatus_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-037 | CustomerRepository | UpdateCustomerKycStatus | 異常系・ログ出力 | 終了ログ例外・DB失敗（CR-01） | UpdateCustomerKycStatus_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CUSTREPO-038 | CustomerRepository | UpdateBasicProfile | 正常系・分岐処理 | 更新1件 | UpdateBasicProfile_OneRow_ReturnsOneAndLogsCompleted |
| UT-SV-CUSTREPO-039 | CustomerRepository | UpdateBasicProfile | 正常系・依存先呼び出し | Gender=null | UpdateBasicProfile_NullGender_ReturnsOneAndLogsCompleted |
| UT-SV-CUSTREPO-040 | CustomerRepository | UpdateBasicProfile | 境界値・分岐処理 | 更新0件 | UpdateBasicProfile_ZeroRows_ReturnsZeroAndLogsFailed |
| UT-SV-CUSTREPO-041 | CustomerRepository | UpdateBasicProfile | 境界値・分岐処理 | 更新2件 | UpdateBasicProfile_MultipleRows_ReturnsCountAndLogsFailed |
| UT-SV-CUSTREPO-042 | CustomerRepository | UpdateBasicProfile | 異常系 | DB実行例外 | UpdateBasicProfile_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CUSTREPO-043 | CustomerRepository | UpdateBasicProfile | 異常系・ログ出力 | 開始ログ例外・DB成功（CR-01） | UpdateBasicProfile_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-044 | CustomerRepository | UpdateBasicProfile | 異常系・ログ出力 | 終了ログ例外・DB成功（CR-01） | UpdateBasicProfile_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-045 | CustomerRepository | UpdateBasicProfile | 異常系・ログ出力 | 終了ログ例外・DB失敗（CR-01） | UpdateBasicProfile_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CUSTREPO-046 | CustomerRepository | UpdateIdentityDocument | 正常系・分岐処理 | 更新1件 | UpdateIdentityDocument_OneRow_ReturnsOneAndLogsCompleted |
| UT-SV-CUSTREPO-047 | CustomerRepository | UpdateIdentityDocument | 正常系・依存先呼び出し | IdType=null | UpdateIdentityDocument_NullIdType_ReturnsOneAndLogsCompleted |
| UT-SV-CUSTREPO-048 | CustomerRepository | UpdateIdentityDocument | 境界値・分岐処理 | 更新0件 | UpdateIdentityDocument_ZeroRows_ReturnsZeroAndLogsFailed |
| UT-SV-CUSTREPO-049 | CustomerRepository | UpdateIdentityDocument | 境界値・分岐処理 | 更新2件 | UpdateIdentityDocument_MultipleRows_ReturnsCountAndLogsFailed |
| UT-SV-CUSTREPO-050 | CustomerRepository | UpdateIdentityDocument | 異常系 | DB実行例外 | UpdateIdentityDocument_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CUSTREPO-051 | CustomerRepository | UpdateIdentityDocument | 異常系・ログ出力 | 開始ログ例外・DB成功（CR-01） | UpdateIdentityDocument_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-052 | CustomerRepository | UpdateIdentityDocument | 異常系・ログ出力 | 終了ログ例外・DB成功（CR-01） | UpdateIdentityDocument_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-053 | CustomerRepository | UpdateIdentityDocument | 異常系・ログ出力 | 終了ログ例外・DB失敗（CR-01） | UpdateIdentityDocument_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CUSTREPO-054 | CustomerRepository | UpdateContactInfo | 正常系・分岐処理 | 更新1件 | UpdateContactInfo_OneRow_ReturnsOneAndLogsCompleted |
| UT-SV-CUSTREPO-055 | CustomerRepository | UpdateContactInfo | 正常系・依存先呼び出し | 一部連絡先が null | UpdateContactInfo_MixedNullFields_ReturnsOneAndLogsCompleted |
| UT-SV-CUSTREPO-056 | CustomerRepository | UpdateContactInfo | 正常系・依存先呼び出し | 連絡先3項目が全て null | UpdateContactInfo_AllNullFields_ReturnsOneAndLogsCompleted |
| UT-SV-CUSTREPO-057 | CustomerRepository | UpdateContactInfo | 境界値・分岐処理 | 更新0件 | UpdateContactInfo_ZeroRows_ReturnsZeroAndLogsFailed |
| UT-SV-CUSTREPO-058 | CustomerRepository | UpdateContactInfo | 境界値・分岐処理 | 更新2件 | UpdateContactInfo_MultipleRows_ReturnsCountAndLogsFailed |
| UT-SV-CUSTREPO-059 | CustomerRepository | UpdateContactInfo | 異常系 | DB実行例外 | UpdateContactInfo_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CUSTREPO-060 | CustomerRepository | UpdateContactInfo | 異常系・ログ出力 | 開始ログ例外・DB成功（CR-01） | UpdateContactInfo_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-061 | CustomerRepository | UpdateContactInfo | 異常系・ログ出力 | 終了ログ例外・DB成功（CR-01） | UpdateContactInfo_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-062 | CustomerRepository | UpdateContactInfo | 異常系・ログ出力 | 終了ログ例外・DB失敗（CR-01） | UpdateContactInfo_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CUSTREPO-063 | CustomerRepository | RemoveCustomer | 正常系・分岐処理 | 更新1件 | RemoveCustomer_OneRow_ReturnsOneAndLogsCompleted |
| UT-SV-CUSTREPO-064 | CustomerRepository | RemoveCustomer | 正常系・依存先呼び出し | 削除理由 null | RemoveCustomer_NullDeletedReason_ReturnsOneAndLogsCompleted |
| UT-SV-CUSTREPO-065 | CustomerRepository | RemoveCustomer | 境界値・分岐処理 | 更新0件 | RemoveCustomer_ZeroRows_ReturnsZeroAndLogsFailed |
| UT-SV-CUSTREPO-066 | CustomerRepository | RemoveCustomer | 境界値・分岐処理 | 更新2件 | RemoveCustomer_MultipleRows_ReturnsCountAndLogsFailed |
| UT-SV-CUSTREPO-067 | CustomerRepository | RemoveCustomer | 異常系 | DB実行例外 | RemoveCustomer_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CUSTREPO-068 | CustomerRepository | RemoveCustomer | 異常系・ログ出力 | 開始ログ例外・DB成功（CR-01） | RemoveCustomer_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-069 | CustomerRepository | RemoveCustomer | 異常系・ログ出力 | 終了ログ例外・DB成功（CR-01） | RemoveCustomer_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-070 | CustomerRepository | RemoveCustomer | 異常系・ログ出力 | 終了ログ例外・DB失敗（CR-01） | RemoveCustomer_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CUSTREPO-071 | CustomerRepository | GetCustomerByIdForUpdate | 正常系 | 1件取得 | GetCustomerByIdForUpdate_SingleRow_ReturnsMappedEntity |
| UT-SV-CUSTREPO-072 | CustomerRepository | GetCustomerByIdForUpdate | 正常系・依存先呼び出し | 論理削除済みレコード取得 | GetCustomerByIdForUpdate_DeletedRow_ReturnsMappedEntity |
| UT-SV-CUSTREPO-073 | CustomerRepository | GetCustomerByIdForUpdate | 正常系・境界値 | 0件取得 | GetCustomerByIdForUpdate_NoRows_ReturnsNull |
| UT-SV-CUSTREPO-074 | CustomerRepository | GetCustomerByIdForUpdate | 異常系 | 複数件取得 | GetCustomerByIdForUpdate_MultipleRows_ThrowsInvalidOperationException |
| UT-SV-CUSTREPO-075 | CustomerRepository | GetCustomerByIdForUpdate | 異常系 | DB実行例外 | GetCustomerByIdForUpdate_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CUSTREPO-076 | CustomerRepository | GetCustomerByIdForUpdate | 異常系・ログ出力 | 開始ログ例外・DB成功（CR-01） | GetCustomerByIdForUpdate_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-077 | CustomerRepository | GetCustomerByIdForUpdate | 異常系・ログ出力 | 終了ログ例外・DB成功（CR-01） | GetCustomerByIdForUpdate_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CUSTREPO-078 | CustomerRepository | GetCustomerByIdForUpdate | 異常系・ログ出力 | 終了ログ例外・DB失敗（CR-01） | GetCustomerByIdForUpdate_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CUSTREPO-079 | CustomerRepository | DataAccess | 依存先呼び出し・状態遷移 | IDataAccess の差し替え | DataAccess_Reassigned_UsesNewConnectionAndTransaction |

**合計：79件（基本・依存先差替え49件、CR-01 ログ出力例外30件）**

### 4.1 テストケース管理方法

- 単体テスト方針書 10.4 に基づき UT-SV-CUSTREPO-001 ～ 079 とする。SV は ServerProject、CUSTREPO は CustomerRepository を表す。
- 原則として1 ID を1 Fact として管理し、実装・報告書・不具合管理・再テストで同一IDを使用する。
- UI 上での表示順とは独立した ID とする。

## 5. テストケース詳細

全ケースに第3章を適用する。特記がない限り、指定の依存先を注入した SUT に対して await で対象メソッドを実行する。ケース内の結果・パラメータは設計上の期待値であり、個別実測値ではない。実施結果は単体テスト結果報告書 Ver.0.20 に記録する。

### 5.1 UT-SV-CUSTREPO-001：1件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerById(int id) |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 1件取得における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerById_SingleRow_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerById.sql の内容と一致。Id=1001。CustomerId ではなく Id のみ（CR-02）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerById。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.2 UT-SV-CUSTREPO-002：0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerById(int id) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 0件取得における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerById_NoRows_ReturnsNull |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行、同一スキーマ) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | null を返す | Assert.Null |
| 2 | SQL 及びパラメータ | GetCustomerById.sql の内容と一致。Id=1001。CustomerId ではなく Id のみ（CR-02）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerById。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.3 UT-SV-CUSTREPO-003：複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerById(int id) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 複数件取得における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerById_MultipleRows_ThrowsInvalidOperationException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1、C1 の2行) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | InvalidOperationException を送出する（Dapper の単件取得契約。A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerById.sql の内容と一致。Id=1001。CustomerId ではなく Id のみ（CR-02）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerById。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.4 UT-SV-CUSTREPO-004：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerById(int id) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | DB実行例外における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerById_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerById.sql の内容と一致。Id=1001。CustomerId ではなく Id のみ（CR-02）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerById。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.5 UT-SV-CUSTREPO-005：開始ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerById(int id) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 開始ログ例外・DB成功（CR-01）における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerById_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1002 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C2) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C2 の全15プロパティが 3.2 の期待値と一致する。DB NULL の nullable enum / DateTime は null、初期値を持つ文字列は string.Empty（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerById.sql の内容と一致。Id=1002。CustomerId ではなく Id のみ（CR-02）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerById。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.6 UT-SV-CUSTREPO-006：終了ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerById(int id) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB成功（CR-01）における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerById_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerById.sql の内容と一致。Id=1001。CustomerId ではなく Id のみ（CR-02）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerById。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.7 UT-SV-CUSTREPO-007：終了ログ例外・DB失敗（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerById(int id) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB失敗（CR-01）における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerById_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerById を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerById.sql の内容と一致。Id=1001。CustomerId ではなく Id のみ（CR-02）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerById。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.8 UT-SV-CUSTREPO-008：正のID・全登録項目あり

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | InsertCustomer(CustomerEntity customer) |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 正のID・全登録項目ありにおける 登録ID・全11パラメータ・入力非変更・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / InsertCustomer_PositiveId_ReturnsIdAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customer=I1（3.3） |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(2001) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2001 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertCustomer.sql の内容と一致。I1 の11パラメータ（3.3）。updated_at / @UpdatedAt を含む。11項目以外なし（CR-04）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=InsertCustomer。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | I1 又は I2 の CustomerId=0 を含む全15プロパティが実行前後で一致する | A-08 |

### 5.9 UT-SV-CUSTREPO-009：nullable 登録項目が null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | InsertCustomer(CustomerEntity customer) |
| テスト観点 | 正常系・依存先呼び出し |
| 検証目的・仕様根拠 | nullable 登録項目が nullにおける 登録ID・全11パラメータ・入力非変更・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / InsertCustomer_NullableFields_ReturnsIdAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | customer=I2（3.3） |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Scalar | EnqueueScalar(2002) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2002 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertCustomer.sql の内容と一致。I2 の11パラメータ（3.3）。updated_at / @UpdatedAt を含む。11項目以外なし（CR-04）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=InsertCustomer。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | I1 又は I2 の CustomerId=0 を含む全15プロパティが実行前後で一致する | A-08 |

### 5.10 UT-SV-CUSTREPO-010：ID=0

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | InsertCustomer(CustomerEntity customer) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | ID=0における 登録ID・全11パラメータ・入力非変更・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / InsertCustomer_ZeroId_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customer=I1（3.3） |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(0) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertCustomer.sql の内容と一致。I1 の11パラメータ（3.3）。updated_at / @UpdatedAt を含む。11項目以外なし（CR-04）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=InsertCustomer。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | I1 又は I2 の CustomerId=0 を含む全15プロパティが実行前後で一致する | A-08 |

### 5.11 UT-SV-CUSTREPO-011：負のID

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | InsertCustomer(CustomerEntity customer) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 負のIDにおける 登録ID・全11パラメータ・入力非変更・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / InsertCustomer_NegativeId_ReturnsNegativeIdAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customer=I1（3.3） |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(-1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | -1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertCustomer.sql の内容と一致。I1 の11パラメータ（3.3）。updated_at / @UpdatedAt を含む。11項目以外なし（CR-04）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=InsertCustomer。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | I1 又は I2 の CustomerId=0 を含む全15プロパティが実行前後で一致する | A-08 |

### 5.12 UT-SV-CUSTREPO-012：スカラー結果なし

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | InsertCustomer(CustomerEntity customer) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | スカラー結果なしにおける 登録ID・全11パラメータ・入力非変更・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / InsertCustomer_NoScalarResult_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | customer=I1（3.3） |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Scalar | EnqueueScalar(null) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す（int の既定値） | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertCustomer.sql の内容と一致。I1 の11パラメータ（3.3）。updated_at / @UpdatedAt を含む。11項目以外なし（CR-04）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=InsertCustomer。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | I1 又は I2 の CustomerId=0 を含む全15プロパティが実行前後で一致する | A-08 |

### 5.13 UT-SV-CUSTREPO-013：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | InsertCustomer(CustomerEntity customer) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | DB実行例外における 登録ID・全11パラメータ・入力非変更・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / InsertCustomer_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customer=I1（3.3） |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueException(FakeDbOperation.Scalar, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | InsertCustomer.sql の内容と一致。I1 の11パラメータ（3.3）。updated_at / @UpdatedAt を含む。11項目以外なし（CR-04）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=InsertCustomer。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | I1 又は I2 の CustomerId=0 を含む全15プロパティが実行前後で一致する | A-08 |

### 5.14 UT-SV-CUSTREPO-014：開始ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | InsertCustomer(CustomerEntity customer) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 開始ログ例外・DB成功（CR-01）における 登録ID・全11パラメータ・入力非変更・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / InsertCustomer_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customer=I1（3.3） |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(2001) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.InsertCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2001 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertCustomer.sql の内容と一致。I1 の11パラメータ（3.3）。updated_at / @UpdatedAt を含む。11項目以外なし（CR-04）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START のみ InvalidOperationException を送出。他方は成功）。Operation=InsertCustomer。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | I1 又は I2 の CustomerId=0 を含む全15プロパティが実行前後で一致する | A-08 |

### 5.15 UT-SV-CUSTREPO-015：終了ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | InsertCustomer(CustomerEntity customer) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB成功（CR-01）における 登録ID・全11パラメータ・入力非変更・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / InsertCustomer_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customer=I1（3.3） |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(2001) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.InsertCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2001 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertCustomer.sql の内容と一致。I1 の11パラメータ（3.3）。updated_at / @UpdatedAt を含む。11項目以外なし（CR-04）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=InsertCustomer。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | I1 又は I2 の CustomerId=0 を含む全15プロパティが実行前後で一致する | A-08 |

### 5.16 UT-SV-CUSTREPO-016：終了ログ例外・DB失敗（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | InsertCustomer(CustomerEntity customer) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB失敗（CR-01）における 登録ID・全11パラメータ・入力非変更・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / InsertCustomer_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customer=I1（3.3） |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueException(FakeDbOperation.Scalar, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.InsertCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | InsertCustomer.sql の内容と一致。I1 の11パラメータ（3.3）。updated_at / @UpdatedAt を含む。11項目以外なし（CR-04）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=InsertCustomer。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力の非変更 | I1 又は I2 の CustomerId=0 を含む全15プロパティが実行前後で一致する | A-08 |

### 5.17 UT-SV-CUSTREPO-017：1件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByPhone(string phone) |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 1件取得における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByPhone_SingleRow_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | phone="09000000001" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByPhone を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerByPhone.sql の内容と一致。Phone="09000000001"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByPhone。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.18 UT-SV-CUSTREPO-018：0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByPhone(string phone) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 0件取得における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByPhone_NoRows_ReturnsNull |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | phone="09000000001" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行、同一スキーマ) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByPhone を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | null を返す | Assert.Null |
| 2 | SQL 及びパラメータ | GetCustomerByPhone.sql の内容と一致。Phone="09000000001"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByPhone。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.19 UT-SV-CUSTREPO-019：複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByPhone(string phone) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 複数件取得における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByPhone_MultipleRows_ThrowsInvalidOperationException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | phone="09000000001" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1、C1 の2行) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByPhone を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | InvalidOperationException を送出する（Dapper の単件取得契約。A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerByPhone.sql の内容と一致。Phone="09000000001"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByPhone。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.20 UT-SV-CUSTREPO-020：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByPhone(string phone) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | DB実行例外における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByPhone_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | phone="09000000001" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByPhone を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerByPhone.sql の内容と一致。Phone="09000000001"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByPhone。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.21 UT-SV-CUSTREPO-021：開始ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByPhone(string phone) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 開始ログ例外・DB成功（CR-01）における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByPhone_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | phone="09000000001" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerByPhone を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerByPhone.sql の内容と一致。Phone="09000000001"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerByPhone。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.22 UT-SV-CUSTREPO-022：終了ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByPhone(string phone) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB成功（CR-01）における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByPhone_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | phone="09000000001" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerByPhone を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerByPhone.sql の内容と一致。Phone="09000000001"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerByPhone。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.23 UT-SV-CUSTREPO-023：終了ログ例外・DB失敗（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByPhone(string phone) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB失敗（CR-01）における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByPhone_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | phone="09000000001" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerByPhone を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerByPhone.sql の内容と一致。Phone="09000000001"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerByPhone。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.24 UT-SV-CUSTREPO-024：1件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByEmail(string email) |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 1件取得における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByEmail_SingleRow_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | email="customer1@example.test" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByEmail を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerByEmail.sql の内容と一致。Email="customer1@example.test"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByEmail。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.25 UT-SV-CUSTREPO-025：0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByEmail(string email) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 0件取得における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByEmail_NoRows_ReturnsNull |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | email="customer1@example.test" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行、同一スキーマ) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByEmail を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | null を返す | Assert.Null |
| 2 | SQL 及びパラメータ | GetCustomerByEmail.sql の内容と一致。Email="customer1@example.test"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByEmail。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.26 UT-SV-CUSTREPO-026：複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByEmail(string email) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 複数件取得における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByEmail_MultipleRows_ThrowsInvalidOperationException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | email="customer1@example.test" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1、C1 の2行) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByEmail を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | InvalidOperationException を送出する（Dapper の単件取得契約。A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerByEmail.sql の内容と一致。Email="customer1@example.test"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByEmail。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.27 UT-SV-CUSTREPO-027：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByEmail(string email) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | DB実行例外における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByEmail_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | email="customer1@example.test" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByEmail を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerByEmail.sql の内容と一致。Email="customer1@example.test"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByEmail。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.28 UT-SV-CUSTREPO-028：開始ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByEmail(string email) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 開始ログ例外・DB成功（CR-01）における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByEmail_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | email="customer1@example.test" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerByEmail を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerByEmail.sql の内容と一致。Email="customer1@example.test"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerByEmail。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.29 UT-SV-CUSTREPO-029：終了ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByEmail(string email) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB成功（CR-01）における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByEmail_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | email="customer1@example.test" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerByEmail を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerByEmail.sql の内容と一致。Email="customer1@example.test"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerByEmail。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.30 UT-SV-CUSTREPO-030：終了ログ例外・DB失敗（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByEmail(string email) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB失敗（CR-01）における 単件取得・0件・複数件・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByEmail_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | email="customer1@example.test" |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerByEmail を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerByEmail.sql の内容と一致。Email="customer1@example.test"。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerByEmail。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.31 UT-SV-CUSTREPO-031：更新1件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateCustomerKycStatus(int customerId, KYCStatus status, DateTime updateAt) |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 更新1件における KYC enum の基底値・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateCustomerKycStatus_OneRow_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、status=KYCStatus.Passed、updateAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCustomerKycStatus を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCustomerKyc.sql の内容と一致。CustomerId=1001、KYCStatus=1 (int)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateCustomerKycStatus。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.32 UT-SV-CUSTREPO-032：更新0件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateCustomerKycStatus(int customerId, KYCStatus status, DateTime updateAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新0件における KYC enum の基底値・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateCustomerKycStatus_ZeroRows_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | customerId=1001、status=KYCStatus.Refused、updateAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | NonQuery | EnqueueNonQuery(0) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCustomerKycStatus を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCustomerKyc.sql の内容と一致。CustomerId=1001、KYCStatus=2 (int)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateCustomerKycStatus。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.33 UT-SV-CUSTREPO-033：更新2件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateCustomerKycStatus(int customerId, KYCStatus status, DateTime updateAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新2件における KYC enum の基底値・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateCustomerKycStatus_MultipleRows_ReturnsCountAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、status=KYCStatus.Passed、updateAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(2) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCustomerKycStatus を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2 を返す（件数を補正せず、そのまま返す） | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCustomerKyc.sql の内容と一致。CustomerId=1001、KYCStatus=1 (int)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateCustomerKycStatus。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.34 UT-SV-CUSTREPO-034：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateCustomerKycStatus(int customerId, KYCStatus status, DateTime updateAt) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | DB実行例外における KYC enum の基底値・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateCustomerKycStatus_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、status=KYCStatus.Passed、updateAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCustomerKycStatus を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | UpdateCustomerKyc.sql の内容と一致。CustomerId=1001、KYCStatus=1 (int)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateCustomerKycStatus。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.35 UT-SV-CUSTREPO-035：開始ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateCustomerKycStatus(int customerId, KYCStatus status, DateTime updateAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 開始ログ例外・DB成功（CR-01）における KYC enum の基底値・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateCustomerKycStatus_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、status=KYCStatus.Passed、updateAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateCustomerKycStatus を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCustomerKyc.sql の内容と一致。CustomerId=1001、KYCStatus=1 (int)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateCustomerKycStatus。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.36 UT-SV-CUSTREPO-036：終了ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateCustomerKycStatus(int customerId, KYCStatus status, DateTime updateAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB成功（CR-01）における KYC enum の基底値・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateCustomerKycStatus_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、status=KYCStatus.Passed、updateAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateCustomerKycStatus を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCustomerKyc.sql の内容と一致。CustomerId=1001、KYCStatus=1 (int)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateCustomerKycStatus。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.37 UT-SV-CUSTREPO-037：終了ログ例外・DB失敗（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateCustomerKycStatus(int customerId, KYCStatus status, DateTime updateAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB失敗（CR-01）における KYC enum の基底値・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateCustomerKycStatus_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、status=KYCStatus.Passed、updateAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateCustomerKycStatus を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | UpdateCustomerKyc.sql の内容と一致。CustomerId=1001、KYCStatus=1 (int)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateCustomerKycStatus。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.38 UT-SV-CUSTREPO-038：更新1件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateBasicProfile(int customerId, string name, short? gender, DateOnly birthDate, DateTime updatedAt) |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 更新1件における Gender の null・DateOnly → DateTime / DbType.Date・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateBasicProfile_OneRow_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、name="Test Customer Updated"、gender=(short)1、birthDate=B2、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateBasicProfile を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateBasicProfile.sql の内容と一致。CustomerId=1001、Name="Test Customer Updated"、Gender=(short)1、BirthDate=B2 00:00:00 (DateTime, Unspecified, DbType.Date)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateBasicProfile。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 出生日期と型 | BirthDate は 2000/02/29 00:00:00、DateTimeKind.Unspecified、DbType.Date。Gender は指定の short 又は DBNull.Value | A-11 |

### 5.39 UT-SV-CUSTREPO-039：Gender=null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateBasicProfile(int customerId, string name, short? gender, DateOnly birthDate, DateTime updatedAt) |
| テスト観点 | 正常系・依存先呼び出し |
| 検証目的・仕様根拠 | Gender=nullにおける Gender の null・DateOnly → DateTime / DbType.Date・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateBasicProfile_NullGender_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、name="Test Customer Updated"、gender=null、birthDate=B2、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateBasicProfile を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateBasicProfile.sql の内容と一致。CustomerId=1001、Name="Test Customer Updated"、Gender=DBNull.Value、BirthDate=B2 00:00:00 (DateTime, Unspecified, DbType.Date)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateBasicProfile。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 出生日期と型 | BirthDate は 2000/02/29 00:00:00、DateTimeKind.Unspecified、DbType.Date。Gender は指定の short 又は DBNull.Value | A-11 |

### 5.40 UT-SV-CUSTREPO-040：更新0件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateBasicProfile(int customerId, string name, short? gender, DateOnly birthDate, DateTime updatedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新0件における Gender の null・DateOnly → DateTime / DbType.Date・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateBasicProfile_ZeroRows_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | customerId=1001、name="Test Customer Updated"、gender=(short)1、birthDate=B2、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | NonQuery | EnqueueNonQuery(0) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateBasicProfile を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateBasicProfile.sql の内容と一致。CustomerId=1001、Name="Test Customer Updated"、Gender=(short)1、BirthDate=B2 00:00:00 (DateTime, Unspecified, DbType.Date)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateBasicProfile。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 出生日期と型 | BirthDate は 2000/02/29 00:00:00、DateTimeKind.Unspecified、DbType.Date。Gender は指定の short 又は DBNull.Value | A-11 |

### 5.41 UT-SV-CUSTREPO-041：更新2件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateBasicProfile(int customerId, string name, short? gender, DateOnly birthDate, DateTime updatedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新2件における Gender の null・DateOnly → DateTime / DbType.Date・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateBasicProfile_MultipleRows_ReturnsCountAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、name="Test Customer Updated"、gender=(short)1、birthDate=B2、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(2) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateBasicProfile を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2 を返す（件数を補正せず、そのまま返す） | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateBasicProfile.sql の内容と一致。CustomerId=1001、Name="Test Customer Updated"、Gender=(short)1、BirthDate=B2 00:00:00 (DateTime, Unspecified, DbType.Date)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateBasicProfile。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 出生日期と型 | BirthDate は 2000/02/29 00:00:00、DateTimeKind.Unspecified、DbType.Date。Gender は指定の short 又は DBNull.Value | A-11 |

### 5.42 UT-SV-CUSTREPO-042：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateBasicProfile(int customerId, string name, short? gender, DateOnly birthDate, DateTime updatedAt) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | DB実行例外における Gender の null・DateOnly → DateTime / DbType.Date・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateBasicProfile_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、name="Test Customer Updated"、gender=(short)1、birthDate=B2、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateBasicProfile を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | UpdateBasicProfile.sql の内容と一致。CustomerId=1001、Name="Test Customer Updated"、Gender=(short)1、BirthDate=B2 00:00:00 (DateTime, Unspecified, DbType.Date)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateBasicProfile。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 出生日期と型 | BirthDate は 2000/02/29 00:00:00、DateTimeKind.Unspecified、DbType.Date。Gender は指定の short 又は DBNull.Value | A-11 |

### 5.43 UT-SV-CUSTREPO-043：開始ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateBasicProfile(int customerId, string name, short? gender, DateOnly birthDate, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 開始ログ例外・DB成功（CR-01）における Gender の null・DateOnly → DateTime / DbType.Date・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateBasicProfile_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、name="Test Customer Updated"、gender=(short)1、birthDate=B2、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateBasicProfile を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateBasicProfile.sql の内容と一致。CustomerId=1001、Name="Test Customer Updated"、Gender=(short)1、BirthDate=B2 00:00:00 (DateTime, Unspecified, DbType.Date)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateBasicProfile。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 出生日期と型 | BirthDate は 2000/02/29 00:00:00、DateTimeKind.Unspecified、DbType.Date。Gender は指定の short 又は DBNull.Value | A-11 |

### 5.44 UT-SV-CUSTREPO-044：終了ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateBasicProfile(int customerId, string name, short? gender, DateOnly birthDate, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB成功（CR-01）における Gender の null・DateOnly → DateTime / DbType.Date・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateBasicProfile_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、name="Test Customer Updated"、gender=(short)1、birthDate=B2、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateBasicProfile を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateBasicProfile.sql の内容と一致。CustomerId=1001、Name="Test Customer Updated"、Gender=(short)1、BirthDate=B2 00:00:00 (DateTime, Unspecified, DbType.Date)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateBasicProfile。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 出生日期と型 | BirthDate は 2000/02/29 00:00:00、DateTimeKind.Unspecified、DbType.Date。Gender は指定の short 又は DBNull.Value | A-11 |

### 5.45 UT-SV-CUSTREPO-045：終了ログ例外・DB失敗（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateBasicProfile(int customerId, string name, short? gender, DateOnly birthDate, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB失敗（CR-01）における Gender の null・DateOnly → DateTime / DbType.Date・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateBasicProfile_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、name="Test Customer Updated"、gender=(short)1、birthDate=B2、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateBasicProfile を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | UpdateBasicProfile.sql の内容と一致。CustomerId=1001、Name="Test Customer Updated"、Gender=(short)1、BirthDate=B2 00:00:00 (DateTime, Unspecified, DbType.Date)、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateBasicProfile。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 出生日期と型 | BirthDate は 2000/02/29 00:00:00、DateTimeKind.Unspecified、DbType.Date。Gender は指定の short 又は DBNull.Value | A-11 |

### 5.46 UT-SV-CUSTREPO-046：更新1件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateIdentityDocument(int customerId, short? idType, string idNumber, DateTime updatedAt) |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 更新1件における IdType の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateIdentityDocument_OneRow_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、idType=(short)1、idNumber="TEST-ID-UPDATED"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateIdentityDocument を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateIdentityDocument.sql の内容と一致。CustomerId=1001、IdType=(short)1、IdNumber="TEST-ID-UPDATED"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateIdentityDocument。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.47 UT-SV-CUSTREPO-047：IdType=null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateIdentityDocument(int customerId, short? idType, string idNumber, DateTime updatedAt) |
| テスト観点 | 正常系・依存先呼び出し |
| 検証目的・仕様根拠 | IdType=nullにおける IdType の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateIdentityDocument_NullIdType_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、idType=null、idNumber="TEST-ID-UPDATED"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateIdentityDocument を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateIdentityDocument.sql の内容と一致。CustomerId=1001、IdType=DBNull.Value、IdNumber="TEST-ID-UPDATED"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateIdentityDocument。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.48 UT-SV-CUSTREPO-048：更新0件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateIdentityDocument(int customerId, short? idType, string idNumber, DateTime updatedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新0件における IdType の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateIdentityDocument_ZeroRows_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | customerId=1001、idType=(short)1、idNumber="TEST-ID-UPDATED"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | NonQuery | EnqueueNonQuery(0) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateIdentityDocument を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateIdentityDocument.sql の内容と一致。CustomerId=1001、IdType=(short)1、IdNumber="TEST-ID-UPDATED"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateIdentityDocument。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.49 UT-SV-CUSTREPO-049：更新2件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateIdentityDocument(int customerId, short? idType, string idNumber, DateTime updatedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新2件における IdType の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateIdentityDocument_MultipleRows_ReturnsCountAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、idType=(short)1、idNumber="TEST-ID-UPDATED"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(2) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateIdentityDocument を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2 を返す（件数を補正せず、そのまま返す） | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateIdentityDocument.sql の内容と一致。CustomerId=1001、IdType=(short)1、IdNumber="TEST-ID-UPDATED"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateIdentityDocument。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.50 UT-SV-CUSTREPO-050：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateIdentityDocument(int customerId, short? idType, string idNumber, DateTime updatedAt) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | DB実行例外における IdType の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateIdentityDocument_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、idType=(short)1、idNumber="TEST-ID-UPDATED"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateIdentityDocument を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | UpdateIdentityDocument.sql の内容と一致。CustomerId=1001、IdType=(short)1、IdNumber="TEST-ID-UPDATED"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateIdentityDocument。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.51 UT-SV-CUSTREPO-051：開始ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateIdentityDocument(int customerId, short? idType, string idNumber, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 開始ログ例外・DB成功（CR-01）における IdType の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateIdentityDocument_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、idType=(short)1、idNumber="TEST-ID-UPDATED"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateIdentityDocument を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateIdentityDocument.sql の内容と一致。CustomerId=1001、IdType=(short)1、IdNumber="TEST-ID-UPDATED"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateIdentityDocument。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.52 UT-SV-CUSTREPO-052：終了ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateIdentityDocument(int customerId, short? idType, string idNumber, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB成功（CR-01）における IdType の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateIdentityDocument_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、idType=(short)1、idNumber="TEST-ID-UPDATED"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateIdentityDocument を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateIdentityDocument.sql の内容と一致。CustomerId=1001、IdType=(short)1、IdNumber="TEST-ID-UPDATED"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateIdentityDocument。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.53 UT-SV-CUSTREPO-053：終了ログ例外・DB失敗（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateIdentityDocument(int customerId, short? idType, string idNumber, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB失敗（CR-01）における IdType の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateIdentityDocument_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、idType=(short)1、idNumber="TEST-ID-UPDATED"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateIdentityDocument を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | UpdateIdentityDocument.sql の内容と一致。CustomerId=1001、IdType=(short)1、IdNumber="TEST-ID-UPDATED"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateIdentityDocument。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.54 UT-SV-CUSTREPO-054：更新1件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateContactInfo(int customerId, string? address, string? phone, string? email, DateTime updatedAt) |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 更新1件における 任意入力の全あり・混在・全 null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateContactInfo_OneRow_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、address="Test Address Updated"、phone="09000000009"、email="updated@example.test"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateContactInfo を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateContactInfo.sql の内容と一致。CustomerId=1001、Address="Test Address Updated"、Phone="09000000009"、Email="updated@example.test"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateContactInfo。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.55 UT-SV-CUSTREPO-055：一部連絡先が null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateContactInfo(int customerId, string? address, string? phone, string? email, DateTime updatedAt) |
| テスト観点 | 正常系・依存先呼び出し |
| 検証目的・仕様根拠 | 一部連絡先が nullにおける 任意入力の全あり・混在・全 null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateContactInfo_MixedNullFields_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、address="Test Address Updated"、phone=null、email="updated@example.test"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateContactInfo を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateContactInfo.sql の内容と一致。CustomerId=1001、Address="Test Address Updated"、Phone=DBNull.Value、Email="updated@example.test"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateContactInfo。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.56 UT-SV-CUSTREPO-056：連絡先3項目が全て null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateContactInfo(int customerId, string? address, string? phone, string? email, DateTime updatedAt) |
| テスト観点 | 正常系・依存先呼び出し |
| 検証目的・仕様根拠 | 連絡先3項目が全て nullにおける 任意入力の全あり・混在・全 null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateContactInfo_AllNullFields_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、address=null、phone=null、email=null、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateContactInfo を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateContactInfo.sql の内容と一致。CustomerId=1001、Address=DBNull.Value、Phone=DBNull.Value、Email=DBNull.Value、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateContactInfo。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.57 UT-SV-CUSTREPO-057：更新0件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateContactInfo(int customerId, string? address, string? phone, string? email, DateTime updatedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新0件における 任意入力の全あり・混在・全 null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateContactInfo_ZeroRows_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | customerId=1001、address="Test Address Updated"、phone="09000000009"、email="updated@example.test"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | NonQuery | EnqueueNonQuery(0) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateContactInfo を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateContactInfo.sql の内容と一致。CustomerId=1001、Address="Test Address Updated"、Phone="09000000009"、Email="updated@example.test"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateContactInfo。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.58 UT-SV-CUSTREPO-058：更新2件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateContactInfo(int customerId, string? address, string? phone, string? email, DateTime updatedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新2件における 任意入力の全あり・混在・全 null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateContactInfo_MultipleRows_ReturnsCountAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、address="Test Address Updated"、phone="09000000009"、email="updated@example.test"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(2) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateContactInfo を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2 を返す（件数を補正せず、そのまま返す） | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateContactInfo.sql の内容と一致。CustomerId=1001、Address="Test Address Updated"、Phone="09000000009"、Email="updated@example.test"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateContactInfo。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.59 UT-SV-CUSTREPO-059：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateContactInfo(int customerId, string? address, string? phone, string? email, DateTime updatedAt) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | DB実行例外における 任意入力の全あり・混在・全 null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateContactInfo_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、address="Test Address Updated"、phone="09000000009"、email="updated@example.test"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateContactInfo を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | UpdateContactInfo.sql の内容と一致。CustomerId=1001、Address="Test Address Updated"、Phone="09000000009"、Email="updated@example.test"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=UpdateContactInfo。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.60 UT-SV-CUSTREPO-060：開始ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateContactInfo(int customerId, string? address, string? phone, string? email, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 開始ログ例外・DB成功（CR-01）における 任意入力の全あり・混在・全 null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateContactInfo_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、address="Test Address Updated"、phone="09000000009"、email="updated@example.test"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateContactInfo を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateContactInfo.sql の内容と一致。CustomerId=1001、Address="Test Address Updated"、Phone="09000000009"、Email="updated@example.test"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateContactInfo。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.61 UT-SV-CUSTREPO-061：終了ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateContactInfo(int customerId, string? address, string? phone, string? email, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB成功（CR-01）における 任意入力の全あり・混在・全 null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateContactInfo_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、address="Test Address Updated"、phone="09000000009"、email="updated@example.test"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateContactInfo を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateContactInfo.sql の内容と一致。CustomerId=1001、Address="Test Address Updated"、Phone="09000000009"、Email="updated@example.test"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateContactInfo。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.62 UT-SV-CUSTREPO-062：終了ログ例外・DB失敗（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | UpdateContactInfo(int customerId, string? address, string? phone, string? email, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB失敗（CR-01）における 任意入力の全あり・混在・全 null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / UpdateContactInfo_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、address="Test Address Updated"、phone="09000000009"、email="updated@example.test"、updatedAt=D2 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.UpdateContactInfo を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | UpdateContactInfo.sql の内容と一致。CustomerId=1001、Address="Test Address Updated"、Phone="09000000009"、Email="updated@example.test"、UpdateAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=UpdateContactInfo。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.63 UT-SV-CUSTREPO-063：更新1件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | RemoveCustomer(int customerId, bool isDeleted, string? deletedReason, DateTime deletedAt) |
| テスト観点 | 正常系・分岐処理 |
| 検証目的・仕様根拠 | 更新1件における 削除フラグ・削除理由の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / RemoveCustomer_OneRow_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、isDeleted=true、deletedReason="withdrawal"、deletedAt=D3 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.RemoveCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | RemoveCustomer.sql の内容と一致。CustomerId=1001、IsDeleted=true、DeletedReason="withdrawal"、DeletedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=RemoveCustomer。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.64 UT-SV-CUSTREPO-064：削除理由 null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | RemoveCustomer(int customerId, bool isDeleted, string? deletedReason, DateTime deletedAt) |
| テスト観点 | 正常系・依存先呼び出し |
| 検証目的・仕様根拠 | 削除理由 nullにおける 削除フラグ・削除理由の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / RemoveCustomer_NullDeletedReason_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、isDeleted=true、deletedReason=null、deletedAt=D3 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.RemoveCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | RemoveCustomer.sql の内容と一致。CustomerId=1001、IsDeleted=true、DeletedReason=DBNull.Value、DeletedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=RemoveCustomer。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.65 UT-SV-CUSTREPO-065：更新0件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | RemoveCustomer(int customerId, bool isDeleted, string? deletedReason, DateTime deletedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新0件における 削除フラグ・削除理由の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / RemoveCustomer_ZeroRows_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：なし（null）。 |
| 入力値 | customerId=1001、isDeleted=false、deletedReason="withdrawal"、deletedAt=D3 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | NonQuery | EnqueueNonQuery(0) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.RemoveCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | RemoveCustomer.sql の内容と一致。CustomerId=1001、IsDeleted=false、DeletedReason="withdrawal"、DeletedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=RemoveCustomer。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.66 UT-SV-CUSTREPO-066：更新2件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | RemoveCustomer(int customerId, bool isDeleted, string? deletedReason, DateTime deletedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新2件における 削除フラグ・削除理由の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / RemoveCustomer_MultipleRows_ReturnsCountAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、isDeleted=true、deletedReason="withdrawal"、deletedAt=D3 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(2) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.RemoveCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2 を返す（件数を補正せず、そのまま返す） | Assert.Equal |
| 2 | SQL 及びパラメータ | RemoveCustomer.sql の内容と一致。CustomerId=1001、IsDeleted=true、DeletedReason="withdrawal"、DeletedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=RemoveCustomer。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.67 UT-SV-CUSTREPO-067：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | RemoveCustomer(int customerId, bool isDeleted, string? deletedReason, DateTime deletedAt) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | DB実行例外における 削除フラグ・削除理由の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / RemoveCustomer_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、isDeleted=true、deletedReason="withdrawal"、deletedAt=D3 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.RemoveCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | RemoveCustomer.sql の内容と一致。CustomerId=1001、IsDeleted=true、DeletedReason="withdrawal"、DeletedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=RemoveCustomer。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.68 UT-SV-CUSTREPO-068：開始ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | RemoveCustomer(int customerId, bool isDeleted, string? deletedReason, DateTime deletedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 開始ログ例外・DB成功（CR-01）における 削除フラグ・削除理由の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / RemoveCustomer_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、isDeleted=true、deletedReason="withdrawal"、deletedAt=D3 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.RemoveCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | RemoveCustomer.sql の内容と一致。CustomerId=1001、IsDeleted=true、DeletedReason="withdrawal"、DeletedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START のみ InvalidOperationException を送出。他方は成功）。Operation=RemoveCustomer。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.69 UT-SV-CUSTREPO-069：終了ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | RemoveCustomer(int customerId, bool isDeleted, string? deletedReason, DateTime deletedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB成功（CR-01）における 削除フラグ・削除理由の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / RemoveCustomer_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、isDeleted=true、deletedReason="withdrawal"、deletedAt=D3 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.RemoveCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | RemoveCustomer.sql の内容と一致。CustomerId=1001、IsDeleted=true、DeletedReason="withdrawal"、DeletedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=RemoveCustomer。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.70 UT-SV-CUSTREPO-070：終了ログ例外・DB失敗（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | RemoveCustomer(int customerId, bool isDeleted, string? deletedReason, DateTime deletedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB失敗（CR-01）における 削除フラグ・削除理由の null・更新件数・例外・ログ の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / RemoveCustomer_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | customerId=1001、isDeleted=true、deletedReason="withdrawal"、deletedAt=D3 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.RemoveCustomer を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | RemoveCustomer.sql の内容と一致。CustomerId=1001、IsDeleted=true、DeletedReason="withdrawal"、DeletedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=RemoveCustomer。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.71 UT-SV-CUSTREPO-071：1件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByIdForUpdate(int id) |
| テスト観点 | 正常系 |
| 検証目的・仕様根拠 | 1件取得における 単件取得・0件・複数件・例外・ログ・削除済み行・ロック用 SQL の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByIdForUpdate_SingleRow_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByIdForUpdate を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerByIdForUpdate.sql の内容と一致。Id=1001。FOR UPDATE を含み is_deleted=false 条件なし。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByIdForUpdate。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.72 UT-SV-CUSTREPO-072：論理削除済みレコード取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByIdForUpdate(int id) |
| テスト観点 | 正常系・依存先呼び出し |
| 検証目的・仕様根拠 | 論理削除済みレコード取得における 単件取得・0件・複数件・例外・ログ・削除済み行・ロック用 SQL の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByIdForUpdate_DeletedRow_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1003 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C3) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByIdForUpdate を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C3 の全15プロパティが一致し、IsDeleted=true、DeletedAt=D3、DeletedReason="withdrawal" を保持する（A-10）。Repository 側で除外しない | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerByIdForUpdate.sql の内容と一致。Id=1003。FOR UPDATE を含み is_deleted=false 条件なし。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByIdForUpdate。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.73 UT-SV-CUSTREPO-073：0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByIdForUpdate(int id) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 0件取得における 単件取得・0件・複数件・例外・ログ・削除済み行・ロック用 SQL の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByIdForUpdate_NoRows_ReturnsNull |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行、同一スキーマ) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByIdForUpdate を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | null を返す | Assert.Null |
| 2 | SQL 及びパラメータ | GetCustomerByIdForUpdate.sql の内容と一致。Id=1001。FOR UPDATE を含み is_deleted=false 条件なし。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByIdForUpdate。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.74 UT-SV-CUSTREPO-074：複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByIdForUpdate(int id) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 複数件取得における 単件取得・0件・複数件・例外・ログ・削除済み行・ロック用 SQL の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByIdForUpdate_MultipleRows_ThrowsInvalidOperationException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1、C1 の2行) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByIdForUpdate を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | InvalidOperationException を送出する（Dapper の単件取得契約。A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerByIdForUpdate.sql の内容と一致。Id=1001。FOR UPDATE を含み is_deleted=false 条件なし。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByIdForUpdate。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.75 UT-SV-CUSTREPO-075：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByIdForUpdate(int id) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | DB実行例外における 単件取得・0件・複数件・例外・ログ・削除済み行・ロック用 SQL の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByIdForUpdate_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCustomerByIdForUpdate を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerByIdForUpdate.sql の内容と一致。Id=1001。FOR UPDATE を含み is_deleted=false 条件なし。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerByIdForUpdate。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.76 UT-SV-CUSTREPO-076：開始ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByIdForUpdate(int id) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 開始ログ例外・DB成功（CR-01）における 単件取得・0件・複数件・例外・ログ・削除済み行・ロック用 SQL の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByIdForUpdate_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerByIdForUpdate を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerByIdForUpdate.sql の内容と一致。Id=1001。FOR UPDATE を含み is_deleted=false 条件なし。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（START のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerByIdForUpdate。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.77 UT-SV-CUSTREPO-077：終了ログ例外・DB成功（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByIdForUpdate(int id) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB成功（CR-01）における 単件取得・0件・複数件・例外・ログ・削除済み行・ロック用 SQL の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByIdForUpdate_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerByIdForUpdate を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが 3.2 の期待値と一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerByIdForUpdate.sql の内容と一致。Id=1001。FOR UPDATE を含み is_deleted=false 条件なし。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerByIdForUpdate。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.78 UT-SV-CUSTREPO-078：終了ログ例外・DB失敗（CR-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | GetCustomerByIdForUpdate(int id) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 終了ログ例外・DB失敗（CR-01）における 単件取得・0件・複数件・例外・ログ・削除済み行・ロック用 SQL の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / GetCustomerByIdForUpdate_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の共通条件。トランザクション：あり（txMock.Object）。 |
| 入力値 | id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 dbException はケースごとに生成。 ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出。他方は成功 |

#### Act：実行内容

SUT.GetCustomerByIdForUpdate を上記引数で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出する（A-09） | A-09 |
| 2 | SQL 及びパラメータ | GetCustomerByIdForUpdate.sql の内容と一致。Id=1001。FOR UPDATE を含み is_deleted=false 条件なし。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START、END 各1回（END のみ InvalidOperationException を送出。他方は成功）。Operation=GetCustomerByIdForUpdate。END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.79 UT-SV-CUSTREPO-079：IDataAccess の差し替え

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CustomerRepository |
| テスト対象メソッド | IDataAccess DataAccess { set; } → GetCustomerById(int id) |
| テスト観点 | 依存先呼び出し・状態遷移 |
| 検証目的・仕様根拠 | IDataAccess の差し替えにおける ICustomerRepository 経由の差し替え後の依存先使用 の現行仕様を確認する。 |
| 対応テストコード | Repositories/CustomerRepositoryTests.cs / CustomerRepositoryTests / DataAccess_Reassigned_UsesNewConnectionAndTransaction |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 異なる Fake 接続 C1 / C2、Strict Mock DA1 / DA2 を生成。SUT は DA1 で生成。DA1 の Transaction=null、DA2 は C2 に紐づく txMock.Object。C1 / C2 は接続名称（Reader の行 C1 とは別）。 |
| 入力値 | DataAccess=DA2、id=1001 |
| その他 | 3.2～3.4 の該当データ・共通条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | DA1：C1 / null、DA2：C2 / txMock.Object |
| FakeDbConnection | Reader | C2：EnqueueReader(DataTable：C1) |
| ILogger&lt;CustomerRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

ICustomerRepository 型の SUT に DA2 を設定し、GetCustomerById(1001) を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の CustomerEntity。C1 の全15プロパティが一致する（A-10） | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCustomerById.sql の内容と一致。Id=1001。CustomerId ではなく Id のみ（CR-02）。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | C2 の Reader 1回、txMock.Object と同一参照。C1 の DB 実行・Open・Close は0回。DA1 は呼び出されず、DA2 の getter のみ各1回。Commit / Rollback / Dispose なし | A-03 / A-04 / DA1.VerifyNoOtherCalls |
| 4 | ログ出力 | START、END 各1回（START / END ともに成功）。Operation=GetCustomerById。END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定方法 | 単体テスト方針書 第8章。Coverlet / ReportGenerator |
| 改修前の測定対象 | 138行・12分岐（EV-SV-TXREPO-001 の統合 HTML 時点の基準） |
| 改修後の測定対象及び実測値 | 行155/155（100%）、分岐12/12（100%）。対象行17増、分岐不変、未実行0 |
| 分岐の根拠 | InsertCustomer の customerId > 0（両分岐2）、5件の更新/論理削除の count == 1（両分岐10）。全10メソッドの正常・異常時の finally 及びログ例外保護を確認 |
| 除外方針 | 新たな製品コードの個別除外は追加しない |
| 回帰結果 | 既存617件＋本書79件＝696件すべて合格、失敗・スキップ0 |

RepositoryBase.TryWriteLog の独自例外捕捉は基底クラス UT にて確認済み。本 UT で10メソッドすべての利用側（CR-01 30件）を検証する。CR-03 の DateTime / DbType.Date の記録、CR-04 の UpdatedAt バインド、CR-02 の Id 名称に重点を置く。分母増減は測定 HTML と製品コードの差分を確認した上で評価する。

カバレッジ報告書 Ver.0.20 の既存代替検証事項を維持する。CV-PENDING-013 は CustomerRepository 利用側30件確認済み、他3クラス未実施。CV-PENDING-014・015 は既存 TransactionRepository の実 DB・ログ、016・017 は CustomerRepository の実 DB・ログを継続管理する。Program.cs（CV-PENDING-001）、DataAccess、Entity、Service UT、AUTH-DTO-01、正式実行コミットの一括確認等を維持する。

カバレッジのみを目的とした製品改修・合理的理由のない除外は行わない。

## 7. 仕様書レビュー及び確定条件

- [x] 対象範囲及び対象外・代替検証が明確である。
- [x] CR-01～05 の改修内容とテスト観点が整合している。
- [x] 正常系、異常系、境界値及び全分岐の確認条件が明確である。
- [x] 共通データ、事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] ID、対応テストメソッド名及び79件の管理に重複・不足がない。
- [x] CR-03 の DbType 記録に必要なテスト専用 Fake の拡張方法が承認されている。
- [x] DB NULL の現行マッピング期待値、実 DB 検証範囲が妥当である。
- [x] 単体テスト方針書及び既存 TransactionRepository UT の方式との整合性が確認されている。
- [x] テストコードと仕様書の対応、テスト実行結果及び Evidence を確認した。
- [x] 行及び分岐カバレッジの実測値・測定範囲差分を確認した。

設計レビュー了承済み。DbType の共通 Fake 拡張も了承・ローカル実施済み。交付コード79件の ID・テスト名及び提供画面の合格表示を照合し、測定結果及び Evidence を確認した。変更済み実ソースの Git 登録・正式実行コミットの一致は別途確認する。設計変更時は改訂履歴に反映し再レビューする。

実行結果、合否、不具合、再テスト及び Evidence は単体テスト結果報告書へ、カバレッジ実測値と代替検証はカバレッジ報告書へ反映する。モジュールの完了判定は方針書 9.1、UT 工程全体の判定は 9.2 に従う。正式実行コミットは UT 工程完了時に一括確認予定とする。

### 7.1 確定結果（Ver.1.0）

| 項目 | 内容 |
|---|---|
| 確定日 | 2027/01/02 |
| UT 実施結果 | 79/79 合格（基本・依存先差替え49、CR-01 ログ異常30）、失敗・未実施0 |
| 全量回帰 | 696/696 合格（ServerProject 635、ShareProject 61、失敗・スキップ0、3.4秒） |
| 行カバレッジ | 100%（155/155） |
| 分岐カバレッジ | 100%（12/12） |
| 測定範囲 | 138→155行、12分岐不変・新規除外なし（CV-CHG-SV-016） |
| エビデンス ID | EV-SV-CUSTREPO-001 |
| 測定実行 ID | 20270102-223016-93c264d4 |
| 保存先 | docs/testing/evidence/ServerProject/Repositories/CustomerRepository/20270102-223016-93c264d4.zip |
| Git 登録 | 提供 ZIP 内容・ローカル配置確認済み、Git 未確認 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |

前回 TransactionRepository 測定との統合 HTML 比較（掲載89クラス）で CustomerRepository の測定対象138→155行（17増）、実行済み0→155行・0→12分岐、対象12分岐は不変。他88クラスの行・分岐集計は一致。ServerProject は1363/9609→1518/9626行・139/1393→151/1393分岐、全体1426/9672→1581/9689行・166/1420→178/1420分岐。新規除外なし。

EV-SV-CUSTREPO-001 の ZIP は CRC 検査正常（135エントリ）。両テストプロジェクトの原始 XML とルート配置コピーはそれぞれ同一。CoverageReport/index.html、ServerProject_CustomerRepository.html、Screenshots/TestResult1.png～TestResult4.png・CoverageResult.png を確認。提供画面と ZIP 内画像はそれぞれ同寸法で内容が整合（形式変換による画素差あり）。全696件合格、失敗・スキップ0件、画面表示3.4秒、CustomerRepositoryTests 79件合格（693ミリ秒）及びクラス別行155/155・分岐12/12を確認。表示省略されたメソッド名は交付コード・仕様書との対応で補足。TRX は含まれないため個別 Assert の実測値、テスト実行と測定の同一性、実行済みローカルコードと Git の完全一致、正式実行コミットは未確定。提供 ZIP の Git blob SHA は 8a15019fd95771470987de63dfe7a5566da8ce07（正式実行 SHA ではない、Git 未登録）。