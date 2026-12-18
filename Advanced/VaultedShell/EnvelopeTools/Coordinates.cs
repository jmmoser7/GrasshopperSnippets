using System;
using System.Collections.Generic;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Types;
using Rhino;
using Rhino.Geometry;

namespace EnvelopeTools;

/// <summary>Report a coordinate, direction, or extent along one world axis.</summary>
public abstract class Axis : UtilityComponent
{
    private readonly int coordinate;
    private static readonly Vector3d[] World = { Vector3d.XAxis, Vector3d.YAxis, Vector3d.ZAxis };

    protected Axis(int index) : base("Axis " + "XYZ"[index], "XYZ"[index].ToString(),
        "Read a coordinate, plane axis, interval length, or geometry extent. A scalar scales the axis.")
        => coordinate = index;

    protected override void RegisterInputParams(GH_InputParamManager p)
    {
        p.AddGenericParameter("Input", "d", "Leave unconnected for the unit vector.", GH_ParamAccess.item);
        p[0].Optional = true;
    }
    protected override void RegisterOutputParams(GH_OutputParamManager p)
        => p.AddGenericParameter("Result", "o", "Axis value or geometric extent.", GH_ParamAccess.item);

    protected override void SolveInstance(IGH_DataAccess da)
    {
        Vector3d axis = World[coordinate];
        if (Params.Input[0].SourceCount == 0)
        {
            da.SetData(0, axis);
            return;
        }
        IGH_Goo value = null;
        if (!da.GetData(0, ref value) || value == null) return;
        switch (value)
        {
            case GH_Point point:
                da.SetData(0, point.Value[coordinate]);
                return;
            case GH_Vector vector:
                da.SetData(0, vector.Value[coordinate]);
                return;
            case GH_Plane plane:
                da.SetData(0, coordinate == 0 ? plane.Value.XAxis :
                    coordinate == 1 ? plane.Value.YAxis : plane.Value.ZAxis);
                return;
            case GH_Interval domain:
                da.SetData(0, domain.Value.Length);
                return;
            case GH_Box box:
                da.SetData(0, coordinate == 0 ? box.Value.X :
                    coordinate == 1 ? box.Value.Y : box.Value.Z);
                return;
            case IGH_GeometricGoo shape:
                var bounds = shape.Boundingbox;
                if (bounds.IsValid)
                    da.SetData(0, new Interval(bounds.Min[coordinate], bounds.Max[coordinate]));
                return;
            default:
                if (GH_Convert.ToDouble(value, out double scale, GH_Conversion.Both))
                    da.SetData(0, axis * scale);
                else Report("Connect a point, vector, plane, interval, geometric object or number.");
                return;
        }
    }
}

public sealed class AxisX : Axis
{
    public AxisX() : base(0) { }
    public override Guid ComponentGuid => new("538eaadf-7677-56cf-bce6-f63fd2e7f4cb");
}
public sealed class AxisY : Axis
{
    public AxisY() : base(1) { }
    public override Guid ComponentGuid => new("48565b6a-9591-565d-a28e-84ef08374075");
}
public sealed class AxisZ : Axis
{
    public AxisZ() : base(2) { }
    public override Guid ComponentGuid => new("627d67be-3b9a-5661-a673-251875f684fe");
}

// These components use Grasshopper's saved ParameterData layout. Parameter
// counts are fixed after loading so canvas edits cannot invalidate the ports.
public abstract class SavedPorts : UtilityComponent, IGH_VariableParameterComponent
{
    protected SavedPorts(string name, string nick, string description) : base(name, nick, description) { }
    public bool CanInsertParameter(GH_ParameterSide side, int index) => false;
    public bool CanRemoveParameter(GH_ParameterSide side, int index) => false;
    public IGH_Param CreateParameter(GH_ParameterSide side, int index) => null;
    public bool DestroyParameter(GH_ParameterSide side, int index) => false;
    public void VariableParameterMaintenance() { }
}

