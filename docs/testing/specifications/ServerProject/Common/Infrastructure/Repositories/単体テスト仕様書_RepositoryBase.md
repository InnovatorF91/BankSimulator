# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（RepositoryBase） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | RepositoryBase |
| バージョン | Ver.1.1 |
| 作成日 | 2026/12/31 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.5（今回改訂）、Ver.0.4（Ver.1.0 確定時） |
| 設計基準コミット（Ver.1.0） | 96aad52100734ede143bbd78c3e758baa9b1a97b |
| 改訂基準コミット（Ver.1.1） | b0691eb278089c82f2d3b85198e0db2445d209e2（改修前 Git main。TryWriteLog はローカル追加済みとの報告に基づく設計、未コミット） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/31 | 初版作成 |
| Ver.1.0 | 2026/12/31 | テスト設計レビュー了承、UT 14件合格、行・分岐100%及び仕様書とテストコードの対応確認により確定 |
| Ver.1.1 | 2027/01/02 | TR-01 対応としてログ出力例外を隔離する共通メソッド TryWriteLog を追加し、UT-SV-REPOBASE-015・016 のテスト設計を追加（設計レビュー了承、追加2件含む16件・全573件合格、行38/38・分岐2/2、Evidence 確認）。既存14件及び旧版確定時の実測結果を保持し今回改訂版を確定 |

## 1. 目的

RepositoryBase が、コンストラクタによって渡された IDataAccess の保持及び差替え、SQL キーからのファイルパス解決、UTF-8 による SQL ファイルの読み込み、読み込み済み内容のキャッシュ並びに異常時の例外送出を正しく実行することを確認する。さらに、ログ出力用 Action を一度実行し、当該 Action の例外を外部に送出しない共通処理を確認する。

本書は単体テスト方針書に従って作成する。実際の PostgreSQL 接続、SQL の実行結果、トランザクション制御及び各業務 Repository のデータアクセス処理は本クラスの責務としない。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | ServerProject.Common.RepositoryBase | `RepositoryBase(IDataAccess dataAccess)` | 渡された依存先参照の保持 | UT-SV-REPOBASE-001 |
| 2 | 同上 | `IDataAccess DataAccess { set; }` | 依存先参照の差替え | UT-SV-REPOBASE-002 |
| 3 | 同上 | `protected string LoadSql(string key)` | ファイル読み込み、戻り値、例外、キャッシュ及び並行呼出し | UT-SV-REPOBASE-003～014 |
| 4 | 同上 | `private string ResolveSqlPath(string key)` | 最初のピリオドでの分割、パス構築、不正形式の判定（LoadSql 経由） | UT-SV-REPOBASE-003～007、009～014 |
| 5 | 同上 | `protected static void TryWriteLog(Action writeLog)` | ログ出力 Action の実行回数、正常終了及び例外の隔離 | UT-SV-REPOBASE-015～016 |

対象ソース：`ServerProject/Common/Infrastructure/Repositories/RepositoryBase.cs`。

設計基準コミットの XML コメント及び現行実装を仕様根拠とする。IDataAccess の契約は `ServerProject/Common/Infrastructure/DataAccess/IDataAccess.cs` を参照する。Ver.1.1 では TR-01 対応として TryWriteLog のみを製品コードに追加する。既存メソッドの入力契約及びカバレッジ除外設定は変更しない。追加メソッドの仕様根拠はローカル改修内容（protected static void TryWriteLog(Action writeLog)：try 内で Action を呼び出し、catch (Exception) で例外を外部に伝播させない）とする。正式実行コミットとは区別する。

`_sqlCache`（static readonly ConcurrentDictionary）と `_sqlRootDir`（static readonly string）は実行時に初期化される。独立したフィールド単位のテストを設定しないが、測定対象から除外しない。前者は LoadSql の初回読み込み、キャッシュ保持及び共有を通じて、後者は実ファイルのパス解決及び読み込みを通じて間接的に検証する。フィールドの反射による読み出し又は書換えは行わない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | ResolveSqlPath の直接呼出し、静的フィールドの直接検証 | 非公開内部実装であり、独立した直接テストを必要としない。処理自体は測定対象内。 | 6.1、8.3.9 | LoadSql 経由で戻り値及び例外、キャッシュの有効性を確認する。 |
| 2 | IDataAccess の宣言及び実装内部 | 宣言に実行可能な処理がなく、実装の責務は別モジュールに属する。 | 8.3.9 | 本 UT では Moq で分離し、実装の独自処理は DataAccess 等の対象 UT で確認する。 |
| 3 | .NET の ConcurrentDictionary、Path、File、Encoding の内部処理 | 標準ライブラリ内部は本プロジェクト独自の処理ではない。 | 8.3.9 | 本クラスからの利用結果及び独自例外処理を確認する。 |
| 4 | 実 SQL の文法、実行結果、DB 接続、実トランザクション・排他制御 | 実 DB 環境に依存する。 | 3、6.3 | PostgreSQL を使用する結合テストにて確認する。 |
| 5 | 各業務 Repository が指定する SQL キー、SQL 引数の設定及び例外処理 | 派生クラスの責務。 | 2.1、6.3 | 各 Repository の単体テストで可能な範囲を確認し、実 SQL の動作は結合テストで確認する。 |
| 6 | ビルド・発行時の SQL ファイル配置、DI 登録及び依存関係の解決 | プロジェクト構成・起動環境の確認事項。 | 3、8.3.7 | ServerProject.csproj の CopyToOutputDirectory / CopyToPublishDirectory をレビューし、実際の発行・起動環境は結合テストで確認する。 |
| 7 | 高負荷・性能・長時間の並行処理、キャッシュ内部実行回数 | 負荷試験及び標準ライブラリ内部の保証は本 UT の範囲外。 | 3、8.3.9 | 014 で並行呼出し時の戻り値を検証し、必要に応じて別途性能・負荷試験を実施する。 |
| 8 | ファイルの権限エラー・ロック・読み込み時の環境依存 I/O 例外 | 本クラスに独自の捕捉・変換処理がなく、OS の条件に依存する。 | 3、8.3.9 | ソースレビューで例外を握りつぶさないことを確認する。必要な環境条件は結合テスト等で確認する。 |
| 9 | 実ログ出力先への保存、各業務 Repository の START / END ログ、業務戻り値及び元例外の保持 | ログ出力基盤及び呼出し側の責務。TryWriteLog 自体の Action の実行・例外隔離は本 UT の測定対象。 | 3、6.3、7 | 各 Repository の UT でログ出力失敗時も処理継続・戻り値保持・元例外保持を確認する。実ログ出力先は結合テスト等で確認する。 |

