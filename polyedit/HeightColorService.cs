using System;
using System.Collections.Generic;
using System.Drawing;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using AcadColor = Autodesk.AutoCAD.Colors.Color;

namespace polyedit
{
    /// <summary>
    /// 高さ範囲と色のペアを表すクラス
    /// </summary>
    public class HeightColorRange
    {
        public double MinHeight { get; set; }
        public double MaxHeight { get; set; }
        public Color RgbColor { get; set; }

        public HeightColorRange(double minHeight, double maxHeight, Color rgbColor)
        {
            MinHeight = minHeight;
            MaxHeight = maxHeight;
            RgbColor = rgbColor;
        }
    }

    /// <summary>
    /// 高さ別色分け設定を表すクラス
    /// </summary>
    public class HeightColorSettings
    {
        public List<HeightColorRange> Ranges { get; set; } = new List<HeightColorRange>();
        public bool ApplyToOutOfRange { get; set; } = false;
        public Color? OutOfRangeColor { get; set; } = null;
    }

    /// <summary>
    /// オブジェクトのZ座標取得と色適用ロジックを担当するサービスクラス
    /// </summary>
    public static class HeightColorService
    {
        private const double ZeroTolerance = 1e-9;

        /// <summary>
        /// オブジェクトのZ座標（高さ）を取得する
        /// </summary>
        /// <param name="entity">対象のエンティティ</param>
        /// <param name="tr">現在のトランザクション</param>
        /// <returns>Z座標。取得できない場合はnull</returns>
        public static double? GetEntityHeight(Entity entity, Transaction tr)
        {
            if (entity == null) return null;

            try
            {
                switch (entity)
                {
                    case Polyline pl:
                        // LWPOLYLINEはElevationプロパティを使用
                        return pl.Elevation;

                    case Polyline3d pl3d:
                        // 3Dポリラインは最初の頂点のZ座標を使用
                        return GetPolyline3dFirstVertexZ(pl3d, tr);

                    case Polyline2d pl2d:
                        // 2DポリラインはElevationプロパティを使用
                        return pl2d.Elevation;

                    case Line line:
                        // 線分は始点と終点のZ座標の平均
                        return (line.StartPoint.Z + line.EndPoint.Z) / 2.0;

                    case Circle circle:
                        // 円は中心のZ座標
                        return circle.Center.Z;

                    case Arc arc:
                        // 円弧は中心のZ座標
                        return arc.Center.Z;

                    case DBPoint point:
                        // 点はPositionのZ座標
                        return point.Position.Z;

                    case BlockReference blockRef:
                        // ブロック参照はPositionのZ座標
                        return blockRef.Position.Z;

                    default:
                        // その他のエンティティはGeometricExtentsのMinPointのZ座標
                        return GetExtentsMinZ(entity);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Polyline3dの最初の頂点のZ座標を取得
        /// </summary>
        private static double? GetPolyline3dFirstVertexZ(Polyline3d pl3d, Transaction tr)
        {
            foreach (ObjectId vertexId in pl3d)
            {
                var vertex = tr.GetObject(vertexId, OpenMode.ForRead) as PolylineVertex3d;
                if (vertex != null)
                {
                    return vertex.Position.Z;
                }
            }
            return null;
        }

        /// <summary>
        /// GeometricExtentsからMinPointのZ座標を取得
        /// </summary>
        private static double? GetExtentsMinZ(Entity entity)
        {
            try
            {
                var extents = entity.GeometricExtents;
                return extents.MinPoint.Z;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 高さがゼロかどうかを判定する
        /// </summary>
        public static bool IsZeroHeight(double height)
        {
            return Math.Abs(height) < ZeroTolerance;
        }

        /// <summary>
        /// 高さに対応する色を取得する
        /// </summary>
        /// <param name="height">高さ</param>
        /// <param name="settings">高さ別色分け設定</param>
        /// <returns>対応する色。該当なしの場合はnull</returns>
        public static Color? GetColorForHeight(double height, HeightColorSettings settings)
        {
            if (settings == null || settings.Ranges == null)
                return null;

            // 範囲リストから該当する色を検索
            foreach (var range in settings.Ranges)
            {
                if (height >= range.MinHeight && height < range.MaxHeight)
                {
                    return range.RgbColor;
                }
            }

            // 範囲外の場合
            if (settings.ApplyToOutOfRange && settings.OutOfRangeColor.HasValue)
            {
                return settings.OutOfRangeColor.Value;
            }

            return null;
        }

        /// <summary>
        /// オブジェクトにRGB色を適用する
        /// </summary>
        /// <param name="entity">対象のエンティティ（ForReadで開かれている必要あり）</param>
        /// <param name="color">適用する色</param>
        /// <returns>成功した場合はtrue</returns>
        public static bool ApplyColor(Entity entity, Color color)
        {
            if (entity == null) return false;

            try
            {
                entity.UpgradeOpen();
                entity.Color = AcadColor.FromRgb(color.R, color.G, color.B);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// ModelSpace内の全オブジェクトに高さ別色分けを適用する
        /// </summary>
        /// <param name="db">データベース</param>
        /// <param name="tr">トランザクション</param>
        /// <param name="settings">高さ別色分け設定</param>
        /// <returns>処理結果（処理数、スキップ数、エラー数）</returns>
        public static (int processed, int skipped, int errors) ApplyHeightColors(
            Database db, Transaction tr, HeightColorSettings settings)
        {
            int processed = 0;
            int skipped = 0;
            int errors = 0;

            // BlockTableを取得
            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

            // ModelSpace内の全オブジェクトを走査
            foreach (ObjectId id in ms)
            {
                var entity = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (entity == null)
                {
                    skipped++;
                    continue;
                }

                // Z座標を取得
                double? height = GetEntityHeight(entity, tr);
                if (!height.HasValue)
                {
                    skipped++;
                    continue;
                }

                // 高さ0はスキップ
                if (IsZeroHeight(height.Value))
                {
                    skipped++;
                    continue;
                }

                // 対応する色を取得
                Color? color = GetColorForHeight(height.Value, settings);
                if (!color.HasValue)
                {
                    skipped++;
                    continue;
                }

                // 色を適用
                if (ApplyColor(entity, color.Value))
                {
                    processed++;
                }
                else
                {
                    errors++;
                }
            }

            return (processed, skipped, errors);
        }
    }
}