public sealed class CurveLinearity : SavedPorts
{
    public CurveLinearity() : base("Curve Linearity", "Linear?", "Test curve deviation from its chord.") { }
    public override Guid ComponentGuid => new("f93e854b-edaf-51e9-812d-78bb46a7d86d");
    protected override void RegisterInputParams(GH_InputParamManager p)
    {
        p.AddCurveParameter("Curve", "C", "Source curve.", GH_ParamAccess.item);
        p.AddNumberParameter("Tolerance", "t", "Maximum deviation in model units.", GH_ParamAccess.item);
        p[1].Optional = true;
    }
    protected override void RegisterOutputParams(GH_OutputParamManager p)
        => p.AddBooleanParameter("Linear", "L", "True for a linear curve.", GH_ParamAccess.item);

    protected override void SolveInstance(IGH_DataAccess da)
    {
        Curve curve = null;
        if (!da.GetData(0, ref curve) || curve == null) return;
        double tolerance = RhinoDoc.ActiveDoc?.ModelAbsoluteTolerance ?? 0.001;
        if (Params.Input.Count > 1 && da.GetData(1, ref tolerance)) tolerance = Math.Abs(tolerance);
        da.SetData(0, curve.IsLinear(tolerance));
    }
}

public sealed class KinkBisectors : SavedPorts
{
    public KinkBisectors() : base("Kink Bisector Planes", "Bisect", "Create miter planes at consecutive curve joints.") { }
    public override Guid ComponentGuid => new("fb184439-7699-56ca-92cd-4ed720ed75e9");

    protected override void RegisterInputParams(GH_InputParamManager p)
        => p.AddGeometryParameter("Polycurve", "Pc", "Connected segments.", GH_ParamAccess.item);
    protected override void RegisterOutputParams(GH_OutputParamManager p)
        => p.AddPlaneParameter("Bisectors", "pl", "Miter planes in curve order.", GH_ParamAccess.list);

    private static Plane Joint(Curve a, Curve b)
    {
        Vector3d incoming = a.TangentAtEnd, outgoing = b.TangentAtStart;
        Vector3d difference = outgoing - incoming;
        Vector3d normal = Vector3d.CrossProduct(outgoing, incoming);
        if (!difference.Unitize() || !normal.Unitize()) return new Plane(a.PointAtEnd, incoming);
        return new Plane(a.PointAtEnd, difference, normal);
    }
    protected override void SolveInstance(IGH_DataAccess da)
    {
        Curve curve = null;
        if (!da.GetData(0, ref curve) || curve == null || !curve.IsValid) return;
        var segments = curve.DuplicateSegments();
        if (segments == null || segments.Length == 0) segments = new[] { curve };
        var planes = new List<Plane>();
        Plane[] ends = curve.IsClosed ? null :
            curve.GetPerpendicularFrames(new[] { curve.Domain.Min, curve.Domain.Max });
        // Anchor the first frame to a world-axis perpendicular. Rotate both
        // transported frames by the same in-plane angle to avoid introducing twist.
        var start = new Plane(curve.PointAtStart, curve.TangentAtStart);
        if (!curve.IsClosed) planes.Add(start);
        for (int i = 1; i < segments.Length; ++i)
            planes.Add(Joint(segments[i - 1], segments[i]));
        if (curve.IsClosed)
        {
            var seam = Joint(segments[^1], segments[0]);
            planes.Add(new Plane(seam.Origin, seam.XAxis, -seam.YAxis));
        }
        else if (ends?.Length == 2)
        {
            double c = start.XAxis * ends[0].XAxis;
            double s = start.XAxis * ends[0].YAxis;
            Vector3d x = c * ends[1].XAxis + s * ends[1].YAxis;
            Vector3d y = c * ends[1].YAxis - s * ends[1].XAxis;
            planes.Add(new Plane(curve.PointAtEnd, x, y));
        }
        else planes.Add(new Plane(curve.PointAtEnd, curve.TangentAtEnd));
        da.SetDataList(0, planes);
    }
}