### 2.3 現行契約及び設計上の留意事項

- SQL キーはコード内部の固定文字列として利用されている。現行の形式判定は Split('.', 2) による2部分への分割可否のみである。空のフォルダ名・ファイル名、パス区切り文字等を厳密に検証する実装ではない。現行の利用範囲を前提とし、これらを許容する業務仕様として確定したり、未実装の検証を期待値としたりしない。動的・外部入力を許可する設計へ変更する場合は入力制約・ルート範囲を再検討する。
- コンストラクタ及び Setter の IDataAccess は非 nullable の契約である。null 代入を正常契約とせず、本書では有効な参照の保持・差替えを確認する。追加の防御検証が必要な場合は別途設計確認を行う。
- キャッシュはプロセス内で共有される。読み込み成功後のファイル変更・削除はキャッシュ内容に自動反映されない。失敗した読み込みはキャッシュに登録されない。運用時の更新反映方法は別途確認する。
- ConcurrentDictionary.GetOrAdd の Value Factory は並行呼出し時に複数回実行される可能性があるため、読み込み回数1回を期待値にしない。
- TryWriteLog は有効な非 null の Action を渡す内部共通処理であり、Action を一度実行する。Action 内で発生した Exception は捕捉し、再実行・再送出・別のログ出力を行わない。null Action を正常な入力契約としない。ログ保護の適用は各業務 Repository の改修及び UT にて別途確認する。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Infrastructure/Repositories/RepositoryBaseTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.Common.Infrastructure.Repositories |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及び既存の個別除外設定（変更なし） |
| 使用ツール | xUnit v3、Moq（既存パッケージ） |
| 外部依存先の分離 | IDataAccess の Strict Mock。TryWriteLog の外部処理はテスト用 Action で分離する。DB へ接続しない。 |
| ファイル操作 | テスト実行ディレクトリの Sql 配下に専用の一時ファイルを作成する。実 SQL ファイルは使用・変更しない。 |

### 3.1 テスト専用派生クラス

RepositoryBase を継承したテスト専用クラス TestRepository をテストコード内に定義する。コンストラクタから base(dataAccess) を呼び出し、protected の `_dataAccess` を読み出す CurrentDataAccess Getter と、protected の LoadSql を呼び出す LoadSqlForTest(string key)、及び protected static の TryWriteLog を呼び出す TryWriteLogForTest(Action writeLog) を公開する。015・016 では後者を使用し、ファイル操作や実 ILogger、ADO.NET Fake は必要としない。製品側メソッドの置換・オーバーライドによる検証の迂回やリフレクションを行わない。

各テストで新規の Strict Mock<IDataAccess> を生成する。IDataAccess のメンバー呼出しは想定しないため Setup は不要。全ての使用 Mock に対して VerifyNoOtherCalls() を実行し、DB 接続・トランザクション操作・Dispose 等が発生していないことを確認する。

### 3.2 共通テストデータ及び隔離方法

| 記号 | 定義 |
|---|---|
| R | Path.Combine(AppContext.BaseDirectory, "Sql") |
| F | ケース実行ごとに生成する一意のフォルダ名（例：UT_RepositoryBase_ + Guid.NewGuid().ToString("N")、ピリオドを含まない） |
| K | SQL キー（F とファイル名をピリオドで連結） |
| P | 対応する絶対ファイルパス。Path.Combine でテスト側から組み立てる。 |
| S / Si | 各ケースで定義する期待 SQL 文字列 |

