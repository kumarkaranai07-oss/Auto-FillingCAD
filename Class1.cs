using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using System.Collections.Generic;

#nullable disable

// Tell AutoCAD to scan this assembly for commands
[assembly: ExtensionApplication(typeof(AutoPopulatePlugin.MyPlugin))]
[assembly: CommandClass(typeof(AutoPopulatePlugin.AutoPopulateAdvanced))]

namespace AutoPopulatePlugin
{
    // Required: IExtensionApplication tells AutoCAD this is a valid plugin
    public class MyPlugin : IExtensionApplication
    {
        public void Initialize()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            doc?.Editor.WriteMessage("\n✅ AutoPopulate Plugin Loaded. Type AUTOPOPULATE_PRO to run.\n");
        }

        public void Terminate() { }
    }

    public class AutoPopulateAdvanced
    {
        private static readonly Dictionary<string, (int row, string type)> LayerMapping = new()
        {
            { "Property Boundary",      (1, "area")   },
            { "Lease area",             (2, "area")   },
            { "TOTAL LOD",              (3, "area")   },
            { "Fence",                  (4, "area")   },
            { "Fence_LENGTH",           (5, "length") },
            { "ARRAY BOUNDARY",         (6, "area")   },
            { "Road",                   (7, "area")   },
            { "C-ROAD-CNTR-OLD-LAYOUT", (8, "length") },
            { "TREE CLEARING AREA",     (9, "area")   },
            { "Staging Area",           (10, "area")  },
            { "2. MV Gen Tie Line",     (11, "length")},
        };

        [CommandMethod("AUTOPOPULATE_PRO")]
        public void AutoPopulatePro()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            Database db = doc.Database;

            try
            {
                // Step 1: Select Drawing Area boundary
                var peo = new PromptEntityOptions("\nSelect Drawing Area boundary polyline: ");
                peo.SetRejectMessage("\nMust be a polyline.");
                peo.AddAllowedClass(typeof(Polyline), true);
                var boundaryResult = ed.GetEntity(peo);
                if (boundaryResult.Status != PromptStatus.OK) return;

                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    Polyline boundary = tr.GetObject(boundaryResult.ObjectId, OpenMode.ForRead) as Polyline;
                    if (boundary == null || !boundary.Closed)
                    {
                        ed.WriteMessage("\nPolyline must be closed. Aborting.");
                        return;
                    }

                    // Step 2: Select all entities inside boundary
                    var pts = new Point3dCollection();
                    for (int i = 0; i < boundary.NumberOfVertices; i++)
                        pts.Add(boundary.GetPoint3dAt(i));

                    var selResult = ed.SelectCrossingPolygon(pts);
                    if (selResult.Status != PromptStatus.OK)
                    {
                        ed.WriteMessage("\nNo entities found inside boundary.");
                        return;
                    }

                    // Step 3: Find table inside boundary
                    Table table = null;
                    foreach (SelectedObject so in selResult.Value)
                    {
                        if (tr.GetObject(so.ObjectId, OpenMode.ForRead) is Table t)
                        {
                            table = tr.GetObject(so.ObjectId, OpenMode.ForWrite) as Table;
                            break;
                        }
                    }

                    if (table == null)
                    {
                        ed.WriteMessage("\nNo table found inside boundary.");
                        return;
                    }

                    ed.WriteMessage($"\nTable found: {table.Rows.Count} rows x {table.Columns.Count} cols");

                    // Step 4: Accumulate area and length per layer
                    var areaAccum = new Dictionary<string, double>();
                    var lengthAccum = new Dictionary<string, double>();

                    foreach (SelectedObject so in selResult.Value)
                    {
                        if (tr.GetObject(so.ObjectId, OpenMode.ForRead) is not Entity ent) continue;
                        if (ent is Table) continue;

                        string layer = ent.Layer;

                        double area = GetArea(ent);
                        if (area > 0)
                        {
                            areaAccum.TryAdd(layer, 0);
                            areaAccum[layer] += area;
                        }

                        double length = GetLength(ent);
                        if (length > 0)
                        {
                            string lKey = layer == "Fence" ? "Fence_LENGTH" : layer;
                            lengthAccum.TryAdd(lKey, 0);
                            lengthAccum[lKey] += length;
                        }
                    }

                    // Debug output
                    foreach (var kv in areaAccum)
                        ed.WriteMessage($"\nAREA  '{kv.Key}' = {kv.Value:F3}");
                    foreach (var kv in lengthAccum)
                        ed.WriteMessage($"\nLENGTH '{kv.Key}' = {kv.Value:F3}");

                    // Step 5: Write to table
                    int written = 0;
                    foreach (var kvp in LayerMapping)
                    {
                        string key = kvp.Key;
                        int row = kvp.Value.row;
                        string type = kvp.Value.type;

                        bool found = type == "area"
                            ? areaAccum.TryGetValue(key, out double v)
                            : lengthAccum.TryGetValue(key, out v);

                        if (found && row < table.Rows.Count)
                        {
                            table.Cells[row, 1].TextString = v.ToString("F3");
                            written++;
                        }
                    }

                    tr.Commit();
                    ed.WriteMessage($"\n✅ Done. {written} value(s) written to table.");
                }
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage($"\n❌ ERROR: {ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private static double GetArea(Entity ent)
        {
            if (ent is Polyline pl && pl.Closed) return pl.Area;
            if (ent is Hatch h) return h.Area;
            if (ent is Region r) return r.Area;
            return 0;
        }

        private static double GetLength(Entity ent)
        {
            if (ent is Curve c)
                return c.GetDistanceAtParameter(c.EndParam);
            return 0;
        }
    }
}