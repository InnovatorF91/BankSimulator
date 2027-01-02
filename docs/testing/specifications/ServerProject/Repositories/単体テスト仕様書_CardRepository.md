# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（CardRepository） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | Repositories / CardRepository |
| バージョン | Ver.1.0 |
| 作成日 | 2027/01/02 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5 |
| 設計基準コミット | bfb26caddee652c5fc90aeb70de4d2fdee34a280（CARD-01 改修前の Git 基準。提供されたローカル改修を含む） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2027/01/02 | 初版作成（CARD-01～05 対応方針反映、Moq + ADO.NET Fake による78件のテスト設計） |
| Ver.1.0 | 2027/01/02 | 仕様書承認、78件実装・全774件合格、行186/186・分岐14/14、Evidence 確認、確認方法参照の誤記訂正（20件、期待値変更なし） |

## 1. 目的

CardRepository のデータアクセス処理について、SQL ファイルの選択、Dapper への引数及びトランザクションの受け渡し、CardEntity の全属性マッピング、登録 ID・件数、条件付き更新の結果判定、例外伝播、ログ出力及びログ出力失敗時の業務処理への影響防止を確認する。

本書は単体テスト方針書 Ver.0.5、TransactionRepository 及び CustomerRepository の確定仕様書 Ver.1.0 の共通分離方式に従う。

### 1.1 製品コード改修の取扱い

| 管理 ID | 対象・対応方針 | 状況 |
|---|---|---|
| CARD-01 | 全10メソッドの START / END ログ計20箇所を RepositoryBase.TryWriteLog(Action) で保護。TR-01 の段階適用。開始ログ失敗時の継続、終了ログ失敗時の正常結果及び元例外保持を各メソッド3件、計30件で検証。 | 提供ソースの差分レビューで確認済み。78件及び全774件回帰合格、Git 登録未確認 |
| CARD-02 | 更新件数及び LogOutcome 判定は現行維持。DeactivateAllCards は0件を含む正常実行を Completed、条件付き更新は1=Completed、0=Rejected、その他=Failed とする。 | 方針了承済み |
| CARD-03 | 本クラス未参照の HasActiveCards.sql は開発側に存在せず、アップロード側で削除したとの利用者報告。対応メソッド・テストを新設しない。 | 次回 Git 登録審査で削除及び残存参照を確認 |
| CARD-04 | CardEntity、SELECT の既存別名、Program.cs の MatchNamesWithUnderscores を維持。 | 方針了承済み。実列名及び実 DB のマッピングは別途検証 |
| CARD-05 | CardService のカード封鎖処理で affectedRows == 0 のみを異常とする判定と Repository の件数判定に不整合がある。CardService UT 時に affectedRows != 1 への変更を検討・確認する。 | 既知の継続管理事項。本 UT では改修しない |

提供ソース：ServerProject/Repositories/CardRepository.cs（提供ファイル CardRepository(20270102-140005).cs）。SHA-256（提供ファイルのバイト列）：

`29d55fafe07515acda031200781e664469a08acec834b5a04eddb102b3b8d47e`

Git 基準ソースに20箇所の TryWriteLog 包装を反映した内容と提供ソースは、BOM・改行形式を正規化した比較で完全一致する。業務ロジック、SQLキー、引数、戻り値及びインターフェースの変更なし。使用される10 SQL は Git 基準コミットを根拠とする。ローカル UT 合格を確認。独立したビルド警告証跡、実行済みソースとの完全一致、実 DB、正式実行コミットは未確認。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

対象ソース：`ServerProject/Repositories/CardRepository.cs`

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | CardRepository | CardRepository(IDataAccess, ILogger&lt;CardRepository&gt;) | 公開メソッドによる依存先使用（間接確認） | UT-SV-CARDREPO-001 ～ UT-SV-CARDREPO-078 |
| 2 | CardRepository | DeactivateAllCards(long accountId, CardStatus status, DateTime deactivatedAt, DateTime updatedAt) | 0件を含む一括停用の戻り値・Completed 判定。既存停用時刻保持は実DBで確認 | UT-SV-CARDREPO-001 ～ UT-SV-CARDREPO-007 |
| 3 | CardRepository | GetCardById(long cardId) | 単件取得・0件・複数件、全14属性のマッピング | UT-SV-CARDREPO-008 ～ UT-SV-CARDREPO-015 |
| 4 | CardRepository | GetCardsByAccountId(long accountId) | 非 null リスト、全属性、Reader 順序の保持（SQL の実ソートは結合テスト） | UT-SV-CARDREPO-016 ～ UT-SV-CARDREPO-022 |
| 5 | CardRepository | CountUsableCardsByAccountIdAndType(long accountId, CardType cardType, short currentYear, short currentMonth) | COUNT の int 返却・null 結果、状態・年/月パラメータを確認。SQL の件数計算そのものは実DB | UT-SV-CARDREPO-023 ～ UT-SV-CARDREPO-030 |
| 6 | CardRepository | InsertNewCard(CardEntity card) | 登録ID・全11バインド・入力非変更、ID > 0 両分岐 | UT-SV-CARDREPO-031 ～ UT-SV-CARDREPO-039 |
| 7 | CardRepository | UpdateCardPIN(long cardId, string newPINHash, DateTime updatedAt) | 更新件数と count == 1、newPINHash から PINHash への転送 | UT-SV-CARDREPO-040 ～ UT-SV-CARDREPO-046 |
| 8 | CardRepository | UpdateCardStatusIfCurrentStatus(long cardId, CardStatus currentStatus, CardStatus newStatus, DateTime updatedAt) | 条件付き更新の Completed / Rejected / Failed、状態 enum 転送 | UT-SV-CARDREPO-047 ～ UT-SV-CARDREPO-053 |
| 9 | CardRepository | UpdatePINFailCount(long cardId, short newFailCount, DateTime updatedAt, DateTime? lockedUntil = null) | PIN失敗件数・ロック時刻、明示 null・省略時の既定値・count == 1 | UT-SV-CARDREPO-054 ～ UT-SV-CARDREPO-062 |
| 10 | CardRepository | GetCardByIdForUpdate(long cardId) | FOR UPDATE SQL 選択・トランザクション渡し・単件/0件/複数件・nullable マッピング | UT-SV-CARDREPO-063 ～ UT-SV-CARDREPO-070 |
| 11 | CardRepository | DeactivateCardForReplacement(long cardId, CardStatus currentStatus, long newCardId, DateTime now) | 旧カードの条件更新・新 ID と Inactive・同一 now の二箇所転送、三結果 | UT-SV-CARDREPO-071 ～ UT-SV-CARDREPO-077 |
| 12 | CardRepository | IDataAccess DataAccess { set; } → GetCardById(long cardId) | ICardRepository 経由の差し替え後の依存先使用 | UT-SV-CARDREPO-078 |

完全修飾名：ServerProject.Repositories.CardRepository。RepositoryBase の独自ロジック及び TryWriteLog 自体は既存 UT 仕様書 Ver.1.1 にて検証済み。基底クラス及び Entity の既存カバレッジ取扱いを変更しない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | 実 SQL、検索条件、並び順、永続化 | PostgreSQL、実データに依存 | 第3章、6.3 | ID/AccountId での検索・INSERT RETURNING・PIN更新・状態更新・ロック時刻の NULL 格納。GetCardsByAccountId の create_at DESC / card_id DESC を同時刻データで検証 |
| 2 | CountUsableCardsByAccountIdAndType の集計 | Fake は SQL を解釈しない | 第3章、6.3 | AccountId・CardType の相違、Active/Blocked を含み Inactive/Expired を除外、過去年・当年先月・当月・将来月/年・年越しの境界、COUNT の PostgreSQL bigint→int 変換 |
| 3 | 停用・交換 SQL、制約、排他制御 | 実 DB、同時実行に依存 | 第3章、6.3 | DeactivateAllCards の対象口座/状態・COALESCE による既存 deactivated_at 保持、0件・複数件及び既に同状態の行除外。DeactivateCardForReplacement の現状態一致、replaced_by/deactivated_at が NULL の条件、旧カード更新と新カードの FK・一意性・整合性。FOR UPDATE のロック待ち・競合、コミット/ロールバック、更新条件不一致を実 DB で確認 |
| 4 | Npgsql の型・列名変換、実ログ出力先 | 実プロバイダ、実スキーマ・起動設定に依存 | 第3章、6.3 | snake_case と Status/CreatedAt/UpdatedAt の別名、enum・smallint・bigint・日時・NULL の実データでの往復、MatchNamesWithUnderscores の起動設定、ログ出力先の設定・永続化を別途確認 |
| 5 | Entity の単純保持、ICardRepository の宣言、Dapper 自体 | 既存除外又は製品独自ロジックなし | 8.2、8.3.2 | 公開インターフェースと実 Dapper マッピングの利用は本 UT で確認。新規除外なし |
| 6 | カード発行・期限・PIN照合・ロック時間の算出、口座・顧客権限、カード交換の整合性 | 業務判断・トランザクション管理は利用側の責務 | 第3章、6.3 | CardService / AccountService / AccountAdminService の UT。CARD-05 は CardService UT 時に対応、実トランザクションは結合テスト |
| 7 | HasActiveCards.sql（CARD-03） | 対応メソッドなし、削除済みとの利用者報告 | 第3章 | 次回 Git 審査にて削除及び参照残存の有無を確認する。専用 UT なし |

Fake は SQL を解析・検索・更新・ソート・ロックしない。返却行・スカラー値・影響件数はテストから設定する。複数件更新・負のID・スカラー結果なし等は防御的戻り値契約の検証であり、実 DB で発生することを保証しない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章準拠。xUnit v3 / Moq / Coverlet / ReportGenerator |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Repositories/CardRepositoryTests.cs |
| 共通支援コード | Repositories/TestSupport/ の既存5ファイルを再利用。現時点で拡張不要 |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及び既存個別除外設定 |
| 分離方法 | Moq + ADO.NET Fake。実 Dapper 拡張を通す。PostgreSQL には接続しない |
| 独立性 | ケースごとに依存先を新規生成。実行順・実時刻に依存しない。SQL ファイル及び Dapper 全体設定をテストから変更しない |
| テストデータ | 架空のカード番号及び PIN ハッシュ相当の固定文字列のみ使用。実機密情報を使用しない |

### 3.1 共通依存先及び分離方法