- ファイルを必要とするケースでのみ R 配下に専用ディレクトリを作成する。各ケースのキー及びパスは他ケース・再実行・実 SQL と重複させない。013 の追加フォルダも一意にする。
- ファイルは特記がなければ BOM なし UTF-8 で書き込む。期待文字列、実ファイル及び戻り値の比較に過剰な正規化を行わない。
- finally 等により、正常終了・失敗のいずれの場合も当該ケースが作成したファイルと専用ディレクトリのみを後片付けする。R 自体、他ケース及び既存 SQL ファイルを削除しない。並行ケースでは全タスクの終了後に後片付けを行う。
- static キャッシュをクリアしたりフィールドを書き換えたりせず、テストキーの一意性で状態を分離する。既存内容や実行順序に依存しない。テスト用の成功キーのキャッシュはテストプロセス終了まで残存し得る。
- 本 UT は一時ファイルの読み書きが可能なテスト環境を前提とする。準備及び後片付けに失敗した場合は実行環境・UT コードの問題として調査し、テストを成功扱いにしない。

正式な単体テストの実行及び実行バージョンの管理については単体テスト方針書 6.5 に従う。現工程では「UT工程完了時に正式実行コミットを一括確認予定」とし、設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-REPOBASE-001 | RepositoryBase | Constructor | 正常系（依存先保持） | コンストラクタが渡された IDataAccess の参照を保持する | Constructor_DataAccessProvided_StoresSameInstance |
| UT-SV-REPOBASE-002 | RepositoryBase | DataAccess Setter | 正常系（依存先差替え） | DataAccess Setter による保持参照の更新を確認する | DataAccess_NewInstanceAssigned_ReplacesPreviousInstance |
| UT-SV-REPOBASE-003 | RepositoryBase | LoadSql | 正常系（UTF-8・パス解決） | SQL ルート・フォルダ・ファイル名の解決と、文字列の完全な読み取りを確認する | LoadSql_ExistingUtf8File_ReturnsExactContent |
| UT-SV-REPOBASE-004 | RepositoryBase | LoadSql | 境界値（空ファイル・正常系） | 0バイトの既存 SQL ファイルに対する現行の読み取り契約を確認する | LoadSql_EmptyFile_ReturnsEmptyString |
| UT-SV-REPOBASE-005 | RepositoryBase | LoadSql | 正常系（複数の区切り文字） | 最初のピリオドだけで分割し、残りをファイル名に保持する現行契約を確認する | LoadSql_KeyWithMultipleDots_ResolvesRemainingDotsAsFileName |
| UT-SV-REPOBASE-006 | RepositoryBase | LoadSql | 異常系（区切り文字なし） | キーが2部分に分割できない場合に独自の ArgumentException を送出する | LoadSql_KeyWithoutDot_ThrowsArgumentException |
| UT-SV-REPOBASE-007 | RepositoryBase | LoadSql | 異常系（空文字列・境界） | 空文字列が不正形式として拒否されることを確認する | LoadSql_EmptyKey_ThrowsArgumentException |
| UT-SV-REPOBASE-008 | RepositoryBase | LoadSql | 異常系（null） | キャッシュの null キー拒否による現行例外契約を確認する | LoadSql_NullKey_ThrowsArgumentNullException |
| UT-SV-REPOBASE-009 | RepositoryBase | LoadSql | 異常系（ファイルなし） | 解決した SQL ファイルが存在しない場合に独自の FileNotFoundException を送出する | LoadSql_MissingSqlFile_ThrowsFileNotFoundException |
| UT-SV-REPOBASE-010 | RepositoryBase | LoadSql | 正常系（失敗後の再読み込み） | ファイルが存在しない場合の読み込み失敗がキャッシュに保持されず、作成後は再取得できることを確認する | LoadSql_FileCreatedAfterFailedLoad_ReturnsNewContent |
| UT-SV-REPOBASE-011 | RepositoryBase | LoadSql | 正常系（キャッシュヒット） | 読み込み後にファイルが更新されても、同一キーのキャッシュ済み内容が保持されることを確認する | LoadSql_FileChangedAfterFirstLoad_ReturnsCachedContent |
| UT-SV-REPOBASE-012 | RepositoryBase | LoadSql | 正常系（インスタンス間共有） | static キャッシュが異なる RepositoryBase インスタンス間でも共有されることを確認する | LoadSql_FileDeletedAfterFirstLoad_OtherInstanceReturnsCachedContent |
| UT-SV-REPOBASE-013 | RepositoryBase | LoadSql | 正常系（キャッシュキー独立性） | フォルダ名とファイル名を含む完全なキーでキャッシュが識別されることを確認する | LoadSql_DifferentKeys_ReturnsEachCachedContent |
| UT-SV-REPOBASE-014 | RepositoryBase | LoadSql | 正常系（並行呼出し） | 未キャッシュ状態を起点とした複数インスタンスの並行呼出し結果が一致することを確認する | LoadSql_ConcurrentCalls_ReturnSameContent |
| UT-SV-REPOBASE-015 | RepositoryBase | TryWriteLog | 正常系（ログ出力成功） | 渡された Action が一度実行され、例外なく終了することを確認する | TryWriteLog_ActionSucceeds_InvokesOnceWithoutException |
| UT-SV-REPOBASE-016 | RepositoryBase | TryWriteLog | 異常系（ログ出力失敗） | Action が一度実行され、その例外が外部へ伝播しないことを確認する | TryWriteLog_ActionThrows_SuppressesExceptionWithoutRetry |

