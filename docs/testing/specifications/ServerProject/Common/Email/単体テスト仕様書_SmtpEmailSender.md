# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（SmtpEmailSender） |
| 対象プロジェクト | ServerProject |
| 対象モジュール | SmtpEmailSender |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/31 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.4 |
| 設計基準コミット | a535b6261e20f5d190619fa683230c7cf8257c78 ＋ SE-01～03、SmtpOption のローカル改修（ユーザーによるビルド・UT 合格確認済み、Git 登録未確認） |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/31 | 初版作成。SE-01～03 改修後の契約に基づくテスト設計（41件）。 |
| Ver.1.0 | 2026/12/31 | 仕様書レビュー了承、41件・全389件合格、行89/89・分岐8/8及び Evidence 確認により確定。 |

## 1. 目的

SmtpEmailSender が設定値を用いてパスワードリセット用メールを組み立て、SMTP クライアントの生成・接続・認証・送信・後処理を正しく制御することを確認する。正常完了及び元の例外が後処理・ログ出力の障害によって上書きされないことを検証する。実 SMTP への通信・認証・メール配送は本 UT の責務としない。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス | 対象メソッド・シグネチャ | 確認内容 | テストケース ID（UT-SV-SMTP-） |
|---|---|---|---|---|
| 1 | ServerProject.Common.SmtpEmailSender | `SmtpEmailSender(IOptions<SmtpOption> smtpOption, Func<ISmtpClient> smtpClientFactory, ILogger<SmtpEmailSender> logger)` | 依存先の保持・引数 null 検証、遅延生成 | 001～004、005、032 等 |
| 2 | ServerProject.Common.SmtpEmailSender | `public Task SendResetPasswordEmailAsync(string toEmail, string resetToken, DateTime expiresAt)`（async） | メール内容、SMTP 引数及び呼出し順序、認証条件、暗号化方式、複数回呼出し、例外伝播、非同期完了待ち | 005～041 |
| 3 | ServerProject.Common.SmtpEmailSender | `private Task CleanupClientAsync(ISmtpClient client)`（async） | 接続状態、切断・解放の試行、後処理例外保護 | 005～015、019～041（間接検証） |
| 4 | ServerProject.Common.SmtpEmailSender | `private void LogCleanupFailure(Exception exception, string operation)` | Warning ログ要求、構造化項目、ログ失敗保護 | 029～041（間接検証） |

対象ソース：`ServerProject/Common/Email/SmtpEmailSender.cs`。設計基準コミット上の構成と、2026/12/31 にレビューした SE-01～03 の改修済みソースを根拠とする。SmtpOption.cs、Program.cs は関連コードとして確認済み。ユーザーからビルド成功の報告を受領した。UT コードを実装・実行し41件及び全389件合格を確認した。Git 登録は未確認。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| 1 | IEmailSender、MailKit の ISmtpClient 等のインターフェース宣言 | 独自の処理ロジックなし | 8.3.9 | 当該インターフェースを経由する実装及び利用側契約を UT で確認する。 |
| 2 | SmtpOption の自動実装プロパティ・単純な初期化 | 設定値保持のみ。クラス単位の ExcludeFromCodeCoverage をローカル改修で付与し、重複属性を削除 | 8.3.6 | 実 SmtpOption インスタンスを用いて設定の利用結果を本 UT で確認する。実設定ファイル・環境変数のバインディング、値の妥当性及び秘密情報管理は設定レビュー・結合テストで確認する。 |
| 3 | private フィールド、CleanupClientAsync、LogCleanupFailure の直接呼出し | 非公開実装 | 6.1、8.3.9 | 公開メソッドから間接検証。SmtpEmailSender 自体のカバレッジ除外は行わない。 |
| 4 | MailKit／MimeKit の内部アルゴリズム、アドレス解析の全仕様、SMTP プロトコル | 外部ライブラリの責務 | 3、8.3.9 | 実 MimeMessage によるメール内容と解析失敗の伝播、ISmtpClient モックによる引数・回数・順序を確認。外部ライブラリそのもののテストは行わない。 |
| 5 | 実 SMTP 接続、認証、STARTTLS／SSL ハンドシェイク、証明書、実 SMTP 受理・配送・表示、障害／タイムアウト、物理接続及び実ログ出力 | 実環境及び外部サービス依存 | 3、6.3 | 結合テストで専用メール環境を使用。実設定での接続・暗号化・認証・配送、失敗時の挙動を確認。正式環境は暗号化必須、証明書検証無効化や平文へのフォールバックなし。実際のメール送信は本 UT で行わない。 |
| 6 | Program.cs の DI 登録とライフタイム、実設定バインディング | 起動処理。F の Singleton 登録は委譲の保持であり SMTP クライアントの Singleton 化ではない | 8.3.7 | CV-PENDING-001 と連携し起動処理レビュー・結合テストで Scoped IEmailSender 解決、設定値、F 呼出しごとの新規 SmtpClient 生成を確認。本 UT では F の利用側からのみ検証する。 |
| 7 | AuthService.ResetPassword、PasswordResetWorker の業務動作 | 利用側業務ロジック | 3、6.3 | AuthService の UT で宛先・トークン・期限引渡し、送信例外時のエラー DTO・ログ、成功時の結果を検証。Worker の処理、実キューとメールの流れは当該モジュールの UT／結合テストで確認する。 |
| 8 | 既存の代替検証事項 | 他のモジュールの責務 | 3、6.3 | CV-PENDING-002（実 SessionOption による5時間・30分）、003（JWT 存続期間）、004（DA-01）、005～007（実 DB、DI、制約等）は従来どおり継続。本 UT で完了扱いにしない。 |

SMTP 関係の代替検証事項は CV-PENDING-008（SMTP 実設定・DI・実通信・配送・ログ）、CV-PENDING-009（AuthService／PasswordResetWorker 利用側）（カバレッジ報告書7.2）で管理する。実環境での設定値として認証情報を仕様書・UT コード・Evidence に格納しない。

### 2.3 改修契約及び設計上の留意事項

| 指摘 ID | 改修前の実装 | 改修後の契約（ビルド・UT 合格） |
|---|---|---|
| SE-01 | メソッド内で直接 new SmtpClient()。外部通信の分離不可。 | Func<ISmtpClient> を DI し、メール組立て後に呼出しごとに F を1回実行する。IOptions、F、ILogger の null を生成時に拒否する。 |
| SE-02 | EnableSsl=true は常に StartTls。465 ポートの SSL 方式と不整合。 | true かつ Port=465 は SslOnConnect、true かつその他ポートは StartTls、false は None。自動フォールバックなし。 |
| SE-03 | SendAsync 成功後の DisconnectAsync／Dispose の例外が結果を上書きし得る。 | finally で I を確認し、接続中なら D、状態確認・切断の成否を問わず X を試行する。後処理例外は Warning ログ要求、ログ例外は捕捉し元の結果・例外を保持する。 |

