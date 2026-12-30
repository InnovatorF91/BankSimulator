# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（LoggerExtensions） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | LoggerExtensions |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/30 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.4 |
| 設計基準コミット | c5c5a3a0f6024db1cedfaf1fa867c0a54a9462bb |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/30 | 初版作成 |
| Ver.1.0 | 2026/12/30 | テスト設計レビュー了承、テストコードとの対応及び実施結果確認により確定 |

## 1. 目的

LoggerExtensions が共通ログ出力の契約に従い、開始ログ及び終了ログを適切な LogLevel、操作名、処理結果、所要時間及びエラーコードで ILogger に引き渡すことを確認する。構造化ログのメッセージテンプレートと各名前付き引数を対象とする。

本書は「単体テスト方針書」に従って作成する。LogOutcome の値 Completed / Rejected / Failed は処理結果を表すものであり、ログ出力メソッド自体の正常終了を検証する各ケースは正常系とする。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（必要に応じて完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ServerProject.Common.LoggerExtensions` | `void LogStart(this ILogger logger, LogLevel level = LogLevel.Information, [CallerMemberName] string operation = "")` | 開始ログのテンプレート、レベル、既定・明示操作名及び呼出し回数 | UT-SV-LOGGER-001～002 |
| 2 | `ServerProject.Common.LoggerExtensions` | `void LogEnd(this ILogger logger, LogOutcome outcome, long elapsedMilliseconds, int? errorCode = null, LogLevel level = LogLevel.Information, [CallerMemberName] string operation = "")` | 終了ログのテンプレート、3種類の処理結果、所要時間、エラーコード、レベル、既定・明示操作名及び呼出し回数 | UT-SV-LOGGER-003～005 |

対象ソース：`ServerProject/Common/Logger/LoggerExtensions.cs`。設計基準コミット上の公開メソッドの引数、既定値及び呼出し先のテンプレートを仕様根拠とする。

LogStart は `START {Operation}`、LogEnd は `END {Operation} {Outcome} ElapsedMilliseconds={ElapsedMilliseconds} ErrorCode={ErrorCode}` を引き渡す。LogOutcome と LogLevel の組合せを自動判定するロジックは存在しない。各ケースの Warning / Error とエラーコードは呼出し側の明示入力として使用するものであり、共通クラスが当該値を選択する業務規則を定義しない。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | `LogOutcome` の Enum 定義 | 独自の実行処理を持たない宣言のみ。 | 8.3.9 | 終了ログ3ケースで定義済みの3値の受渡しを確認する。 |
| 2 | .NET 標準 ILogger 拡張メソッド及びログ整形の内部処理 | 本プロジェクト独自の処理ではない。 | 8.3.9 | ILogger.Log<TState> へ渡されたテンプレート、構造化データ及びレベルを検証する。 |
| 3 | 実際の出力先・ログプロバイダー・フィルタ設定・タイムスタンプ | アプリケーション構成及び外部環境に依存する。 | 6.3、8.3.7、8.3.9 | 結合テスト等で実際の出力及び構成を確認する。 |
| 4 | 利用側の業務処理とログ出力条件 | 開始・終了の実行順、例外時の Outcome、レベル、エラーコード、所要時間の算出は利用側の責務。 | 6.3、7 | Controller / Service / Repository / Worker 等の UT で必要なログ出力を検証する。 |
| 5 | null logger、未定義 Enum、負の所要時間等の個別入力検証 | 独自の入力検証・分岐がなく、これらの値を保証する明示的な契約がない。 | 7、8.3.9 | 必要な入力制約は利用側の UT 等で確認する。新たな契約は定義しない。 |

独自の条件分岐、状態遷移及び例外変換は存在しない。所要時間0msは正当な入力として扱い、具体的な日時や計測時間を使用しない。標準ライブラリの内部テストは実施しない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠。.NET 8.0 / xUnit v3 3.2.2 / Moq 4.21.0 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Logger/LoggerExtensionsTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.Common.Logger |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及び既存の個別除外設定 |
| 共通テストデータ | 各ケースで独立した Logger モックと固定入力値を使用する。 |
| 共通依存先・分離方法 | `var logger = new Mock<ILogger>(MockBehavior.Loose);`。外部ログ出力先は使用しない。 |
| その他の実行条件 | 実行順序、実行時刻、カルチャ、実際の I/O に依存しない。 |

各ケースは独立した [Fact] として AAA パターンで実装する。

### 3.1 共通のモック及び確認方法

- LoggerExtensions を実際に呼び出す。静的な拡張メソッド自体を Moq でモック又は Verify しない。
- モックの呼出し履歴から ILogger.Log<TState> の呼出しを条件指定付き Assert.Single で抽出し、1回であることを確認する。
- Log<TState> の引数は LogLevel、EventId、state、Exception、formatter の順で確認できる。今回の合否条件は LogLevel、既定 EventId（Id = 0）、state、Exception（null）、Log 呼出し回数とする。formatter の内部処理は検証しない。
- state を IReadOnlyList<KeyValuePair<string, object?>> として取得し、名前付き値をキーで検証する。具体的な内部状態型、キーの並び順及び整形後文字列のカルチャ依存表現は合否条件にしない。
- {OriginalFormat} の値でテンプレートを確認する。Operation は string、Outcome は LogOutcome、ElapsedMilliseconds は long、ErrorCode は null 又はボックス化された int として、入力値と一致することを確認する。ErrorCode が null の場合もキーの存在を確認する。
- CallerMemberName を検証するケースでは、テストメソッドの本体から拡張メソッドを直接呼び出し、期待値は nameof(当該テストメソッド) とする。ヘルパー経由で呼び出さない。

正式な単体テストの実行及び実行バージョン管理は方針書 6.5 に従う。UT工程完了時に正式実行コミットを一括確認予定。設計基準コミットを正式実行コミットとして代用しない。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-LOGGER-001 | LoggerExtensions | LogStart | 正常系（既定引数・依存先呼び出し） | 開始ログ・既定引数及び呼出し元メソッド名 | LogStart_DefaultArguments_LogsInformationWithCallerName |
| UT-SV-LOGGER-002 | LoggerExtensions | LogStart | 正常系（明示引数・依存先呼び出し） | 開始ログ・明示した引数 | LogStart_ExplicitArguments_LogsSpecifiedLevelAndOperation |
| UT-SV-LOGGER-003 | LoggerExtensions | LogEnd | 正常系（既定引数・0ミリ秒・依存先呼び出し） | 終了ログ・Completed及び既定引数 | LogEnd_CompletedWithDefaultArguments_LogsInformationAndCallerName |
| UT-SV-LOGGER-004 | LoggerExtensions | LogEnd | 正常系（業務拒否を表すログ・依存先呼び出し） | 終了ログ・Rejected及び明示した引数 | LogEnd_RejectedWithExplicitArguments_LogsStructuredState |
| UT-SV-LOGGER-005 | LoggerExtensions | LogEnd | 正常系（処理失敗を表すログ・依存先呼び出し） | 終了ログ・Failed及び明示した引数 | LogEnd_FailedWithExplicitArguments_LogsStructuredState |

合計：5件（正常系5件）。

### 4.1 テストケースの管理方法

- 方針書 10.4 に従い、テストケース ID はプロジェクト内で一意とする。
- SV は ServerProject、LOGGER は LoggerExtensions を表す。連番は3桁とする。
- テストケース ID と [Fact] のテストメソッドを1対1で対応させる。
- 同一 ID をテストコード、結果報告書、不具合管理及び再テスト管理に共通して使用する。

## 5. テストケース詳細

### 5.1 UT-SV-LOGGER-001：開始ログ・既定引数及び呼出し元メソッド名

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.LoggerExtensions` |
| テスト対象メソッド | `LogStart(ILogger, LogLevel, string)` |
| テスト観点 | 正常系（既定引数・依存先呼び出し） |
| 検証目的・仕様根拠 | level と operation を省略した場合に、既定の Information と CallerMemberName による呼出し元メソッド名が渡されることを確認する。 |
| 対応テストコード | `Common/Logger/LoggerExtensionsTests.cs` / `LoggerExtensionsTests` / `LogStart_DefaultArguments_LogsInformationWithCallerName` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var logger = new Mock<ILogger>(MockBehavior.Loose);` |
| 入力値 | `level / operation：省略` |
| その他 | 他のログ呼出しは行わない。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ILogger | Log<TState>（全引数） | Loose モック、追加 Setup 不要。呼出し履歴を記録し、実際のログ出力先には接続しない。 |

#### Act：実行内容

`logger.Object.LogStart();` をテストメソッド本体から1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | Log 呼出し回数 | 1回 | ILogger.Log<TState> 呼出しを条件指定付き Assert.Single で確認 |
| 2 | ログレベル | `LogLevel.Information` | Log の第1引数を Assert.Equal |
| 3 | EventId | Id = 0 | 第2引数の EventId.Id を Assert.Equal |
| 4 | 例外引数 | null | 第4引数を Assert.Null |
| 5 | 構造化ログ状態 | キー・値を取得可能 | 第3引数を IReadOnlyList<KeyValuePair<string, object?>> に変換できること |
| 6 | メッセージテンプレート | `START {Operation}` | `{OriginalFormat}` のキー存在及び文字列の一致 |
| 7 | Operation | `nameof(LogStart_DefaultArguments_LogsInformationWithCallerName)` | Operation のキー存在、string 型及び値の一致 |
| 8 | 開始ログの項目 | Outcome / ElapsedMilliseconds / ErrorCode は含まれない | 各キーが存在しないことを確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.2 UT-SV-LOGGER-002：開始ログ・明示した引数

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.LoggerExtensions` |
| テスト対象メソッド | `LogStart(ILogger, LogLevel, string)` |
| テスト観点 | 正常系（明示引数・依存先呼び出し） |
| 検証目的・仕様根拠 | level と operation を明示した場合に、その値が変更されずログへ渡されることを確認する。 |
| 対応テストコード | `Common/Logger/LoggerExtensionsTests.cs` / `LoggerExtensionsTests` / `LogStart_ExplicitArguments_LogsSpecifiedLevelAndOperation` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var logger = new Mock<ILogger>(MockBehavior.Loose);` |
| 入力値 | `level = LogLevel.Warning、operation = "Deposit"` |
| その他 | 他のログ呼出しは行わない。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ILogger | Log<TState>（全引数） | Loose モック、追加 Setup 不要。呼出し履歴を記録し、実際のログ出力先には接続しない。 |

#### Act：実行内容

`logger.Object.LogStart(level: LogLevel.Warning, operation: "Deposit");` をテストメソッド本体から1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | Log 呼出し回数 | 1回 | ILogger.Log<TState> 呼出しを条件指定付き Assert.Single で確認 |
| 2 | ログレベル | `LogLevel.Warning` | Log の第1引数を Assert.Equal |
| 3 | EventId | Id = 0 | 第2引数の EventId.Id を Assert.Equal |
| 4 | 例外引数 | null | 第4引数を Assert.Null |
| 5 | 構造化ログ状態 | キー・値を取得可能 | 第3引数を IReadOnlyList<KeyValuePair<string, object?>> に変換できること |
| 6 | メッセージテンプレート | `START {Operation}` | `{OriginalFormat}` のキー存在及び文字列の一致 |
| 7 | Operation | `"Deposit"` | Operation のキー存在、string 型及び値の一致 |
| 8 | 開始ログの項目 | Outcome / ElapsedMilliseconds / ErrorCode は含まれない | 各キーが存在しないことを確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.3 UT-SV-LOGGER-003：終了ログ・Completed及び既定引数

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.LoggerExtensions` |
| テスト対象メソッド | `LogEnd(ILogger, LogOutcome, long, int?, LogLevel, string)` |
| テスト観点 | 正常系（既定引数・0ミリ秒・依存先呼び出し） |
| 検証目的・仕様根拠 | Completed の状態、所要時間0ms、既定の null エラーコード、Information、呼出し元メソッド名が構造化ログへ正しく渡されることを確認する。 |
| 対応テストコード | `Common/Logger/LoggerExtensionsTests.cs` / `LoggerExtensionsTests` / `LogEnd_CompletedWithDefaultArguments_LogsInformationAndCallerName` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var logger = new Mock<ILogger>(MockBehavior.Loose);` |
| 入力値 | `outcome = LogOutcome.Completed、elapsedMilliseconds = 0L、errorCode / level / operation：省略` |
| その他 | 他のログ呼出しは行わない。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ILogger | Log<TState>（全引数） | Loose モック、追加 Setup 不要。呼出し履歴を記録し、実際のログ出力先には接続しない。 |

#### Act：実行内容

`logger.Object.LogEnd(LogOutcome.Completed, 0L);` をテストメソッド本体から1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | Log 呼出し回数 | 1回 | ILogger.Log<TState> 呼出しを条件指定付き Assert.Single で確認 |
| 2 | ログレベル | `LogLevel.Information` | Log の第1引数を Assert.Equal |
| 3 | EventId | Id = 0 | 第2引数の EventId.Id を Assert.Equal |
| 4 | 例外引数 | null | 第4引数を Assert.Null |
| 5 | 構造化ログ状態 | キー・値を取得可能 | 第3引数を IReadOnlyList<KeyValuePair<string, object?>> に変換できること |
| 6 | メッセージテンプレート | `END {Operation} {Outcome} ElapsedMilliseconds={ElapsedMilliseconds} ErrorCode={ErrorCode}` | `{OriginalFormat}` のキー存在及び文字列の一致 |
| 7 | Operation | `nameof(LogEnd_CompletedWithDefaultArguments_LogsInformationAndCallerName)` | Operation のキー存在、string 型及び値の一致 |
| 8 | Outcome | `LogOutcome.Completed` | Outcome のキー存在、LogOutcome 型及び値の一致 |
| 9 | ElapsedMilliseconds | `0L` | ElapsedMilliseconds のキー存在、long 型及び値の一致 |
| 10 | ErrorCode | `null` | ErrorCode キーが存在し、値が null |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.4 UT-SV-LOGGER-004：終了ログ・Rejected及び明示した引数

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.LoggerExtensions` |
| テスト対象メソッド | `LogEnd(ILogger, LogOutcome, long, int?, LogLevel, string)` |
| テスト観点 | 正常系（業務拒否を表すログ・依存先呼び出し） |
| 検証目的・仕様根拠 | Rejected の状態と明示した所要時間、エラーコード、Warning、操作名が変更されずログへ渡されることを確認する。 |
| 対応テストコード | `Common/Logger/LoggerExtensionsTests.cs` / `LoggerExtensionsTests` / `LogEnd_RejectedWithExplicitArguments_LogsStructuredState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var logger = new Mock<ILogger>(MockBehavior.Loose);` |
| 入力値 | `outcome = LogOutcome.Rejected、elapsedMilliseconds = 125L、errorCode = 2002、level = LogLevel.Warning、operation = "Withdraw"` |
| その他 | 他のログ呼出しは行わない。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ILogger | Log<TState>（全引数） | Loose モック、追加 Setup 不要。呼出し履歴を記録し、実際のログ出力先には接続しない。 |