合計：16件（正常系11件［境界値1件を含む］、異常系5件［境界値1件を含む］）。既存14件、新規2件。

### 4.1 テストケースの管理方法

- テストケース ID は方針書 10.4 に従い、REPOBASE を RepositoryBase の略称として3桁の連番を付与する。
- 16件を独立した [Fact] として実装し、テストケース ID とテストメソッドを1対1で対応させる。014 は非同期の Fact とし、内部の8タスクを8件として集計しない。
- テストケース ID は単体テスト結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-REPOBASE-001：正常系（依存先保持）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `RepositoryBase(IDataAccess dataAccess)` |
| テスト観点 | 正常系（依存先保持） |
| 検証目的・仕様根拠 | コンストラクタが渡された IDataAccess の参照を保持する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `Constructor_DataAccessProvided_StoresSameInstance` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 新規の Strict Mock<IDataAccess> を1個生成する。sut は未生成。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

mock.Object を引数として TestRepository を生成する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保持された参照 | mock.Object と同一インスタンス | Assert.Same(mock.Object, sut.CurrentDataAccess) |
| 2 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.2 UT-SV-REPOBASE-002：正常系（依存先差替え）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `IDataAccess DataAccess { set; }` |
| テスト観点 | 正常系（依存先差替え） |
| 検証目的・仕様根拠 | DataAccess Setter による保持参照の更新を確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `DataAccess_NewInstanceAssigned_ReplacesPreviousInstance` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 相互に異なる Strict Mock<IDataAccess> A、B を生成し、A.Object で sut を生成する。事前に保持参照が A.Object と同一であることを確認する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

sut.DataAccess = B.Object を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 保持された参照 | B.Object と同一 | Assert.Same(B.Object, sut.CurrentDataAccess) |
| 2 | 旧参照 | A.Object ではない | Assert.NotSame(A.Object, sut.CurrentDataAccess) |
| 3 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.3 UT-SV-REPOBASE-003：正常系（UTF-8・パス解決）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 正常系（UTF-8・パス解決） |
| 検証目的・仕様根拠 | SQL ルート・フォルダ・ファイル名の解決と、文字列の完全な読み取りを確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_ExistingUtf8File_ReturnsExactContent` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = F.Query。P = R/F/Query.sql を作成する。UTF-8（BOM なし）で S = `-- 日本語・中文\r\nSELECT 1;\r\n`（C# 文字列のエスケープ表記。ファイルには実際の CRLF を書き込む）を書き込む。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

actual = sut.LoadSqlForTest(K) を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | S と完全一致（非 ASCII 文字、改行、末尾改行を含む） | Assert.Equal(S, actual) |
| 2 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.4 UT-SV-REPOBASE-004：境界値（空ファイル・正常系）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 境界値（空ファイル・正常系） |
| 検証目的・仕様根拠 | 0バイトの既存 SQL ファイルに対する現行の読み取り契約を確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_EmptyFile_ReturnsEmptyString` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = F.Empty。P = R/F/Empty.sql を0バイトで作成する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

actual = sut.LoadSqlForTest(K) を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | 空文字列（null ではない） | Assert.Equal(string.Empty, actual) |
| 2 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.5 UT-SV-REPOBASE-005：正常系（複数の区切り文字）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 正常系（複数の区切り文字） |
| 検証目的・仕様根拠 | 最初のピリオドだけで分割し、残りをファイル名に保持する現行契約を確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_KeyWithMultipleDots_ResolvesRemainingDotsAsFileName` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = F.Query.V2。P = R/F/Query.V2.sql のみを作成し、S = `SELECT 2;` を UTF-8 で書き込む。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

actual = sut.LoadSqlForTest(K) を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値 | S と完全一致 | Assert.Equal(S, actual) |
| 2 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.6 UT-SV-REPOBASE-006：異常系（区切り文字なし）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 異常系（区切り文字なし） |
| 検証目的・仕様根拠 | キーが2部分に分割できない場合に独自の ArgumentException を送出する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_KeyWithoutDot_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = F（ピリオドを含まない一意の文字列）。ファイルは不要。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

sut.LoadSqlForTest(K) を呼び出し、例外 ex を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException（完全一致） | Assert.Throws<ArgumentException> |
| 2 | メッセージ | `Invalid SQL key format: ` + K | Assert.Equal(expectedMessage, ex.Message) |
| 3 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.7 UT-SV-REPOBASE-007：異常系（空文字列・境界）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 異常系（空文字列・境界） |
| 検証目的・仕様根拠 | 空文字列が不正形式として拒否されることを確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_EmptyKey_ThrowsArgumentException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = string.Empty。ファイルは不要。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

sut.LoadSqlForTest(K) を呼び出し、例外 ex を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentException（完全一致） | Assert.Throws<ArgumentException> |
| 2 | メッセージ | `Invalid SQL key format: `（末尾の半角空白を含む） | Assert.Equal(expectedMessage, ex.Message) |
| 3 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.8 UT-SV-REPOBASE-008：異常系（null）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 異常系（null） |
| 検証目的・仕様根拠 | キャッシュの null キー拒否による現行例外契約を確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_NullKey_ThrowsArgumentNullException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = null!（nullable 警告を抑制するのはテスト入力のみ）。ファイルは不要。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

sut.LoadSqlForTest(K) を呼び出し、例外 ex を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | ArgumentNullException（完全一致） | Assert.Throws<ArgumentNullException> |
| 2 | 引数名 | key | Assert.Equal("key", ex.ParamName) |
| 3 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.9 UT-SV-REPOBASE-009：異常系（ファイルなし）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 異常系（ファイルなし） |
| 検証目的・仕様根拠 | 解決した SQL ファイルが存在しない場合に独自の FileNotFoundException を送出する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_MissingSqlFile_ThrowsFileNotFoundException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = F.Missing。R/F を作成するが、P = R/F/Missing.sql は作成しない。File.Exists(P) が false であることを事前確認する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

sut.LoadSqlForTest(K) を呼び出し、例外 ex を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 例外型 | FileNotFoundException（完全一致） | Assert.Throws<FileNotFoundException> |
| 2 | メッセージ | `SQL file not found: ` + P | Assert.Equal(expectedMessage, ex.Message) |
| 3 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.10 UT-SV-REPOBASE-010：正常系（失敗後の再読み込み）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 正常系（失敗後の再読み込み） |
| 検証目的・仕様根拠 | ファイルが存在しない場合の読み込み失敗がキャッシュに保持されず、作成後は再取得できることを確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_FileCreatedAfterFailedLoad_ReturnsNewContent` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = F.Retry。R/F を作成し、P = R/F/Retry.sql は未作成とする。期待内容 S = `SELECT 3;`。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