- メール本文の文言、トークンの表示、日時フォーマットを維持する。UTC から現地時刻への変換は行わず、受け取った DateTime を `yyyy-MM-dd HH:mm:ss` で表示する。タイムゾーン表記・入力検証の追加は今回の改修対象外。期限の業務的妥当性は AuthService 側の責務とする。
- SMTP 認証の判定は UserName の `string.IsNullOrWhiteSpace` のみ。認証を行う場合は UserName と Password の値を変換せずに渡す。空 Password のモック成功は実認証成功の保証ではない。
- `EnableSsl=false` の None は現行実装の条件を確認するためのモックケースである。25／465 の None の実通信を推奨しない。実運用で平文接続を許容しないことは別途検証事項とする。
- SendAsync が正常に完了したことを SMTP 送信操作の成功として扱う。実際の受信者への配送、失敗時のサーバー側受理の有無、その再試行は本クラスでは確定しない。自動再試行は行わない。
- F が正常に生成した非 null クライアントを返すことは DI 工場の契約である。F 自身が例外を送出するケースは検証するが、F が null を返すケースや IOptions.Value が null を返す不正な実装に対する新規契約を設けない。
- 実装上、CleanupClientAsync の最初の try は IsConnected の getter を含む。その取得失敗も Disconnect としてログを試行し、Dispose を実施する。
- 後処理ログに例外オブジェクト・メール・トークン・認証情報・例外 Message を渡さない。例外型名と操作名のみを構造化値として渡す。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠 |
| テストプロジェクト | ServerProject.Tests |
| テストコード配置先 | Common/Email/SmtpEmailSenderTests.cs |
| テストクラスの名前空間 | ServerProject.Tests.Common.Email |
| 実行方法 | Run-UnitTests.ps1（方針書 6.4） |
| カバレッジ設定 | coverage.runsettings 及び既存除外設定。SmtpOption のクラス単位除外のみ変更済み |
| 使用ツール | xUnit v3、Moq、製品参照の MailKit 4.16.0／MimeKit |
| 外部依存先の分離 | Strict Mock<ISmtpClient>、記録用 Func<ISmtpClient>、記録用 ILogger<SmtpEmailSender>、実 Options.Create と実 MimeMessage。SMTP ソケット・ネットワーク・実メールアカウントを使用しない。 |

### 3.1 共通テストデータ及び初期状態

| 記号 | 定義 |
|---|---|
| O | `Options.Create(new SmtpOption { ... })`。各ケース独立。Host=smtp.example.test、Port=587、UserName=U、Password=P、FromEmail=support@example.test、FromName=Bank サポート、EnableSsl=true。指定がないときはこの設定。 |
| U / P | U=ut-user@example.test、P=UT-fake-password。実アカウントではない。013 の P は前後半角空白を追加した文字列。 |
| T / R / E | T=recipient@example.test、R=UT-reset-Token_A1-9、E=2026-12-31 23:59:58.123（DateTimeKind.Utc）。日時期待値=2026-12-31 23:59:58。 |
| T2 / R2 / E2 | T2=second@example.test、R2=UT-reset-Token_B2-8、E2=2027-01-01 00:01:02.456（UTC）。日時期待値=2027-01-01 00:01:02。 |
| F | クライアント工場。呼出しを記録後に各ケースの M を返す。015 は順に M1 / M2 を返す。 |
| M / M1 / M2 | Strict Mock<ISmtpClient> の Object。ケースごと独立。015 では別インスタンス。 |
| L | 記録用 ILogger<SmtpEmailSender>。LogLevel、Exception、構造化 State、順序を記録。指定時は記録後 ELog を throw。 |
| sut | SmtpEmailSender(O, F, L)。生成時に F を実行しない。 |
| C(mode) | M.ConnectAsync(Host, Port, 指定 SecureSocketOptions, CancellationToken.None)。既定は Task.CompletedTask。 |
| A | M.AuthenticateAsync(UserName, Password, CancellationToken.None)。既定は Task.CompletedTask。 |
| S | M.SendAsync(MimeMessage, CancellationToken.None, null)。MimeMessage を捕捉、既定は Task.FromResult("250 UT accepted")。実 SMTP 応答ではない。 |
| I(true/false/throw) | M.IsConnected getter を1回呼出す。既定 true。接続例外時の状態はケースごとに指定。 |
| D | M.DisconnectAsync(true, CancellationToken.None)。既定は Task.CompletedTask。 |
| X | M.Dispose()。既定は正常終了。 |
| W(operation, exception) | L への Warning ログ試行。operation と exception.GetType().Name を State に格納し、実例外参照は渡さない（3.2参照）。 |
| EFactory / EConnect / EAuth / ESend | 互いに異なる例外インスタンス。例：InvalidOperationException("fixture factory") / IOException("fixture connect") / InvalidOperationException("fixture authenticate") / IOException("fixture send")。実 SMTP 障害を発生させない。 |
| EDisconnect / EDispose / EState / ELog | IOException / ObjectDisposedException / InvalidOperationException / InvalidOperationException の別インスタンス。Message に UT のダミー宛先・トークン・パスワード等を含め、ログに転記されないことも確認する。 |
| K | 取消し済みの CancellationToken。024 の mock Task で使用。 |

005 の期待メール本文（改行コードのみ LF に正規化。インデントは16半角スペース。空行や本文末尾の文字を維持する。製品ソースから実行時に期待値を生成しない）：

```text
You requested to reset your password.

                Reset Token:
                UT-reset-Token_A1-9

                This token will expire at:
                2026-12-31 23:59:58

                If you did not request this, please ignore this email.
```

### 3.2 隔離及び検証方法

- 事前条件の特記がない場合は3.1の値を用い、各依存先は正常設定とする。ケース固有の変更のみ各詳細へ記載。未呼出しとするメソッドは設定せず、実ネットワークは使用しない。
- F、C、A、S、I、D、X、W の矢印は厳密な呼出し順序であり、特記なき各要素は1回。例外送出前に試行を記録する。期待順序にない操作は0回。Verify、VerifyNoOtherCalls、全順序記録で確認する。try/catch で隠れる Strict モックの予期しない例外も呼出し履歴により検出する。製品が捕捉し得る callback 内で Assert を行わず、Act 後に検証する。
- C、A、S、D ではオーバーロードの全引数を明示してモック設定・Verify を行う。特に optional CancellationToken は None、SendAsync の ITransferProgress は null を指定。S の MIME 型・From/To/Subject/TextBody は取得した実オブジェクトで検証する。必要なテストでは同一参照／別参照を確認する。
- W は LogLevel.Warning、Exception 引数 null、State の Operation が Disconnect 又は Dispose、ExceptionType が例外型の Name、{OriginalFormat} が `SMTP client cleanup failed. Operation={Operation}, ExceptionType={ExceptionType}`、描画メッセージはその置換結果と完全一致する。例外 Message、ダミー認証情報、ダミートークン、メールアドレスを含まないことを確認。正常時はログ0件。ログ失敗時は記録／試行回数を検証し、実ログ保存を意味しない。
- 例外伝播は Assert.ThrowsAsync 等及び Assert.Same で参照一致を確認する。同期例外も公開 async Task を await して検証する。取消しタスクの場合は派生型差／Task による正規化を許容し、OperationCanceledException 系、K の一致、Task.IsCanceled を確認する。解析の例外型は外部ライブラリの公開契約に従い、Message や ParamName の内部文言は固定しない。
- 005、015 では CultureInfo.CurrentCulture をテストスコープ内で InvariantCulture に設定し、finally で復元。日時を実時刻に依存させない。本文の改行コードのみ正規化し、末尾改行の有無など実際の TextPart 表現の差がある場合は仕様書レビューで明示する。比較のために無条件 Trim しない。メールの Date／MessageId 等のライブラリ自動生成値は固定しない。
- 025～028 の非同期制御では TaskCompletionSource（RunContinuationsAsynchronously）を使用。C/A/D は Task、S は Task<string> に適合させる。呼出し開始通知を待って後続の未呼出しと Task の未完了を確認し、ゲートを正常完了させる。固定 Sleep は使わない。待機には上限を設け、finally でゲートを解放してテストの停止を防ぐ。
- 全ケースは個別 [Fact]、async Task（コンストラクタのみ同期可）、順序非依存とする。既存348件を含む全体回帰を行う。実 SMTP 設定・資格情報・外部テストサーバーは使用しない。後片付けのために M.Dispose を追加で呼ぶことはせず、製品による試行回数を確定させる。
- 正式実行コミットの管理は方針書 6.5 に準拠する。「UT工程完了時に正式実行コミットを一括確認予定」とし、設計基準コミットを代用しない。

