# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（ConnectionFactory） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | ConnectionFactory |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/31 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.4 |
| 設計基準コミット | cd8df10f762012cf197eeaf690576cc019596264 |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/31 | 初版作成（テスト設計レビュー用） |
| Ver.1.0 | 2026/12/31 | テスト設計レビュー了承、UT 7件合格、行・分岐100%及び仕様書とテストコードの対応確認により確定 |

## 1. 目的

ConnectionFactory が指定の設定キーから接続文字列を取得・保持し、未オープンの PostgreSQL 用接続オブジェクトを生成すること、必須設定欠落時に所定の例外を送出することを確認する。実 DB 接続及び SQL 実行は本 UT の責務としない。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | ServerProject.Common.ConnectionFactory | `ConnectionFactory(IConfiguration configuration)` | Bankingdb の取得・保持、未設定時例外、空文字・空白の現行契約 | UT-SV-CONNFACT-001、003～006 |
| 2 | ServerProject.Common.ConnectionFactory | `IDbConnection GetConnection()` | 生成、未オープン状態、独立性、設定値利用、生成時例外伝播 | UT-SV-CONNFACT-001～003、007 |

対象ソース：`ServerProject/Common/Infrastructure/DataAccess/ConnectionFactory.cs`。設計基準コミットの現行実装。private readonly _connectionString は GetConnection の結果から間接検証する。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | IConnectionFactory 宣言 | 実行可能な独自処理なし。 | 8.3.9 | 実装クラス及び利用側 UT で契約確認。 |
| 2 | IConfiguration / NpgsqlConnection の内部処理、null の IConfiguration | 外部ライブラリの責務。configuration は非 nullable の依存先で独自 null 判定なし。 | 3、8.3.9 | 取得・生成結果・例外伝播を本 UT で確認。 |
| 3 | 実 DB 接続・認証・実運用設定値・設定プロバイダー優先順位 | 実環境依存。 | 3、6.3 | 結合テスト・起動環境レビューで Bankingdb の有効性、接続、実 SQL を確認。 |
| 4 | DI 登録・ライフタイム | 起動処理。 | 8.3.7 | Program.cs をレビューし、結合テストで解決・動作確認。 |

### 2.3 現行契約及び設計上の留意事項

- DA-01（空文字・空白のみを明示的に拒否していない）は今回の製品改修対象外。005・006 は有効な接続情報としての許容を保証せず、現行コンストラクタの検証境界を明示する。恒久対応を決定した場合は期待例外・入力契約を再レビューし、ケース修正・再テストする。実際の有効性は結合テストで確認する。未対応事項を解決済みとして扱わない。
- GetConnection は接続生成のみを担当する。Open は呼び出さない。007 は現行 Npgsql の生成時例外の伝播を確認し、ライブラリの文字列構文を網羅するものではない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Infrastructure/DataAccess/ConnectionFactoryTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.Common.Infrastructure.DataAccess |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及び既存の個別除外設定（変更なし） |
| 使用ツール | xUnit v3、既存 Npgsql 及び IConfiguration |
| 外部依存先の分離 | 実 IConfiguration（インメモリ）、未オープンの NpgsqlConnection。実 DB、外部設定ファイル、環境変数は使用しない。 |

### 3.1 共通テストデータ及び初期状態

| 記号 | 定義 |
|---|---|
| C | new ConfigurationBuilder().AddInMemoryCollection(...) で生成する IConfiguration（ケースごとに新規生成） |
| S1 | Host=localhost;Port=5432;Database=ut_bank_a;Username=ut_user_a |
| S2 | Host=localhost;Port=5433;Database=ut_bank_b;Username=ut_user_b |
| 設定キー | ConnectionStrings:Bankingdb（別キー例：ConnectionStrings:Otherdb） |
| sut | ConnectionFactory |

### 3.2 隔離及び検証方法

- 実設定ファイルを読み込まず、パスワードや実運用情報を使用しない。
- GetConnectionString は拡張メソッドのため Moq で直接置換せず、インメモリ設定で値を制御する。
- 接続文字列比較は NpgsqlConnectionStringBuilder の Host、Port、Database、Username を比較する。Open、OpenAsync、SQL 実行を行わない。
- 生成した接続は using 又は finally で必ず解放する。各ケースは順序非依存とし、実 DB 接続失敗を利用しない。