同一 sut・同一 K で初回呼出しを行い例外を確認する。その後 P に S を UTF-8 で書き込み、同一 K で再度呼び出して actual を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 初回 | FileNotFoundException | Assert.Throws<FileNotFoundException> |
| 2 | 初回メッセージ | `SQL file not found: ` + P | Assert.Equal(expectedMessage, ex.Message) |
| 3 | 再実行 | S と完全一致 | Assert.Equal(S, actual) |
| 4 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.11 UT-SV-REPOBASE-011：正常系（キャッシュヒット）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 正常系（キャッシュヒット） |
| 検証目的・仕様根拠 | 読み込み後にファイルが更新されても、同一キーのキャッシュ済み内容が保持されることを確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_FileChangedAfterFirstLoad_ReturnsCachedContent` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = F.Cache。P = R/F/Cache.sql に S1 = `SELECT 10;` を書き込む。更新内容 S2 = `SELECT 20;`。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

初回呼出しで actual1 を取得する。P を S2 で上書きし、実ファイルの内容が S2 であることを確認してから同一 sut・同一 K を再度呼び出し actual2 を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 初回 | S1 | Assert.Equal(S1, actual1) |
| 2 | 再実行 | S1（S2 ではない） | Assert.Equal(S1, actual2)、Assert.NotEqual(S2, actual2) |
| 3 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.12 UT-SV-REPOBASE-012：正常系（インスタンス間共有）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 正常系（インスタンス間共有） |
| 検証目的・仕様根拠 | static キャッシュが異なる RepositoryBase インスタンス間でも共有されることを確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_FileDeletedAfterFirstLoad_OtherInstanceReturnsCachedContent` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = F.Shared。P = R/F/Shared.sql に S = `SELECT 30;` を書き込む。sutA と別の IDataAccess Mock を渡す sutB を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