参考：MimeKit 公開 API `MailboxAddress.Parse(string)` の null／解析失敗契約（https://mimekit.net/docs/html/M_MimeKit_MailboxAddress_Parse_7.htm）。公開文書の掲載バージョンとプロジェクト参照バージョンの差は実行時に確認する。

## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SV-SMTP-001 | SmtpEmailSender | Constructor | 正常系（依存先保持） | インスタンス生成成功。生成時に接続しない。設定・F・L の利用は005及び032等で間接検証。 F 0回、SMTP 操作0回、ログ0件。 | Constructor_ValidDependencies_DoesNotCreateClient |
| UT-SV-SMTP-002 | SmtpEmailSender | Constructor | 異常系（null Option） | ArgumentNullException、ParamName=smtpOption。 F 0回、SMTP 操作0回、ログ0件。 | Constructor_NullOptions_ThrowsArgumentNullException |
| UT-SV-SMTP-003 | SmtpEmailSender | Constructor | 異常系（null Factory） | ArgumentNullException、ParamName=smtpClientFactory。 F 0回、SMTP 操作0回、ログ0件。 | Constructor_NullFactory_ThrowsArgumentNullException |
| UT-SV-SMTP-004 | SmtpEmailSender | Constructor | 異常系（null Logger） | ArgumentNullException、ParamName=logger。 F 0回、SMTP 操作0回、ログ0件。 | Constructor_NullLogger_ThrowsArgumentNullException |
| UT-SV-SMTP-005 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（メール内容・認証・接続） | 正常完了。From は1件（表示名・アドレス一致）、To は1件（T）、Cc/Bcc は空、Subject 完全一致、本文は3.1 の期待本文に一致し HTML 本文なし。Host/Port/認証引数・TLS 種別も一致。 F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | SendResetPasswordEmailAsync_ValidOptions_SendsExactMessage |
| UT-SV-SMTP-006 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（465 / SSL） | Task 正常完了。送信結果を維持する。 F → C(SslOnConnect) → A → S → I(true) → D → X。ログ0件。 | SendResetPasswordEmailAsync_EncryptedPort465_UsesSslOnConnect |
| UT-SV-SMTP-007 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（その他ポート / TLS） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → A → S → I(true) → D → X。Port=2525、ログ0件。 | SendResetPasswordEmailAsync_EncryptedOtherPort_UsesStartTls |
| UT-SV-SMTP-008 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（非暗号化 / 標準以外） | Task 正常完了。送信結果を維持する。 F → C(None) → A → S → I(true) → D → X。ログ0件。 | SendResetPasswordEmailAsync_UnencryptedPort25_UsesNone |
| UT-SV-SMTP-009 | SmtpEmailSender | SendResetPasswordEmailAsync | 条件組合せ（非暗号化 / 465） | Task 正常完了。送信結果を維持する。 F → C(None) → A → S → I(true) → D → X。ログ0件。実接続の妥当性は保証しない。 | SendResetPasswordEmailAsync_UnencryptedPort465_UsesNone |
| UT-SV-SMTP-010 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（認証省略 / null） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → S → I(true) → D → X。A 0回、ログ0件。 | SendResetPasswordEmailAsync_NullUserName_SkipsAuthentication |
| UT-SV-SMTP-011 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（認証省略 / 空文字） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → S → I(true) → D → X。A 0回、ログ0件。初期値の利用を間接確認。 | SendResetPasswordEmailAsync_DefaultEmptyUserName_SkipsAuthentication |
| UT-SV-SMTP-012 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（認証省略 / 空白） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → S → I(true) → D → X。A 0回、ログ0件。 | SendResetPasswordEmailAsync_WhitespaceUserName_SkipsAuthentication |
| UT-SV-SMTP-013 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（認証引数の保持） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → A → S → I(true) → D → X。認証引数を Trim・変換しない。ログ0件。 | SendResetPasswordEmailAsync_UserNameWithWhitespace_PassesOriginalCredentials |
| UT-SV-SMTP-014 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（空パスワード引渡し） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → A → S → I(true) → D → X。A 1回、パスワード空文字のまま。実認証の成功を意味しない。 | SendResetPasswordEmailAsync_EmptyPasswordWithUserName_StillAuthenticates |
| UT-SV-SMTP-015 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（複数回呼出し） | 両方正常完了。クライアントと MimeMessage は別参照。各メールの宛先・本文は対応する入力のみを含み、前回の宛先・トークンを再利用しない。 F → C(StartTls) → A → S → I(true) → D → X を M1、M2 ごとに各1回、F 合計2回。2回目の F は1回目 X の後。ログ0件。 | SendResetPasswordEmailAsync_MultipleCalls_UseDistinctClientsAndMessages |
| UT-SV-SMTP-016 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（不正な受信者形式） | MimeKit.ParseException が外部へ伝播する。製品側の再分類なし。 F 0回、SMTP 操作0回、ログ0件。 | SendResetPasswordEmailAsync_InvalidRecipient_ThrowsBeforeCreatingClient |
| UT-SV-SMTP-017 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（null 受信者） | ArgumentNullException が外部へ伝播する。ライブラリ内部の ParamName は固定しない。 F 0回、SMTP 操作0回、ログ0件。 | SendResetPasswordEmailAsync_NullRecipient_ThrowsBeforeCreatingClient |
| UT-SV-SMTP-018 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（Factory 生成失敗） | EFactory と同一参照。SMTP 生成に失敗した状態で後処理を呼ばない。 F のみ1回。SMTP 操作0回、ログ0件。 | SendResetPasswordEmailAsync_FactoryThrows_PropagatesOriginal |
| UT-SV-SMTP-019 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（接続失敗 / 未接続） | EConnect と同一参照。認証・送信を行わず、Dispose を試行。 F → C(StartTls) → I(false) → X。A/S/D 0回、ログ0件。 | SendResetPasswordEmailAsync_ConnectFailureWhenDisconnected_DisposesAndRethrows |
| UT-SV-SMTP-020 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（接続同期失敗 / 接続状態あり） | EConnect と同一参照。接続状態に応じて切断・解放を試行。 F → C(StartTls) → I(true) → D → X。A/S 0回、ログ0件。 | SendResetPasswordEmailAsync_ConnectThrowsWhenConnected_DisconnectsAndRethrows |
| UT-SV-SMTP-021 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（認証失敗） | EAuth と同一参照、SendAsync は呼ばない。 F → C(StartTls) → A → I(true) → D → X。S 0回、ログ0件。 | SendResetPasswordEmailAsync_AuthenticationFails_PropagatesOriginal |
| UT-SV-SMTP-022 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信失敗 / 接続維持） | ESend と同一参照、接続状態に応じて切断・解放を試行。 F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | SendResetPasswordEmailAsync_SendFailureWhenConnected_PropagatesOriginal |
| UT-SV-SMTP-023 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信失敗 / 接続喪失） | ESend と同一参照、切断不要、Dispose 試行。 F → C(StartTls) → A → S → I(false) → X。D 0回、ログ0件。 | SendResetPasswordEmailAsync_SendFailureWhenDisconnected_SkipsDisconnect |
| UT-SV-SMTP-024 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信取消し） | OperationCanceledException 派生型、CancellationToken=K、sut の Task が取消し状態。通常例外・正常完了に置換されない。 F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | SendResetPasswordEmailAsync_SendCanceled_PropagatesCancellation |
| UT-SV-SMTP-025 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（接続の非同期完了待ち） | 未完了中 sut の Task は未完了、A/S/I/D/X は0回。TCS 完了後は正常完了。 未完了時：F → C(StartTls)。完了後：F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | SendResetPasswordEmailAsync_ConnectPending_AwaitsBeforeAuthentication |
| UT-SV-SMTP-026 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（認証の非同期完了待ち） | 未完了中 sut の Task は未完了、S/I/D/X は0回。TCS 完了後は正常完了。 未完了時：F → C(StartTls) → A。完了後：F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | SendResetPasswordEmailAsync_AuthenticationPending_AwaitsBeforeSend |
| UT-SV-SMTP-027 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（送信の非同期完了待ち） | 未完了中 sut の Task は未完了、I/D/X は0回。TCS 完了後は正常完了。 未完了時：F → C(StartTls) → A → S。完了後：F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | SendResetPasswordEmailAsync_SendPending_AwaitsBeforeCleanup |
| UT-SV-SMTP-028 | SmtpEmailSender | SendResetPasswordEmailAsync | 正常系（切断の非同期完了待ち） | 未完了中 sut の Task は未完了、X は0回。TCS 完了後は正常完了。 未完了時：F → C(StartTls) → A → S → I(true) → D。完了後：F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | SendResetPasswordEmailAsync_DisconnectPending_AwaitsBeforeDispose |
| UT-SV-SMTP-029 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信成功 / 切断失敗） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X。ログ1件。 | SendResetPasswordEmailAsync_SuccessDisconnectFailure_PreservesSuccess |
| UT-SV-SMTP-030 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信成功 / 解放失敗） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → A → S → I(true) → D → X → W(Dispose, EDispose)。ログ1件。 | SendResetPasswordEmailAsync_SuccessDisposeFailure_PreservesSuccess |
| UT-SV-SMTP-031 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信成功 / 両後処理失敗） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X → W(Dispose, EDispose)。ログ2件。 | SendResetPasswordEmailAsync_SuccessBothCleanupFailures_PreservesSuccess |
| UT-SV-SMTP-032 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信成功 / 切断及びログ失敗） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X。ログ試行1件。 | SendResetPasswordEmailAsync_SuccessDisconnectAndLoggerFailure_StillDisposes |
| UT-SV-SMTP-033 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信成功 / 解放及びログ失敗） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → A → S → I(true) → D → X → W(Dispose, EDispose)。ログ試行1件。 | SendResetPasswordEmailAsync_SuccessDisposeAndLoggerFailure_PreservesSuccess |
| UT-SV-SMTP-034 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信成功 / 全後処理失敗） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X → W(Dispose, EDispose)。ログ試行2件。 | SendResetPasswordEmailAsync_SuccessBothCleanupAndLoggerFailures_PreservesSuccess |
| UT-SV-SMTP-035 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（接続失敗 / 解放及びログ失敗） | EConnect と同一参照。後処理・ログ例外で上書きされない。 F → C(StartTls) → I(false) → X → W(Dispose, EDispose)。A/S/D 0回、ログ試行1件。 | SendResetPasswordEmailAsync_ConnectDisposeAndLoggerFailure_PreservesOriginal |
| UT-SV-SMTP-036 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（認証失敗 / 切断及びログ失敗） | EAuth と同一参照。後処理・ログ例外で上書きされない。 F → C(StartTls) → A → I(true) → D → W(Disconnect, EDisconnect) → X。S 0回、ログ試行1件。 | SendResetPasswordEmailAsync_AuthenticationDisconnectAndLoggerFailure_PreservesOriginal |
| UT-SV-SMTP-037 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信失敗 / 切断失敗） | ESend と同一参照、EDisconnect に置換されない。 F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X。ログ1件。 | SendResetPasswordEmailAsync_SendAndDisconnectFailure_PreservesOriginal |
| UT-SV-SMTP-038 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信失敗 / 解放失敗） | ESend と同一参照、EDispose に置換されない。 F → C(StartTls) → A → S → I(true) → D → X → W(Dispose, EDispose)。ログ1件。 | SendResetPasswordEmailAsync_SendAndDisposeFailure_PreservesOriginal |
| UT-SV-SMTP-039 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信失敗 / 全後処理失敗） | ESend と同一参照、全後処理例外及びログ例外に置換されない。 F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X → W(Dispose, EDispose)。ログ試行2件。 | SendResetPasswordEmailAsync_SendBothCleanupAndLoggerFailures_PreservesOriginal |
| UT-SV-SMTP-040 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信成功 / 接続状態取得失敗） | Task 正常完了。送信結果を維持する。 F → C(StartTls) → A → S → I(throw) → W(Disconnect, EState) → X。D 0回、ログ1件。 | SendResetPasswordEmailAsync_SuccessIsConnectedFailure_StillDisposes |
| UT-SV-SMTP-041 | SmtpEmailSender | SendResetPasswordEmailAsync | 異常系（送信失敗 / 接続状態取得・ログ失敗） | ESend と同一参照、EState/ELog に置換されない。 F → C(StartTls) → A → S → I(throw) → W(Disconnect, EState) → X。D 0回、ログ試行1件。 | SendResetPasswordEmailAsync_SendIsConnectedAndLoggerFailure_PreservesOriginal |

