# AutoCAD .NET 開発時の注意点まとめ（実戦・安定運用・統合版）

本ドキュメントは AutoCAD .NET API を用いたアドイン開発において、
通常の .NET 開発とは異なる「クラッシュを引き起こす固有仕様」を
実体験ベースで整理したものである。

AutoCAD は try/catch では防げないクラッシュが多いため、
**正しいコードよりも正しい順序**を最優先とする。

---

## 0. 最重要原則

- AutoCAD は try/catch では防げないクラッシュが存在する
- API の呼び順が間違うと即プロセス終了する
- 「落ちないコード」は仕様理解と順序がすべて

---

## 1. クラス設計の原則（最初に決める）

### 責務分離（必須）

- Command クラス  
  → 全体制御のみ。UI や計算を書かない
- Service クラス  
  → DB操作・計算ロジックのみ。Editor入力禁止
- UI（Form）  
  → 表示と入力のみ。Editor / Transaction 禁止
- FilePicker クラス  
  → ファイル選択のみ。AutoCAD API 禁止
- Reader クラス（Excel 等）  
  → データ読み込み専用。AutoCAD API 禁止
- Geometry / Station クラス  
  → 測点変換・オフセット等の共通計算

---

## 2. 名前空間の曖昧参照対策（必須）

Application / Timer / OpenFileDialog は必ず衝突する。

必ず alias を使う。

using CoreApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;
using WinApp  = System.Windows.Forms.Application;

System.Windows.Forms.OpenFileDialog は完全修飾で使用する。

---

## 3. Editor 入力と Transaction / DocumentLock の分離

### 正しい処理順序（必須）

1. Editor 入力  
   - GetEntity  
   - GetSelection  
   - GetPoint  
   - GetString  
2. 入力結果（ObjectId / Point / string）を保持
3. doc.LockDocument()
4. Transaction 開始
5. DB 操作
6. Commit

### 絶対禁止

- Transaction 内で Editor.GetEntity()
- DocumentLock 中で Editor 入力
- モデルレス UI から直接 Editor 入力

→ 例外なしで AutoCAD が落ちる

---

## 4. 外部データ処理の位置づけ

- Excel / CSV / JSON 読み込み
- ファイル選択
- パース処理

これらは **必ず Editor 入力後・Transaction 前**に行う。  
この段階では AutoCAD API を一切使わない。

---

## 5. DocumentLock の原則

- DB 書き込み時は必ず doc.LockDocument()
- Editor 入力は LockDocument の外
- LockDocument と Editor を同時に使わない

---

## 6. Transaction の基本ルール

- 読み取りでも Transaction を使う
- 書き込みは必ず LockDocument + Transaction
- Transaction のネストは禁止

---

## 7. OpenMode の使い方

- 読み取り：OpenMode.ForRead
- 変更直前に：UpgradeOpen()
- 最初から ForWrite で開かない

---

## 8. 新規 Entity 追加の正しい手順

1. ms.AppendEntity(entity)
2. tr.AddNewlyCreatedDBObject(entity, true)

この順序を守らないと、
表示されない / Undo 不可 / 不整合が起きる。

---

## 9. ObjectId 永続化の禁止

- ObjectId は保存しない
- Undo / Redo で無効化される
- 永続化は Handle(string) を使用

使用時に ObjectId を再取得する。

db.TryGetObjectId(new Handle(handleLong), out ObjectId id);

---

## 10. ExtensionDictionary / Xrecord の前提

- 無い前提で書く
- Data が null の可能性を考慮
- GetOrCreate ヘルパーを必ず使う

---

## 11. モデルレスフォーム（ShowModelessDialog）

### 正しい設計

- フォームは UI のみ
- 処理は必ず AutoCAD コマンド経由

doc.SendStringToExecute("_.SETBASECL ", true, false, false);

### 禁止

- ボタンから直接 GetEntity / GetSelection
- ボタンから Transaction を開始

---

## 12. 測点・線形・オフセット処理の分離

- 測点変換：StationService
- 線形オフセット：GeometryService
- 図形生成：DrawingService

Command に計算ロジックを書かない。

---

## 13. オフセット符号ルール（AutoCAD仕様）

- +distance → 左側
- -distance → 右側
- 進行方向（Start → End）基準

業務感覚と逆になりやすいので注意。

---

## 14. レイヤーと色の原則

- レイヤー：現在画層が基本
- 色：ByLayer 原則
- 色固定は後で必ず問題になる

---

## 15. 表示更新（Regen）

- Regen の多用は禁止
- DB 更新と表示更新を分離
- 必要なら GraphicsFlush を検討

---

## 16. 例外処理の考え方

- try/catch はログ用途
- クラッシュ防止は「順序」で行う
- Managed 例外が出ない前提で設計する

---

## 最終まとめ（これだけ守れば落ちない）

- Editor は外
- Excel は先
- Lock は書く時だけ
- Transaction は DB だけ
- UI は命令を投げるだけ

この流れを守れば AutoCAD は安定して動作する
