using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text.RegularExpressions;
using GH_IO.Serialization;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Types;
using Grasshopper.Kernel.Data;
using Rhino;
using Rhino.DocObjects;
using Rhino.Geometry;
using static Grasshopper.Kernel.GH_ParamAccess;

namespace EnvelopeTools;

public sealed class Library : GH_AssemblyInfo
{
    public override Guid Id => new("2491f662-569c-5378-9e24-6a345cd1804b");
    public override string Name => "EnvelopeTools";
    public override string AuthorName => "EnvelopeTools contributors";
    public override string Description => "Geometry and attribute tools for parametric building envelopes in Rhino 9.";
}

public abstract class Adapter : UtilityComponent
{
    protected Adapter(string name, string nick, string description) : base(name, nick, description) { }
    protected sealed override void SolveInstance(IGH_DataAccess da)
    {
        try { Run(da); }
        catch (Exception err) { AddRuntimeMessage(GH_RuntimeMessageLevel.Error, err.Message); }
    }
    protected abstract void Run(IGH_DataAccess da);
    protected static bool Match(string text, string pattern)
    {
        if (string.IsNullOrEmpty(text)) return false;
        string match = "^" + Regex.Escape(pattern ?? "").Replace("\\*", ".*").Replace("\\?", ".") + "$";
        return Regex.IsMatch(text, match, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }
    protected static ObjectAttributes Extract(IGH_Goo goo)
    {
        object v = goo?.ScriptVariable();
        if (v is ObjectAttributes oa) return oa;
        if (v is RhinoObject ro) return ro.Attributes;
        var a = new ObjectAttributes();
        if (v is GeometryBase g)
        {
            NameValueCollection strings = g.GetUserStrings();
            foreach (string k in strings.AllKeys)
                if (!k.StartsWith(MetadataPrefix, StringComparison.Ordinal)) a.SetUserString(k, strings[k]);
            a.Name = strings[MetadataPrefix + "Name"];
            if (int.TryParse(strings[MetadataPrefix + "Color"], out int rgb)) a.ObjectColor = System.Drawing.Color.FromArgb(rgb);
            if (Enum.TryParse(strings[MetadataPrefix + "Source"], out ObjectColorSource src)) a.ColorSource = src;
            string layer = strings[MetadataPrefix + "Layer"];
            if (!string.IsNullOrEmpty(layer))
            {
                int index = RhinoDoc.ActiveDoc?.Layers.FindByFullPath(layer, -1) ?? -1;
                // Indices in external models have no meaning in the active document.
                if (index >= 0) a.LayerIndex = index;
                else a.SetUserString("__EnvelopeTools_v1__Layer", layer);
            }
        }
        return a;
    }
    protected const string MetadataPrefix = "__EnvelopeTools_v1__";
    protected static void ApplyMetadata(GeometryBase shape, ObjectAttributes attr, string layerPath = null)
    {
        foreach (string k in attr.GetUserStrings().AllKeys) shape.SetUserString(k, attr.GetUserString(k));
        layerPath ??= attr.GetUserString(MetadataPrefix + "Layer");
        if (layerPath == null && attr.LayerIndex >= 0 && attr.LayerIndex < RhinoDoc.ActiveDoc?.Layers.Count)
            layerPath = RhinoDoc.ActiveDoc.Layers[attr.LayerIndex]?.FullPath;
        if (!string.IsNullOrEmpty(layerPath)) shape.SetUserString(MetadataPrefix + "Layer", layerPath);
        if (!string.IsNullOrEmpty(attr.Name)) shape.SetUserString(MetadataPrefix + "Name", attr.Name);
        shape.SetUserString(MetadataPrefix + "Color", attr.ObjectColor.ToArgb().ToString());
        shape.SetUserString(MetadataPrefix + "Source", attr.ColorSource.ToString());
    }
    protected static IGH_Goo Wrap(GeometryBase g)
        => (IGH_Goo)GH_Convert.ToGeometricGoo(g) ?? new GH_ObjectWrapper(g);
    protected static List<string> Strings(IGH_DataAccess da, int i)
    {
        var result = new List<string>();
        da.GetDataList(i, result);
        return result;
    }
    protected static int PairCount(List<string> k, List<string> v)
        => k.Count == 0 || v.Count == 0 ? 0 : Math.Max(k.Count, v.Count);
    protected static string At(List<string> list, int i) => list[Math.Min(i, list.Count - 1)];
    protected static bool Matches(ObjectAttributes a, List<string> keys, List<string> values, int i)
        => Match(a.GetUserString(At(keys, i)), At(values, i));
}

public class AttributesBuilder : Adapter
{
    public AttributesBuilder() : base("Envelope Attributes", "Att", "Build an attribute record from matched user text pairs.") { }
    public override Guid ComponentGuid => new("5bea70a1-55a2-5161-8888-02b077b6db29");
    protected override void RegisterInputParams(GH_InputParamManager p)
    {
        p.AddTextParameter("Keys", "K", "User keys", list); p[0].Optional = true;
        p.AddTextParameter("Values", "V", "User values", list); p[1].Optional = true;
    }
    protected override void RegisterOutputParams(GH_OutputParamManager p)
        => p.AddGenericParameter("Attributes", "A", "Object attributes", item);
    protected override void Run(IGH_DataAccess da)
    {
        var keys = Strings(da, 0); var values = Strings(da, 1);
        var a = new ObjectAttributes();
        for (int i = 0; i < PairCount(keys, values); i++)
            if (!string.IsNullOrEmpty(At(keys, i))) a.SetUserString(At(keys, i), At(values, i));
        da.SetData(0, new GH_ObjectWrapper(a));
        if (Params.Output.Count > 1) { da.SetDataList(1, keys); da.SetDataList(2, values); }
    }
}

public sealed class ExpandedAttributes : AttributesBuilder
{
    public override Guid ComponentGuid => new("2f18e778-34c7-5446-a909-d75871d1e4d4");
    protected override void RegisterOutputParams(GH_OutputParamManager p)
    {
        base.RegisterOutputParams(p);
        p.AddTextParameter("Keys", "K", "User keys", list);
        p.AddTextParameter("Values", "V", "User text", list);
    }
}

public sealed class UserValue : Adapter
{
    public UserValue() : base("Get User Value", "GetUV", "Extract a value for each user key.") { }
    public override Guid ComponentGuid => new("a7d7b454-9748-570a-9ca7-9dc055b028db");
    protected override void RegisterInputParams(GH_InputParamManager p)
    { p.AddGenericParameter("Geometry", "G", "Geometry or attributes", item); p.AddTextParameter("Key", "K", "Requested keys", list); }
    protected override void RegisterOutputParams(GH_OutputParamManager p) => p.AddTextParameter("Values", "V", "User text", item);
    protected override void Run(IGH_DataAccess da)
    {
        IGH_Goo g = null; if (!da.GetData(0, ref g)) return;
        var a = Extract(g);
        var keys = Strings(da, 1);
        if (keys.Count == 1) da.SetData(0, a.GetUserString(keys[0]));
        else da.SetDataList(0, keys.Select(k => a.GetUserString(k)));
    }
}

public sealed class AllKeys : Adapter
{
    public AllKeys() : base("Get All Keys/Values", "GetKV", "Read user text as ordered pairs.") { }
    public override Guid ComponentGuid => new("54261360-2e7a-5398-a91d-e8b03fb59559");
    protected override void RegisterInputParams(GH_InputParamManager p) => p.AddGenericParameter("Attributes or Attributed Geometry", "A", "Source", item);
    protected override void RegisterOutputParams(GH_OutputParamManager p)
    { p.AddTextParameter("Keys", "K", "Keys", list); p.AddTextParameter("Values", "V", "Values", list); p.AddTextParameter("BakeName", "B", "Bake name", list); }
    protected override void Run(IGH_DataAccess da)
    {
        IGH_Goo g = null; if (!da.GetData(0, ref g)) return;
        var strings = Extract(g).GetUserStrings();
        var keys = strings.AllKeys.Where(k => !k.StartsWith(MetadataPrefix, StringComparison.Ordinal)).ToArray();
        da.SetDataList(0, keys);
        da.SetDataList(1, keys.Select(k => strings[k]));
        da.SetDataList(2, new[] { strings["BakeName"] ?? "" });
    }
}

public sealed class Attach : Adapter
{
    public Attach() : base("Attach Attributes", "AttAtt", "Copy user text onto duplicate geometry.") { }
    public override Guid ComponentGuid => new("de35f666-00cd-5edf-91f6-9746576a6322");
    protected override void RegisterInputParams(GH_InputParamManager p)
    { p.AddGenericParameter("Geometry", "G", "Base geometry", item); p.AddGenericParameter("Attributes", "A", "User text", item); }
    protected override void RegisterOutputParams(GH_OutputParamManager p) => p.AddGenericParameter("Attributed Geometry", "AG", "Geometry with user text", item);
    protected override void Run(IGH_DataAccess da)
    {
        IGH_Goo g = null, a = null; if (!da.GetData(0, ref g) || !da.GetData(1, ref a)) return;
        var geometry = g.ScriptVariable() switch
        {
            GeometryBase r => r.Duplicate(),
            Line l => new LineCurve(l),
            Polyline pl => new PolylineCurve(pl),
            Arc a1 => new ArcCurve(a1),
            Circle c => new ArcCurve(c),
            Point3d pt => new Rhino.Geometry.Point(pt),
            Box b => b.ToBrep(),
            _ => null
        };
        if (geometry == null) throw new ArgumentException("Cannot attach user text to " + g.TypeName);
        var attr = Extract(a);
        // The wall schedule assigns one Inside/Outside thickness per sheet.
        // Boolean results can inherit the generator's "name" string, doubling
        // the key count and breaking positional matching in the finish filters.
        var keys = attr.GetUserStrings().AllKeys;
        if (keys.Length == 1 && (keys[0].StartsWith("Inside", StringComparison.Ordinal) ||
           keys[0].StartsWith("Outside", StringComparison.Ordinal)))
            geometry.SetUserString("name", null);
        ApplyMetadata(geometry, attr);
        da.SetData(0, Wrap(geometry));
    }
}

public sealed class Detach : Adapter
{
    public Detach() : base("Detach Attributes", "DetAtt", "Separate geometry from its user text without modifying the input.") { }
    public override Guid ComponentGuid => new("7f856bea-0cf1-5749-9b9c-9d4d41723ac2");
    protected override void RegisterInputParams(GH_InputParamManager p) => p.AddGenericParameter("Geometry", "G", "Attributed geometry", item);
    protected override void RegisterOutputParams(GH_OutputParamManager p)
    { p.AddGenericParameter("Geometry", "G", "Clean geometry", item); p.AddGenericParameter("Attributes", "A", "Object attributes", item); }
    protected override void Run(IGH_DataAccess da)
    {
        IGH_Goo g = null; if (!da.GetData(0, ref g)) return;
        if (ModelAttributes.TryUnwrap(g, out var shape, out var attributes))
        {
            da.SetData(0, shape);
            da.SetData(1, new GH_ObjectWrapper(attributes));
            return;
        }
        var attr = Extract(g);
        if (g.ScriptVariable() is GeometryBase src)
        {
            var geometry = src.Duplicate();
            foreach (string k in geometry.GetUserStrings().AllKeys) geometry.SetUserString(k, null);
            da.SetData(0, Wrap(geometry));
        }
        else da.SetData(0, g);
        da.SetData(1, new GH_ObjectWrapper(attr));
    }
}

public sealed class AttributeFilter : Adapter
{
    public AttributeFilter() : base("Filter by User Attributes", "FilterAtt", "Filter attributed objects by key and wildcard value.") { }
    public override Guid ComponentGuid => new("11473ccc-c829-5d64-8490-6b3e2ba6c05f");
    protected override void RegisterInputParams(GH_InputParamManager p)
    { p.AddTextParameter("Key", "K", "User keys", list); p.AddTextParameter("Val", "V", "User text", list); p.AddGenericParameter("Attributes", "A", "Objects", list); }
    protected override void RegisterOutputParams(GH_OutputParamManager p) => p.AddGenericParameter("Geometry", "G", "Filtered objects", tree);
    protected override void Run(IGH_DataAccess da)
    {
        var keys = Strings(da, 0); var vals = Strings(da, 1); var data = new List<IGH_Goo>();
        if (!da.GetDataList(2, data)) return;
        var result = new GH_Structure<IGH_Goo>();
        var attrs = data.Select(Extract).ToList();
        for (int i = 0; i < PairCount(keys, vals); i++)
        {
            GH_Path path = da.ParameterTargetPath(0).AppendElement(i);
            result.EnsurePath(path);
            for (int j = 0; j < data.Count; j++) if (Matches(attrs[j], keys, vals, i)) result.Append(data[j], path);
        }
        da.SetDataTree(0, result);
    }
}

public sealed class CleanParallel : Adapter
{
    private bool removeEmpty;
    public CleanParallel() : base("Clean Parallel", "CleanP", "Remove null primary items and their parallel partners, retaining branch paths.") { }
    public override Guid ComponentGuid => new("9f6367fa-3e04-5fb5-b4b9-d5749b8ff464");
    public override bool Read(GH_IReader r) { r.TryGetBoolean("removeEmpty", ref removeEmpty); return base.Read(r); }
    public override bool Write(GH_IWriter w) { w.SetBoolean("removeEmpty", removeEmpty); return base.Write(w); }
    protected override void RegisterInputParams(GH_InputParamManager p)
    { p.AddGenericParameter("Primary Data", "P", "Primary", tree); p.AddGenericParameter("Secondary Data 1", "1", "Parallel data", tree); p[1].Optional = true; }
    protected override void RegisterOutputParams(GH_OutputParamManager p)
    { p.AddGenericParameter("Primary Data", "P", "Cleaned primary", tree); p.AddGenericParameter("Secondary Data 1", "1", "Parallel data", tree); }
    protected override void Run(IGH_DataAccess da)
    {
        if (!da.GetDataTree(0, out GH_Structure<IGH_Goo> data)) return;
        da.GetDataTree(1, out GH_Structure<IGH_Goo> other);
        var primary = new GH_Structure<IGH_Goo>(); var parallel = new GH_Structure<IGH_Goo>();
        for (int i = 0; i < data.PathCount; i++)
        {
            var path = data.Paths[i]; var first = data.Branches[i];
            var second = other?.PathCount > 0 ? other.Branches[Math.Min(i, other.PathCount - 1)] : null;
            if (!removeEmpty) { primary.EnsurePath(path); parallel.EnsurePath(path); }
            for (int j = 0; j < first.Count; j++)
            {
                if (first[j] == null || !first[j].IsValid) continue;
                primary.Append(first[j], path);
                if (second?.Count > 0) parallel.Append(second[Math.Min(j, second.Count - 1)], path);
            }
        }
        da.SetDataTree(0, primary); da.SetDataTree(1, parallel);
    }
}

public sealed class SkylightClosure : Adapter
{
    public SkylightClosure() : base("Close Skylight", "Close", "Cap a planar rim, or close the six-edge skylight rim with two ruled panels.") { }
    public override Guid ComponentGuid => new("58ea7968-5635-59cf-8942-98766721c52a");
    protected override void RegisterInputParams(GH_InputParamManager p) => p.AddBrepParameter("Brep", "B", "Brep to close", item);
    protected override void RegisterOutputParams(GH_OutputParamManager p) => p.AddBrepParameter("Brep", "B", "Closed Brep", item);
    protected override void Run(IGH_DataAccess da)
    {
        Brep original = null;
        if (!da.GetData(0, ref original)) return;
        var tol = RhinoDoc.ActiveDoc.ModelAbsoluteTolerance;
        var body = original.IsSolid ? original.DuplicateBrep() : original.CapPlanarHoles(tol) ?? original.DuplicateBrep();
        if (!body.IsSolid)
        {
            var edges = body.Edges.Where(e => e.Valence == EdgeAdjacency.Naked).ToArray();
            if (edges.Length != 6) throw new ArgumentException("Expected a six-edge skylight opening.");
            // The north and south profiles each have a flat segment and a sloping return.
            var profiles = edges.Where(e => Math.Abs(e.PointAtStart.X - e.PointAtEnd.X) > tol)
                              .OrderBy(e => e.GetBoundingBox(true).Center.X).ToArray();
            if (profiles.Length != 4) throw new ArgumentException("Expected two mirrored skylight rim profiles.");
            var fragments = new List<Brep> { body };
            for (int i = 0; i < 4; i += 2)
            {
                var a = profiles[i].DuplicateCurve(); var b = profiles[i + 1].DuplicateCurve();
                if (a.PointAtStart.X > a.PointAtEnd.X) a.Reverse();
                if (b.PointAtStart.X > b.PointAtEnd.X) b.Reverse();
                if (Math.Abs(a.PointAtStart.X - b.PointAtStart.X) > tol ||
                   Math.Abs(a.PointAtEnd.X - b.PointAtEnd.X) > tol ||
                   Math.Abs(a.PointAtStart.Z - b.PointAtStart.Z) > tol ||
                   Math.Abs(a.PointAtEnd.Z - b.PointAtEnd.Z) > tol)
                    throw new ArgumentException("The opposing skylight edges are no longer aligned.");
                var panel = NurbsSurface.CreateRuledSurface(a, b);
                if (panel == null) throw new ArgumentException("Could not span the skylight rim.");
                fragments.Add(panel.ToBrep());
            }
            var result = Brep.JoinBreps(fragments, tol);
            if (result?.Length != 1) throw new ArgumentException("Could not join the skylight closure.");
            body = result[0];
        }
        if (!body.IsSolid || !body.IsValid) throw new ArgumentException("Invalid skylight closure.");
        if (body.SolidOrientation == BrepSolidOrientation.Inward) body.Flip();
        da.SetData(0, body);
    }
}

public sealed class OrderedProfiles : Adapter
{
    public OrderedProfiles() : base("Join End Profiles", "Join", "Join each edge set, then match north with north and south with south before lofting.") { }
    public override Guid ComponentGuid => new("7d59fbb6-56cf-5840-8fcb-dac069373fe1");
    protected override void RegisterInputParams(GH_InputParamManager p)
    { p.AddCurveParameter("Curves", "C", "End profile segments", list); p.AddBooleanParameter("Preserve", "P", "Preserve input directions", item, false); }
    protected override void RegisterOutputParams(GH_OutputParamManager p) => p.AddCurveParameter("Curves", "C", "Joined profiles sorted by northing", list);
    protected override void Run(IGH_DataAccess da)
    {
        var curves = new List<Curve>(); bool preserve = false;
        if (!da.GetDataList(0, curves)) return;
        da.GetData(1, ref preserve);
        var joined = Curve.JoinCurves(curves, RhinoDoc.ActiveDoc.ModelAbsoluteTolerance, preserve)
                        .OrderByDescending(x => x.GetBoundingBox(true).Center.Y).ToArray();
        if (joined.Length != 2) throw new ArgumentException("Expected a north and a south profile in this offset branch.");
        foreach (var curve in joined)
            if (curve.PointAtStart.X > curve.PointAtEnd.X) curve.Reverse();
        da.SetDataList(0, joined);
    }
}

/// <summary>
/// Use the original open Normal settings without splitting at tangent transitions.
/// This avoids artificial seams when Rhino offsets the two skylight end panels.
/// </summary>
public sealed class EndPanelLoft : Adapter
{
    public EndPanelLoft() : base("Loft End Panel", "Loft",
        "Unsplit normal loft of two end profiles. Open, no adjustment, no rebuild or refit.")
    { }
    public override Guid ComponentGuid => new("3cd56e8b-05a4-5f62-ab42-77bedc87d7b7");
    protected override void RegisterInputParams(GH_InputParamManager p) =>
        p.AddCurveParameter("Curves", "C", "Two matching profiles from one end of the skylight", list);
    protected override void RegisterOutputParams(GH_OutputParamManager p) =>
        p.AddBrepParameter("Loft", "L", "Single-face end panel", list);
    protected override void Run(IGH_DataAccess da)
    {
        var profiles = new List<Curve>();
        if (!da.GetDataList(0, profiles)) return;
        if (profiles.Count != 2 || profiles.Any(c => c == null || !c.IsValid || c.IsClosed))
            throw new ArgumentException("Provide two open, valid profiles for each skylight end.");
        var result = Brep.CreateFromLoft(profiles, Point3d.Unset, Point3d.Unset, LoftType.Normal, false);
        if (result == null || result.Length != 1 || result[0] == null || !result[0].IsValid || result[0].Faces.Count != 1)
            throw new ArgumentException("The paired skylight profiles could not form a single valid end face.");
        da.SetDataList(0, result);
    }
}
