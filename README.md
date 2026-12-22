# Schedule Management

**C# とオブジェクト指向を基礎から身につけるために、生成 AI に頼らず自分で実装した予定管理プログラム**

このプロジェクトは、C# の文法を覚えるだけでなく、**オブジェクト指向によって実際の要求をどのようにコードへ落とし込むか**を学ぶことを目的として作成しました。学習時の設計・コーディングでは生成 AI を使用せず、クラスの分割、継承、多態性、コレクションの扱いを自分で考えながら実装しました。

初めは固定長配列を使用したコンソールアプリケーションとして開発し、その後ジェネリックコレクションを用いた実装へ拡張しました。さらに利用者管理と利用者ごとの予定管理を追加し、要求の増加に伴う設計の変化を経験しました。

この学習を通じてオブジェクト指向の基礎を身につけるとともに、変更に対応しやすいクラス構造や責務分担の重要性を実感したことが、その後の **デザインパターンの学習を始めるきっかけ** になりました。

## 開発の流れ

| バージョン | 内容 |
| :--- | :--- |
| [ScheduleManagement](ScheduleManagement/) | 固定長配列による予定管理。基本的なクラス構造、登録・検索・整列などを実装 |
| [ScheduleManagement_GenericCollection](ScheduleManagement_GenericCollection/) | `List<T>` を使った管理、利用者の登録・検索・削除、利用者別の予定検索や整列へ拡張 |

Git の履歴には、基礎実装からデータ型の見直し、コレクションへの移行、利用者管理の追加までの変化が残っています。

| 開発段階 | 主な変更 |
| :--- | :--- |
| 初期実装 | 固定長の `ScheduleItem[]` と予定の継承構造 |
| 改良 | 日付・時刻を `DateOnly`・`TimeOnly` に変更、予定ごとに表示をオーバーライド |
| コレクション学習 | 配列版を保存したまま、`List<ScheduleItem>` を用いる版へ拡張 |
| 利用者管理 | `UserItem`・`UserManager` を追加し、利用者に紐づく予定を扱う |

## 主な機能

- 一般予定・会議・タスク・リマインダーの登録、一覧表示、個別照会、変更、削除
- タイトル・日付・優先度による検索と、日付・優先度・完了状態による整列
- 予定の完了処理と、リマインダーの手動通知
- 拡張版では利用者登録、利用者別の予定表示・検索・整列、会議の参加者・主催者の確認
- 拡張版では会議登録時に関係する利用者が所有する既存予定との時間帯の重複を確認し、予定や会議に関係する利用者の削除を制限

アプリケーションはコンソール上で動作し、データは実行中のメモリで管理します。

## オブジェクト指向設計

### クラス構造

```mermaid
classDiagram
    class ScheduleItem {
        +Id
        +Title
        +StartDate
        +Priority
        +DisplayInfo()
        +MarkAsCompleted()
        +NotifyUser()
    }
    ScheduleItem <|-- GeneralSchedule
    ScheduleItem <|-- MeetingSchedule
    ScheduleItem <|-- TaskSchedule
    ScheduleItem <|-- ReminderSchedule
    class Manager {
        -List~ScheduleItem~ schedule
        +AddSchedule()
        +CompleteSchedule()
        +DisplayAllSchedules()
    }
    class UserManager {
        -List~UserItem~ user
        +FindUserById()
        +DeleteUser()
    }
    Manager --> ScheduleItem : 予定を管理
    Manager --> UserManager : 利用者を参照
    UserManager --> UserItem : 利用者を管理
```

※ 図はジェネリックコレクション版の構成です。

### 学習した考え方と実装

| オブジェクト指向の考え方 | 本プロジェクトでの実装 |
| :--- | :--- |
| 抽象化 | 共通の予定情報と操作を `ScheduleItem` にまとめる |
| カプセル化 | フィールドを `private` にし、プロパティを通じて値を取得・変更。一部の入力値を検証 |
| 継承 | 4 種類の予定が `ScheduleItem` を継承し、固有の情報や動作を追加 |
| 多態性 | `virtual` と `override` により、同じ表示・完了操作でも実際の予定の種類に応じた振る舞いを実行 |
| オブジェクトの組み合わせ | 拡張版の `Manager` が `UserManager` をコンストラクターで受け取り、利用者情報を利用する |