### 4.1 テストケースの管理方法

SMTP をモジュール略称とし、方針書 10.4 に従いテストケース ID と個別 [Fact] のメソッド名を1対1で対応させる。全41件の実施・合格を確認した。既存348件を含む全389件合格。

## 5. テストケース詳細

### 5.1 UT-SV-SMTP-001：正常系（依存先保持）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | Constructor |
| テスト観点 | 正常系（依存先保持） |
| 検証目的・仕様根拠 | インスタンス生成成功。生成時に接続しない。設定・F・L の利用は005及び032等で間接検証。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `Constructor_ValidDependencies_DoesNotCreateClient` |
| 設計状態 | SE-01 / SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | O、F、L を指定。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | F、L は呼出し記録のみ。クライアントの生成・接続は設定しない。 |

#### Act：実行内容

指定引数で sut を生成する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | インスタンス生成成功。生成時に接続しない。設定・F・L の利用は005及び032等で間接検証。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F 0回、SMTP 操作0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.2 UT-SV-SMTP-002：異常系（null Option）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（null Option） |
| 検証目的・仕様根拠 | ArgumentNullException、ParamName=smtpOption。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `Constructor_NullOptions_ThrowsArgumentNullException` |
| 設計状態 | SE-01 / SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | smtpOption=null、F、L は有効。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | F、L は呼出し記録のみ。クライアントの生成・接続は設定しない。 |