sutA で初回読み込みを実施し actual1 を取得する。P を削除し File.Exists(P) が false であることを確認後、sutB で同一 K を読み込み actual2 を取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 初回 | S と完全一致 | Assert.Equal(S, actual1) |
| 2 | 別インスタンス | ファイルがなくても S が返る | Assert.Equal(S, actual2) |
| 3 | インスタンス | sutA と sutB は別インスタンス | Assert.NotSame(sutA, sutB) |
| 4 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.13 UT-SV-REPOBASE-013：正常系（キャッシュキー独立性）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 正常系（キャッシュキー独立性） |
| 検証目的・仕様根拠 | フォルダ名とファイル名を含む完全なキーでキャッシュが識別されることを確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_DifferentKeys_ReturnsEachCachedContent` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | F1 = F、F2 = F + `_Other`。K1 = F1.Query、K2 = F1.Other、K3 = F2.Query。対応する3ファイルにそれぞれ S1 = `SELECT 41;`、S2 = `SELECT 42;`、S3 = `SELECT 43;` を書き込む。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

同一 sut で K1、K2、K3 をそれぞれ読み込み、各戻り値を確認する。3ファイルを削除し、いずれも存在しないことを確認後、K3、K1、K2 の順で再度読み込む。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 初回 | 各キーに対応する S1、S2、S3 | 各 Assert.Equal(Si, actuali) |
| 2 | 再実行 | 順序に関係なく各キーの元の SQL 内容 | 各 Assert.Equal(Si, actuali) |
| 3 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.14 UT-SV-REPOBASE-014：正常系（並行呼出し）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `string LoadSql(string key)` |
| テスト観点 | 正常系（並行呼出し） |
| 検証目的・仕様根拠 | 未キャッシュ状態を起点とした複数インスタンスの並行呼出し結果が一致することを確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `LoadSql_ConcurrentCalls_ReturnSameContent` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。新規 sut を用意する（複数インスタンスを用いる場合は下記条件に従う）。 |
| 入力値・準備データ | K = F.Concurrent。P = R/F/Concurrent.sql に S = `SELECT 50;` を書き込む。事前読み込みは行わない。独立した Strict Mock と TestRepository を8組用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |

#### Act：実行内容

8個のタスクを用意し、共通の開始ゲート（非同期で待機する TaskCompletionSource 等）を全タスクに設定した後、ゲートを解放して LoadSqlForTest(K) を呼び出す。Task.WhenAll で全タスクの終了を待機して戻り値を取得する。開始時刻の厳密な同時性や Value Factory の実行回数は要求しない。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 実行結果 | 8個すべて正常完了 | Task.WhenAll が例外なく完了し、Assert.Equal(8, results.Length) |
| 2 | 戻り値 | 8個すべて S と完全一致 | Assert.All(results, actual => Assert.Equal(S, actual)) |
| 3 | 依存先呼出し | 全ての IDataAccess に対するメンバー呼出しなし | 全 Mock の VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。


### 5.15 UT-SV-REPOBASE-015：正常系（ログ出力成功）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `protected static void TryWriteLog(Action writeLog)` |
| テスト観点 | 正常系（ログ出力成功・呼出し回数） |
| 検証目的・仕様根拠 | 渡されたログ出力用 Action を一度実行し、例外なく正常終了することを確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `TryWriteLog_ActionSucceeds_InvokesOnceWithoutException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 に従い Strict Mock<IDataAccess> と新規 TestRepository (sut) を用意する。ファイル操作及び実ログ出力は行わない。 |
| 入力値・準備データ | callCount = 0。呼出し時に callCount を1増加して正常終了する非 null の Action (writeLog) を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |
| ログ出力処理（Action） | writeLog() | callCount を1増加、例外なし（テスト用デリゲート、Moq 不使用） |

#### Act：実行内容

`Record.Exception(() => sut.TryWriteLogForTest(writeLog))` を一度実行し、外部へ伝播した例外を actual として取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 呼出し回数 | Action が正確に1回実行される | Assert.Equal(1, callCount) |
| 2 | 実行結果 | 正常終了、外部へ伝播する例外なし | Assert.Null(actual) |
| 3 | 依存先呼出し | IDataAccess に対するメンバー呼出しなし | mock.VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。一時ファイル等の後片付けは不要。

### 5.16 UT-SV-REPOBASE-016：異常系（ログ出力失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.RepositoryBase |
| テスト対象メソッド | `protected static void TryWriteLog(Action writeLog)` |
| テスト観点 | 異常系（ログ例外の隔離・再実行なし） |
| 検証目的・仕様根拠 | Action 内の例外が捕捉されて外部へ伝播せず、Action の再実行も行われないことを確認する。 |
| 対応テストコード | `Common/Infrastructure/Repositories/RepositoryBaseTests.cs` / `RepositoryBaseTests` / `TryWriteLog_ActionThrows_SuppressesExceptionWithoutRetry` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1 に従い Strict Mock<IDataAccess> と新規 TestRepository (sut) を用意する。ファイル操作及び実ログ出力は行わない。 |
| 入力値・準備データ | callCount = 0。expectedException = new InvalidOperationException("Simulated log failure.")。呼出し時に callCount を1増加した後、expectedException を送出する非 null の Action (writeLog) を用意する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| IDataAccess | メンバー呼出しなし | Strict Mock、Setup なし |
| ログ出力処理（Action） | writeLog() | callCount を1増加後、expectedException を送出（テスト用デリゲート、Moq 不使用） |

#### Act：実行内容

`Record.Exception(() => sut.TryWriteLogForTest(writeLog))` を一度実行し、外部へ伝播した例外を actual として取得する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 呼出し回数 | Action が正確に1回実行され、再実行されない | Assert.Equal(1, callCount) |
| 2 | 実行結果 | Action の例外が捕捉され、外部へ伝播しない | Assert.Null(actual) |
| 3 | 依存先呼出し | IDataAccess に対するメンバー呼出しなし | mock.VerifyNoOtherCalls() |

全ての確認項目が期待結果を満たす場合に合格とする。一時ファイル等の後片付けは不要。実際の業務処理の戻り値・元例外が保持されることは利用側 Repository の UT にて確認する。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | コンストラクタ、Setter、LoadSql、ラムダ式、ResolveSqlPath、TryWriteLog の正常・例外経路及び静的フィールドの初期化処理を測定対象とする。新規除外なし。 |

### 6.1 主な処理経路とテストケースの対応