### 具体例：予定の種類が違っても、同じ完了処理を呼ぶ

`Manager` は予定を基底クラスの型で管理し、対象の予定に `MarkAsCompleted()` を呼び出します。

一般予定では完了フラグを更新しますが、`TaskSchedule` ではメソッドをオーバーライドし、基底クラスの完了処理に加えて進捗率を 100 に、タスクの状態を `DONE` に変更します。

この違いを呼び出し側の条件分岐ではなく予定クラスに持たせることで、呼び出し方を統一しながら、各予定に固有の振る舞いを持たせる仕組みを学びました。

- [ScheduleItem.cs](ScheduleManagement_GenericCollection/ScheduleItem.cs)
- [TaskSchedule.cs](ScheduleManagement_GenericCollection/TaskSchedule.cs)
- [ReminderSchedule.cs](ScheduleManagement_GenericCollection/ReminderSchedule.cs)

## 配列からジェネリックコレクションへの拡張

配列版では `ScheduleItem[100]` を用い、登録件数を別に管理して、削除後には後続要素を移動します。日時や優先度についても、配列の要素を比較・交換する基本的な整列処理を実装しました。

ジェネリックコレクション版では `List<ScheduleItem>` を用いて可変長のコレクションに移行し、利用者情報を `List<UserItem>` で管理します。登録済みの利用者を基に予定を絞り込み、利用者別の検索・整列を追加しました。

- [配列版の Manager](ScheduleManagement/Manager.cs)
- [ジェネリックコレクション版の Manager](ScheduleManagement_GenericCollection/Manager.cs)
- [UserManager.cs](ScheduleManagement_GenericCollection/UserManager.cs)

## デザインパターンの学習へ

予定の種類を増やしたり、検索・整列や利用者管理の機能を追加したりする中で、クラスの責務を適切に分離し、既存のコードへの変更を抑えながら拡張することの重要性を感じました。例えば、完了処理は各予定クラスに任せられる一方、予定を生成する際は [Manager.AddSchedule() の実装](ScheduleManagement_GenericCollection/Manager.cs) に種類ごとの条件分岐と生成処理が残っています。新しい予定の種類を追加する場合、どのクラスを変更する必要があるのかを考えるきっかけになりました。

特にこのプロジェクトでは、共通の型を通じて異なる振る舞いを扱うことや、オブジェクト同士の依存関係を明示することを学びました。それを発展させるために、後から Strategy、Observer、Factory Method などのデザインパターンを C# で学習しました。

- [C# Design Patterns：その後の学習記録](https://github.com/inrjin/DesignPatterns_Csharp)

## 開発環境・実行方法

C# / .NET 10 SDK、JetBrains Rider で開発したコンソールプロジェクトです。Rider では [ScheduleManagement.sln](ScheduleManagement.sln) を開き、実行するバージョンを選択してください。

リポジトリのルートから個別に実行する場合：

```bash
# 配列版
dotnet run --project ScheduleManagement/ScheduleManagement.csproj

# ジェネリックコレクション版
dotnet run --project ScheduleManagement_GenericCollection/ScheduleManagement_GenericCollection.csproj
```

拡張版は、利用者登録 → 予定登録 → 利用者別の予定照会という順で確認できます。登録例では優先度に `HIGH`、`MEDIUM`、`LOW` を用います。画面は韓国語です。

## 学習時の実装範囲と今後の課題

本プロジェクトはオブジェクト指向と C# の習得に重点を置いたコンソールアプリケーションです。データベースによる永続化、ログイン認証、予約時刻に応じた外部通知は含まれていません。会議の重複確認は拡張版の登録時に行う一部の条件に限定されており、あらゆる予定の衝突を防止するものではありません。入力値の表記（優先度の大文字・小文字）の統一、バリデーションの一貫性、例外処理の改善や自動テストの追加も今後の課題です。今回のREADME作成時は、既存のソースと履歴を確認しており、ビルド・実行による再検証は行っていません。

- [初期の要件定義（韓国語）](ScheduleManagement/README.md)