正式実行の管理は単体テスト方針書 6.5 に従う。「UT工程完了時に正式実行コミットを一括確認予定」とし、設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-CONNFACT-001 | ConnectionFactory | Constructor / GetConnection | 正常系（設定取得・接続生成） | NpgsqlConnection 型のインスタンスが返る。State は Closed。接続文字列の Host、Port、Database、Username が S1 と一致し、別キーの S2 を使用していない。 | Constructor_ValidConfiguration_ReturnsClosedNpgsqlConnection |
| UT-SV-CONNFACT-002 | ConnectionFactory | GetConnection | 正常系（インスタンス独立性） | 両方とも NpgsqlConnection、State=Closed、S1 の各設定値と一致する。異なる参照である。 | GetConnection_MultipleCalls_ReturnsDistinctClosedConnections |
| UT-SV-CONNFACT-003 | ConnectionFactory | Constructor / GetConnection | 正常系（設定値保持） | State=Closed、接続文字列の各要素は S1 と一致し、S2 の変更を反映していない。 | GetConnection_ConfigurationChangedAfterConstruction_UsesOriginalValue |
| UT-SV-CONNFACT-004 | ConnectionFactory | Constructor | 異常系（必須キーなし） | ArgumentException が送出され、Message は `Connection string 'Bankingdb' is required.` と完全一致する。 | Constructor_MissingBankingdb_ThrowsArgumentException |
| UT-SV-CONNFACT-005 | ConnectionFactory | Constructor | 境界値（空文字・現行契約） | 生成時点では例外を送出せずインスタンスを返す。GetConnection や Open の成功は要求しない。 | Constructor_EmptyConnectionString_DoesNotRejectAtConstruction |
| UT-SV-CONNFACT-006 | ConnectionFactory | Constructor | 境界値（空白・現行契約） | 生成時点では例外を送出さない。GetConnection や Open の成功は要求しない。 | Constructor_WhitespaceConnectionString_DoesNotRejectAtConstruction |
| UT-SV-CONNFACT-007 | ConnectionFactory | GetConnection | 異常系（形式不正・例外伝播） | NpgsqlConnection の生成に起因する ArgumentException（派生型を含む）が呼出し元へ伝播する。例外メッセージの完全一致は要求しない。 | GetConnection_MalformedConnectionString_PropagatesArgumentException |

合計：7件（正常系3件、異常系2件, 現行契約の境界値2件）。

### 4.1 テストケースの管理方法

CONNFACT をモジュール略称とし、方針書 10.4 に従って各ケースを個別の [Fact] として実装する。ID とメソッド名は1対1対応とする。複数の操作・確認を含むケースは一連の検証として1件と数える。結果報告書、不具合及び再テスト管理で同一 ID を使用する。

## 5. テストケース詳細

### 5.1 UT-SV-CONNFACT-001：正常系（設定取得・接続生成）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ConnectionFactory |
| テスト対象メソッド | Constructor / GetConnection |
| テスト観点 | 正常系（設定取得・接続生成） |
| 検証目的・仕様根拠 | NpgsqlConnection 型のインスタンスが返る。State は Closed。接続文字列の Host、Port、Database、Username が S1 と一致し、別キーの S2 を使用していない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/ConnectionFactoryTests.cs` / `ConnectionFactoryTests` / `Constructor_ValidConfiguration_ReturnsClosedNpgsqlConnection` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | C に S1 と別キー用 S2 を設定する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IConfiguration | 3.1 のインメモリ設定を用いる。 | 実インメモリ設定を用い、モックなし。 |

#### Act：実行内容

new ConnectionFactory(C) を生成し、GetConnection() を1回呼び出す。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | NpgsqlConnection 型のインスタンスが返る。State は Closed。接続文字列の Host、Port、Database、Username が S1 と一致し、別キーの S2 を使用していない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Assert.IsType、Assert.Equal。NpgsqlConnectionStringBuilder で各要素を比較する。 | 記載の確認方法で検証する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.2 UT-SV-CONNFACT-002：正常系（インスタンス独立性）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ConnectionFactory |
| テスト対象メソッド | GetConnection |
| テスト観点 | 正常系（インスタンス独立性） |
| 検証目的・仕様根拠 | 両方とも NpgsqlConnection、State=Closed、S1 の各設定値と一致する。異なる参照である。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/ConnectionFactoryTests.cs` / `ConnectionFactoryTests` / `GetConnection_MultipleCalls_ReturnsDistinctClosedConnections` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | C に S1 を設定し sut を生成する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IConfiguration | 3.1 のインメモリ設定を用いる。 | 実インメモリ設定を用い、モックなし。 |

#### Act：実行内容