| 条件・処理経路 | 確認ケース（UT-SV-REPOBASE-） |
|---|---|
| コンストラクタによる依存先の保持 | 001 |
| DataAccess Setter による依存先の差替え | 002 |
| キーの分割結果が2部分でない / 2部分である | 006、007 / 003～005、009～014 |
| 解決先ファイルが存在しない / 存在する | 009、010（初回） / 003～005、010（再実行）、011～014（初回） |
| UTF-8 読み込み及び戻り値 | 003～005、010～014 |
| キャッシュミス / ヒット | 003～005 等の初回 / 011～013 の再取得 |
| キャッシュ失敗後の再試行 | 010 |
| 静的キャッシュ共有及びキー独立性 | 012～014 |
| 静的フィールド初期化 | 001～014 の型利用（実際の読み込み・キャッシュ利用は003～014の該当ケース） |
| null キーによる例外 | 008（標準ライブラリの契約に基づく） |
| TryWriteLog：Action の正常実行及び終了 | 015 |
| TryWriteLog：Action 内の Exception の捕捉及び伝播防止 | 016 |

上表はソース上の論理経路を示す。キャッシュ内部のヒット・ミスや null キー判定など、標準ライブラリ内部の分岐自体を Coverlet の製品コード分岐として数えない。測定対象行数・分岐数及び達成状況は実測 XML・統合レポートで確認し、現時点では推定値を確定値として記録しない。

目標未達箇所が存在する場合は原因を分析し、必要なケース追加または合理的な代替検証方法を検討する。数値だけを目的とした製品コード変更・除外・リフレクションによる直接呼出しは行わない。

### 6.2 実測結果（Ver.1.0 確定時の履歴）

| 対象メソッド | 実行済み行数 / 対象行数 | 行カバレッジ | 実行済み分岐数 / 対象分岐数 | 分岐カバレッジ |
|---|---|---|---|---|
| .cctor | 3/3 | 100% | 0/0 | N/A |
| set_DataAccess | 1/1 | 100% | 0/0 | N/A |
| .ctor | 4/4 | 100% | 0/0 | N/A |
| LoadSql（ラムダ式を含む） | 14/14 | 100% | 0/0 | N/A |
| ResolveSqlPath | 8/8 | 100% | 2/2 | 100% |
| 合計 | 30/30 | 100% | 2/2 | 100% |

原始 XML の計測対象分岐2件は ResolveSqlPath の77行（キー形式判定）のみ。LoadSql 内の File.Exists 判定は原始 XML で分岐件数として計上されていないが、57行の判定、58行の例外送出、61行の正常読み込みがいずれも実行済みであり、003～005、009・010 等の正常・異常両経路を確認した。標準ライブラリ内部の分岐や論理上の全経路とは区別する。

静的フィールド初期化は .cctor の14、19、20行が全て実行済み。対象範囲・除外設定を変更せず100%を達成した（EV-SV-REPOBASE-001）。新規除外なし。測定値は設計基準コミットの正式実行を意味しない。

### 6.3 今回改訂後の実測結果（Ver.1.1）

| 項目 | 確認内容・現状 |
|---|---|
| 既存ケース | 001～014 回帰合格 |
| 新規ケース | 015～016 合格 |
| 行カバレッジ | 100%（38/38、未実行0行） |
| 分岐カバレッジ | 100%（2/2、未実行0分岐） |
| 除外設定 | 変更なし（新規除外なし） |
| 測定範囲 | TryWriteLog 追加に伴い30→38行（8増）、2分岐不変 |

| 対象メソッド | 実行済み行数 / 対象行数 | 行カバレッジ | 実行済み分岐数 / 対象分岐数 | 分岐カバレッジ |
|---|---|---|---|---|
| .cctor | 3/3 | 100% | 0/0 | N/A |
| set_DataAccess | 1/1 | 100% | 0/0 | N/A |
| .ctor | 4/4 | 100% | 0/0 | N/A |
| LoadSql（ラムダ式を含む） | 14/14 | 100% | 0/0 | N/A |
| TryWriteLog | 8/8 | 100% | 0/0 | N/A |
| ResolveSqlPath | 8/8 | 100% | 2/2 | 100% |
| 合計 | 38/38 | 100% | 2/2 | 100% |

原始 XML で TryWriteLog の70、72、73、74、75、76、78、79行がすべて実行済み。73行の Action 呼出し2回、74行の正常終了1回、75～76・78行の例外処理1回を確認した。ResolveSqlPath の計測対象分岐は改修後93行の2件のみ。try-catch の論理経路は分岐数として追加計上しない。旧版30/30行・2/2分岐と区別する（EV-SV-REPOBASE-002）。

## 7. 仕様書レビュー及び確定条件

以下は今回改訂（Ver.1.1）のレビュー項目とする。Ver.1.0 の確定履歴は 7.1、7.2 に保持する。

- [x] 対象クラス及びメソッドの範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 正常系・異常系・境界値・キャッシュ、並行呼出し及びログ例外隔離の観点が適切である。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複していない。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 設計基準コミット及び仕様根拠が明確である。
- [x] 単体テスト方針書との整合性が確認されている。

### 7.1 レビュー時の確認事項

