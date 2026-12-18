using System;
using System.Collections.Generic;
using System.Linq;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Data;
using Grasshopper.Kernel.Types;
using Rhino;
using Rhino.Geometry;
using static Grasshopper.Kernel.GH_ParamAccess;

namespace EnvelopeTools;

public sealed class FitTrim : Adapter
{
    public FitTrim() : base("Check Tech Strip Width", "FitTrim",
        "Skip only straight-edged strips that cannot fit a two-sided XY inset. Keep the original paths.")
    { }
    public override Guid ComponentGuid => new("c8cccd0d-7fef-56be-9ba5-def2caaa6d57");
    protected override void RegisterInputParams(GH_InputParamManager p)
    {
        p.AddBrepParameter("Breps", "B", "Joined strip faces before the body and cutter split", tree);
        p.AddNumberParameter("Distance", "D", "Signed inward offset in model units", item);
    }
    protected override void RegisterOutputParams(GH_OutputParamManager p) =>
        p.AddBrepParameter("Breps", "B", "Faces eligible for the existing inset operation", tree);

    private static bool Collapses(Brep strip, double d)
    {
        if (d >= 0 || strip == null || !strip.IsValid || strip.Vertices.Count < 3 || strip.Edges.Count < 3)
            return false;
        // The next components project to World XY. The underlying surfaces may be
        // much wider than the trimmed region. Straight trims are bounded by vertices.
        double eps = RhinoMath.ZeroTolerance;
        if (strip.Edges.Any(e => !e.IsLinear(eps))) return false;
        var pts = strip.Vertices.Select(v => v.Location).ToArray();
        double dx = pts.Max(v => v.X) - pts.Min(v => v.X);
        double dy = pts.Max(v => v.Y) - pts.Min(v => v.Y);
        return Math.Min(dx, dy) + 2 * eps < -2 * d;
    }
    protected override void Run(IGH_DataAccess da)
    {
        double d = 0;
        if (!da.GetDataTree(0, out GH_Structure<GH_Brep> input) || !da.GetData(1, ref d)) return;
        if (!RhinoMath.IsValidDouble(d)) throw new ArgumentException("Invalid tech strip inset distance.");
        var result = new GH_Structure<GH_Brep>();
        var skipped = new List<string>();
        for (int i = 0; i < input.PathCount; i++)
        {
            var path = input.Paths[i];
            var branch = input.Branches[i];
            if (branch.Count == 1 && Collapses(branch[0]?.Value, d))
                skipped.Add(path.ToString());
            else
                result.AppendRange(branch, path);
        }
        if (skipped.Count > 0)
        {
            AddRuntimeMessage(GH_RuntimeMessageLevel.Warning,
                $"Skipped {skipped.Count} profiles narrower than the two insets ({-2 * d:G6} model units total). " +
                $"Affected paths {string.Join(", ", skipped.Take(30))}" + (skipped.Count > 30 ? " …" : "."));
        }
        da.SetDataTree(0, result);
    }
}
