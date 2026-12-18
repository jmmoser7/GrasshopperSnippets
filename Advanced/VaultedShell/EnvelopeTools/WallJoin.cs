using System;
using System.Collections.Generic;
using System.Linq;
using Grasshopper.Kernel;
using Rhino;
using Rhino.Geometry;
using static Grasshopper.Kernel.GH_ParamAccess;

namespace EnvelopeTools;

public sealed class WallJoin : Adapter
{
    public WallJoin() : base("Join Wall Panels", "Join", "Join the envelope and close the two recognized skylight rim profiles.") { }
    public override Guid ComponentGuid => new("0726e510-1011-53c2-9a3f-91f2dd451d82");
    protected override void RegisterInputParams(GH_InputParamManager p) =>
        p.AddBrepParameter("Breps", "B", "Envelope and skylight faces", list);
    protected override void RegisterOutputParams(GH_OutputParamManager p)
    {
        p.AddBrepParameter("Breps", "B", "Joined envelope", list);
        p.AddBooleanParameter("Closed", "C", "Solid test", list);
    }
    protected override void Run(IGH_DataAccess da)
    {
        var parts = new List<Brep>();
        if (!da.GetDataList(0, parts)) return;
        var tol = RhinoDoc.ActiveDoc.ModelAbsoluteTolerance;
        var shells = Brep.JoinBreps(parts, tol);
        if (shells?.Length != 1)
            throw new ArgumentException("The roof and envelope must meet in one shell.");
        var body = shells[0];
        if (!body.IsSolid) body = Close(body, tol);
        if (!body.IsSolid || !body.IsValid)
            throw new ArgumentException("Check the wall/skylight intersection. The result is not a valid solid.");
        if (body.SolidOrientation == BrepSolidOrientation.Inward) body.Flip();
        da.SetDataList(0, new[] { body });
        da.SetDataList(1, new[] { body.IsSolid });
    }
    private static Brep Close(Brep body, double tol)
    {
        var edges = body.Edges.Where(e => e.Valence == EdgeAdjacency.Naked).ToArray();
        if (edges.Length == 4)
        {
            // The curved north and south trims are in one tilted plane.
            // A ruled patch here would introduce near-singular end tangents.
            var planeCap = body.CapPlanarHoles(tol);
            if (planeCap != null && planeCap.IsSolid && planeCap.IsValid) return planeCap;
            throw new ArgumentException("The four exposed roof edges do not bound a planar opening.");
        }
        if (edges.Length != 12)
            throw new ArgumentException("Unrecognized skylight opening. Check the envelope profile.");
        // On the stepped profile bridge the two parallel spans at the change in height.
        var pair = edges.Where(e => Math.Abs(e.PointAtEnd.X - e.PointAtStart.X) <= tol)
                        .Select(e => e.DuplicateCurve()).ToArray();
        if (pair.Length != 2) throw new ArgumentException("Expected paired skylight rails.");
        var a = pair[0];
        var b = pair[1];
        if (a.PointAtEnd.DistanceTo(b.PointAtStart) < a.PointAtEnd.DistanceTo(b.PointAtEnd)) b.Reverse();
        bool Aligned(Point3d p, Point3d q) => Math.Abs(p.X - q.X) <= tol &&
            Math.Abs(p.Y - q.Y) <= tol;
        if (!Aligned(a.PointAtStart, b.PointAtStart) || !Aligned(a.PointAtEnd, b.PointAtEnd))
            throw new ArgumentException("The two rim rails are no longer aligned.");
        var span = NurbsSurface.CreateRuledSurface(a, b);
        if (span == null || !span.IsValid) throw new ArgumentException("Could not build the rim surface.");
        var joined = Brep.JoinBreps(new[] { body, span.ToBrep() }, tol);
        if (joined?.Length != 1) throw new ArgumentException("The rim surface could not be joined.");
        var shell = joined[0];
        if (shell.IsSolid) return shell;
        // Close the small end returns on the two parallel planes.
        var loops = Curve.JoinCurves(shell.DuplicateNakedEdgeCurves(true, true), tol);
        var panels = new List<Brep> { shell };
        foreach (var loop in loops)
        {
            if (!loop.IsClosed || !loop.TryGetPlane(out Plane plane, tol))
                throw new ArgumentException("Open or nonplanar return at the skylight.");
            // At the fillet two edges meet tangentially. A trimmed plane
            // there can report a valid Brep but fail mass calculations.
            var bounds = loop.GetBoundingBox(true);
            double x = a.PointAtStart.X;
            bool atSpan = x >= bounds.Min.X - tol && x <= bounds.Max.X + tol;
            var cap = atSpan ? Brep.CreateTrimmedPlane(plane, loop) :
                Brep.CreateEdgeSurface(loop.DuplicateSegments());
            if (cap == null || !cap.IsValid) throw new ArgumentException("Could not close a skylight return.");
            panels.Add(cap);
        }
        var solid = Brep.JoinBreps(panels, tol);
        if (solid?.Length != 1) throw new ArgumentException("Disconnected return surface at the skylight.");
        return solid[0];
    }
}