#### Act：実行内容

指定引数で sut を生成する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ArgumentNullException、ParamName=smtpOption。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F 0回、SMTP 操作0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.3 UT-SV-SMTP-003：異常系（null Factory）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（null Factory） |
| 検証目的・仕様根拠 | ArgumentNullException、ParamName=smtpClientFactory。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `Constructor_NullFactory_ThrowsArgumentNullException` |
| 設計状態 | SE-01 / SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | O、smtpClientFactory=null、L は有効。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | F、L は呼出し記録のみ。クライアントの生成・接続は設定しない。 |

#### Act：実行内容

指定引数で sut を生成する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ArgumentNullException、ParamName=smtpClientFactory。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F 0回、SMTP 操作0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.4 UT-SV-SMTP-004：異常系（null Logger）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | Constructor |
| テスト観点 | 異常系（null Logger） |
| 検証目的・仕様根拠 | ArgumentNullException、ParamName=logger。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `Constructor_NullLogger_ThrowsArgumentNullException` |
| 設計状態 | SE-01 / SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | O、F、logger=null。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | F、L は呼出し記録のみ。クライアントの生成・接続は設定しない。 |

#### Act：実行内容

指定引数で sut を生成する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ArgumentNullException、ParamName=logger。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F 0回、SMTP 操作0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.5 UT-SV-SMTP-005：正常系（メール内容・認証・接続）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（メール内容・認証・接続） |
| 検証目的・仕様根拠 | 正常完了。From は1件（表示名・アドレス一致）、To は1件（T）、Cc/Bcc は空、Subject 完全一致、本文は3.1 の期待本文に一致し HTML 本文なし。Host/Port/認証引数・TLS 種別も一致。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_ValidOptions_SendsExactMessage` |
| 設計状態 | SE-01 / SE-02（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通 O、宛先 T、トークン R、有効期限 E。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | 共通正常設定。SendAsync の MimeMessage を捕捉する。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 正常完了。From は1件（表示名・アドレス一致）、To は1件（T）、Cc/Bcc は空、Subject 完全一致、本文は3.1 の期待本文に一致し HTML 本文なし。Host/Port/認証引数・TLS 種別も一致。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.6 UT-SV-SMTP-006：正常系（465 / SSL）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（465 / SSL） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_EncryptedPort465_UsesSslOnConnect` |
| 設計状態 | SE-02（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | EnableSsl=true、Port=465。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | ConnectAsync の引数を SslOnConnect とする。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(SslOnConnect) → A → S → I(true) → D → X。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.7 UT-SV-SMTP-007：正常系（その他ポート / TLS）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（その他ポート / TLS） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_EncryptedOtherPort_UsesStartTls` |
| 設計状態 | SE-02（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | EnableSsl=true、Port=2525。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | ConnectAsync の引数を StartTls とする。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → X。Port=2525、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.8 UT-SV-SMTP-008：正常系（非暗号化 / 標準以外）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（非暗号化 / 標準以外） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_UnencryptedPort25_UsesNone` |
| 設計状態 | SE-02（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | EnableSsl=false、Port=25。モック環境のみ。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | ConnectAsync の引数を None とする。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(None) → A → S → I(true) → D → X。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.9 UT-SV-SMTP-009：条件組合せ（非暗号化 / 465）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 条件組合せ（非暗号化 / 465） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_UnencryptedPort465_UsesNone` |
| 設計状態 | SE-02（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | EnableSsl=false、Port=465。現行条件の優先順位の検証のみ。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | ConnectAsync の引数を None とする。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(None) → A → S → I(true) → D → X。ログ0件。実接続の妥当性は保証しない。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.10 UT-SV-SMTP-010：正常系（認証省略 / null）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（認証省略 / null） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_NullUserName_SkipsAuthentication` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | UserName=null（テスト上の null!）。Password=P。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | AuthenticateAsync を設定しない。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → S → I(true) → D → X。A 0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.11 UT-SV-SMTP-011：正常系（認証省略 / 空文字）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（認証省略 / 空文字） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_DefaultEmptyUserName_SkipsAuthentication` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 実 SmtpOption の初期 UserName=空文字をそのまま利用。Host/Port/From/EnableSsl を共通値に指定し、Password=P。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | AuthenticateAsync を設定しない。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → S → I(true) → D → X。A 0回、ログ0件。初期値の利用を間接確認。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.12 UT-SV-SMTP-012：正常系（認証省略 / 空白）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（認証省略 / 空白） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_WhitespaceUserName_SkipsAuthentication` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | UserName=半角スペース、タブ、改行のみ。Password=P。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | AuthenticateAsync を設定しない。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → S → I(true) → D → X。A 0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.13 UT-SV-SMTP-013：正常系（認証引数の保持）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（認証引数の保持） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_UserNameWithWhitespace_PassesOriginalCredentials` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | UserName=前後空白付きの ' user@example.test '、Password=P（前後空白付き）。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | AuthenticateAsync に元の2引数をそのまま渡す。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → X。認証引数を Trim・変換しない。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.14 UT-SV-SMTP-014：正常系（空パスワード引渡し）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（空パスワード引渡し） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_EmptyPasswordWithUserName_StillAuthenticates` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | UserName=U、Password=string.Empty。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | AuthenticateAsync(U, 空文字) を正常完了させる。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → X。A 1回、パスワード空文字のまま。実認証の成功を意味しない。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.15 UT-SV-SMTP-015：正常系（複数回呼出し）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（複数回呼出し） |
| 検証目的・仕様根拠 | 両方正常完了。クライアントと MimeMessage は別参照。各メールの宛先・本文は対応する入力のみを含み、前回の宛先・トークンを再利用しない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_MultipleCalls_UseDistinctClientsAndMessages` |
| 設計状態 | SE-01 / SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 同一 sut に T/R/E、続いて T2/R2/E2 を指定して2回 await。F は順に M1、M2 を返す。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | M1/M2 を別々に設定し、それぞれ SendAsync の引数を捕捉。 |

#### Act：実行内容

sut.SendResetPasswordEmailAsync(T, R, E) と sut.SendResetPasswordEmailAsync(T2, R2, E2) を順次 await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 両方正常完了。クライアントと MimeMessage は別参照。各メールの宛先・本文は対応する入力のみを含み、前回の宛先・トークンを再利用しない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → X を M1、M2 ごとに各1回、F 合計2回。2回目の F は1回目 X の後。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.16 UT-SV-SMTP-016：異常系（不正な受信者形式）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（不正な受信者形式） |
| 検証目的・仕様根拠 | MimeKit.ParseException が外部へ伝播する。製品側の再分類なし。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_InvalidRecipient_ThrowsBeforeCreatingClient` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | T を '<' に変更。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | F/SMTP 呼出しなし。MimeKit の解析を実行。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | MimeKit.ParseException が外部へ伝播する。製品側の再分類なし。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F 0回、SMTP 操作0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.17 UT-SV-SMTP-017：異常系（null 受信者）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（null 受信者） |
| 検証目的・仕様根拠 | ArgumentNullException が外部へ伝播する。ライブラリ内部の ParamName は固定しない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_NullRecipient_ThrowsBeforeCreatingClient` |
| 設計状態 | 既存契約維持（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | T=null（テスト上の null!）。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | F/SMTP 呼出しなし。MimeKit の解析を実行。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ArgumentNullException が外部へ伝播する。ライブラリ内部の ParamName は固定しない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F 0回、SMTP 操作0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.18 UT-SV-SMTP-018：異常系（Factory 生成失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（Factory 生成失敗） |
| 検証目的・仕様根拠 | EFactory と同一参照。SMTP 生成に失敗した状態で後処理を呼ばない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_FactoryThrows_PropagatesOriginal` |
| 設計状態 | SE-01（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通値。F が生成前に EFactory を同期送出。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | F の試行を記録後 EFactory を throw。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EFactory と同一参照。SMTP 生成に失敗した状態で後処理を呼ばない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F のみ1回。SMTP 操作0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.19 UT-SV-SMTP-019：異常系（接続失敗 / 未接続）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（接続失敗 / 未接続） |
| 検証目的・仕様根拠 | EConnect と同一参照。認証・送信を行わず、Dispose を試行。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_ConnectFailureWhenDisconnected_DisposesAndRethrows` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 接続時に EConnect。I=false。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | ConnectAsync は faulted Task、I=false。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EConnect と同一参照。認証・送信を行わず、Dispose を試行。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → I(false) → X。A/S/D 0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.20 UT-SV-SMTP-020：異常系（接続同期失敗 / 接続状態あり）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（接続同期失敗 / 接続状態あり） |
| 検証目的・仕様根拠 | EConnect と同一参照。接続状態に応じて切断・解放を試行。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_ConnectThrowsWhenConnected_DisconnectsAndRethrows` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 接続処理が同期送出、I=true（部分的な接続状態を模擬）。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | ConnectAsync は EConnect を同期 throw、I=true。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EConnect と同一参照。接続状態に応じて切断・解放を試行。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → I(true) → D → X。A/S 0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.21 UT-SV-SMTP-021：異常系（認証失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（認証失敗） |
| 検証目的・仕様根拠 | EAuth と同一参照、SendAsync は呼ばない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_AuthenticationFails_PropagatesOriginal` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | A が EAuth。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | AuthenticateAsync は faulted Task。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EAuth と同一参照、SendAsync は呼ばない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → I(true) → D → X。S 0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.22 UT-SV-SMTP-022：異常系（送信失敗 / 接続維持）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信失敗 / 接続維持） |
| 検証目的・仕様根拠 | ESend と同一参照、接続状態に応じて切断・解放を試行。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SendFailureWhenConnected_PropagatesOriginal` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | S が ESend、I=true。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | SendAsync は faulted Task。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ESend と同一参照、接続状態に応じて切断・解放を試行。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.23 UT-SV-SMTP-023：異常系（送信失敗 / 接続喪失）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信失敗 / 接続喪失） |
| 検証目的・仕様根拠 | ESend と同一参照、切断不要、Dispose 試行。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SendFailureWhenDisconnected_SkipsDisconnect` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | S が ESend、I=false。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | SendAsync は faulted Task、I=false。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ESend と同一参照、切断不要、Dispose 試行。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(false) → X。D 0回、ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.24 UT-SV-SMTP-024：異常系（送信取消し）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信取消し） |
| 検証目的・仕様根拠 | OperationCanceledException 派生型、CancellationToken=K、sut の Task が取消し状態。通常例外・正常完了に置換されない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SendCanceled_PropagatesCancellation` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | S は取消し済み Token K の Task。I=true。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | SendAsync は Task.FromCanceled<string>(K)。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | OperationCanceledException 派生型、CancellationToken=K、sut の Task が取消し状態。通常例外・正常完了に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.25 UT-SV-SMTP-025：正常系（接続の非同期完了待ち）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（接続の非同期完了待ち） |
| 検証目的・仕様根拠 | 未完了中 sut の Task は未完了、A/S/I/D/X は0回。TCS 完了後は正常完了。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_ConnectPending_AwaitsBeforeAuthentication` |
| 設計状態 | SE-01 / SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通値。C を未完了 TCS で制御する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | C の呼出しを別通知で確認後、意図的に完了させず、後続未開始を確認して TCS を正常完了する。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。 3.2 の非同期ゲートの手順で、完了前及び完了後を個別確認する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 未完了中 sut の Task は未完了、A/S/I/D/X は0回。TCS 完了後は正常完了。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | 未完了時：F → C(StartTls)。完了後：F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.26 UT-SV-SMTP-026：正常系（認証の非同期完了待ち）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（認証の非同期完了待ち） |
| 検証目的・仕様根拠 | 未完了中 sut の Task は未完了、S/I/D/X は0回。TCS 完了後は正常完了。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_AuthenticationPending_AwaitsBeforeSend` |
| 設計状態 | SE-01 / SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通値。A を未完了 TCS で制御する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | A の呼出しを別通知で確認後、意図的に完了させず、後続未開始を確認して TCS を正常完了する。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。 3.2 の非同期ゲートの手順で、完了前及び完了後を個別確認する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 未完了中 sut の Task は未完了、S/I/D/X は0回。TCS 完了後は正常完了。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | 未完了時：F → C(StartTls) → A。完了後：F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.27 UT-SV-SMTP-027：正常系（送信の非同期完了待ち）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（送信の非同期完了待ち） |
| 検証目的・仕様根拠 | 未完了中 sut の Task は未完了、I/D/X は0回。TCS 完了後は正常完了。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SendPending_AwaitsBeforeCleanup` |
| 設計状態 | SE-01 / SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通値。S を未完了 TCS で制御する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | S の呼出しを別通知で確認後、意図的に完了させず、後続未開始を確認して TCS を正常完了する。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。 3.2 の非同期ゲートの手順で、完了前及び完了後を個別確認する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 未完了中 sut の Task は未完了、I/D/X は0回。TCS 完了後は正常完了。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | 未完了時：F → C(StartTls) → A → S。完了後：F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.28 UT-SV-SMTP-028：正常系（切断の非同期完了待ち）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 正常系（切断の非同期完了待ち） |
| 検証目的・仕様根拠 | 未完了中 sut の Task は未完了、X は0回。TCS 完了後は正常完了。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_DisconnectPending_AwaitsBeforeDispose` |
| 設計状態 | SE-01 / SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | 共通値。D を未完了 TCS で制御する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | D の呼出しを別通知で確認後、意図的に完了させず、後続未開始を確認して TCS を正常完了する。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。 3.2 の非同期ゲートの手順で、完了前及び完了後を個別確認する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | 未完了中 sut の Task は未完了、X は0回。TCS 完了後は正常完了。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | 未完了時：F → C(StartTls) → A → S → I(true) → D。完了後：F → C(StartTls) → A → S → I(true) → D → X。ログ0件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.29 UT-SV-SMTP-029：異常系（送信成功 / 切断失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信成功 / 切断失敗） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SuccessDisconnectFailure_PreservesSuccess` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | D が EDisconnect。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | DisconnectAsync は faulted Task、X 正常、L 正常。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X。ログ1件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.30 UT-SV-SMTP-030：異常系（送信成功 / 解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信成功 / 解放失敗） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SuccessDisposeFailure_PreservesSuccess` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | X が EDispose。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | Dispose は EDispose を throw、L 正常。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → X → W(Dispose, EDispose)。ログ1件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.31 UT-SV-SMTP-031：異常系（送信成功 / 両後処理失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信成功 / 両後処理失敗） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SuccessBothCleanupFailures_PreservesSuccess` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | D が EDisconnect、X が EDispose。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | D は faulted Task、X は throw、L 正常。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X → W(Dispose, EDispose)。ログ2件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.32 UT-SV-SMTP-032：異常系（送信成功 / 切断及びログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信成功 / 切断及びログ失敗） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SuccessDisconnectAndLoggerFailure_StillDisposes` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | D が EDisconnect、W が ELog。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | D は faulted Task、L は記録後 ELog を throw、X 正常。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X。ログ試行1件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.33 UT-SV-SMTP-033：異常系（送信成功 / 解放及びログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信成功 / 解放及びログ失敗） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SuccessDisposeAndLoggerFailure_PreservesSuccess` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | X が EDispose、W が ELog。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | X は throw、L は記録後 ELog を throw。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → X → W(Dispose, EDispose)。ログ試行1件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.34 UT-SV-SMTP-034：異常系（送信成功 / 全後処理失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信成功 / 全後処理失敗） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SuccessBothCleanupAndLoggerFailures_PreservesSuccess` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | D が EDisconnect、X が EDispose、両 W が ELog。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | D は faulted Task、X は throw、L は毎回記録後 throw。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X → W(Dispose, EDispose)。ログ試行2件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.35 UT-SV-SMTP-035：異常系（接続失敗 / 解放及びログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（接続失敗 / 解放及びログ失敗） |
| 検証目的・仕様根拠 | EConnect と同一参照。後処理・ログ例外で上書きされない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_ConnectDisposeAndLoggerFailure_PreservesOriginal` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | C が EConnect、I=false、X が EDispose、W が ELog。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | C は faulted Task、X は throw、L は記録後 throw。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EConnect と同一参照。後処理・ログ例外で上書きされない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → I(false) → X → W(Dispose, EDispose)。A/S/D 0回、ログ試行1件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.36 UT-SV-SMTP-036：異常系（認証失敗 / 切断及びログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（認証失敗 / 切断及びログ失敗） |
| 検証目的・仕様根拠 | EAuth と同一参照。後処理・ログ例外で上書きされない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_AuthenticationDisconnectAndLoggerFailure_PreservesOriginal` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | A が EAuth、D が EDisconnect、W が ELog。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | A/D は faulted Task、L は記録後 throw、X 正常。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | EAuth と同一参照。後処理・ログ例外で上書きされない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → I(true) → D → W(Disconnect, EDisconnect) → X。S 0回、ログ試行1件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.37 UT-SV-SMTP-037：異常系（送信失敗 / 切断失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信失敗 / 切断失敗） |
| 検証目的・仕様根拠 | ESend と同一参照、EDisconnect に置換されない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SendAndDisconnectFailure_PreservesOriginal` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | S が ESend、D が EDisconnect。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | S/D は faulted Task、L/X 正常。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ESend と同一参照、EDisconnect に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X。ログ1件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.38 UT-SV-SMTP-038：異常系（送信失敗 / 解放失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信失敗 / 解放失敗） |
| 検証目的・仕様根拠 | ESend と同一参照、EDispose に置換されない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SendAndDisposeFailure_PreservesOriginal` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | S が ESend、X が EDispose。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | S は faulted Task、X は throw、L 正常。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ESend と同一参照、EDispose に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → X → W(Dispose, EDispose)。ログ1件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.39 UT-SV-SMTP-039：異常系（送信失敗 / 全後処理失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信失敗 / 全後処理失敗） |
| 検証目的・仕様根拠 | ESend と同一参照、全後処理例外及びログ例外に置換されない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SendBothCleanupAndLoggerFailures_PreservesOriginal` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | S が ESend、D が EDisconnect、X が EDispose、両 W が ELog。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | S/D は faulted Task、X は throw、L は毎回記録後 throw。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ESend と同一参照、全後処理例外及びログ例外に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(true) → D → W(Disconnect, EDisconnect) → X → W(Dispose, EDispose)。ログ試行2件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.40 UT-SV-SMTP-040：異常系（送信成功 / 接続状態取得失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信成功 / 接続状態取得失敗） |
| 検証目的・仕様根拠 | Task 正常完了。送信結果を維持する。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SuccessIsConnectedFailure_StillDisposes` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | I が EState。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | IsConnected getter は EState を throw、L/X 正常。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | Task 正常完了。送信結果を維持する。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(throw) → W(Disconnect, EState) → X。D 0回、ログ1件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

