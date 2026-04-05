// Minimal stubs for Autodesk.AutoCAD namespaces used by Class1.cs.
// These stubs allow compilation in environments without AutoCAD references.
#if INCLUDE_AUTOCAD_STUBS

using System;
using System.Collections.Generic;

namespace Autodesk.AutoCAD.ApplicationServices
{
    public static class Application { public static DocumentManager DocumentManager { get; } = new DocumentManager(); }
    public class DocumentManager { public Document MdiActiveDocument { get; } = new Document(); }
    public class Document { public EditorInput.Editor Editor { get; } = new EditorInput.Editor(); public DatabaseServices.Database Database { get; } = new DatabaseServices.Database(); }
}

namespace Autodesk.AutoCAD.EditorInput
{
    public enum PromptStatus { OK, Cancel }
    public class PromptEntityOptions { public PromptEntityOptions(string m) { } public void SetRejectMessage(string m) { } public void AddAllowedClass(Type t, bool e) { } }
    public class PromptEntityResult { public PromptStatus Status { get; set; } public DatabaseServices.ObjectId ObjectId { get; set; } }
    public class PromptSelectionResult { public PromptStatus Status { get; set; } public SelectionSet Value { get; set; } }
    public class SelectionSet : IEnumerable<SelectedObject> { public SelectedObject[] Value { get; set; } public IEnumerator<SelectedObject> GetEnumerator() => ((IEnumerable<SelectedObject>)(Value ?? Array.Empty<SelectedObject>())).GetEnumerator(); System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator(); }
    public class SelectedObject { public DatabaseServices.ObjectId ObjectId { get; set; } }
    public class Editor { public void WriteMessage(string m) { } public PromptEntityResult GetEntity(PromptEntityOptions p) => new PromptEntityResult { Status = PromptStatus.OK }; public PromptSelectionResult SelectCrossingPolygon(Geometry.Point3dCollection pts) => new PromptSelectionResult { Status = PromptStatus.OK, Value = new SelectionSet { Value = new SelectedObject[0] } }; }
}

namespace Autodesk.AutoCAD.DatabaseServices
{
    public class ObjectId { }
    public enum OpenMode { ForRead, ForWrite }
    public class Database { public TransactionManager TransactionManager { get; } = new TransactionManager(); }
    public class TransactionManager { public Transaction StartTransaction() => new Transaction(); }
    public class Transaction : IDisposable { public object GetObject(ObjectId id, OpenMode mode) => null; public void Commit() { } public void Dispose() { } }
    public abstract class Entity { public string Layer { get; set; } }
    public class Polyline : Entity { public int NumberOfVertices { get; set; } public bool Closed { get; set; } public double Area { get; set; } public Geometry.Point3d GetPoint3dAt(int i) => new Geometry.Point3d(); }
    public class Hatch : Entity { public double Area { get; set; } }
    public class Region : Entity { public double Area { get; set; } }
    public class MPolygon : Entity { public double Area { get; set; } }
    public abstract class Curve : Entity { public double EndParam { get; set; } public double GetDistanceAtParameter(double p) => 0; }
    public class Table : Entity { public TableRows Rows { get; } = new TableRows(); public TableColumns Columns { get; } = new TableColumns(); public TableCellCollection Cells { get; } = new TableCellCollection(); }
    public class TableRows { public int Count { get; set; } }
    public class TableColumns { public int Count { get; set; } }
    public class TableCellCollection { private readonly Dictionary<(int, int), TableCell> _cells = new(); public TableCell this[int r, int c] { get { var key = (r, c); if (!_cells.ContainsKey(key)) _cells[key] = new TableCell(); return _cells[key]; } } }
    public class TableCell { public string TextString { get; set; } }
}

namespace Autodesk.AutoCAD.Geometry { public class Point3d { } public class Point3dCollection : List<Point3d> { } }

namespace Autodesk.AutoCAD.Runtime 
{ 
    [AttributeUsage(AttributeTargets.Method)] public class CommandMethodAttribute : Attribute { public CommandMethodAttribute(string name) { } } 
    [AttributeUsage(AttributeTargets.Assembly)] public class ExtensionApplicationAttribute : Attribute { public ExtensionApplicationAttribute(Type t) { } } 
    [AttributeUsage(AttributeTargets.Assembly)] public class CommandClassAttribute : Attribute { public CommandClassAttribute(Type t) { } } 
}

namespace Autodesk.AutoCAD.ApplicationServices { public interface IExtensionApplication { void Initialize(); void Terminate(); } }

#endif