| No. | 確認事項 | 現時点の対応方針 | 状態 |
|---|---|---|---|
| 1 | 静的 readonly フィールドの取扱い | 独立 UT は設定せず、LoadSql 等を通じて間接検証・カバレッジ測定を行う。新規除外なし。 | 確認済み（.cctor 3/3行） |
| 2 | SQL キーの入力契約 | 現行の内部固定キーの利用を前提に現状維持。動的入力を導入する場合の入力制約は別途設計確認する。 | 現状維持了承・将来の設計確認 |
| 3 | 静的キャッシュとテストの隔離 | ケースごとの一意キー及び専用ファイル、確実な後片付けで隔離する。 | 交付コード・テスト合格確認済み |
| 4 | 並行呼出し | 8タスクの並行呼出し結果を検証し、単一回のファイル読み込みや厳密な同時開始は保証しない。 | 014 合格（画面確認） |
| 5 | 測定範囲（Ver.1.0） | Ver.1.0 では製品コード・除外設定を変更せず、実際のカバレッジを確認した。 | 旧版実測確認済み（30/30行・2/2分岐） |
| 6 | TR-01 共通対応 | TryWriteLog のみ追加。015・016 で正常実行と例外隔離を検証する。 | 追加2件合格・8/8行確認済み |
| 7 | TR-01 利用側対応 | 各 Repository の UT に先立ち段階的に適用し、ログ異常時の処理継続・戻り値・元例外の保持を別途検証する。 | 利用側 UT にて確認予定 |
| 8 | 改修後の測定範囲及び回帰 | 新規除外なし。改修前との差分及び既存14件・プロジェクト全体の回帰を実測で確認する。 | 16件・全573件合格、38/38行・2/2分岐確認済み |

指摘事項への対応及びテスト設計レビューの了承後にテストコード実装へ移行し、対応確認後に仕様書を確定する。変更が発生した場合は改訂履歴に記録し、必要なレビューを実施する。

実際のテスト結果（実施日、実行コミット、実際の結果、合否、エビデンス、不具合及び再テスト結果）は単体テスト結果報告書に、実測カバレッジ及び測定範囲の変更はカバレッジ報告書に記録する。

モジュール単位の完了判定は方針書 9.1、工程全体の完了判定は 9.2 に従う。既存の SessionOption、JwtProvider の代替検証事項は本モジュールとは別管理を継続する。

### 7.2 確定結果（Ver.1.0 の履歴）

| 項目 | 内容 |
|---|---|
| 確定日 | 2026/12/31 |
| UT 実施結果 | 14/14 合格（正常系10件、異常系4件、失敗0件・未実施0件） |
| 回帰結果 | 全236件合格（失敗0件・スキップ0件） |
| 行カバレッジ | 100%（30/30） |
| 分岐カバレッジ | 100%（2/2） |
| 製品・UT コード不具合及び再テスト | 報告なし |
| エビデンス ID | EV-SV-REPOBASE-001 |
| カバレッジ測定実行 ID | 20261231-182937-3746b52d |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |
| Evidence の Git 登録 | 未確認（提供 ZIP 内容・ローカル配置確認済み） |

テスト設計レビュー了承後に交付した RepositoryBaseTests.cs の14件の ID・メソッド名とテスト結果画面を照合し、全件合格を確認した。一部表示省略のある名称は交付コードで補足する。個別 Assert の実測値、実行済みローカルコードと Git の同一性、正式実行コミットは未確認。確定仕様書及び成果物の Git 登録は後続レビューで確認する。
### 7.3 今回改訂の確定結果（Ver.1.1）

| 項目 | 内容 |
|---|---|
| レビュー状況 | 設計レビュー了承・追加2件の画面及びカバレッジ確認済み |
| 製品コード | TryWriteLog の追加をクラス別 HTML・原始 XML で確認、Git 登録未確認 |
| UT コード | 015・016 の交付コードと実行画面のメソッド名を照合、実行済みローカルコードとの Git 同一性未確認 |
| UT 実施結果 | 16/16 合格（正常系11件、異常系5件、失敗0件・未実施0件） |
| プロジェクト回帰 | 全573件合格（ServerProject 512件、ShareProject 61件、失敗・スキップ0） |
| 行カバレッジ | 100%（38/38） |
| 分岐カバレッジ | 100%（2/2） |
| 製品・UT コード不具合及び再テスト | 今回の実行における報告なし（TR-01 共通改修とは区別） |
| エビデンス ID | EV-SV-REPOBASE-002 |
| カバレッジ測定実行 ID | 20270102-202021-dc6c9490 |
| エビデンス保存先 | docs/testing/evidence/ServerProject/Common/Infrastructure/Repositories/20270102-202021-dc6c9490.zip |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |
| Git 登録 | 今回改訂分は未確認（提供 ZIP 内容・ローカル配置確認済み） |
| 確定日 | 2027/01/02 |

提供画面と交付コード・テストケース ID の対応を確認した。TRX は含まれず、個別 Assert の実測値、テスト実行とカバレッジ測定の同一性及び正式実行コミットは未確定。旧 EV-SV-REPOBASE-001 は保持し、カバレッジ報告書 Ver.0.17 で Git 登録確認済み（cd8df10f）と記録されている。7.2 は当時の確認状態を保持する。TR-01 は RepositoryBase の共通処理のみ実装・検証済み。各業務 Repository の START / END ログ異常時に業務処理継続、戻り値保持及び元例外保持ができることは各クラスの UT に先立ち段階的に改修し、利用側 UT で確認する。

今回のテスト設計及び段階的品質評価に基づく仕様書確定であり、工程全体の正式完了を意味しない。