#### Act：実行内容

`logger.Object.LogEnd(LogOutcome.Rejected, 125L, errorCode: 2002, level: LogLevel.Warning, operation: "Withdraw");` をテストメソッド本体から1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | Log 呼出し回数 | 1回 | ILogger.Log<TState> 呼出しを条件指定付き Assert.Single で確認 |
| 2 | ログレベル | `LogLevel.Warning` | Log の第1引数を Assert.Equal |
| 3 | EventId | Id = 0 | 第2引数の EventId.Id を Assert.Equal |
| 4 | 例外引数 | null | 第4引数を Assert.Null |
| 5 | 構造化ログ状態 | キー・値を取得可能 | 第3引数を IReadOnlyList<KeyValuePair<string, object?>> に変換できること |
| 6 | メッセージテンプレート | `END {Operation} {Outcome} ElapsedMilliseconds={ElapsedMilliseconds} ErrorCode={ErrorCode}` | `{OriginalFormat}` のキー存在及び文字列の一致 |
| 7 | Operation | `"Withdraw"` | Operation のキー存在、string 型及び値の一致 |
| 8 | Outcome | `LogOutcome.Rejected` | Outcome のキー存在、LogOutcome 型及び値の一致 |
| 9 | ElapsedMilliseconds | `125L` | ElapsedMilliseconds のキー存在、long 型及び値の一致 |
| 10 | ErrorCode | `2002` | ErrorCode のキー存在、int 型及び値の一致 |

