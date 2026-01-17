using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

/// <summary>
/// XY平面上の通常断面図用（Y軸方向の鉛直線を検出してX方向にずらす）
/// </summary>
public class PolylineDupVertexShift2D
{
    [CommandMethod("DUPVERTSHIFT_2D")]
    public static void DupVertShift2D()
    {
        Document doc = AcadApp.DocumentManager.MdiActiveDocument;
        Editor ed = doc.Editor;
        Database db = doc.Database;

        // 1) 複数選択（ポリラインのみ）
        TypedValue[] filter = new TypedValue[]
        {
            new TypedValue((int)DxfCode.Start, "LWPOLYLINE,POLYLINE")
        };
        SelectionFilter sf = new SelectionFilter(filter);

        PromptSelectionOptions pso = new PromptSelectionOptions
        {
            MessageForAdding = "\n対象のポリラインを選択:"
        };

        PromptSelectionResult psr = ed.GetSelection(pso, sf);
        if (psr.Status != PromptStatus.OK) return;

        // 2) ずらし量（図面単位）
        PromptDoubleOptions pdo = new PromptDoubleOptions("\nずらし量（図面単位） <1.0>: ")
        {
            DefaultValue = 1.0,
            UseDefaultValue = true,
            AllowZero = false,
            AllowNegative = false
        };
        PromptDoubleResult pdr = ed.GetDouble(pdo);
        if (pdr.Status != PromptStatus.OK) return;
        double offset = pdr.Value;

        int totalMoved = 0;

        using (Transaction tr = db.TransactionManager.StartTransaction())
        {
            foreach (SelectedObject so in psr.Value)
            {
                if (so == null) continue;

                Entity ent = tr.GetObject(so.ObjectId, OpenMode.ForRead) as Entity;
                if (ent == null) continue;

                if (ent is Polyline pl)
                    totalMoved += ProcessLWPolyline(pl, offset);

                else if (ent is Polyline2d pl2d)
                    totalMoved += ProcessPolyline2d(pl2d, tr, offset);

                else if (ent is Polyline3d pl3d)
                    totalMoved += ProcessPolyline3d(pl3d, tr, offset);
            }

            tr.Commit();
        }

        ed.WriteMessage($"\n完了：合計 {totalMoved} 点を処理しました。");
    }

    // ---------- LWPOLYLINE ----------
    private static int ProcessLWPolyline(Polyline pl, double offset)
    {
        pl.UpgradeOpen();
        int n = pl.NumberOfVertices;
        int moved = 0;

        for (int i = 0; i < n - 1; i++)
        {
            Point2d p = pl.GetPoint2dAt(i);
            Point2d p1 = pl.GetPoint2dAt(i + 1);
            if (!SameX(p, p1)) continue;

            int j = i + 2;
            while (j < n && SameX(p1, pl.GetPoint2dAt(j))) j++;
            if (j >= n) continue;

            double dirX = Math.Sign(pl.GetPoint2dAt(j).X - p1.X);
            pl.SetPointAt(i + 1, new Point2d(p1.X + dirX * offset, p1.Y));
            moved++;
        }
        return moved;
    }

    // ---------- Polyline2d ----------
    private static int ProcessPolyline2d(Polyline2d pl2d, Transaction tr, double offset)
    {
        pl2d.UpgradeOpen();
        var verts = new List<Vertex2d>();
        foreach (ObjectId id in pl2d)
            verts.Add((Vertex2d)tr.GetObject(id, OpenMode.ForWrite));

        int n = verts.Count;
        int moved = 0;

        for (int i = 0; i < n - 1; i++)
        {
            Point2d p = To2d(verts[i].Position);
            Point2d p1 = To2d(verts[i + 1].Position);
            if (!SameX(p, p1)) continue;

            int j = i + 2;
            while (j < n && SameX(p1, To2d(verts[j].Position))) j++;
            if (j >= n) continue;

            double dirX = Math.Sign(To2d(verts[j].Position).X - p1.X);
            verts[i + 1].Position =
                new Point3d(p1.X + dirX * offset, p1.Y, verts[i + 1].Position.Z);
            moved++;
        }
        return moved;
    }

    // ---------- Polyline3d ----------
    private static int ProcessPolyline3d(Polyline3d pl3d, Transaction tr, double offset)
    {
        pl3d.UpgradeOpen();
        var verts = new List<PolylineVertex3d>();
        foreach (ObjectId id in pl3d)
            verts.Add((PolylineVertex3d)tr.GetObject(id, OpenMode.ForWrite));

        int n = verts.Count;
        int moved = 0;

        for (int i = 0; i < n - 1; i++)
        {
            Point2d p = To2d(verts[i].Position);
            Point2d p1 = To2d(verts[i + 1].Position);
            if (!SameX(p, p1)) continue;

            int j = i + 2;
            while (j < n && SameX(p1, To2d(verts[j].Position))) j++;
            if (j >= n) continue;

            double dirX = Math.Sign(To2d(verts[j].Position).X - p1.X);
            verts[i + 1].Position =
                new Point3d(p1.X + dirX * offset, p1.Y, verts[i + 1].Position.Z);
            moved++;
        }
        return moved;
    }

    private static Point2d To2d(Point3d p) => new Point2d(p.X, p.Y);

    // X座標のみ比較（Y方向の鉛直線検出）
    private static bool SameX(Point2d a, Point2d b, double tol = 1e-12)
        => Math.Abs(a.X - b.X) <= tol;
}
