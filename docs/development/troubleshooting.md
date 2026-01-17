# トラブルシューティング

本ドキュメントは、AutoCAD_admin プロジェクトで発生した問題とその対処法をまとめたものです。

---

## プロジェクト読み込みエラー（Visual Studio）

### 症状
Visual Studio で `AutoCAD_admin.csproj` を開くと、プロジェクト読み込み時にエラーが発生する。

### 原因
`ReferenceCopyLocalPaths` の **組み込みメタデータ** を `Condition` で参照していた。

例：
- `%(ReferenceCopyLocalPaths.Extension)`
- `%(FileName)`

これらのメタデータは **Project 評価フェーズでは使用できない** ため、Visual Studio のプロジェクト読み込み時にエラーが発生する。

### 対処
- 組み込みメタデータ参照をやめ、**ファイルパスのワイルドカード** による `Exclude` フィルタに置き換える
- Autodesk/AutoCAD 系 DLL は引き続き CopyLocal せず、それ以外は CopyLocal して `EmbeddedDeps/` に集約される挙動を維持

### 再発防止
- `Condition` やプロジェクト評価時の `ItemGroup` で `%(...)` 形式のメタデータ参照を追加しない
- 依存 DLL のフィルタリングは **Target 内** で `Include` / `Exclude` のパス指定によって行う

---

## NETLOAD 後にコマンドが動作しない

### 症状
`NETLOAD AutoCAD_admin.dll` を実行しても、コマンドが認識されない。

### 考えられる原因
1. 依存 DLL が埋め込まれていない
2. AutoCAD のバージョンとターゲットフレームワークの不一致
3. 埋め込みアセンブリローダーが初期化されていない

### 対処
1. `EmbeddedDeps/` フォルダに必要な DLL が存在するか確認
2. 再ビルドして埋め込み直す
3. AutoCAD のコマンドラインでエラーメッセージを確認

---

## XRecord の読み込みエラー

### 症状
旗揚げや縦断計算結果が正しく読み込めない。

### 考えられる原因
1. XRecord のスキーマバージョンが古い
2. データが破損している
3. 異なるプラグインバージョンで保存されたデータ

### 対処
1. `FlagMetadataXRecordStore` はレガシーバージョン（V1〜V9）を自動変換する
2. 自動修復が有効な場合、読み込み時に最新スキーマへ更新される
3. データの再作成が必要な場合もある

---

## 縦断計算結果が不正

### 症状
縦断計画高または地盤高が期待値と異なる。

### 考えられる原因
1. LandXML ファイルの座標系や単位が異なる
2. 測点範囲が地盤線の範囲外
3. VCL（縦断曲線長）の設定ミス

### 対処
1. LandXML ファイルの内容を確認
2. `MEASPTVERTPROFILECHECK` コマンドで結果を確認
3. [縦断計算アルゴリズム仕様](./vertical_profile.md) を参照して計算ロジックを確認

---

## ビルドエラー

### 症状
ビルド時に依存関係エラーが発生する。

### 考えられる原因
1. NuGet パッケージの復元が完了していない
2. Autodesk 参照が見つからない
3. ターゲットフレームワークの不一致

### 対処
1. `dotnet restore` を実行
2. AutoCAD ObjectARX SDK がインストールされているか確認
3. `.csproj` のターゲットフレームワークを確認
