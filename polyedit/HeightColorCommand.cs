using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace polyedit
{
    /// <summary>
    /// 高さ別色分けコマンド
    /// 図面上のオブジェクトのZ座標に基づいて色を付ける
    /// </summary>
    public class HeightColorCommand
    {
        /// <summary>
        /// HEIGHTCOLORコマンド
        /// </summary>
        [CommandMethod("HEIGHTCOLOR")]
        public static void HeightColor()
        {
            Document doc = AcadApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            Database db = doc.Database;

            // 1. フォームを表示（Editor入力の代わり、Transaction外で実行）
            HeightColorSettings? settings = ShowSettingsForm();
            if (settings == null)
            {
                ed.WriteMessage("\nコマンドがキャンセルされました。");
                return;
            }

            // 2. 設定の検証
            if (settings.Ranges.Count == 0)
            {
                ed.WriteMessage("\n範囲が設定されていません。");
                return;
            }

            // 3. LockDocument + Transaction で色を適用
            int processed = 0;
            int skipped = 0;
            int errors = 0;

            using (doc.LockDocument())
            {
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    try
                    {
                        var result = HeightColorService.ApplyHeightColors(db, tr, settings);
                        processed = result.processed;
                        skipped = result.skipped;
                        errors = result.errors;

                        tr.Commit();
                    }
                    catch (System.Exception ex)
                    {
                        ed.WriteMessage($"\nエラーが発生しました: {ex.Message}");
                        return;
                    }
                }
            }

            // 4. 結果メッセージを表示
            ed.WriteMessage($"\n高さ別色分け完了:");
            ed.WriteMessage($"\n  処理済み: {processed} オブジェクト");
            ed.WriteMessage($"\n  スキップ: {skipped} オブジェクト（高さ0または範囲外）");
            if (errors > 0)
            {
                ed.WriteMessage($"\n  エラー: {errors} オブジェクト");
            }
        }

        /// <summary>
        /// 設定フォームを表示
        /// </summary>
        /// <returns>設定。キャンセル時はnull</returns>
        private static HeightColorSettings? ShowSettingsForm()
        {
            using (var form = new HeightColorForm())
            {
                // モーダルダイアログとして表示
                var result = AcadApp.ShowModalDialog(form);

                if (result == System.Windows.Forms.DialogResult.OK)
                {
                    return form.Settings;
                }

                return null;
            }
        }
    }
}