同一 sut から GetConnection() を2回呼び出す。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 両方とも NpgsqlConnection、State=Closed、S1 の各設定値と一致する。異なる参照である。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Assert.IsType、Assert.NotSame、Assert.Equal。 | 記載の確認方法で検証する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.3 UT-SV-CONNFACT-003：正常系（設定値保持）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ConnectionFactory |
| テスト対象メソッド | Constructor / GetConnection |
| テスト観点 | 正常系（設定値保持） |
| 検証目的・仕様根拠 | State=Closed、接続文字列の各要素は S1 と一致し、S2 の変更を反映していない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/ConnectionFactoryTests.cs` / `ConnectionFactoryTests` / `GetConnection_ConfigurationChangedAfterConstruction_UsesOriginalValue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | C に S1 を設定して sut を生成した後、C["ConnectionStrings:Bankingdb"] を S2 に変更する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IConfiguration | 3.1 のインメモリ設定を用いる。 | 実インメモリ設定を用い、モックなし。 |

#### Act：実行内容

sut.GetConnection() を呼び出す。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | State=Closed、接続文字列の各要素は S1 と一致し、S2 の変更を反映していない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Assert.Equal（各設定要素・State）。 | 記載の確認方法で検証する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.4 UT-SV-CONNFACT-004：異常系（必須キーなし）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ConnectionFactory |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（必須キーなし） |
| 検証目的・仕様根拠 | ArgumentException が送出され、Message は `Connection string 'Bankingdb' is required.` と完全一致する。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/ConnectionFactoryTests.cs` / `ConnectionFactoryTests` / `Constructor_MissingBankingdb_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | C には別名の接続文字列のみ S2 を設定する。Bankingdb は未登録。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IConfiguration | 3.1 のインメモリ設定を用いる。 | 実インメモリ設定を用い、モックなし。 |

#### Act：実行内容

new ConnectionFactory(C) を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ArgumentException が送出され、Message は `Connection string 'Bankingdb' is required.` と完全一致する。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Assert.Throws<ArgumentException>、Assert.Equal。 | 記載の確認方法で検証する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.5 UT-SV-CONNFACT-005：境界値（空文字・現行契約）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ConnectionFactory |
| テスト対象メソッド | Constructor |
| テスト観点 | 境界値（空文字・現行契約） |
| 検証目的・仕様根拠 | 生成時点では例外を送出せずインスタンスを返す。GetConnection や Open の成功は要求しない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/ConnectionFactoryTests.cs` / `ConnectionFactoryTests` / `Constructor_EmptyConnectionString_DoesNotRejectAtConstruction` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | C の Bankingdb に空文字列を設定する。GetConnectionString("Bankingdb") が空文字列であることを事前確認する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IConfiguration | 3.1 のインメモリ設定を用いる。 | 実インメモリ設定を用い、モックなし。 |

#### Act：実行内容

new ConnectionFactory(C) を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 生成時点では例外を送出せずインスタンスを返す。GetConnection や Open の成功は要求しない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Record.Exception が null、生成結果が null でない。 | 記載の確認方法で検証する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.6 UT-SV-CONNFACT-006：境界値（空白・現行契約）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ConnectionFactory |
| テスト対象メソッド | Constructor |
| テスト観点 | 境界値（空白・現行契約） |
| 検証目的・仕様根拠 | 生成時点では例外を送出さない。GetConnection や Open の成功は要求しない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/ConnectionFactoryTests.cs` / `ConnectionFactoryTests` / `Constructor_WhitespaceConnectionString_DoesNotRejectAtConstruction` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | C の Bankingdb に半角空白3文字を設定する。GetConnectionString("Bankingdb") が同じ空白文字列であることを事前確認する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IConfiguration | 3.1 のインメモリ設定を用いる。 | 実インメモリ設定を用い、モックなし。 |

#### Act：実行内容