| 依存先 | 設定・使用方法 |
|---|---|
| IDataAccess | RepositoryTestHelper.CreateDataAccessMock（Strict）。DbConnection、DbTransaction、UseTransaction |
| DbConnection / DbCommand / DbParameter / DbParameterCollection | FakeDbConnection、FakeDbCommand、FakeDbParameter、FakeDbParameterCollection。初期状態 Open。既存 FakeDbParameterSnapshot の Name / Value / DbType を利用できる |
| DbTransaction | あり：RepositoryTestHelper.CreateTransactionMock(connection).Object。なし：null |
| ILogger&lt;CardRepository&gt; | RepositoryTestHelper.CreateLoggerMock&lt;CardRepository&gt;()（Loose）。実ログ出力先なし |
| SQL | RepositoryTestHelper.ReadSql("Card", SQL名（拡張子なし）) で実ファイルを取得。UpdatePINFailCount の SQL ファイルは UpdateCardPINFailCount.sql |
| Reader | EnqueueReader(DataTable)。0行も同一スキーマ。QuerySingleOrDefaultAsync / QueryAsync を実際に通す |
| Scalar | EnqueueScalar(value)。COUNT は PostgreSQL の COUNT 相当の long を投入して int への変換を確認。INSERT は long、結果なしは null |
| NonQuery | EnqueueNonQuery(int affectedRows)。ExecuteAsync を実際に通す |
| DB 実行例外 | EnqueueException(FakeDbOperation.Reader / Scalar / NonQuery, dbException)。dbException = new TimeoutException("Simulated DB failure.") |
| ログ例外 | START 又は END の ILogger.Log 呼び出しを記録後、別の InvalidOperationException を送出。他方のログは正常 |

既存 Fake の Reader / Scalar / NonQuery は TransactionRepository、CustomerRepository の計123件で段階確認済み。共通支援コードは原則変更しない。製品コードへのテスト用ラッパー追加なし。

### 3.2 共通テストデータ（Reader）

D1=2026/12/01 09:00:00 UTC、D2=2026/12/02 09:00:00 UTC、D3=2026/12/03 09:00:00 UTC。すべて DateTimeKind.Utc とする。

| プロパティ（CLR 型） | C1：nullable 全て null | C2：nullable 全て値あり |
|---|---|---|
| CardId (long) | 9001L | 9002L |
| AccountId (long) | 5001L | 5001L |
| CardNumber (string) | "TEST-CARD-001" | "TEST-CARD-002" |
| ExpiryYear (short) | 2029 | 2030 |
| ExpiryMonth (short) | 12 | 1 |
| PINHash (string) | "TEST-PIN-HASH-001" | "TEST-PIN-HASH-002" |
| PINFailCount (short) | 0 | 3 |
| PINLockedUntil (DateTime?) | DB NULL → null | D3 |
| CardType (CardType) | Debit (0) | ATM (1) |
| Status (CardStatus) | Active (0) | Inactive (1) |
| DeactivatedAt (DateTime?) | DB NULL → null | D3 |
| ReplacedBy (long?) | DB NULL → null | 9003L |
| CreatedAt (DateTime) | D1 | D2 |
| UpdatedAt (DateTime) | D2 | D3 |

DataTable の列名は CLR プロパティ名と一致させる。enum 列は int、long/short 列は対応型、nullable 列は非 nullable の基底型、NULL は DBNull.Value、日時列は DateTimeMode=Utc とする。全14項目を個別比較する。C2 は実スキーマの業務制約を保証するデータではなくマッピング検証専用。CardEntity の nullable 3属性の初期値は null。Dapper の既定 ApplyNullValues を変更しない。実 DB の列名・データ型・起動設定は別途検証する。

### 3.3 共通テストデータ（登録入力・引数）

I1：CardId=0、AccountId=5001L、CardNumber="TEST-CARD-003"、ExpiryYear=(short)2030、ExpiryMonth=(short)12、PINHash="TEST-PIN-HASH-003"、PINFailCount=(short)3、PINLockedUntil=D3、CardType=Debit、Status=Active、DeactivatedAt=null、ReplacedBy=null、CreatedAt=D1、UpdatedAt=D2。  
I2：I1 と同様だが CardNumber="TEST-CARD-004"、PINFailCount=0、PINLockedUntil=null、CardType=ATM。作成時刻と更新時刻を別値にし、それぞれの値が独立して伝達されることを確認する。値はテスト専用入力であり実 DB の業務制約は保証しない。

| DbParameter 名 | I1 | I2 |
|---|---|---|
| AccountId | 5001L | 5001L |
| CardNumber | "TEST-CARD-003" | "TEST-CARD-004" |
| ExpiryYear | (short)2030 | (short)2030 |
| ExpiryMonth | (short)12 | (short)12 |
| PINHash | "TEST-PIN-HASH-003" | "TEST-PIN-HASH-003" |
| PINFailCount | (short)3 | (short)0 |
| PINLockedUntil | D3 | DBNull.Value |
| CardType | 0 (int) | 1 (int) |
| Status | 0 (int) | 0 (int) |
| CreatedAt | D1 | D1 |
| UpdatedAt | D2 | D2 |

InsertNewCard.sql の11パラメータを過不足なく比較。参照しない CardId / DeactivatedAt / ReplacedBy はコマンドに含めない。登録入力の全14属性は実行前後で不変（DB例外時を含む）。新IDを入力 Entity に設定する処理は Service の責務。

### 3.4 共通 Assert（全ケースに適用）

| ID | 確認項目 | 期待結果・確認方法 |
|---|---|---|
| A-01 | SQL | FakeDbExecution.CommandText が指定実ファイルの内容と一致（Assert.Equal）、CommandType.Text。下記 SQL 文面の確認も行う |
| A-02 | パラメータ | 指定の名称・値・個数が完全一致、欠落・余分なし。順序非依存。enum は int、NULL は DBNull.Value、short/long は対応型。Assert.Single(collection, predicate)、必要な型は Assert.IsType 等で警告なく検証。DbType だけで Npgsql の実型を保証しない |
| A-03 | DB 実行 | 指定操作 Reader/Scalar/NonQuery 1回、Executions.Count=1、PendingCount=0、OpenCount=0、CloseCount=0。例外時も実行履歴を確認 |
| A-04 | IDataAccess / Transaction | DbConnection と DbTransaction は各1回取得。指定 tx と同一参照又は null、Commit/Rollback/Dispose 等の追加呼び出しなし（VerifyNoOtherCalls） |
| A-05 | START | Debug、ILogger.Log 試行1回。構造化ログ {OriginalFormat}=START {Operation}、Operation=対象メソッド名 |
| A-06 | END | Debug、ILogger.Log 試行1回。{OriginalFormat}=END {Operation} {Outcome} ElapsedMilliseconds={ElapsedMilliseconds} ErrorCode={ErrorCode}、Operation=対象メソッド名、Outcome=指定値、ElapsedMilliseconds は long かつ0以上、ErrorCode=null |
| A-07 | 順序・ログ例外 | START時のDB履歴0件→DB実行→END時1件。ログ試行計2回、追加ログ・再試行なし。指定ログだけ例外を発生させ、他方は正常。例外は記録後に送出し、実出力成功とは区別 |
| A-08 | INSERT 入力非変更 | InsertNewCard のみ。CardId を含む全14属性が実行前後で一致、DB例外時も検証 |
| A-09 | 例外 | DB例外は Assert.ThrowsAsync&lt;TimeoutException&gt; と Assert.Same。複数行の単件取得は InvalidOperationException、メッセージ固定なし |
| A-10 | Entity マッピング | 非 null 行の全14属性比較（3.2）、List は型・件数・順序と各要素の値も比較 |
| A-11 | 既定引数 | UpdatePINFailCount の引数省略ケースで第4引数を渡さず呼び出し、PINLockedUntil=DBNull.Value を確認。明示 null ケースも独立して検証 |

SQL 文面の確認（製品 SQL の意味・実行結果を保証しない）：
- DeactivateAllCards：account_id 条件、card_status <> @Status、COALESCE(deactivated_at, @DeactivatedAt)。
- GetCardById / GetCardByIdForUpdate：card_id = @CardId、Status/CreatedAt/UpdatedAt の別名。後者のみ FOR UPDATE。
- GetCardsByAccountId：account_id = @AccountId、ORDER BY create_at DESC, card_id DESC。
- CountUsableCardsByAccountIdAndType：account_id/card_type、Active/Blocked の IN、expiry_year と expiry_month の境界述語。
- InsertNewCard：11項目の INSERT、RETURNING card_id。
- UpdateCardPIN：pin_hash = @PINHash、card_id 条件。
- UpdateCardStatusIfCurrentStatus：NewStatus と CurrentStatus 条件。
- UpdateCardPINFailCount：PINFailCount、PINLockedUntil、UpdatedAt、CardId。
- DeactivateCardForReplacement：InactiveStatus、CurrentStatus 条件、replaced_by IS NULL、deactivated_at IS NULL、NewCardId、両時刻。

