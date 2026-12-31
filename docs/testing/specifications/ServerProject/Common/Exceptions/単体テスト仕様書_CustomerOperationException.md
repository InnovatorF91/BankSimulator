# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（CustomerOperationException） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | CustomerOperationException |
| バージョン | Ver.1.1 |
| 作成日 | 2026/12/30 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.4 |
| 設計基準コミット | 7172556999d87bae793573108fbfe2319daecbf7 ＋ SVB-02 ローカル改修（ビルド・UT 合格確認済み、Git 登録未確認） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/30 | 初版作成 |
| Ver.1.0 | 2026/12/30 | テスト設計レビュー了承、テストコードとの対応及び実施結果確認により確定 |
| Ver.1.1 | 2026/12/31 | SVB-02 対応の新コンストラクタ、UT-SV-CUSTEX-003、回帰結果及び再測定により改訂・確定 |

## 1. 目的

指定された業務エラーコード及びメッセージを保持し、既存コンストラクタでは内部例外が null、新コンストラクタでは指定された内部例外を同一参照で保持することを確認する。

本書は「単体テスト方針書」に従って作成する。例外の生成は正常系として扱い、業務処理の異常発生条件とは区別する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（必要に応じて完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.Common.CustomerOperationException` | `CustomerOperationException(CustomerErrorCode errorCode, string message)` | CustomerNotFound による例外生成 | UT-SV-CUSTEX-001 |
| 2 | `ServerProject.Common.CustomerOperationException` | `CustomerOperationException(CustomerErrorCode errorCode, string message)` | DuplicateCustomer による例外生成 | UT-SV-CUSTEX-002 |
| 3 | `ServerProject.Common.CustomerOperationException` | `CustomerOperationException(CustomerErrorCode errorCode, string message, Exception innerException)` | エラーコード・メッセージ・内部例外保持 | UT-SV-CUSTEX-003 |

対象ソース：`ServerProject/Common/Exceptions/CustomerOperationException.cs`。

設計基準コミット及び SVB-02 の交付改修コードを仕様根拠とする。既存2引数コンストラクタを維持し、新3引数コンストラクタを追加。Git 登録は次回 Review で確認する。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | .NET 標準 Exception の内部処理 | 本プロジェクト独自の処理ではない。 | 8.3.5 | 公開プロパティによる引渡し結果を本書で確認する。 |
| 2 | 例外の発生条件、捕捉・変換、ログ及びトランザクション制御 | 例外を使用する側の責務である。 | 6.3、8.3.5 | 該当 Controller / Service / Repository 等の異常系 UT にて確認する。 |
| 3 | null メッセージ、空文字、null 内部例外等の個別入力検証 | 独自の入力検証ロジック及び当該入力を保証する明示的な契約がない。 | 7、8.3.5 | 必要な業務上の入力制約は利用側の UT で確認する。 |
| 4 | ErrorCode の自動 Getter | 既存の ExcludeFromCodeCoverage 属性により測定対象外。独自のアクセス処理なし。 | 8.3.1、8.3.5 | コンストラクタの設定結果を ErrorCode で確認する。 |
| 5 | Enum 定義自体及び未定義列挙値 | 列挙型定義は独立 UT 対象外。未定義値に対する独自判定・契約なし。 | 8.3.9 | 定義済みの異なる2値を用いて保持を確認する。 |

本クラスに独自の条件分岐及び入力チェックはないため、独立した異常系・境界値テストは設定しない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。.NET 8.0 / xUnit v3 3.2.2 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Exceptions/CustomerOperationExceptionTests.cs |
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
| UT-SV-CUSTEX-001 | CustomerOperationException | コンストラクタ | 正常系（例外オブジェクト生成） | CustomerNotFound による例外生成 | Constructor_CustomerNotFound_PreservesErrorCodeAndMessage |
| UT-SV-CUSTEX-002 | CustomerOperationException | コンストラクタ | 正常系（例外オブジェクト生成） | DuplicateCustomer による例外生成 | Constructor_DuplicateCustomer_PreservesErrorCodeAndMessage |
| UT-SV-CUSTEX-003 | CustomerOperationException | コンストラクタ（3引数） | 正常系（内部例外保持） | DuplicateCustomer、Message、InnerException 同一参照 | Constructor_InnerExceptionProvided_PreservesErrorCodeMessageAndInnerException |

合計：3件（正常系3件、既存2件＋追加1件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、テストケース ID はプロジェクト内で一意とする。
- SV は ServerProject、CUSTEX は CustomerOperationException を表す。
- テストケース ID と [Fact] のテストメソッドを1対1で対応させる。
- テストケース ID は結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-CUSTEX-001：CustomerNotFound による例外生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CustomerOperationException` |
| テスト対象メソッド | `CustomerOperationException(CustomerErrorCode errorCode, string message)` |
| テスト観点 | 正常系（例外オブジェクト生成） |
| 検証目的・仕様根拠 | 指定されたエラーコードを ErrorCode に保持し、メッセージを基底クラスへ引き渡すというコンストラクタの契約を確認する。 |
| 対応テストコード | `Common/Exceptions/CustomerOperationExceptionTests.cs` / `CustomerOperationExceptionTests` / `Constructor_CustomerNotFound_PreservesErrorCodeAndMessage` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 新規インスタンスを生成する。 |
| 入力値 | `errorCode = CustomerErrorCode.CustomerNotFound`、`message = "Customer not found."` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`var exception = new CustomerOperationException(CustomerErrorCode.CustomerNotFound, "Customer not found.");` を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | エラーコード | `CustomerErrorCode.CustomerNotFound` | `Assert.Equal(CustomerErrorCode.CustomerNotFound, exception.ErrorCode)` |
| 2 | メッセージ | `"Customer not found."` | `Assert.Equal("Customer not found.", exception.Message)` |
| 3 | 内部例外 | null | `Assert.Null(exception.InnerException)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-CUSTEX-002：DuplicateCustomer による例外生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CustomerOperationException` |
| テスト対象メソッド | `CustomerOperationException(CustomerErrorCode errorCode, string message)` |
| テスト観点 | 正常系（例外オブジェクト生成） |
| 検証目的・仕様根拠 | 指定されたエラーコードを ErrorCode に保持し、メッセージを基底クラスへ引き渡すというコンストラクタの契約を確認する。 |
| 対応テストコード | `Common/Exceptions/CustomerOperationExceptionTests.cs` / `CustomerOperationExceptionTests` / `Constructor_DuplicateCustomer_PreservesErrorCodeAndMessage` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 新規インスタンスを生成する。 |
| 入力値 | `errorCode = CustomerErrorCode.DuplicateCustomer`、`message = "Duplicate customer."` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`var exception = new CustomerOperationException(CustomerErrorCode.DuplicateCustomer, "Duplicate customer.");` を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | エラーコード | `CustomerErrorCode.DuplicateCustomer` | `Assert.Equal(CustomerErrorCode.DuplicateCustomer, exception.ErrorCode)` |
| 2 | メッセージ | `"Duplicate customer."` | `Assert.Equal("Duplicate customer.", exception.Message)` |
| 3 | 内部例外 | null | `Assert.Null(exception.InnerException)` |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-CUSTEX-003：内部例外を指定した例外生成

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.CustomerOperationException` |
| テスト対象メソッド | `CustomerOperationException(CustomerErrorCode errorCode, string message, Exception innerException)` |
| テスト観点 | 正常系（内部例外保持） |
| 検証目的・仕様根拠 | SVB-02：指定エラーコード・メッセージを維持し、内部例外を同一インスタンスとして保有する。 |
| 対応テストコード | `Common/Exceptions/CustomerOperationExceptionTests.cs` / `CustomerOperationExceptionTests` / `Constructor_InnerExceptionProvided_PreservesErrorCodeMessageAndInnerException` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 新規インスタンスを生成する。 |
| 入力値 | `errorCode = CustomerErrorCode.DuplicateCustomer`、`message = "Duplicate customer."`、`innerException = new InvalidOperationException("Original database failure.")` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`var exception = new CustomerOperationException(errorCode, message, innerException);` を実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | エラーコード | `CustomerErrorCode.DuplicateCustomer` | `Assert.Equal(errorCode, exception.ErrorCode)` |
| 2 | メッセージ | `"Duplicate customer."` | `Assert.Equal(message, exception.Message)` |
| 3 | 内部例外 | 入力と同一参照 | `Assert.Same(innerException, exception.InnerException)` |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（ソース上の独自条件分岐なし。実測で確認する。） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 既存の ErrorCode アクセサ除外を維持し、コンストラクタ内の代入処理を測定する。 |

測定対象行数、分岐数及び達成判定は実測によって確認する。目標未達箇所、個別除外の理由及び代替検証方法はカバレッジ報告書に記録する。カバレッジ値のみを目的とした製品コード変更や合理的理由のない除外は行わない。

2026/12/31 再測定：8/8行（100%）、0/0分岐（N/A）。既存 ErrorCode Getter 除外を維持し、新規除外なし。Evidence：EV-SV-SERVICEBASE-001（20261231-201225-a14a8c9c）。

## 7. 仕様書レビュー及び確定条件

- [x] 対象クラス及びメソッドの範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 必要な正常系・異常系・境界値及び分岐等が検討されている。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複していない。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 設計基準コミット及び仕様根拠が明確である。
- [x] 単体テスト方針書との整合性が確認されている。

2026/12/30 にテスト設計レビューを了承し、テストケース ID、対応テストコード及びテスト実施結果との対応を確認した。本クラスの 2件は全件合格し、Exceptions 全14件及び全121件の回帰テストは合格（失敗0件、スキップ0件）。統合 HTML にて本クラスの行カバレッジ 4/4（100%）、分岐 0/0（N/A）を確認した。エビデンス ID：EV-SV-EXC-001、測定実行 ID：20261230-201718-1f6bd963。テスト結果画像とカバレッジ測定が同一の実行であることは未確定であり、UT工程完了時に正式実行コミットを一括確認予定。

2026/12/31 SVB-02 に伴う追加ケース003及び既存001・002が全3件合格。Exceptions 全15件、全348件回帰合格（失敗・スキップ0）。行8/8（100%）、分岐0/0（N/A）。Evidence：EV-SV-SERVICEBASE-001（20261231-201225-a14a8c9c）、提供 ZIP・ローカル配置確認済み、Git 登録待ち。既存仕様・追加テストの期待値と合格結果を確認し Ver.1.1 として確定する。正式実行 SHA と測定・テスト同一実行性は未確認。

レビュー項目は未確認の場合は [ ]、確認済みの場合は [x] として管理する。仕様書確定後の変更は改訂履歴に反映し、必要なレビュー及び再テストを行う。

正式な単体テストの実行は方針書 6.5 に従う。実際のテスト結果、合否、エビデンス、不具合及び再テスト結果は単体テスト結果報告書に、実測カバレッジはカバレッジ報告書に記録する。モジュール単位の完了判定は方針書 9.1、工程全体の完了判定は 9.2 に従う。