### 5.41 UT-SV-SMTP-041：異常系（送信失敗 / 接続状態取得・ログ失敗）

| 項目 | 内容 |
|---|---|
| テスト対象クラス | ServerProject.Common.SmtpEmailSender |
| テスト対象メソッド | SendResetPasswordEmailAsync |
| テスト観点 | 異常系（送信失敗 / 接続状態取得・ログ失敗） |
| 検証目的・仕様根拠 | ESend と同一参照、EState/ELog に置換されない。 |
| 対応テストコード | `Common/Email/SmtpEmailSenderTests.cs` / `SmtpEmailSenderTests` / `SendResetPasswordEmailAsync_SendIsConnectedAndLoggerFailure_PreservesOriginal` |
| 設計状態 | SE-03（UT 合格） |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 3.1、3.2 に従う。 |
| 入力値・準備データ | S が ESend、I が EState、W が ELog。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| F / M / L | 3.1 の正常設定、ケース固有の条件、下記期待順序に従う。 | S は faulted Task、getter は throw、L は記録後 throw、X 正常。 |

#### Act：実行内容

ケース指定値で sut.SendResetPasswordEmailAsync(toEmail, resetToken, expiresAt) を呼出し、Task を await する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 処理結果・状態・例外 | ESend と同一参照、EState/ELog に置換されない。 | 3.2 に従い Assert.Equal、Assert.Same、Assert.IsType、Assert.ThrowsAsync 等で該当項目を確認する。 |
| 2 | 依存先・副作用等 | F → C(StartTls) → A → S → I(throw) → W(Disconnect, EState) → X。D 0回、ログ試行1件。 | 引数・回数・順序・ログ内容を記録し、Verify / VerifyNoOtherCalls と組み合わせて確認する。 |