new ConnectionFactory(C) を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 生成時点では例外を送出さない。GetConnection や Open の成功は要求しない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Record.Exception が null、生成結果が null でない。 | 記載の確認方法で検証する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.7 UT-SV-CONNFACT-007：異常系（形式不正・例外伝播）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.ConnectionFactory |
| テスト対象メソッド | GetConnection |
| テスト観点 | 異常系（形式不正・例外伝播） |
| 検証目的・仕様根拠 | NpgsqlConnection の生成に起因する ArgumentException（派生型を含む）が呼出し元へ伝播する。例外メッセージの完全一致は要求しない。 |
| 対応テストコード | `Common/Infrastructure/DataAccess/ConnectionFactoryTests.cs` / `ConnectionFactoryTests` / `GetConnection_MalformedConnectionString_PropagatesArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | C の Bankingdb に `not-a-connection-string` を設定して sut を生成する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IConfiguration | 3.1 のインメモリ設定を用いる。 | 実インメモリ設定を用い、モックなし。 |

#### Act：実行内容

sut.GetConnection() を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | NpgsqlConnection の生成に起因する ArgumentException（派生型を含む）が呼出し元へ伝播する。例外メッセージの完全一致は要求しない。 | Assert.Equal、Assert.Same、Assert.Null、Assert.Throws 等により該当項目を全て検証する。 |
| 2 | 依存先・副作用等 | Assert.ThrowsAny<ArgumentException>。Npgsql の現在のバージョンに依存する外部例外の伝播点として確認する。 | 記載の確認方法で検証する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | コンストラクタ・GetConnection、保持処理を対象とする。新規除外なし。 |

### 6.1 主な処理経路とテストケースの対応

| 条件・処理経路 | 確認ケース（UT-SV-CONNFACT-） |
|---|---|
| 設定キー null / 非 null | 004 / 001～003、005～007 |
| 接続生成・独立性・設定保持 | 001～003 |
| 生成時例外伝播 | 007 |
| 空文字・空白（現行の境界） | 005、006 |

上表は論理経路を示す。外部ライブラリ内部の分岐及び例外処理を製品コードの測定分岐数と同一視しない。対象行数・分岐数及び達成状況は原始 XML と統合レポートで確認する。目標未達の場合、原因と必要な追加検証を確認し、数値のみを目的とする製品コード変更・除外・リフレクションによる直接呼出しは行わない。

### 6.2 実測結果

| 対象 | 行カバレッジ（実行済み / 対象） | 分岐カバレッジ（実行済み / 対象） |
|---|---|---|
| ConnectionFactory | 100%（10/10） | 100%（2/2） |

| 対象メソッド | 実行済み行数 / 対象行数 | 行カバレッジ | 実行済み分岐数 / 対象分岐数 | 分岐カバレッジ |
|---|---|---|---|---|
| .ctor | 7/7 | 100% | 2/2 | 100% |
| GetConnection | 3/3 | 100% | 0/0 | N/A |
| 合計 | 10/10 | 100% | 2/2 | 100% |

EV-SV-DATAACCESS-001 の原始 XML と個別 HTML、提供画面を照合した。未実行0行・0分岐。個別除外なし。 新規除外なし。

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
| 1 | DA-01 | 現行契約の境界と恒久対応の切り分けを確認する。 | 005・006 合格（DA-01 の恒久対応は未実施） |
| 2 | DB 接続分離 | 未オープンの接続型・状態・設定値・独立性を確認する。 | 001～003 合格、実 DB に接続しない設計 |
| 3 | 代替検証 | 実設定・DI・起動はレビュー及び結合テスト。 | 確認先明確化済み（実環境の検証は未実施） |

テスト設計レビュー了承、交付コードとの ID・メソッド名対応、提供画面と Evidence の全件合格及び実測値を確認し、仕様書を確定する。実際のテスト結果は単体テスト結果報告書、実測カバレッジはカバレッジ報告書で管理する。モジュール単位の完了判定は方針書 9.1、工程全体の完了判定は 9.2 に従う。段階的な品質評価は Common/Infrastructure/DataAccess 単位で実施する。SessionOption、JwtProvider の既存代替検証事項は別管理を継続する。

### 7.2 確定結果

| 項目 | 内容 |
|---|---|
| 確定日 | 2026/12/31 |
| UT 実施結果 | 7/7 合格（7（正常系3件、異常系2件、現行契約の境界値2件）、失敗0件・未実施0件） |
| 回帰結果 | 全279件合格（失敗0件・スキップ0件） |
| 行・分岐カバレッジ | 行100%（10/10）、分岐100%（2/2） |
| 不具合及び再テスト | DA-01 未対応（現行境界確認）、UT 不合格の報告なし |
| エビデンス ID / 実行 ID | EV-SV-DATAACCESS-001 / 20261231-192111-5ccbb942 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |
| Evidence の Git 登録 | 提供 ZIP 内容・ローカル配置確認済み、Git 登録未確認 |

Bankingdb の設定取得・保持、新規の未オープン接続の生成と独立性、キー欠落・不正形式例外、空文字・空白の現行境界を確認した。 DA-01 は未対応（空文字・空白の現行契約を確認。恒久対応時に入力契約・期待値を再設計し再テスト）。

提供画面の一部表示省略は交付コードで補足した。実行済みローカルコードと Git の完全一致、各 Assert の個別実測値、正式実行 SHA は未確認（TRX なし）。仕様書確定は工程全体完了又は代替検証の完了を意味しない。