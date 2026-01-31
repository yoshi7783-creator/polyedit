using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace polyedit
{
    /// <summary>
    /// 2つのテキストオブジェクトの数値を計算するコマンド
    /// </summary>
    public class TextCalcCommand
    {
        /// <summary>
        /// 足し算コマンド
        /// </summary>
        [CommandMethod("TEXTADD")]
        public static void TextAdd()
        {
            ExecuteCalculation(CalcOperation.Add);
        }

        /// <summary>
        /// 掛け算コマンド
        /// </summary>
        [CommandMethod("TEXTMUL")]
        public static void TextMultiply()
        {
            ExecuteCalculation(CalcOperation.Multiply);
        }

        /// <summary>
        /// 割り算コマンド
        /// </summary>
        [CommandMethod("TEXTDIV")]
        public static void TextDivide()
        {
            ExecuteCalculation(CalcOperation.Divide);
        }

        /// <summary>
        /// 計算の種類
        /// </summary>
        private enum CalcOperation
        {
            Add,
            Multiply,
            Divide
        }

        /// <summary>
        /// 計算を実行
        /// </summary>
        private static void ExecuteCalculation(CalcOperation operation)
        {
            Document doc = AcadApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            Database db = doc.Database;

            string opName = operation switch
            {
                CalcOperation.Add => "足し算",
                CalcOperation.Multiply => "掛け算",
                CalcOperation.Divide => "割り算",
                _ => "計算"
            };

            // 1つ目のオブジェクトを選択
            PromptEntityOptions peo1 = new PromptEntityOptions($"\n{opName}: 1つ目のテキストを選択:");
            peo1.SetRejectMessage("\nテキストまたはMTextを選択してください。");
            peo1.AddAllowedClass(typeof(DBText), true);
            peo1.AddAllowedClass(typeof(MText), true);

            PromptEntityResult per1 = ed.GetEntity(peo1);
            if (per1.Status != PromptStatus.OK) return;

            // 2つ目のオブジェクトを選択
            PromptEntityOptions peo2 = new PromptEntityOptions($"\n{opName}: 2つ目のテキストを選択:");
            peo2.SetRejectMessage("\nテキストまたはMTextを選択してください。");
            peo2.AddAllowedClass(typeof(DBText), true);
            peo2.AddAllowedClass(typeof(MText), true);

            PromptEntityResult per2 = ed.GetEntity(peo2);
            if (per2.Status != PromptStatus.OK) return;

            // 配置位置を取得
            PromptPointOptions ppo = new PromptPointOptions("\n結果の配置位置を指定:");
            PromptPointResult ppr = ed.GetPoint(ppo);
            if (ppr.Status != PromptStatus.OK) return;

            Point3d insertionPoint = ppr.Value;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                // 1つ目のテキスト情報を取得
                Entity? ent1 = tr.GetObject(per1.ObjectId, OpenMode.ForRead) as Entity;
                if (ent1 == null)
                {
                    ed.WriteMessage("\n1つ目のオブジェクトを取得できませんでした。");
                    return;
                }

                // 2つ目のテキスト情報を取得
                Entity? ent2 = tr.GetObject(per2.ObjectId, OpenMode.ForRead) as Entity;
                if (ent2 == null)
                {
                    ed.WriteMessage("\n2つ目のオブジェクトを取得できませんでした。");
                    return;
                }

                // テキスト内容と書式を取得
                (string text1, double height1, ObjectId styleId1) = GetTextInfo(ent1);
                (string text2, double _, ObjectId _) = GetTextInfo(ent2);

                // 数値に変換
                if (!TryParseNumber(text1, out double value1))
                {
                    ed.WriteMessage($"\n1つ目のテキスト \"{text1}\" を数値に変換できませんでした。");
                    return;
                }

                if (!TryParseNumber(text2, out double value2))
                {
                    ed.WriteMessage($"\n2つ目のテキスト \"{text2}\" を数値に変換できませんでした。");
                    return;
                }

                // 計算実行
                double result;
                string opSymbol;
                switch (operation)
                {
                    case CalcOperation.Add:
                        result = value1 + value2;
                        opSymbol = "+";
                        break;
                    case CalcOperation.Multiply:
                        result = value1 * value2;
                        opSymbol = "×";
                        break;
                    case CalcOperation.Divide:
                        if (Math.Abs(value2) < 1e-12)
                        {
                            ed.WriteMessage("\nゼロで割ることはできません。");
                            return;
                        }
                        result = value1 / value2;
                        opSymbol = "÷";
                        break;
                    default:
                        return;
                }

                // 結果テキストを作成
                string resultText = FormatResult(result);

                // ModelSpaceに追加
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // 1つ目と同じタイプのテキストを作成
                if (ent1 is MText)
                {
                    MText mtext = new MText
                    {
                        Contents = resultText,
                        Location = insertionPoint,
                        TextHeight = height1,
                        TextStyleId = styleId1
                    };
                    ms.AppendEntity(mtext);
                    tr.AddNewlyCreatedDBObject(mtext, true);
                }
                else
                {
                    DBText dbtext = new DBText
                    {
                        TextString = resultText,
                        Position = insertionPoint,
                        Height = height1,
                        TextStyleId = styleId1
                    };
                    ms.AppendEntity(dbtext);
                    tr.AddNewlyCreatedDBObject(dbtext, true);
                }

                tr.Commit();

                ed.WriteMessage($"\n{value1} {opSymbol} {value2} = {resultText}");
            }
        }

        /// <summary>
        /// テキストエンティティから情報を取得
        /// </summary>
        private static (string text, double height, ObjectId styleId) GetTextInfo(Entity entity)
        {
            if (entity is DBText dbText)
            {
                return (dbText.TextString, dbText.Height, dbText.TextStyleId);
            }
            else if (entity is MText mText)
            {
                // MTextのContentsからフォーマットを除去してプレーンテキストを取得
                string plainText = mText.Text; // Textプロパティはフォーマット除去済み
                return (plainText, mText.TextHeight, mText.TextStyleId);
            }

            return (string.Empty, 2.5, ObjectId.Null);
        }

        /// <summary>
        /// 文字列を数値に変換（カンマや空白を考慮）
        /// </summary>
        private static bool TryParseNumber(string text, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            // 前後の空白を除去
            string cleaned = text.Trim();

            // カンマを除去
            cleaned = cleaned.Replace(",", "");

            // 全角数字を半角に変換
            cleaned = ConvertFullWidthToHalfWidth(cleaned);

            return double.TryParse(cleaned, out value);
        }

        /// <summary>
        /// 全角数字・記号を半角に変換
        /// </summary>
        private static string ConvertFullWidthToHalfWidth(string input)
        {
            char[] result = new char[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                // 全角数字（０-９）を半角に
                if (c >= '０' && c <= '９')
                {
                    result[i] = (char)(c - '０' + '0');
                }
                // 全角マイナス・ハイフン
                else if (c == '－' || c == 'ー')
                {
                    result[i] = '-';
                }
                // 全角ピリオド
                else if (c == '．')
                {
                    result[i] = '.';
                }
                // 全角プラス
                else if (c == '＋')
                {
                    result[i] = '+';
                }
                else
                {
                    result[i] = c;
                }
            }
            return new string(result);
        }

        /// <summary>
        /// 結果を適切な形式でフォーマット
        /// </summary>
        private static string FormatResult(double value)
        {
            // 整数の場合は小数点なし
            if (Math.Abs(value - Math.Round(value)) < 1e-9)
            {
                return ((long)Math.Round(value)).ToString();
            }

            // 小数点以下の有効桁数を保持（最大6桁）
            string formatted = value.ToString("0.######");
            return formatted;
        }
    }
}