全ての確認項目が期待結果を満たす場合に合格とする。3.2 に従って後片付けを行う。

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | private メソッド、finally、例外伝播、ログ失敗を公開経路から間接検証。SmtpEmailSender の新規除外なし。SmtpOption はクラス単位の個別除外を別途記録する。 |

### 6.1 主な処理経路とテストケースの対応

| 条件・処理経路 | 確認ケース（UT-SV-SMTP-） |
|---|---|
| コンストラクタの正常生成／各依存先 null | 001～004 |
| メール From / To / Subject / 本文 / 期限 | 005、015 |
| 暗号化有効とポート 465 / 587 / その他、暗号化無効 | 005～009 |
| UserName：非空白／null／空文字／空白、認証引数保持 | 005、010～014 |
| 送信ごとのクライアント・メール生成 | 001、005、015 |
| メール生成失敗／Factory 失敗 | 016～018 |
| Connect／Authenticate／Send の例外及び取消し、後続呼出し抑止 | 019～024、035～039、041 |
| Connect／Authenticate／Send／Disconnect 非同期完了待ち | 025～028 |
| IsConnected true / false / 取得失敗 | 005、019～023、035、040、041 |
| Disconnect／Dispose 失敗時の正常結果維持 | 029～034、040 |
| 元例外の維持、複合障害時のリソース解放試行 | 035～039、041 |
| Warning ログの正常試行、失敗時の保護 | 029～041（特に032～036、039、041） |