全ての確認項目が期待結果を満たす場合に合格とする。

### 5.5 UT-SV-LOGGER-005：終了ログ・Failed及び明示した引数

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ServerProject.Common.LoggerExtensions` |
| テスト対象メソッド | `LogEnd(ILogger, LogOutcome, long, int?, LogLevel, string)` |
| テスト観点 | 正常系（処理失敗を表すログ・依存先呼び出し） |
| 検証目的・仕様根拠 | Failed の状態と明示した所要時間、エラーコード、Error、操作名が変更されずログへ渡されることを確認する。 |
| 対応テストコード | `Common/Logger/LoggerExtensionsTests.cs` / `LoggerExtensionsTests` / `LogEnd_FailedWithExplicitArguments_LogsStructuredState` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | `var logger = new Mock<ILogger>(MockBehavior.Loose);` |
| 入力値 | `outcome = LogOutcome.Failed、elapsedMilliseconds = 250L、errorCode = 2999、level = LogLevel.Error、operation = "Transfer"` |
| その他 | 他のログ呼出しは行わない。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| ILogger | Log<TState>（全引数） | Loose モック、追加 Setup 不要。呼出し履歴を記録し、実際のログ出力先には接続しない。 |

#### Act：実行内容

`logger.Object.LogEnd(LogOutcome.Failed, 250L, errorCode: 2999, level: LogLevel.Error, operation: "Transfer");` をテストメソッド本体から1回実行する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | Log 呼出し回数 | 1回 | ILogger.Log<TState> 呼出しを条件指定付き Assert.Single で確認 |
| 2 | ログレベル | `LogLevel.Error` | Log の第1引数を Assert.Equal |
| 3 | EventId | Id = 0 | 第2引数の EventId.Id を Assert.Equal |
| 4 | 例外引数 | null | 第4引数を Assert.Null |
| 5 | 構造化ログ状態 | キー・値を取得可能 | 第3引数を IReadOnlyList<KeyValuePair<string, object?>> に変換できること |
| 6 | メッセージテンプレート | `END {Operation} {Outcome} ElapsedMilliseconds={ElapsedMilliseconds} ErrorCode={ErrorCode}` | `{OriginalFormat}` のキー存在及び文字列の一致 |
| 7 | Operation | `"Transfer"` | Operation のキー存在、string 型及び値の一致 |
| 8 | Outcome | `LogOutcome.Failed` | Outcome のキー存在、LogOutcome 型及び値の一致 |
| 9 | ElapsedMilliseconds | `250L` | ElapsedMilliseconds のキー存在、long 型及び値の一致 |
| 10 | ErrorCode | `2999` | ErrorCode のキー存在、int 型及び値の一致 |

全ての確認項目が期待結果を満たす場合に合格とする。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | N/A（独自条件分岐なし。実測で確認する。） |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | LogStart 及び LogEnd の独自処理を測定対象とする。LogOutcome の Enum は宣言のみで独立 UT 対象外（8.3.9）。追加除外及び製品コード変更は行わない。 |

測定対象行数、分岐数及び達成判定は実測で確定する。目標未達箇所、個別除外の理由及び代替検証方法はカバレッジ報告書に記録する。カバレッジ値のみを目的とした製品コード変更又は合理的理由のない除外は行わない。

## 7. 仕様書レビュー及び確定条件

- [x] 対象クラス及びメソッドの範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 必要な正常系・異常系・境界値及び分岐等が検討されている。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID が重複していない。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 設計基準コミット及び仕様根拠が明確である。
- [x] 単体テスト方針書との整合性が確認されている。
- [x] ILogger.Log<TState> の構造化ログ引数及び CallerMemberName の検証方法が適切である。

2026/12/30 にテスト設計レビューを了承し、テストケース ID、対応テストコード及びテスト実施結果との対応を確認した。本クラス5件及び全126件の回帰テストは全件合格（失敗0件、スキップ0件）。原始 XML 及び統合 HTML にて行カバレッジ12/12（100%）、分岐0/0（N/A）を確認した。エビデンス ID：EV-SV-LOG-001、測定実行 ID：20261230-211628-ed5d17d3。テスト結果画像とカバレッジ測定が同一の実行であることは未確定であり、UT工程完了時に正式実行コミットを一括確認予定。

テストコードに対する xUnit Analyzer の警告（Where による事前絞り込み）に対して条件指定付き Assert.Single への変更を案内した。検証条件及びケース数は変更しない。製品コードの不具合には該当しない。

レビュー項目は未確認の場合は [ ]、確認済みの場合は [x] として管理する。仕様書確定後の変更は改訂履歴に反映し、必要なレビュー及び再テストを行う。

正式な単体テストの実行は方針書 6.5 に従う。実際のテスト結果、合否、エビデンス、不具合及び再テスト結果は単体テスト結果報告書に、実測カバレッジはカバレッジ報告書に記録する。モジュール単位の完了判定は方針書 9.1、工程全体の完了判定は 9.2 に従う。