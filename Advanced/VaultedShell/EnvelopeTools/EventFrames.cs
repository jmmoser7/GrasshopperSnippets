using System;
using System.Linq;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Data;
using Grasshopper.Kernel.Types;
using Rhino.Geometry;
using static Grasshopper.Kernel.GH_ParamAccess;

namespace EnvelopeTools;

// Curve | Curve appends an event branch to the original curve path.
// A sequential zip loses that relationship when a rail is hit more than once.
public sealed class EventFrames : Adapter
{
    public EventFrames() : base("Frames at Curve Intersections", "PFrame",
        "Evaluate each intersection on the parent curve and preserve its event path.")
    { }
    public override Guid ComponentGuid => new("8f7918a3-fea5-5f0a-8586-346245496165");

    protected override void RegisterInputParams(GH_InputParamManager p)
    {
        p.AddCurveParameter("Curve", "C", "One source curve at each parent path", tree);
        p.AddNumberParameter("Parameter", "t", "Curve A parameters from Curve | Curve", tree);
    }
    protected override void RegisterOutputParams(GH_OutputParamManager p) =>
        p.AddPlaneParameter("Frame", "F", "Perpendicular frame on the matching parent curve", tree);

    protected override void Run(IGH_DataAccess da)
    {
        if (!da.GetDataTree(0, out GH_Structure<GH_Curve> curves) ||
           !da.GetDataTree(1, out GH_Structure<GH_Number> events)) return;
        var frames = new GH_Structure<GH_Plane>();
        int failed = 0;
        for (int i = 0; i < events.PathCount; ++i)
        {
            var path = events.Paths[i];
            frames.EnsurePath(path);
            var parent = path.Length > 1 ? new GH_Path(path.Indices.Take(path.Length - 1).ToArray()) : path;
            int index = curves.Paths.IndexOf(parent);
            if (index < 0) index = curves.Paths.IndexOf(path);
            var branch = index >= 0 ? curves.Branches[index] : null;
            Curve curve = branch?.Count == 1 ? branch[0]?.Value : null;
            foreach (var value in events.Branches[i])
            {
                if (curve != null && value != null && value.IsValid && curve.Domain.IncludesParameter(value.Value)
                    && curve.PerpendicularFrameAt(value.Value, out Plane frame) && frame.IsValid)
                    frames.Append(new GH_Plane(frame), path);
                else
                {
                    frames.Append(null, path);
                    ++failed;
                }
            }
        }
        if (failed > 0) AddRuntimeMessage(GH_RuntimeMessageLevel.Warning,
            $"{failed} events could not be matched to a valid parent curve and parameter.");
        da.SetDataTree(0, frames);
    }
}