上表は論理経路であり、例外状態と測定器の分岐数を同一視しない。前回からの差分：SmtpEmailSender 35→89行（54増）、4→8分岐（4増）、Program.cs 89→91行（2増）、4→6分岐（2増、DI 登録変更、未実行）、SmtpOption 5→0行（5減、クラス単位除外、0分岐）。ServerProject 測定対象9584→9635行・1391→1397分岐、全体9647→9698行・1418→1424分岐。実行済み ServerProject 572→661行・129→137分岐、全体635→724行・156→164分岐。前回101クラスと今回100クラスの統合 HTML を比較し上記3クラスのみ差分（SmtpOption 非掲載）、既存実施済み24クラスの値は維持。 今回の原始 XML・統合 HTML で SmtpEmailSender 89/89行・8/8分岐、SmtpOption・SessionOption 非掲載を確認した。数値のみを目的とする製品改修・除外は行っていない。

### 6.2 実測結果

| 対象 | 行カバレッジ（実行済み / 対象） | 分岐カバレッジ（実行済み / 対象） |
|---|---|---|
| SmtpEmailSender | 89/89（100%） | 8/8（100%） |
| SmtpOption | 個別除外（XML・HTML 非掲載確認済み） | 個別除外（0分岐） |

## 7. 仕様書レビュー及び確定条件

- [x] 対象範囲、代替検証、独立 UT と実環境の責任範囲が明確。
- [x] SE-01～03 の正常系・異常系・条件組合せ及び処理結果の優先順位を網羅。
- [x] 事前条件、入力値、依存先、回数・順序、期待値が具体的。
- [x] ID とテストコードのメソッド名が重複せず、1対1で対応。
- [x] 改修後ソース及び方針書との整合を確認。
- [x] 設計レビュー了承、UT 実装、全ケース及び既存テストの回帰合格、両カバレッジ、Evidence の確認。

### 7.1 レビュー時の確認事項

| No. | 確認事項 | 現時点の対応方針 | 状態 |
|---|---|---|---|
| 1 | SE-01 | DI 工場による外部通信分離、生成時 null 検証、呼出しごとのクライアント生成、引数検証 | 改修・ビルド・UT 合格確認済み |
| 2 | SE-02 | 暗号化設定とポート条件を検証し、実接続は結合テストへ分離 | 改修・ビルド・UT 合格確認済み |
| 3 | SE-03 | finally での切断・解放試行、ログ障害、元結果／例外の保持 | 改修・ビルド・UT 合格確認済み |
| 4 | SmtpOption | 実インスタンスの利用確認、クラス単位の除外（旧5行）、実設定の別途検証 | ローカル属性改修・測定除外確認済み、Git 登録待ち |
| 5 | 代替検証 | 実 SMTP、設定、DI、利用側 AuthService 等。既定 CV-PENDING-001～007 の該当事項も継続 | 継続管理 |
| 6 | 前回 Evidence | EV-SV-SERVICEBASE-001 の Git 登録及び ZIP 一致を a535b626 で確認済み。次回の報告書に反映 | Ver.0.16 反映済み |
| 7 | 既存 UT ファイル名 | ServiceBaseTests.cs.cs を正式名 ServiceBaseTests.cs に変更し全体回帰する（内容変更不要） | 次回 Git 登録時の修正確認待ち |

設計レビュー了承後に UT コードを実装し、41件及び既存348件を含む全389件合格、行・分岐100%、Evidence の確認により本仕様書を確定する。全389件合格（ShareProject 61件、ServerProject 328件、失敗・スキップ0）。既存348件回帰及び SmtpEmailSender 41件。実施済み25クラス724/724行・164/164分岐（分岐対象なしは N/A）。ServerProject/Common の独立 UT 対象23クラス328件、661/661行・137/137分岐は段階完了。SessionOption、SmtpOption は対象外であり代替検証を残す。Common 全体の評価は独立 UT 範囲の完了であり、全プロジェクト UT 工程完了又は全代替検証完了ではない。 CV-PENDING-008（SMTP 実設定・DI・実通信・配送・ログ）、CV-PENDING-009（AuthService／PasswordResetWorker 利用側） は継続管理する。正式実行コミット及び Git 登録は別途確認する。

### 7.2 確定結果

| 項目 | 内容 |
|---|---|
| 確定日 | 2026/12/31 |
| UT 実施結果 | 41/41 合格、失敗・未実施0件 |
| 回帰結果 | 全389/389 合格、失敗・スキップ0件 |
| 行・分岐カバレッジ | 89/89行（100%）、8/8分岐（100%） |
| 不具合及び再テスト | SE-01～03 設計指摘対応後合格。UT 実行失敗・再テストの報告なし |
| エビデンス ID / 実行 ID | EV-SV-SMTP-001 / 20261231-211309-882f7d61 |
| 正式実行コミット | UT工程完了時に正式実行コミットを一括確認予定 |
| Evidence の Git 登録 | ローカル配置・提供 ZIP 内容確認済み、Git 登録待ち |

| 項目 | 内容 |
|---|---|
| エビデンス ID | EV-SV-SMTP-001 |
| 対象モジュール | Common/Email（SmtpEmailSender、SmtpOption 除外）/ 既存24クラス（回帰・再測定）/ Session（除外確認） |
| カバレッジ測定実施日 | 2026/12/31 |
| カバレッジ測定実行 ID | 20261231-211309-882f7d61 |
| 保存ファイル | 20261231-211309-882f7d61.zip |
| 保存先 | docs/testing/evidence/ServerProject/Common/Email/ |
| 保存状態 | ローカル配置（提供画面）・提供 ZIP 内容確認済み（Git 登録未確認） |

EV-SV-SMTP-001 の ZIP は CRC 検査正常（144エントリ）。両テストプロジェクト配下の coverage.cobertura.xml とルート配置 XML はそれぞれ同一。CoverageReport/index.html、ServerProject_SmtpEmailSender.html、Screenshots/TestResult1.png・TestResult2.png・CoverageResult.png を確認した。提供画像と ZIP 内3画像は内容・寸法が一致（形式変換差あり）。Visual Studio テストエクスプローラーの全389件合格、失敗0件・スキップ0件、所要2.9秒、SmtpEmailSenderTests 41件を確認した（ServerProject 328件・ShareProject 61件は既存348件と追加41件の内訳による集計）。表示省略・画面外の個々のテスト名は仕様書及び交付 UT コードとの対応で補足した。TRX は含まれず、各 Assert の個別実測値、テスト画面とカバレッジ測定が同一実行であること、正式実行 SHA は未確認。Git 登録は次回 Review で確認する。