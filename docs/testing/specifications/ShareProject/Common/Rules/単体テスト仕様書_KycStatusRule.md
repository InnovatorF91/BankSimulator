# Bank Simulator 単体テスト仕様書

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Bank Simulator |
| ドキュメント名 | 単体テスト仕様書（KycStatusRule） |
| 対象プロジェクト | ShareProject |
| 対象モジュール | Common / Rules / KycStatusRule |
| バージョン | Ver.1.0 |
| 作成日 | 2026/12/09 |
| ステータス | 確定 |
| 参照方針書 | 単体テスト方針書 Ver.0.2 |
| 設計基準コミット | `2a99432a3d561ab7af91bba858d5345599f7b3ff` |

## 改訂履歴

| バージョン | 改訂日 | 改訂内容 |
|---|---|---|
| Ver.0.1 | 2026/12/09 | 初版作成（KYC 状態遷移のテストケース設計） |
| Ver.1.0 | 2026/12/10 | レビュー完了、正式版として確定 |

## 1. 目的

KycStatusRule の CanTransit メソッドが、現在の KYC 状態から遷移先の KYC 状態への遷移可否を仕様どおりに判定することを確認する。

本書は「単体テスト方針書 Ver.0.2」に従って作成する。

## 2. テスト対象範囲

### 2.1 対象クラス及びメソッド

| No. | 対象クラス（必要に応じて完全修飾名） | 対象メソッド・シグネチャ | 確認内容 | テストケース ID |
|---|---|---|---|---|
| 1 | `ShareProject.Common.KycStatusRule` | `public static bool CanTransit(KYCStatus current, KYCStatus target)` | KYC 状態遷移の可否判定 | UT-SP-KYC-001 ～ UT-SP-KYC-013 |

対象クラスは静的クラスであり、公開静的メソッド CanTransit を直接呼び出して検証する。

設計根拠（設計基準コミット時点）：