拡張メソッドを直接 Mock せず、ILogger.Log&lt;TState&gt; の構造化データ（Invocations / Callback）を使用する。両ログ同時例外は基底クラスの既存 UT と各呼出し箇所の個別検証で担保し、追加ケースとはしない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-CARDREPO-001 | CardRepository | DeactivateAllCards | 正常系・境界値 | 0件更新 | DeactivateAllCards_ZeroRows_ReturnsZeroAndLogsCompleted |
| UT-SV-CARDREPO-002 | CardRepository | DeactivateAllCards | 正常系・境界値 | 1件更新 | DeactivateAllCards_OneRow_ReturnsOneAndLogsCompleted |
| UT-SV-CARDREPO-003 | CardRepository | DeactivateAllCards | 正常系・境界値 | 複数件更新 | DeactivateAllCards_MultipleRows_ReturnsCountAndLogsCompleted |
| UT-SV-CARDREPO-004 | CardRepository | DeactivateAllCards | 異常系 | DB実行例外 | DeactivateAllCards_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CARDREPO-005 | CardRepository | DeactivateAllCards | 異常系・ログ出力 | 開始ログ例外・DB成功（CARD-01） | DeactivateAllCards_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-006 | CardRepository | DeactivateAllCards | 異常系・ログ出力 | 終了ログ例外・DB成功（CARD-01） | DeactivateAllCards_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-007 | CardRepository | DeactivateAllCards | 異常系・ログ出力 | 終了ログ例外・DB失敗（CARD-01） | DeactivateAllCards_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CARDREPO-008 | CardRepository | GetCardById | 正常系・境界値 | 1件取得 | GetCardById_SingleRow_ReturnsMappedEntity |
| UT-SV-CARDREPO-009 | CardRepository | GetCardById | 正常系・境界値 | nullable 項目ありの行取得 | GetCardById_NullableFields_ReturnsMappedEntity |
| UT-SV-CARDREPO-010 | CardRepository | GetCardById | 正常系・境界値 | 0件取得 | GetCardById_NoRows_ReturnsNull |
| UT-SV-CARDREPO-011 | CardRepository | GetCardById | 異常系 | 複数件取得 | GetCardById_MultipleRows_ThrowsInvalidOperationException |
| UT-SV-CARDREPO-012 | CardRepository | GetCardById | 異常系 | DB実行例外 | GetCardById_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CARDREPO-013 | CardRepository | GetCardById | 異常系・ログ出力 | 開始ログ例外・DB成功（CARD-01） | GetCardById_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-014 | CardRepository | GetCardById | 異常系・ログ出力 | 終了ログ例外・DB成功（CARD-01） | GetCardById_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-015 | CardRepository | GetCardById | 異常系・ログ出力 | 終了ログ例外・DB失敗（CARD-01） | GetCardById_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CARDREPO-016 | CardRepository | GetCardsByAccountId | 正常系・境界値 | 0件取得 | GetCardsByAccountId_NoRows_ReturnsEmptyList |
| UT-SV-CARDREPO-017 | CardRepository | GetCardsByAccountId | 正常系・境界値 | 1件取得 | GetCardsByAccountId_SingleRow_ReturnsMappedList |
| UT-SV-CARDREPO-018 | CardRepository | GetCardsByAccountId | 正常系・境界値 | 複数件取得 | GetCardsByAccountId_MultipleRows_ReturnsMappedListInReaderOrder |
| UT-SV-CARDREPO-019 | CardRepository | GetCardsByAccountId | 異常系 | DB実行例外 | GetCardsByAccountId_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CARDREPO-020 | CardRepository | GetCardsByAccountId | 異常系・ログ出力 | 開始ログ例外・DB成功（CARD-01） | GetCardsByAccountId_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-021 | CardRepository | GetCardsByAccountId | 異常系・ログ出力 | 終了ログ例外・DB成功（CARD-01） | GetCardsByAccountId_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-022 | CardRepository | GetCardsByAccountId | 異常系・ログ出力 | 終了ログ例外・DB失敗（CARD-01） | GetCardsByAccountId_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CARDREPO-023 | CardRepository | CountUsableCardsByAccountIdAndType | 正常系・境界値 | 0件 | CountUsableCardsByAccountIdAndType_ZeroCount_ReturnsZero |
| UT-SV-CARDREPO-024 | CardRepository | CountUsableCardsByAccountIdAndType | 正常系・境界値 | 1件 | CountUsableCardsByAccountIdAndType_OneCount_ReturnsOne |
| UT-SV-CARDREPO-025 | CardRepository | CountUsableCardsByAccountIdAndType | 正常系・境界値 | 複数件 | CountUsableCardsByAccountIdAndType_MultipleCount_ReturnsCount |
| UT-SV-CARDREPO-026 | CardRepository | CountUsableCardsByAccountIdAndType | 正常系・境界値 | スカラー結果なし | CountUsableCardsByAccountIdAndType_NoScalarResult_ReturnsZero |
| UT-SV-CARDREPO-027 | CardRepository | CountUsableCardsByAccountIdAndType | 異常系 | DB実行例外 | CountUsableCardsByAccountIdAndType_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CARDREPO-028 | CardRepository | CountUsableCardsByAccountIdAndType | 異常系・ログ出力 | 開始ログ例外・DB成功（CARD-01） | CountUsableCardsByAccountIdAndType_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-029 | CardRepository | CountUsableCardsByAccountIdAndType | 異常系・ログ出力 | 終了ログ例外・DB成功（CARD-01） | CountUsableCardsByAccountIdAndType_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-030 | CardRepository | CountUsableCardsByAccountIdAndType | 異常系・ログ出力 | 終了ログ例外・DB失敗（CARD-01） | CountUsableCardsByAccountIdAndType_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CARDREPO-031 | CardRepository | InsertNewCard | 正常系・境界値 | 正の登録ID | InsertNewCard_PositiveId_ReturnsIdAndLogsCompleted |
| UT-SV-CARDREPO-032 | CardRepository | InsertNewCard | 正常系・境界値 | PINLockedUntil=null | InsertNewCard_NullableLockUntil_ReturnsIdAndLogsCompleted |
| UT-SV-CARDREPO-033 | CardRepository | InsertNewCard | 境界値・分岐処理 | ID=0 | InsertNewCard_ZeroId_ReturnsZeroAndLogsFailed |
| UT-SV-CARDREPO-034 | CardRepository | InsertNewCard | 境界値・分岐処理 | 負のID | InsertNewCard_NegativeId_ReturnsNegativeIdAndLogsFailed |
| UT-SV-CARDREPO-035 | CardRepository | InsertNewCard | 境界値・分岐処理 | スカラー結果なし | InsertNewCard_NoScalarResult_ReturnsZeroAndLogsFailed |
| UT-SV-CARDREPO-036 | CardRepository | InsertNewCard | 異常系 | DB実行例外 | InsertNewCard_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CARDREPO-037 | CardRepository | InsertNewCard | 異常系・ログ出力 | 開始ログ例外・DB成功（CARD-01） | InsertNewCard_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-038 | CardRepository | InsertNewCard | 異常系・ログ出力 | 終了ログ例外・DB成功（CARD-01） | InsertNewCard_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-039 | CardRepository | InsertNewCard | 異常系・ログ出力 | 終了ログ例外・DB失敗（CARD-01） | InsertNewCard_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CARDREPO-040 | CardRepository | UpdateCardPIN | 正常系・境界値 | 1件更新 | UpdateCardPIN_OneRow_ReturnsOneAndLogsCompleted |
| UT-SV-CARDREPO-041 | CardRepository | UpdateCardPIN | 境界値・分岐処理 | 0件更新 | UpdateCardPIN_ZeroRows_ReturnsZeroAndLogsFailed |
| UT-SV-CARDREPO-042 | CardRepository | UpdateCardPIN | 境界値・分岐処理 | 複数件更新 | UpdateCardPIN_MultipleRows_ReturnsCountAndLogsFailed |
| UT-SV-CARDREPO-043 | CardRepository | UpdateCardPIN | 異常系 | DB実行例外 | UpdateCardPIN_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CARDREPO-044 | CardRepository | UpdateCardPIN | 異常系・ログ出力 | 開始ログ例外・DB成功（CARD-01） | UpdateCardPIN_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-045 | CardRepository | UpdateCardPIN | 異常系・ログ出力 | 終了ログ例外・DB成功（CARD-01） | UpdateCardPIN_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-046 | CardRepository | UpdateCardPIN | 異常系・ログ出力 | 終了ログ例外・DB失敗（CARD-01） | UpdateCardPIN_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CARDREPO-047 | CardRepository | UpdateCardStatusIfCurrentStatus | 正常系・境界値 | 1件更新 | UpdateCardStatusIfCurrentStatus_OneRow_ReturnsOneAndLogsCompleted |
| UT-SV-CARDREPO-048 | CardRepository | UpdateCardStatusIfCurrentStatus | 境界値・分岐処理 | 0件更新 | UpdateCardStatusIfCurrentStatus_ZeroRows_ReturnsZeroAndLogsRejected |
| UT-SV-CARDREPO-049 | CardRepository | UpdateCardStatusIfCurrentStatus | 境界値・分岐処理 | 複数件更新 | UpdateCardStatusIfCurrentStatus_MultipleRows_ReturnsCountAndLogsFailed |
| UT-SV-CARDREPO-050 | CardRepository | UpdateCardStatusIfCurrentStatus | 異常系 | DB実行例外 | UpdateCardStatusIfCurrentStatus_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CARDREPO-051 | CardRepository | UpdateCardStatusIfCurrentStatus | 異常系・ログ出力 | 開始ログ例外・DB成功（CARD-01） | UpdateCardStatusIfCurrentStatus_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-052 | CardRepository | UpdateCardStatusIfCurrentStatus | 異常系・ログ出力 | 終了ログ例外・DB成功（CARD-01） | UpdateCardStatusIfCurrentStatus_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-053 | CardRepository | UpdateCardStatusIfCurrentStatus | 異常系・ログ出力 | 終了ログ例外・DB失敗（CARD-01） | UpdateCardStatusIfCurrentStatus_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CARDREPO-054 | CardRepository | UpdatePINFailCount | 正常系・境界値 | ロック時刻あり | UpdatePINFailCount_LockUntilSpecified_ReturnsOneAndLogsCompleted |
| UT-SV-CARDREPO-055 | CardRepository | UpdatePINFailCount | 正常系・境界値 | ロック時刻明示 null・失敗回数リセット | UpdatePINFailCount_ExplicitNullLockUntil_ReturnsOneAndLogsCompleted |
| UT-SV-CARDREPO-056 | CardRepository | UpdatePINFailCount | 正常系・境界値 | ロック時刻引数省略 | UpdatePINFailCount_DefaultLockUntil_ReturnsOneAndLogsCompleted |
| UT-SV-CARDREPO-057 | CardRepository | UpdatePINFailCount | 境界値・分岐処理 | 0件更新 | UpdatePINFailCount_ZeroRows_ReturnsZeroAndLogsFailed |
| UT-SV-CARDREPO-058 | CardRepository | UpdatePINFailCount | 境界値・分岐処理 | 複数件更新 | UpdatePINFailCount_MultipleRows_ReturnsCountAndLogsFailed |
| UT-SV-CARDREPO-059 | CardRepository | UpdatePINFailCount | 異常系 | DB実行例外 | UpdatePINFailCount_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CARDREPO-060 | CardRepository | UpdatePINFailCount | 異常系・ログ出力 | 開始ログ例外・DB成功（CARD-01） | UpdatePINFailCount_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-061 | CardRepository | UpdatePINFailCount | 異常系・ログ出力 | 終了ログ例外・DB成功（CARD-01） | UpdatePINFailCount_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-062 | CardRepository | UpdatePINFailCount | 異常系・ログ出力 | 終了ログ例外・DB失敗（CARD-01） | UpdatePINFailCount_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CARDREPO-063 | CardRepository | GetCardByIdForUpdate | 正常系・境界値 | 1件取得 | GetCardByIdForUpdate_SingleRow_ReturnsMappedEntity |
| UT-SV-CARDREPO-064 | CardRepository | GetCardByIdForUpdate | 正常系・境界値 | nullable 項目ありの行取得 | GetCardByIdForUpdate_NullableFields_ReturnsMappedEntity |
| UT-SV-CARDREPO-065 | CardRepository | GetCardByIdForUpdate | 正常系・境界値 | 0件取得 | GetCardByIdForUpdate_NoRows_ReturnsNull |
| UT-SV-CARDREPO-066 | CardRepository | GetCardByIdForUpdate | 異常系 | 複数件取得 | GetCardByIdForUpdate_MultipleRows_ThrowsInvalidOperationException |
| UT-SV-CARDREPO-067 | CardRepository | GetCardByIdForUpdate | 異常系 | DB実行例外 | GetCardByIdForUpdate_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CARDREPO-068 | CardRepository | GetCardByIdForUpdate | 異常系・ログ出力 | 開始ログ例外・DB成功（CARD-01） | GetCardByIdForUpdate_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-069 | CardRepository | GetCardByIdForUpdate | 異常系・ログ出力 | 終了ログ例外・DB成功（CARD-01） | GetCardByIdForUpdate_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-070 | CardRepository | GetCardByIdForUpdate | 異常系・ログ出力 | 終了ログ例外・DB失敗（CARD-01） | GetCardByIdForUpdate_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CARDREPO-071 | CardRepository | DeactivateCardForReplacement | 正常系・境界値 | 1件更新 | DeactivateCardForReplacement_OneRow_ReturnsOneAndLogsCompleted |
| UT-SV-CARDREPO-072 | CardRepository | DeactivateCardForReplacement | 境界値・分岐処理 | 0件更新 | DeactivateCardForReplacement_ZeroRows_ReturnsZeroAndLogsRejected |
| UT-SV-CARDREPO-073 | CardRepository | DeactivateCardForReplacement | 境界値・分岐処理 | 複数件更新 | DeactivateCardForReplacement_MultipleRows_ReturnsCountAndLogsFailed |
| UT-SV-CARDREPO-074 | CardRepository | DeactivateCardForReplacement | 異常系 | DB実行例外 | DeactivateCardForReplacement_DatabaseThrows_PropagatesOriginalException |
| UT-SV-CARDREPO-075 | CardRepository | DeactivateCardForReplacement | 異常系・ログ出力 | 開始ログ例外・DB成功（CARD-01） | DeactivateCardForReplacement_StartLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-076 | CardRepository | DeactivateCardForReplacement | 異常系・ログ出力 | 終了ログ例外・DB成功（CARD-01） | DeactivateCardForReplacement_EndLogThrows_PreservesSuccessfulResult |
| UT-SV-CARDREPO-077 | CardRepository | DeactivateCardForReplacement | 異常系・ログ出力 | 終了ログ例外・DB失敗（CARD-01） | DeactivateCardForReplacement_EndLogThrows_PreservesOriginalDatabaseException |
| UT-SV-CARDREPO-078 | CardRepository | DataAccess → GetCardById | 依存先呼び出し・状態遷移 | IDataAccess の差し替え | DataAccess_Reassigned_UsesNewConnectionAndTransaction |