- [KycStatusRule.cs](https://github.com/InnovatorF91/BankSimulator/blob/2a99432a3d561ab7af91bba858d5345599f7b3ff/ShareProject/ShareProject/Common/Rules/KycStatusRule.cs)：状態遷移可否判定及び XML コメント。
- [KYCStatus.cs](https://github.com/InnovatorF91/BankSimulator/blob/2a99432a3d561ab7af91bba858d5345599f7b3ff/ShareProject/ShareProject/Common/Enums/KYCStatus.cs)：列挙値の定義。
- テスト設計時の確認事項：未定義の列挙値を入力した場合も遷移を許可しないことを確認対象とする。

### 2.2 テスト対象外及び別途検証対象

| No. | 対象 | 対象外とする理由 | 方針書の該当節 | 代替検証方法・確認先 |
|---|---|---|---|---|
| — | 該当なし | 該当なし | 該当なし | 該当なし |

本クラスは状態遷移の可否判定のみを行う。実際の KYC 状態の更新及び DB への永続化は本メソッドの責務ではなく、各処理のテストで別途確認する。本モジュール固有のカバレッジ除外は設けない。

## 3. テスト環境及び共通条件

| 項目 | 内容 |
|---|---|
| テスト環境 | 単体テスト方針書 第4章に準拠する。 |
| テストプロジェクト | ShareProject.Tests |
| テストコード配置先 | `Common/Rules/KycStatusRuleTests.cs`（正式実装時の予定） |
| 実行方法 | `Run-UnitTests.ps1`（方針書 6.4） |
| カバレッジ設定 | `coverage.runsettings` 及びソースコード上の個別除外設定 |
| 共通テストデータ | `KYCStatus.Unreviewed`（0：未審査）、`KYCStatus.Passed`（1：審査通過）、`KYCStatus.Refused`（2：審査拒否）。未定義値の代表値として `(KYCStatus)999`、`(KYCStatus)1000` を用いる。 |
| 共通依存先・分離方法 | 該当なし（外部依存先を持たない静的メソッドのため、モック等は不要）。 |
| その他の実行条件 | 該当なし |

各テストケースは独立して実行し、実行順序に依存しない。

既存の疎通確認用 `KycStatusRuleTests.cs` は、正式実装時に方針書 5.1 に従って配置を整理する。既存の `CanTransit_UnreviewedToPassed_ReturnsTrue` は UT-SP-KYC-001 との対応を確認して再利用できる。Moq の疎通確認用 `Compare_ReturnsConfiguredValue` は方針書 5.2 に従って正式実装への移行時に削除し、正式なテスト件数に含めない。


## 4. テストケース一覧

| テストケース ID | 対象クラス | 対象メソッド | テスト観点 | テスト内容 | 対応テストメソッド名 |
|---|---|---|---|---|---|
| UT-SP-KYC-001 | KycStatusRule | CanTransit | 正常系・状態遷移・分岐処理 | 未審査から審査通過への遷移：`true` を返すこと | `CanTransit_UnreviewedToPassed_ReturnsTrue` |
| UT-SP-KYC-002 | KycStatusRule | CanTransit | 正常系・状態遷移・分岐処理 | 未審査から審査拒否への遷移：`true` を返すこと | `CanTransit_UnreviewedToRefused_ReturnsTrue` |
| UT-SP-KYC-003 | KycStatusRule | CanTransit | 正常系・状態遷移・分岐処理 | 審査通過から審査拒否への遷移：`true` を返すこと | `CanTransit_PassedToRefused_ReturnsTrue` |
| UT-SP-KYC-004 | KycStatusRule | CanTransit | 正常系・状態遷移・分岐処理 | 審査拒否から審査通過への遷移：`true` を返すこと | `CanTransit_RefusedToPassed_ReturnsTrue` |
| UT-SP-KYC-005 | KycStatusRule | CanTransit | 異常系・状態遷移・分岐処理 | 審査通過から未審査への遷移：`false` を返すこと | `CanTransit_PassedToUnreviewed_ReturnsFalse` |
| UT-SP-KYC-006 | KycStatusRule | CanTransit | 異常系・状態遷移・分岐処理 | 審査拒否から未審査への遷移：`false` を返すこと | `CanTransit_RefusedToUnreviewed_ReturnsFalse` |
| UT-SP-KYC-007 | KycStatusRule | CanTransit | 異常系・状態遷移・分岐処理 | 未審査から同一状態への遷移：`false` を返すこと | `CanTransit_UnreviewedToUnreviewed_ReturnsFalse` |
| UT-SP-KYC-008 | KycStatusRule | CanTransit | 異常系・状態遷移・分岐処理 | 審査通過から同一状態への遷移：`false` を返すこと | `CanTransit_PassedToPassed_ReturnsFalse` |
| UT-SP-KYC-009 | KycStatusRule | CanTransit | 異常系・状態遷移・分岐処理 | 審査拒否から同一状態への遷移：`false` を返すこと | `CanTransit_RefusedToRefused_ReturnsFalse` |
| UT-SP-KYC-010 | KycStatusRule | CanTransit | 異常系・分岐処理 | 現在状態のみが未定義値の場合：`false` を返すこと | `CanTransit_UndefinedCurrentToPassed_ReturnsFalse` |
| UT-SP-KYC-011 | KycStatusRule | CanTransit | 異常系・分岐処理 | 遷移先状態のみが未定義値の場合：`false` を返すこと | `CanTransit_PassedToUndefinedTarget_ReturnsFalse` |
| UT-SP-KYC-012 | KycStatusRule | CanTransit | 異常系・分岐処理 | 現在状態と遷移先状態が同一の未定義値の場合：`false` を返すこと | `CanTransit_SameUndefinedValues_ReturnsFalse` |
| UT-SP-KYC-013 | KycStatusRule | CanTransit | 異常系・分岐処理 | 現在状態と遷移先状態が異なる未定義値の場合：`false` を返すこと | `CanTransit_DifferentUndefinedValues_ReturnsFalse` |

### 4.1 テストケースの管理方法

- ID は `UT-SP-KYC-001` ～ `UT-SP-KYC-013` とし、プロジェクト内で一意に管理する。
- 定義済みの列挙値同士の全9組合せ及び未定義の列挙値を含む代表的な4組合せを対象とする。
- 正常系4件、異常系9件の計13件とする。異常系で `false` が返ることは、遷移を拒否するという期待どおりの動作であり、テスト失敗や例外発生を意味しない。
- 本書では1ケースにつき1つの `[Fact]` テストメソッドを対応付ける設計とする（実装予定）。実装時に `[Theory]` を採用する場合はケース ID とデータ行の対応を明示し、本書を更新する。
- ID は結果報告書、不具合管理及び再テストでも共通して使用する。

## 5. テストケース詳細

各ケースは AAA パターンに従って記載する。テストコードの配置及びメソッド名は正式実装時の予定である。

### 5.1 UT-SP-KYC-001：未審査から審査通過への遷移

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 正常系・状態遷移・分岐処理 |
| 検証目的・仕様根拠 | 未審査の状態から審査通過の状態への遷移を許可する。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_UnreviewedToPassed_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`KYCStatus.Unreviewed`、`target`（KYCStatus）：`KYCStatus.Passed` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.2 UT-SP-KYC-002：未審査から審査拒否への遷移

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 正常系・状態遷移・分岐処理 |
| 検証目的・仕様根拠 | 未審査の状態から審査拒否の状態への遷移を許可する。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_UnreviewedToRefused_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`KYCStatus.Unreviewed`、`target`（KYCStatus）：`KYCStatus.Refused` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.3 UT-SP-KYC-003：審査通過から審査拒否への遷移

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 正常系・状態遷移・分岐処理 |
| 検証目的・仕様根拠 | 審査通過の状態から審査拒否の状態への遷移を許可する。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_PassedToRefused_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`KYCStatus.Passed`、`target`（KYCStatus）：`KYCStatus.Refused` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.4 UT-SP-KYC-004：審査拒否から審査通過への遷移

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 正常系・状態遷移・分岐処理 |
| 検証目的・仕様根拠 | 審査拒否の状態から審査通過の状態への遷移を許可する。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_RefusedToPassed_ReturnsTrue` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`KYCStatus.Refused`、`target`（KYCStatus）：`KYCStatus.Passed` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `true` | `Assert.True(result)` |

### 5.5 UT-SP-KYC-005：審査通過から未審査への遷移

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 異常系・状態遷移・分岐処理 |
| 検証目的・仕様根拠 | 審査通過の状態から未審査の状態への遷移を許可しない。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_PassedToUnreviewed_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`KYCStatus.Passed`、`target`（KYCStatus）：`KYCStatus.Unreviewed` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.6 UT-SP-KYC-006：審査拒否から未審査への遷移

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 異常系・状態遷移・分岐処理 |
| 検証目的・仕様根拠 | 審査拒否の状態から未審査の状態への遷移を許可しない。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_RefusedToUnreviewed_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`KYCStatus.Refused`、`target`（KYCStatus）：`KYCStatus.Unreviewed` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.7 UT-SP-KYC-007：未審査から同一状態への遷移

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 異常系・状態遷移・分岐処理 |
| 検証目的・仕様根拠 | 現在と遷移先が同一状態である場合、遷移を許可しない。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_UnreviewedToUnreviewed_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`KYCStatus.Unreviewed`、`target`（KYCStatus）：`KYCStatus.Unreviewed` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.8 UT-SP-KYC-008：審査通過から同一状態への遷移

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 異常系・状態遷移・分岐処理 |
| 検証目的・仕様根拠 | 現在と遷移先が同一状態である場合、遷移を許可しない。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_PassedToPassed_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`KYCStatus.Passed`、`target`（KYCStatus）：`KYCStatus.Passed` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.9 UT-SP-KYC-009：審査拒否から同一状態への遷移

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 異常系・状態遷移・分岐処理 |
| 検証目的・仕様根拠 | 現在と遷移先が同一状態である場合、遷移を許可しない。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_RefusedToRefused_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`KYCStatus.Refused`、`target`（KYCStatus）：`KYCStatus.Refused` |
| その他 | 該当なし |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.10 UT-SP-KYC-010：現在状態のみが未定義値の場合

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 現在状態が未定義の列挙値である場合、遷移を許可しない。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_UndefinedCurrentToPassed_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`(KYCStatus)999`、`target`（KYCStatus）：`KYCStatus.Passed` |
| その他 | 未定義値の代表値を使用する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.11 UT-SP-KYC-011：遷移先状態のみが未定義値の場合

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 遷移先状態が未定義の列挙値である場合、遷移を許可しない。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_PassedToUndefinedTarget_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`KYCStatus.Passed`、`target`（KYCStatus）：`(KYCStatus)999` |
| その他 | 未定義値の代表値を使用する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.12 UT-SP-KYC-012：現在状態と遷移先状態が同一の未定義値の場合

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 両方が同一の未定義値である場合も、同一状態として遷移を許可しない。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_SameUndefinedValues_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`(KYCStatus)999`、`target`（KYCStatus）：`(KYCStatus)999` |
| その他 | 未定義値の代表値を使用する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

### 5.13 UT-SP-KYC-013：現在状態と遷移先状態が異なる未定義値の場合

| 項目 | 内容 |
|---|---|
| テスト対象クラス | `ShareProject.Common.KycStatusRule` |
| テスト対象メソッド | `CanTransit(KYCStatus current, KYCStatus target)` |
| テスト観点 | 異常系・分岐処理 |
| 検証目的・仕様根拠 | 両方が異なる未定義値である場合も、許可された遷移に該当しないため遷移を許可しない。 |
| 対応テストコード | `Common/Rules/KycStatusRuleTests.cs` / `KycStatusRuleTests` / `CanTransit_DifferentUndefinedValues_ReturnsFalse` |

#### Arrange：事前条件・入力値

| 項目 | 設定値・条件 |
|---|---|
| 事前条件・初期状態 | 該当なし（静的メソッドのためインスタンス生成不要） |
| 入力値 | `current`（KYCStatus）：`(KYCStatus)999`、`target`（KYCStatus）：`(KYCStatus)1000` |
| その他 | 未定義値の代表値を使用する。 |

#### Arrange：モック設定

| 依存先 | 対象メソッド・引数条件 | 戻り値・例外・動作 |
|---|---|---|
| 該当なし | 該当なし | 該当なし |

#### Act：実行内容

`KycStatusRule.CanTransit(current, target)` を実行し、戻り値を `result` に格納する。

#### Assert：期待結果・確認項目

| No. | 確認項目 | 期待結果 | 確認方法 |
|---|---|---|---|
| 1 | 戻り値（bool） | `false` | `Assert.False(result)` |

## 6. カバレッジ確認方針

| 項目 | 内容 |
|---|---|
| 行カバレッジ目標値 | 100% |
| 分岐カバレッジ目標値 | 100% |
| 測定及び評価方法 | 単体テスト方針書 第8章に準拠する。 |
| 本モジュール固有の留意事項 | 同一状態の判定、4種類の許可された遷移及び既定分岐を確認する。未定義値は代表値で検証する。実測カバレッジは正式テスト実行後に確認する。 |

同一状態判定の成立・不成立及び switch 式の各許可パターン・既定分岐を検証する。定義済みの列挙値の全組合せは業務規則の確認を目的とし、未定義値を含むケースは堅牢性の確認を目的とする。

目標未達箇所及び個別除外の理由、対応方針、代替検証方法等はカバレッジ報告書に記載する。カバレッジ値のみを目的としたテストや合理的理由のない除外は行わない。

## 7. レビュー及び完了条件

- [x] 対象クラス及びメソッドの範囲が明確である。
- [x] 対象外の理由及び必要な代替検証方法が明確である。
- [x] 必要な正常系・異常系・境界値及び分岐等が検討されている。
- [x] 事前条件、入力値、モック設定及び期待結果が具体的である。
- [x] テストケース ID とテストコードの対応を確認できる。
- [x] 単体テスト方針書との整合性が確認されている。

仕様書のレビュー完了後、テストコードを実装する。実装時の仕様変更やケース追加は本書に反映する。

実際のテスト結果（実施日、実行コミット、実測値、合否、証跡、不具合及び再テスト結果）は単体テスト結果報告書に記録し、実測カバレッジはカバレッジ報告書に記録する。単体テスト工程全体の完了判定は方針書 第9章に従う。