| 区分 | 件数 |
|---|---:|
| 基本・境界・DB例外・依存先差し替え | 48 |
| CARD-01 ログ例外 | 30 |
| 合計 | 78 |

## 5. テストケース詳細

第3章の共通条件を全ケースに適用する。原則として指定依存先を注入した SUT に対し await で対象メソッドを実行する。個々の期待値は設計値であり、テスト合格画面をもって確認した（個別 Assert の実測値は記録されていない）。各ケースを独立した Fact として実装し、全78件の合格を確認した。

### 5.1 UT-SV-CARDREPO-001：0件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateAllCards(long accountId, CardStatus status, DateTime deactivatedAt, DateTime updatedAt) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 0件を含む一括停用の戻り値・Completed 判定。既存停用時刻保持は実DBで確認 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateAllCards_ZeroRows_ReturnsZeroAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, status=Inactive, deactivatedAt=D2, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(0) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.DeactivateAllCards を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | DeactivateAllCards.sql の内容と一致。AccountId=5001 (long)、Status=1 (int)、DeactivatedAt=D2、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=DeactivateAllCards、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.2 UT-SV-CARDREPO-002：1件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateAllCards(long accountId, CardStatus status, DateTime deactivatedAt, DateTime updatedAt) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 0件を含む一括停用の戻り値・Completed 判定。既存停用時刻保持は実DBで確認 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateAllCards_OneRow_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, status=Inactive, deactivatedAt=D2, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.DeactivateAllCards を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | DeactivateAllCards.sql の内容と一致。AccountId=5001 (long)、Status=1 (int)、DeactivatedAt=D2、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=DeactivateAllCards、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.3 UT-SV-CARDREPO-003：複数件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateAllCards(long accountId, CardStatus status, DateTime deactivatedAt, DateTime updatedAt) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 0件を含む一括停用の戻り値・Completed 判定。既存停用時刻保持は実DBで確認 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateAllCards_MultipleRows_ReturnsCountAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, status=Inactive, deactivatedAt=D2, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(3) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.DeactivateAllCards を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 3 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | DeactivateAllCards.sql の内容と一致。AccountId=5001 (long)、Status=1 (int)、DeactivatedAt=D2、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=DeactivateAllCards、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.4 UT-SV-CARDREPO-004：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateAllCards(long accountId, CardStatus status, DateTime deactivatedAt, DateTime updatedAt) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 0件を含む一括停用の戻り値・Completed 判定。既存停用時刻保持は実DBで確認 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateAllCards_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, status=Inactive, deactivatedAt=D2, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.DeactivateAllCards を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | DeactivateAllCards.sql の内容と一致。AccountId=5001 (long)、Status=1 (int)、DeactivatedAt=D2、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=DeactivateAllCards、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.5 UT-SV-CARDREPO-005：開始ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateAllCards(long accountId, CardStatus status, DateTime deactivatedAt, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 0件を含む一括停用の戻り値・Completed 判定。既存停用時刻保持は実DBで確認 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateAllCards_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, status=Inactive, deactivatedAt=D2, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(3) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.DeactivateAllCards を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 3 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | DeactivateAllCards.sql の内容と一致。AccountId=5001 (long)、Status=1 (int)、DeactivatedAt=D2、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START のみ InvalidOperationException を送出、他方は成功）。Operation=DeactivateAllCards、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.6 UT-SV-CARDREPO-006：終了ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateAllCards(long accountId, CardStatus status, DateTime deactivatedAt, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 0件を含む一括停用の戻り値・Completed 判定。既存停用時刻保持は実DBで確認 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateAllCards_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, status=Inactive, deactivatedAt=D2, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(3) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.DeactivateAllCards を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 3 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | DeactivateAllCards.sql の内容と一致。AccountId=5001 (long)、Status=1 (int)、DeactivatedAt=D2、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=DeactivateAllCards、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.7 UT-SV-CARDREPO-007：終了ログ例外・DB失敗（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateAllCards(long accountId, CardStatus status, DateTime deactivatedAt, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 0件を含む一括停用の戻り値・Completed 判定。既存停用時刻保持は実DBで確認 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateAllCards_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, status=Inactive, deactivatedAt=D2, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.DeactivateAllCards を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | DeactivateAllCards.sql の内容と一致。AccountId=5001 (long)、Status=1 (int)、DeactivatedAt=D2、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=DeactivateAllCards、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.8 UT-SV-CARDREPO-008：1件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardById(long cardId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 単件取得・0件・複数件、全14属性のマッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardById_SingleRow_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardById を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | C1 の全14属性を持つ非 null の CardEntity | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCardById.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardById、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.9 UT-SV-CARDREPO-009：nullable 項目ありの行取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardById(long cardId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 単件取得・0件・複数件、全14属性のマッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardById_NullableFields_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9002 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C2) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardById を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | C2 の全14属性を持つ非 null の CardEntity | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCardById.sql の内容と一致。CardId=9002 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardById、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.10 UT-SV-CARDREPO-010：0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardById(long cardId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 単件取得・0件・複数件、全14属性のマッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardById_NoRows_ReturnsNull |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：null |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行（同一スキーマ）) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardById を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | null を返す | Assert.Null |
| 2 | SQL 及びパラメータ | GetCardById.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardById、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.11 UT-SV-CARDREPO-011：複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardById(long cardId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 単件取得・0件・複数件、全14属性のマッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardById_MultipleRows_ThrowsInvalidOperationException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1、C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardById を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | InvalidOperationException を送出（メッセージ固定なし） | A-09 |
| 2 | SQL 及びパラメータ | GetCardById.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardById、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.12 UT-SV-CARDREPO-012：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardById(long cardId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 単件取得・0件・複数件、全14属性のマッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardById_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardById を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | GetCardById.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardById、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.13 UT-SV-CARDREPO-013：開始ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardById(long cardId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 単件取得・0件・複数件、全14属性のマッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardById_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.GetCardById を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | C1 の全14属性を持つ非 null の CardEntity | A-10 |
| 2 | SQL 及びパラメータ | GetCardById.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START のみ InvalidOperationException を送出、他方は成功）。Operation=GetCardById、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.14 UT-SV-CARDREPO-014：終了ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardById(long cardId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 単件取得・0件・複数件、全14属性のマッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardById_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.GetCardById を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | C1 の全14属性を持つ非 null の CardEntity | A-10 |
| 2 | SQL 及びパラメータ | GetCardById.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=GetCardById、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.15 UT-SV-CARDREPO-015：終了ログ例外・DB失敗（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardById(long cardId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 単件取得・0件・複数件、全14属性のマッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardById_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.GetCardById を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | GetCardById.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=GetCardById、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.16 UT-SV-CARDREPO-016：0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardsByAccountId(long accountId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 非 null リスト、全属性、Reader 順序の保持（SQL の実ソートは結合テスト） |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardsByAccountId_NoRows_ReturnsEmptyList |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：null |
| 入力値 | accountId=5001 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行（同一スキーマ）) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardsByAccountId を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 非 null の List&lt;CardEntity&gt;、Count=0 | Assert.IsType / Assert.Empty |
| 2 | SQL 及びパラメータ | GetCardsByAccountId.sql の内容と一致。AccountId=5001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardsByAccountId、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.17 UT-SV-CARDREPO-017：1件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardsByAccountId(long accountId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 非 null リスト、全属性、Reader 順序の保持（SQL の実ソートは結合テスト） |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardsByAccountId_SingleRow_ReturnsMappedList |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardsByAccountId を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | List&lt;CardEntity&gt;、Count=1、C1 の全14属性一致 | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCardsByAccountId.sql の内容と一致。AccountId=5001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardsByAccountId、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.18 UT-SV-CARDREPO-018：複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardsByAccountId(long accountId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 非 null リスト、全属性、Reader 順序の保持（SQL の実ソートは結合テスト） |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardsByAccountId_MultipleRows_ReturnsMappedListInReaderOrder |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C2、C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardsByAccountId を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | List&lt;CardEntity&gt;、Count=2、順番は C2→C1、全14属性を各行比較 | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCardsByAccountId.sql の内容と一致。AccountId=5001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardsByAccountId、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.19 UT-SV-CARDREPO-019：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardsByAccountId(long accountId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 非 null リスト、全属性、Reader 順序の保持（SQL の実ソートは結合テスト） |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardsByAccountId_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardsByAccountId を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | GetCardsByAccountId.sql の内容と一致。AccountId=5001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardsByAccountId、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.20 UT-SV-CARDREPO-020：開始ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardsByAccountId(long accountId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 非 null リスト、全属性、Reader 順序の保持（SQL の実ソートは結合テスト） |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardsByAccountId_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C2、C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.GetCardsByAccountId を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | List&lt;CardEntity&gt;、Count=2、順番は C2→C1、全14属性を各行比較 | A-10 |
| 2 | SQL 及びパラメータ | GetCardsByAccountId.sql の内容と一致。AccountId=5001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START のみ InvalidOperationException を送出、他方は成功）。Operation=GetCardsByAccountId、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.21 UT-SV-CARDREPO-021：終了ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardsByAccountId(long accountId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 非 null リスト、全属性、Reader 順序の保持（SQL の実ソートは結合テスト） |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardsByAccountId_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C2、C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.GetCardsByAccountId を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | List&lt;CardEntity&gt;、Count=2、順番は C2→C1、全14属性を各行比較 | A-10 |
| 2 | SQL 及びパラメータ | GetCardsByAccountId.sql の内容と一致。AccountId=5001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=GetCardsByAccountId、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.22 UT-SV-CARDREPO-022：終了ログ例外・DB失敗（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardsByAccountId(long accountId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 非 null リスト、全属性、Reader 順序の保持（SQL の実ソートは結合テスト） |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardsByAccountId_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.GetCardsByAccountId を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | GetCardsByAccountId.sql の内容と一致。AccountId=5001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=GetCardsByAccountId、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.23 UT-SV-CARDREPO-023：0件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | CountUsableCardsByAccountIdAndType(long accountId, CardType cardType, short currentYear, short currentMonth) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | COUNT の int 返却・null 結果、状態・年/月パラメータを確認。SQL の件数計算そのものは実DB |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / CountUsableCardsByAccountIdAndType_ZeroCount_ReturnsZero |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：null |
| 入力値 | accountId=5001, cardType=Debit, currentYear=(short)2027, currentMonth=(short)1 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / null |
| FakeDbConnection | Scalar | EnqueueScalar(0L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.CountUsableCardsByAccountIdAndType を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | int 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | CountUsableCardsByAccountIdAndType.sql の内容と一致。AccountId=5001 (long)、CardType=0 (int)、CurrentYear=2027 (short)、CurrentMonth=1 (short)、ActiveStatus=0 (int)、BlockedStatus=2 (int)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=null。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=CountUsableCardsByAccountIdAndType、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.24 UT-SV-CARDREPO-024：1件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | CountUsableCardsByAccountIdAndType(long accountId, CardType cardType, short currentYear, short currentMonth) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | COUNT の int 返却・null 結果、状態・年/月パラメータを確認。SQL の件数計算そのものは実DB |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / CountUsableCardsByAccountIdAndType_OneCount_ReturnsOne |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, cardType=Debit, currentYear=(short)2027, currentMonth=(short)1 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(1L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.CountUsableCardsByAccountIdAndType を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | int 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | CountUsableCardsByAccountIdAndType.sql の内容と一致。AccountId=5001 (long)、CardType=0 (int)、CurrentYear=2027 (short)、CurrentMonth=1 (short)、ActiveStatus=0 (int)、BlockedStatus=2 (int)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=CountUsableCardsByAccountIdAndType、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.25 UT-SV-CARDREPO-025：複数件

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | CountUsableCardsByAccountIdAndType(long accountId, CardType cardType, short currentYear, short currentMonth) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | COUNT の int 返却・null 結果、状態・年/月パラメータを確認。SQL の件数計算そのものは実DB |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / CountUsableCardsByAccountIdAndType_MultipleCount_ReturnsCount |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, cardType=ATM, currentYear=(short)2027, currentMonth=(short)12 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(2L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.CountUsableCardsByAccountIdAndType を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | int 2 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | CountUsableCardsByAccountIdAndType.sql の内容と一致。AccountId=5001 (long)、CardType=1 (int)、CurrentYear=2027 (short)、CurrentMonth=12 (short)、ActiveStatus=0 (int)、BlockedStatus=2 (int)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=CountUsableCardsByAccountIdAndType、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.26 UT-SV-CARDREPO-026：スカラー結果なし

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | CountUsableCardsByAccountIdAndType(long accountId, CardType cardType, short currentYear, short currentMonth) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | COUNT の int 返却・null 結果、状態・年/月パラメータを確認。SQL の件数計算そのものは実DB |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / CountUsableCardsByAccountIdAndType_NoScalarResult_ReturnsZero |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, cardType=Debit, currentYear=(short)2027, currentMonth=(short)1 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(null) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.CountUsableCardsByAccountIdAndType を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | int 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | CountUsableCardsByAccountIdAndType.sql の内容と一致。AccountId=5001 (long)、CardType=0 (int)、CurrentYear=2027 (short)、CurrentMonth=1 (short)、ActiveStatus=0 (int)、BlockedStatus=2 (int)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=CountUsableCardsByAccountIdAndType、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.27 UT-SV-CARDREPO-027：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | CountUsableCardsByAccountIdAndType(long accountId, CardType cardType, short currentYear, short currentMonth) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | COUNT の int 返却・null 結果、状態・年/月パラメータを確認。SQL の件数計算そのものは実DB |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / CountUsableCardsByAccountIdAndType_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, cardType=Debit, currentYear=(short)2027, currentMonth=(short)1 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueException(FakeDbOperation.Scalar, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.CountUsableCardsByAccountIdAndType を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | CountUsableCardsByAccountIdAndType.sql の内容と一致。AccountId=5001 (long)、CardType=0 (int)、CurrentYear=2027 (short)、CurrentMonth=1 (short)、ActiveStatus=0 (int)、BlockedStatus=2 (int)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=CountUsableCardsByAccountIdAndType、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.28 UT-SV-CARDREPO-028：開始ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | CountUsableCardsByAccountIdAndType(long accountId, CardType cardType, short currentYear, short currentMonth) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | COUNT の int 返却・null 結果、状態・年/月パラメータを確認。SQL の件数計算そのものは実DB |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / CountUsableCardsByAccountIdAndType_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, cardType=Debit, currentYear=(short)2027, currentMonth=(short)1 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(1L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.CountUsableCardsByAccountIdAndType を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | int 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | CountUsableCardsByAccountIdAndType.sql の内容と一致。AccountId=5001 (long)、CardType=0 (int)、CurrentYear=2027 (short)、CurrentMonth=1 (short)、ActiveStatus=0 (int)、BlockedStatus=2 (int)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START のみ InvalidOperationException を送出、他方は成功）。Operation=CountUsableCardsByAccountIdAndType、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.29 UT-SV-CARDREPO-029：終了ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | CountUsableCardsByAccountIdAndType(long accountId, CardType cardType, short currentYear, short currentMonth) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | COUNT の int 返却・null 結果、状態・年/月パラメータを確認。SQL の件数計算そのものは実DB |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / CountUsableCardsByAccountIdAndType_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, cardType=Debit, currentYear=(short)2027, currentMonth=(short)1 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(1L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.CountUsableCardsByAccountIdAndType を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | int 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | CountUsableCardsByAccountIdAndType.sql の内容と一致。AccountId=5001 (long)、CardType=0 (int)、CurrentYear=2027 (short)、CurrentMonth=1 (short)、ActiveStatus=0 (int)、BlockedStatus=2 (int)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=CountUsableCardsByAccountIdAndType、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.30 UT-SV-CARDREPO-030：終了ログ例外・DB失敗（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | CountUsableCardsByAccountIdAndType(long accountId, CardType cardType, short currentYear, short currentMonth) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | COUNT の int 返却・null 結果、状態・年/月パラメータを確認。SQL の件数計算そのものは実DB |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / CountUsableCardsByAccountIdAndType_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | accountId=5001, cardType=Debit, currentYear=(short)2027, currentMonth=(short)1 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueException(FakeDbOperation.Scalar, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.CountUsableCardsByAccountIdAndType を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | CountUsableCardsByAccountIdAndType.sql の内容と一致。AccountId=5001 (long)、CardType=0 (int)、CurrentYear=2027 (short)、CurrentMonth=1 (short)、ActiveStatus=0 (int)、BlockedStatus=2 (int)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=CountUsableCardsByAccountIdAndType、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.31 UT-SV-CARDREPO-031：正の登録ID

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | InsertNewCard(CardEntity card) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 登録ID・全11バインド・入力非変更、ID > 0 両分岐 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / InsertNewCard_PositiveId_ReturnsIdAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | card=I1（3.3） |
| その他 | 3.2～3.4 の該当条件を使用。入力の全14属性を事前記録する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(9003L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertNewCard を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | long 9003 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertNewCard.sql の内容と一致。3.3 の I1 全11パラメータ。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=InsertNewCard、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力非変更 | CardId を含む全14属性が事前記録と一致 | A-08 |

### 5.32 UT-SV-CARDREPO-032：PINLockedUntil=null

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | InsertNewCard(CardEntity card) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 登録ID・全11バインド・入力非変更、ID > 0 両分岐 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / InsertNewCard_NullableLockUntil_ReturnsIdAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | card=I2（3.3） |
| その他 | 3.2～3.4 の該当条件を使用。入力の全14属性を事前記録する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(9003L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertNewCard を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | long 9003 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertNewCard.sql の内容と一致。3.3 の I2 全11パラメータ。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=InsertNewCard、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力非変更 | CardId を含む全14属性が事前記録と一致 | A-08 |

### 5.33 UT-SV-CARDREPO-033：ID=0

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | InsertNewCard(CardEntity card) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 登録ID・全11バインド・入力非変更、ID > 0 両分岐 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / InsertNewCard_ZeroId_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | card=I1（3.3） |
| その他 | 3.2～3.4 の該当条件を使用。入力の全14属性を事前記録する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(0L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertNewCard を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | long 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertNewCard.sql の内容と一致。3.3 の I1 全11パラメータ。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=InsertNewCard、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力非変更 | CardId を含む全14属性が事前記録と一致 | A-08 |

### 5.34 UT-SV-CARDREPO-034：負のID

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | InsertNewCard(CardEntity card) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 登録ID・全11バインド・入力非変更、ID > 0 両分岐 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / InsertNewCard_NegativeId_ReturnsNegativeIdAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | card=I1（3.3） |
| その他 | 3.2～3.4 の該当条件を使用。入力の全14属性を事前記録する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(-1L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertNewCard を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | long -1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertNewCard.sql の内容と一致。3.3 の I1 全11パラメータ。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=InsertNewCard、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力非変更 | CardId を含む全14属性が事前記録と一致 | A-08 |

### 5.35 UT-SV-CARDREPO-035：スカラー結果なし

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | InsertNewCard(CardEntity card) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 登録ID・全11バインド・入力非変更、ID > 0 両分岐 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / InsertNewCard_NoScalarResult_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | card=I1（3.3） |
| その他 | 3.2～3.4 の該当条件を使用。入力の全14属性を事前記録する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(null) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertNewCard を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | long 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertNewCard.sql の内容と一致。3.3 の I1 全11パラメータ。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=InsertNewCard、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力非変更 | CardId を含む全14属性が事前記録と一致 | A-08 |

### 5.36 UT-SV-CARDREPO-036：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | InsertNewCard(CardEntity card) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 登録ID・全11バインド・入力非変更、ID > 0 両分岐 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / InsertNewCard_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | card=I1（3.3） |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。入力の全14属性を事前記録する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueException(FakeDbOperation.Scalar, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.InsertNewCard を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | InsertNewCard.sql の内容と一致。3.3 の I1 全11パラメータ。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=InsertNewCard、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力非変更 | CardId を含む全14属性が事前記録と一致 | A-08 |

### 5.37 UT-SV-CARDREPO-037：開始ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | InsertNewCard(CardEntity card) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 登録ID・全11バインド・入力非変更、ID > 0 両分岐 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / InsertNewCard_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | card=I1（3.3） |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。入力の全14属性を事前記録する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(9003L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.InsertNewCard を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | long 9003 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertNewCard.sql の内容と一致。3.3 の I1 全11パラメータ。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START のみ InvalidOperationException を送出、他方は成功）。Operation=InsertNewCard、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力非変更 | CardId を含む全14属性が事前記録と一致 | A-08 |

### 5.38 UT-SV-CARDREPO-038：終了ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | InsertNewCard(CardEntity card) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 登録ID・全11バインド・入力非変更、ID > 0 両分岐 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / InsertNewCard_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | card=I1（3.3） |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。入力の全14属性を事前記録する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueScalar(9003L) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.InsertNewCard を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | long 9003 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | InsertNewCard.sql の内容と一致。3.3 の I1 全11パラメータ。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=InsertNewCard、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力非変更 | CardId を含む全14属性が事前記録と一致 | A-08 |

### 5.39 UT-SV-CARDREPO-039：終了ログ例外・DB失敗（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | InsertNewCard(CardEntity card) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 登録ID・全11バインド・入力非変更、ID > 0 両分岐 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / InsertNewCard_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | card=I1（3.3） |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。ログ例外は DB 例外と別インスタンス。入力の全14属性を事前記録する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Scalar | EnqueueException(FakeDbOperation.Scalar, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.InsertNewCard を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | InsertNewCard.sql の内容と一致。3.3 の I1 全11パラメータ。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Scalar 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=InsertNewCard、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 入力非変更 | CardId を含む全14属性が事前記録と一致 | A-08 |

### 5.40 UT-SV-CARDREPO-040：1件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardPIN(long cardId, string newPINHash, DateTime updatedAt) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 更新件数と count == 1、newPINHash から PINHash への転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardPIN_OneRow_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newPINHash="TEST-PIN-HASH-NEW", updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCardPIN を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPIN.sql の内容と一致。CardId=9001 (long)、PINHash="TEST-PIN-HASH-NEW"、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdateCardPIN、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.41 UT-SV-CARDREPO-041：0件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardPIN(long cardId, string newPINHash, DateTime updatedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新件数と count == 1、newPINHash から PINHash への転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardPIN_ZeroRows_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newPINHash="TEST-PIN-HASH-NEW", updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(0) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCardPIN を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPIN.sql の内容と一致。CardId=9001 (long)、PINHash="TEST-PIN-HASH-NEW"、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdateCardPIN、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.42 UT-SV-CARDREPO-042：複数件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardPIN(long cardId, string newPINHash, DateTime updatedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 更新件数と count == 1、newPINHash から PINHash への転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardPIN_MultipleRows_ReturnsCountAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newPINHash="TEST-PIN-HASH-NEW", updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(2) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCardPIN を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPIN.sql の内容と一致。CardId=9001 (long)、PINHash="TEST-PIN-HASH-NEW"、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdateCardPIN、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.43 UT-SV-CARDREPO-043：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardPIN(long cardId, string newPINHash, DateTime updatedAt) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 更新件数と count == 1、newPINHash から PINHash への転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardPIN_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newPINHash="TEST-PIN-HASH-NEW", updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCardPIN を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | UpdateCardPIN.sql の内容と一致。CardId=9001 (long)、PINHash="TEST-PIN-HASH-NEW"、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdateCardPIN、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.44 UT-SV-CARDREPO-044：開始ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardPIN(long cardId, string newPINHash, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 更新件数と count == 1、newPINHash から PINHash への転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardPIN_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newPINHash="TEST-PIN-HASH-NEW", updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.UpdateCardPIN を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPIN.sql の内容と一致。CardId=9001 (long)、PINHash="TEST-PIN-HASH-NEW"、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START のみ InvalidOperationException を送出、他方は成功）。Operation=UpdateCardPIN、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.45 UT-SV-CARDREPO-045：終了ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardPIN(long cardId, string newPINHash, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 更新件数と count == 1、newPINHash から PINHash への転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardPIN_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newPINHash="TEST-PIN-HASH-NEW", updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.UpdateCardPIN を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPIN.sql の内容と一致。CardId=9001 (long)、PINHash="TEST-PIN-HASH-NEW"、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=UpdateCardPIN、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.46 UT-SV-CARDREPO-046：終了ログ例外・DB失敗（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardPIN(long cardId, string newPINHash, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 更新件数と count == 1、newPINHash から PINHash への転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardPIN_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newPINHash="TEST-PIN-HASH-NEW", updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.UpdateCardPIN を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | UpdateCardPIN.sql の内容と一致。CardId=9001 (long)、PINHash="TEST-PIN-HASH-NEW"、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=UpdateCardPIN、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.47 UT-SV-CARDREPO-047：1件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardStatusIfCurrentStatus(long cardId, CardStatus currentStatus, CardStatus newStatus, DateTime updatedAt) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 条件付き更新の Completed / Rejected / Failed、状態 enum 転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardStatusIfCurrentStatus_OneRow_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Active, newStatus=Blocked, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCardStatusIfCurrentStatus を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardStatusIfCurrentStatus.sql の内容と一致。CardId=9001 (long)、CurrentStatus=0 (int)、NewStatus=2 (int)、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdateCardStatusIfCurrentStatus、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.48 UT-SV-CARDREPO-048：0件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardStatusIfCurrentStatus(long cardId, CardStatus currentStatus, CardStatus newStatus, DateTime updatedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 条件付き更新の Completed / Rejected / Failed、状態 enum 転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardStatusIfCurrentStatus_ZeroRows_ReturnsZeroAndLogsRejected |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Active, newStatus=Blocked, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(0) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCardStatusIfCurrentStatus を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardStatusIfCurrentStatus.sql の内容と一致。CardId=9001 (long)、CurrentStatus=0 (int)、NewStatus=2 (int)、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdateCardStatusIfCurrentStatus、END Outcome=Rejected、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.49 UT-SV-CARDREPO-049：複数件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardStatusIfCurrentStatus(long cardId, CardStatus currentStatus, CardStatus newStatus, DateTime updatedAt) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 条件付き更新の Completed / Rejected / Failed、状態 enum 転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardStatusIfCurrentStatus_MultipleRows_ReturnsCountAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Active, newStatus=Blocked, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(2) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCardStatusIfCurrentStatus を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardStatusIfCurrentStatus.sql の内容と一致。CardId=9001 (long)、CurrentStatus=0 (int)、NewStatus=2 (int)、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdateCardStatusIfCurrentStatus、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.50 UT-SV-CARDREPO-050：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardStatusIfCurrentStatus(long cardId, CardStatus currentStatus, CardStatus newStatus, DateTime updatedAt) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 条件付き更新の Completed / Rejected / Failed、状態 enum 転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardStatusIfCurrentStatus_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Active, newStatus=Blocked, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdateCardStatusIfCurrentStatus を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | UpdateCardStatusIfCurrentStatus.sql の内容と一致。CardId=9001 (long)、CurrentStatus=0 (int)、NewStatus=2 (int)、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdateCardStatusIfCurrentStatus、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.51 UT-SV-CARDREPO-051：開始ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardStatusIfCurrentStatus(long cardId, CardStatus currentStatus, CardStatus newStatus, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 条件付き更新の Completed / Rejected / Failed、状態 enum 転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardStatusIfCurrentStatus_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Active, newStatus=Blocked, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.UpdateCardStatusIfCurrentStatus を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardStatusIfCurrentStatus.sql の内容と一致。CardId=9001 (long)、CurrentStatus=0 (int)、NewStatus=2 (int)、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START のみ InvalidOperationException を送出、他方は成功）。Operation=UpdateCardStatusIfCurrentStatus、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.52 UT-SV-CARDREPO-052：終了ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardStatusIfCurrentStatus(long cardId, CardStatus currentStatus, CardStatus newStatus, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 条件付き更新の Completed / Rejected / Failed、状態 enum 転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardStatusIfCurrentStatus_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Active, newStatus=Blocked, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.UpdateCardStatusIfCurrentStatus を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardStatusIfCurrentStatus.sql の内容と一致。CardId=9001 (long)、CurrentStatus=0 (int)、NewStatus=2 (int)、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=UpdateCardStatusIfCurrentStatus、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.53 UT-SV-CARDREPO-053：終了ログ例外・DB失敗（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdateCardStatusIfCurrentStatus(long cardId, CardStatus currentStatus, CardStatus newStatus, DateTime updatedAt) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 条件付き更新の Completed / Rejected / Failed、状態 enum 転送 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdateCardStatusIfCurrentStatus_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Active, newStatus=Blocked, updatedAt=D3 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.UpdateCardStatusIfCurrentStatus を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | UpdateCardStatusIfCurrentStatus.sql の内容と一致。CardId=9001 (long)、CurrentStatus=0 (int)、NewStatus=2 (int)、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=UpdateCardStatusIfCurrentStatus、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.54 UT-SV-CARDREPO-054：ロック時刻あり

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdatePINFailCount(long cardId, short newFailCount, DateTime updatedAt, DateTime? lockedUntil = null) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | PIN失敗件数・ロック時刻、明示 null・省略時の既定値・count == 1 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdatePINFailCount_LockUntilSpecified_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newFailCount=(short)3, updatedAt=D2, lockedUntil=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdatePINFailCount を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPINFailCount.sql の内容と一致。CardId=9001 (long)、PINFailCount=3 (short)、PINLockedUntil=D3、UpdatedAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdatePINFailCount、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.55 UT-SV-CARDREPO-055：ロック時刻明示 null・失敗回数リセット

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdatePINFailCount(long cardId, short newFailCount, DateTime updatedAt, DateTime? lockedUntil = null) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | PIN失敗件数・ロック時刻、明示 null・省略時の既定値・count == 1 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdatePINFailCount_ExplicitNullLockUntil_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newFailCount=(short)0, updatedAt=D2, lockedUntil=null |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdatePINFailCount を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPINFailCount.sql の内容と一致。CardId=9001 (long)、PINFailCount=0 (short)、PINLockedUntil=DBNull.Value、UpdatedAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdatePINFailCount、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.56 UT-SV-CARDREPO-056：ロック時刻引数省略

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdatePINFailCount(long cardId, short newFailCount, DateTime updatedAt, DateTime? lockedUntil = null) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | PIN失敗件数・ロック時刻、明示 null・省略時の既定値・count == 1 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdatePINFailCount_DefaultLockUntil_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newFailCount=(short)1, updatedAt=D2（第4引数省略） |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdatePINFailCount を上記入力値で await する。 第4引数を省略する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPINFailCount.sql の内容と一致。CardId=9001 (long)、PINFailCount=1 (short)、PINLockedUntil=DBNull.Value、UpdatedAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdatePINFailCount、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |
| 5 | 既定引数 | 引数省略で PINLockedUntil=DBNull.Value | A-11 |

### 5.57 UT-SV-CARDREPO-057：0件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdatePINFailCount(long cardId, short newFailCount, DateTime updatedAt, DateTime? lockedUntil = null) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | PIN失敗件数・ロック時刻、明示 null・省略時の既定値・count == 1 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdatePINFailCount_ZeroRows_ReturnsZeroAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newFailCount=(short)3, updatedAt=D2, lockedUntil=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(0) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdatePINFailCount を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPINFailCount.sql の内容と一致。CardId=9001 (long)、PINFailCount=3 (short)、PINLockedUntil=D3、UpdatedAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdatePINFailCount、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.58 UT-SV-CARDREPO-058：複数件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdatePINFailCount(long cardId, short newFailCount, DateTime updatedAt, DateTime? lockedUntil = null) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | PIN失敗件数・ロック時刻、明示 null・省略時の既定値・count == 1 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdatePINFailCount_MultipleRows_ReturnsCountAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newFailCount=(short)3, updatedAt=D2, lockedUntil=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(2) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdatePINFailCount を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPINFailCount.sql の内容と一致。CardId=9001 (long)、PINFailCount=3 (short)、PINLockedUntil=D3、UpdatedAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdatePINFailCount、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.59 UT-SV-CARDREPO-059：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdatePINFailCount(long cardId, short newFailCount, DateTime updatedAt, DateTime? lockedUntil = null) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | PIN失敗件数・ロック時刻、明示 null・省略時の既定値・count == 1 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdatePINFailCount_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newFailCount=(short)3, updatedAt=D2, lockedUntil=D3 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.UpdatePINFailCount を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | UpdateCardPINFailCount.sql の内容と一致。CardId=9001 (long)、PINFailCount=3 (short)、PINLockedUntil=D3、UpdatedAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=UpdatePINFailCount、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.60 UT-SV-CARDREPO-060：開始ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdatePINFailCount(long cardId, short newFailCount, DateTime updatedAt, DateTime? lockedUntil = null) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | PIN失敗件数・ロック時刻、明示 null・省略時の既定値・count == 1 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdatePINFailCount_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newFailCount=(short)3, updatedAt=D2, lockedUntil=D3 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.UpdatePINFailCount を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPINFailCount.sql の内容と一致。CardId=9001 (long)、PINFailCount=3 (short)、PINLockedUntil=D3、UpdatedAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START のみ InvalidOperationException を送出、他方は成功）。Operation=UpdatePINFailCount、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.61 UT-SV-CARDREPO-061：終了ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdatePINFailCount(long cardId, short newFailCount, DateTime updatedAt, DateTime? lockedUntil = null) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | PIN失敗件数・ロック時刻、明示 null・省略時の既定値・count == 1 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdatePINFailCount_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newFailCount=(short)3, updatedAt=D2, lockedUntil=D3 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.UpdatePINFailCount を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | UpdateCardPINFailCount.sql の内容と一致。CardId=9001 (long)、PINFailCount=3 (short)、PINLockedUntil=D3、UpdatedAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=UpdatePINFailCount、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.62 UT-SV-CARDREPO-062：終了ログ例外・DB失敗（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | UpdatePINFailCount(long cardId, short newFailCount, DateTime updatedAt, DateTime? lockedUntil = null) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | PIN失敗件数・ロック時刻、明示 null・省略時の既定値・count == 1 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / UpdatePINFailCount_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, newFailCount=(short)3, updatedAt=D2, lockedUntil=D3 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.UpdatePINFailCount を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | UpdateCardPINFailCount.sql の内容と一致。CardId=9001 (long)、PINFailCount=3 (short)、PINLockedUntil=D3、UpdatedAt=D2。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=UpdatePINFailCount、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.63 UT-SV-CARDREPO-063：1件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardByIdForUpdate(long cardId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | FOR UPDATE SQL 選択・トランザクション渡し・単件/0件/複数件・nullable マッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardByIdForUpdate_SingleRow_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardByIdForUpdate を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | C1 の全14属性を持つ非 null の CardEntity | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCardByIdForUpdate.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardByIdForUpdate、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.64 UT-SV-CARDREPO-064：nullable 項目ありの行取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardByIdForUpdate(long cardId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | FOR UPDATE SQL 選択・トランザクション渡し・単件/0件/複数件・nullable マッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardByIdForUpdate_NullableFields_ReturnsMappedEntity |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9002 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C2) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardByIdForUpdate を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | C2 の全14属性を持つ非 null の CardEntity | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCardByIdForUpdate.sql の内容と一致。CardId=9002 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardByIdForUpdate、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.65 UT-SV-CARDREPO-065：0件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardByIdForUpdate(long cardId) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | FOR UPDATE SQL 選択・トランザクション渡し・単件/0件/複数件・nullable マッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardByIdForUpdate_NoRows_ReturnsNull |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：0行（同一スキーマ）) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardByIdForUpdate を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | null を返す | Assert.Null |
| 2 | SQL 及びパラメータ | GetCardByIdForUpdate.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardByIdForUpdate、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.66 UT-SV-CARDREPO-066：複数件取得

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardByIdForUpdate(long cardId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | FOR UPDATE SQL 選択・トランザクション渡し・単件/0件/複数件・nullable マッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardByIdForUpdate_MultipleRows_ThrowsInvalidOperationException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1、C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardByIdForUpdate を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | InvalidOperationException を送出（メッセージ固定なし） | A-09 |
| 2 | SQL 及びパラメータ | GetCardByIdForUpdate.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardByIdForUpdate、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.67 UT-SV-CARDREPO-067：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardByIdForUpdate(long cardId) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | FOR UPDATE SQL 選択・トランザクション渡し・単件/0件/複数件・nullable マッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardByIdForUpdate_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.GetCardByIdForUpdate を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | GetCardByIdForUpdate.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardByIdForUpdate、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.68 UT-SV-CARDREPO-068：開始ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardByIdForUpdate(long cardId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | FOR UPDATE SQL 選択・トランザクション渡し・単件/0件/複数件・nullable マッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardByIdForUpdate_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.GetCardByIdForUpdate を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | C1 の全14属性を持つ非 null の CardEntity | A-10 |
| 2 | SQL 及びパラメータ | GetCardByIdForUpdate.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START のみ InvalidOperationException を送出、他方は成功）。Operation=GetCardByIdForUpdate、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.69 UT-SV-CARDREPO-069：終了ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardByIdForUpdate(long cardId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | FOR UPDATE SQL 選択・トランザクション渡し・単件/0件/複数件・nullable マッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardByIdForUpdate_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueReader(DataTable：C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.GetCardByIdForUpdate を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | C1 の全14属性を持つ非 null の CardEntity | A-10 |
| 2 | SQL 及びパラメータ | GetCardByIdForUpdate.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=GetCardByIdForUpdate、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.70 UT-SV-CARDREPO-070：終了ログ例外・DB失敗（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | GetCardByIdForUpdate(long cardId) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | FOR UPDATE SQL 選択・トランザクション渡し・単件/0件/複数件・nullable マッピング |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / GetCardByIdForUpdate_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | Reader | EnqueueException(FakeDbOperation.Reader, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.GetCardByIdForUpdate を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | GetCardByIdForUpdate.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Reader 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=GetCardByIdForUpdate、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.71 UT-SV-CARDREPO-071：1件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateCardForReplacement(long cardId, CardStatus currentStatus, long newCardId, DateTime now) |
| テスト観点 | 正常系・境界値 |
| 検証目的・仕様根拠 | 旧カードの条件更新・新 ID と Inactive・同一 now の二箇所転送、三結果 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateCardForReplacement_OneRow_ReturnsOneAndLogsCompleted |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Blocked, newCardId=9003, now=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.DeactivateCardForReplacement を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | DeactivateCardForReplacement.sql の内容と一致。CardId=9001 (long)、CurrentStatus=2 (int)、InactiveStatus=1 (int)、NewCardId=9003 (long)、DeactivatedAt=D3、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=DeactivateCardForReplacement、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.72 UT-SV-CARDREPO-072：0件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateCardForReplacement(long cardId, CardStatus currentStatus, long newCardId, DateTime now) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 旧カードの条件更新・新 ID と Inactive・同一 now の二箇所転送、三結果 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateCardForReplacement_ZeroRows_ReturnsZeroAndLogsRejected |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Blocked, newCardId=9003, now=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(0) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.DeactivateCardForReplacement を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 0 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | DeactivateCardForReplacement.sql の内容と一致。CardId=9001 (long)、CurrentStatus=2 (int)、InactiveStatus=1 (int)、NewCardId=9003 (long)、DeactivatedAt=D3、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=DeactivateCardForReplacement、END Outcome=Rejected、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.73 UT-SV-CARDREPO-073：複数件更新

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateCardForReplacement(long cardId, CardStatus currentStatus, long newCardId, DateTime now) |
| テスト観点 | 境界値・分岐処理 |
| 検証目的・仕様根拠 | 旧カードの条件更新・新 ID と Inactive・同一 now の二箇所転送、三結果 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateCardForReplacement_MultipleRows_ReturnsCountAndLogsFailed |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Blocked, newCardId=9003, now=D3 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(2) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.DeactivateCardForReplacement を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 2 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | DeactivateCardForReplacement.sql の内容と一致。CardId=9001 (long)、CurrentStatus=2 (int)、InactiveStatus=1 (int)、NewCardId=9003 (long)、DeactivatedAt=D3、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=DeactivateCardForReplacement、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.74 UT-SV-CARDREPO-074：DB実行例外

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateCardForReplacement(long cardId, CardStatus currentStatus, long newCardId, DateTime now) |
| テスト観点 | 異常系 |
| 検証目的・仕様根拠 | 旧カードの条件更新・新 ID と Inactive・同一 now の二箇所転送、三結果 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateCardForReplacement_DatabaseThrows_PropagatesOriginalException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Blocked, newCardId=9003, now=D3 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

SUT.DeactivateCardForReplacement を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | DeactivateCardForReplacement.sql の内容と一致。CardId=9001 (long)、CurrentStatus=2 (int)、InactiveStatus=1 (int)、NewCardId=9003 (long)、DeactivatedAt=D3、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=DeactivateCardForReplacement、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.75 UT-SV-CARDREPO-075：開始ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateCardForReplacement(long cardId, CardStatus currentStatus, long newCardId, DateTime now) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 旧カードの条件更新・新 ID と Inactive・同一 now の二箇所転送、三結果 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateCardForReplacement_StartLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Blocked, newCardId=9003, now=D3 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.DeactivateCardForReplacement を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | DeactivateCardForReplacement.sql の内容と一致。CardId=9001 (long)、CurrentStatus=2 (int)、InactiveStatus=1 (int)、NewCardId=9003 (long)、DeactivatedAt=D3、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（START のみ InvalidOperationException を送出、他方は成功）。Operation=DeactivateCardForReplacement、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.76 UT-SV-CARDREPO-076：終了ログ例外・DB成功（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateCardForReplacement(long cardId, CardStatus currentStatus, long newCardId, DateTime now) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 旧カードの条件更新・新 ID と Inactive・同一 now の二箇所転送、三結果 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateCardForReplacement_EndLogThrows_PreservesSuccessfulResult |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Blocked, newCardId=9003, now=D3 |
| その他 | 3.2～3.4 の該当条件を使用。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueNonQuery(1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.DeactivateCardForReplacement を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | 1 を返す | Assert.Equal |
| 2 | SQL 及びパラメータ | DeactivateCardForReplacement.sql の内容と一致。CardId=9001 (long)、CurrentStatus=2 (int)、InactiveStatus=1 (int)、NewCardId=9003 (long)、DeactivatedAt=D3、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=DeactivateCardForReplacement、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.77 UT-SV-CARDREPO-077：終了ログ例外・DB失敗（CARD-01）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | DeactivateCardForReplacement(long cardId, CardStatus currentStatus, long newCardId, DateTime now) |
| テスト観点 | 異常系・ログ出力 |
| 検証目的・仕様根拠 | 旧カードの条件更新・新 ID と Inactive・同一 now の二箇所転送、三結果 |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DeactivateCardForReplacement_EndLogThrows_PreservesOriginalDatabaseException |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 の条件。トランザクション：txMock.Object |
| 入力値 | cardId=9001, currentStatus=Blocked, newCardId=9003, now=D3 |
| その他 | 3.2～3.4 の該当条件を使用。DB例外はケースごとに生成。ログ例外は DB 例外と別インスタンス。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | Fake 接続 / txMock.Object |
| FakeDbConnection | NonQuery | EnqueueException(FakeDbOperation.NonQuery, dbException) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | END のみ InvalidOperationException を送出、他方は成功 |

#### Act：実行内容

SUT.DeactivateCardForReplacement を上記入力値で await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | dbException と同一インスタンスの TimeoutException を送出 | A-09 |
| 2 | SQL 及びパラメータ | DeactivateCardForReplacement.sql の内容と一致。CardId=9001 (long)、CurrentStatus=2 (int)、InactiveStatus=1 (int)、NewCardId=9003 (long)、DeactivatedAt=D3、UpdatedAt=D3。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | NonQuery 1回、Transaction=txMock.Object。Commit / Rollback / Dispose なし | A-03 / A-04 |
| 4 | ログ出力 | START/END 各1回（END のみ InvalidOperationException を送出、他方は成功）。Operation=DeactivateCardForReplacement、END Outcome=Failed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

### 5.78 UT-SV-CARDREPO-078：IDataAccess の差し替え

| 項目 | 内容 |
|---|---|
| テスト対象クラス | CardRepository |
| テスト対象メソッド | IDataAccess DataAccess { set; } → GetCardById(long cardId) |
| テスト観点 | 依存先呼び出し・状態遷移 |
| 検証目的・仕様根拠 | ICardRepository 経由で依存先を差し替え、旧接続・旧依存先が使われないこと |
| 対応テストコード | Repositories/CardRepositoryTests.cs / CardRepositoryTests / DataAccess_Reassigned_UsesNewConnectionAndTransaction |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 異なる Fake 接続 Conn1 / Conn2 と Strict Mock DA1 / DA2。SUT は DA1 で生成。DA1 の Transaction=null、DA2 は Conn2 に紐づく txMock.Object。 |
| 入力値 | DataAccess=DA2、cardId=9001 |
| その他 | 3.2～3.4 の該当条件を使用。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | DbConnection / DbTransaction | DA1：Conn1 / null、DA2：Conn2 / txMock.Object |
| FakeDbConnection | Reader | Conn2：EnqueueReader(DataTable：C1) |
| ILogger&lt;CardRepository&gt; | ILogger.Log（START / END） | START / END ともに成功 |

#### Act：実行内容

ICardRepository 型の SUT に DA2 を設定し、GetCardById(9001L) を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値・例外 | C1 の全14属性を持つ非 null の CardEntity | A-10（全項目） |
| 2 | SQL 及びパラメータ | GetCardById.sql の内容と一致。CardId=9001 (long)。CommandType.Text | A-01 / A-02 |
| 3 | DB 実行及びトランザクション | Conn2 の Reader 1回、Transaction=txMock.Object と同一参照。Conn1 の実行・Open・Close は0回。DA1 は呼び出されず、DA2 の getter 各1回。Commit / Rollback / Dispose なし | A-03 / A-04 / DA1.VerifyNoOtherCalls |
| 4 | ログ出力 | START/END 各1回（START / END ともに成功）。Operation=GetCardById、END Outcome=Completed、Debug、経過時間0以上、ErrorCode=null | A-05 ～ A-07 |

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 改修前測定範囲 | 186行・14分岐（前回統合 HTML 基準） |
| 改修後の測定範囲及び実測値 | 186/186行（100%）、14/14分岐（100%）、未実行0、測定対象増減なし |
| 分岐の根拠 | InsertNewCard の cardId > 0（2）、UpdateCardPIN と UpdatePINFailCount の count == 1（各2）、UpdateCardStatusIfCurrentStatus と DeactivateCardForReplacement の count switch（各4）、合計14分岐（改修前） |
| ログ異常 | 全10メソッドで START例外/DB成功、END例外/DB成功、END例外/DB失敗の30件 |
| 除外方針 | 新規除外なし |
| 回帰目標 | 既存696件＋新規78件＝774件、全件合格、失敗・スキップ0（実績） |
| 測定方法 | 単体テスト方針書 第8章。Coverlet / ReportGenerator |

前回 CustomerRepository 測定との統合 HTML 比較（掲載89クラス）で CardRepository のみ実行済み0→186行・0→14分岐、測定対象186行・14分岐は不変。他88クラスの行・分岐集計は一致。ServerProject は1518/9626→1704/9626行・151/1393→165/1393分岐、全体1581/9689→1767/9689行・178/1420→192/1420分岐。新規除外なし。カバレッジのみを目的とする改修・安易な除外は行わない。

カバレッジ報告書 Ver.0.21 にて CV-PENDING-001～017、AUTH-DTO-01 等を維持し、013 に CARD-01 の30件合格を反映。AccountRepository / CustomerAuthRepository は継続。018（実 DB）、019（実ログ）、020（CARD-05）を追加。CARD-03 は Git 登録審査、CARD-05 は CardService UT に引き継ぐ。正式実行コミットは UT 工程完了時に一括確認予定。

## 7. 仕様書レビュー及び確定条件

- [x] 対象範囲・対象外・代替検証事項が明確である。
- [x] CARD-01～05 の了承済み方針とテスト設計が整合している。
- [x] 正常系・異常系・境界値・14分岐の確認条件が明確である。
- [x] 共通データ、入力値、モック設定及び期待結果が具体的である。
- [x] 全78ケースの ID と実装テストメソッド名に重複・不足がない。
- [x] 共通 Fake の再利用及び実DB結合テストとの区分が妥当である。
- [x] 利用者の仕様書承認後、テストコードを実装し対応関係を確認した。
- [x] ローカル実施結果、回帰テスト、行/分岐測定及び Evidence を確認した。

承認前はテストコードを実装しない。設計変更時は改訂履歴を反映して再レビューを行う。合否、不具合、再テスト、Evidence は単体テスト結果報告書へ、測定値及び代替検証事項はカバレッジ報告書へ反映する。

Ver.1.0 はテスト実施及びカバレッジの確認に基づき確定する。モジュール完了判定は方針書 9.1、全体判定は 9.2 に従う。

### 7.1 実施確認結果

| 項目 | 内容 |
|---|---|
| 実施日 | 2027/01/02（日本時間） |
| テスト結果 | 78/78 合格、全774/774 合格、失敗・スキップ0 |
| カバレッジ | 186/186行・14/14分岐（各100%） |
| Evidence | EV-SV-CARDREPO-001 / 20270102-232810-5d08bc56.zip |
| 実行コミット | UT 工程完了時に一括確認予定 |

EV-SV-CARDREPO-001 の ZIP は CRC 検査正常（135エントリ）。両テストプロジェクトの原始 XML とルート配置コピーはそれぞれ同一。CoverageReport/index.html、ServerProject_CardRepository.html、Screenshots/TestResult1.png～TestResult4.png・CoverageResult.png を確認。提供画面と ZIP 内の5画像は同寸法で内容が整合（画像形式変換による画素差あり）。全774件合格、失敗・スキップ0件、画面表示3.8秒、CardRepositoryTests 78件合格（1.4秒）、行186/186・分岐14/14を確認。表示省略されたメソッド名は交付コード・仕様書との対応で補足。TRX は含まれず、個別 Assert の実測値、テスト実行と測定の同一性、実行済みローカルコードと Git の完全一致、正式実行コミットは未確定。提供 ZIP の Git blob SHA は bc4a7a10f55a20a64d62d4b2867bebecd11d6d0b（正式実行 SHA ではない、Git 未登録）。