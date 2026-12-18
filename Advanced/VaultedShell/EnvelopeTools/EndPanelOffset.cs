using System;
using System.Linq;
using Grasshopper.Kernel;
using Rhino;
using Rhino.Geometry;

namespace EnvelopeTools
{
    public sealed class EndPanelOffset : UtilityComponent
    {
        public EndPanelOffset() : base("Offset End Panels", "BrepOffset",
            "Offset a trimmed face or polysurface. Both Sides offsets to either side of the source.")
        { }
        public override Guid ComponentGuid => new Guid("b67e2cd0-7ec9-53be-a771-8ac5828ef02f");

        protected override void RegisterInputParams(GH_InputParamManager p)
        {
            p.AddBrepParameter("Brep", "B", "Source Brep", GH_ParamAccess.item);
            p.AddNumberParameter("Distance", "D", "Signed offset distance", GH_ParamAccess.item, 1.0);
            p.AddBooleanParameter("Solid", "S", "Close between the two surfaces", GH_ParamAccess.item, false);
            p.AddBooleanParameter("Both Sides", "B", "Use opposite offsets", GH_ParamAccess.item, false);
            p.AddBooleanParameter("Extend Corners", "C", "Extend the adjoining offset faces", GH_ParamAccess.item, true);
            p.AddBooleanParameter("MergeFaces", "M", "Merge coplanar faces", GH_ParamAccess.item, false);
        }
        protected override void RegisterOutputParams(GH_OutputParamManager p) =>
            p.AddBrepParameter("Brep", "B", "Offset geometry", GH_ParamAccess.list);

        protected override void SolveInstance(IGH_DataAccess da)
        {
            Brep source = null;
            double distance = 1.0;
            bool solid = false, both = false, extend = true, merge = false;
            if (!da.GetData(0, ref source) || !da.GetData(1, ref distance) ||
                !da.GetData(2, ref solid) || !da.GetData(3, ref both) ||
                !da.GetData(4, ref extend) || !da.GetData(5, ref merge)) return;
            if (source == null || source.Faces.Count == 0 || !source.IsValid || !RhinoMath.IsValidDouble(distance))
            {
                Report("An invalid Brep or distance reached Offset Brep.");
                return;
            }
            var tol = RhinoDoc.ActiveDoc?.ModelAbsoluteTolerance ?? 0.001;
            if (Math.Abs(distance) < RhinoMath.ZeroTolerance)
            {
                da.SetDataList(0, new[] { source.DuplicateBrep() });
                return;
            }

            Brep[] result;
            if (source.Faces.Count == 1)
            {
                // This bypasses the general multi-surface intersection algorithm.
                // Retain trimmed edges and the orientation of reversed faces.
                var face = source.Faces[0];
                double d = distance;
                if (both && !solid)
                {
                    result = new[] {
                        Brep.CreateFromOffsetFace(face, d, tol, false, false),
                        Brep.CreateFromOffsetFace(face, -d, tol, false, false)
                    };
                }
                else result = new[] { Brep.CreateFromOffsetFace(face, d, tol, both, solid) };
            }
            else
            {
                // The saved component passes the fifth input to Rhino's extend
                // option. A cube with that option on retains six planar faces.
                Brep[] Offset(Brep b, double d, bool close) =>
                    Brep.CreateOffsetBrep(b, d, close, extend, tol, out _, out _) ?? Array.Empty<Brep>();
                if (both && solid && !source.IsSolid)
                {
                    var inside = Offset(source, -distance, false);
                    if (inside.Length != 1 || inside[0] == null)
                    {
                        Report("Could not close the inside offset of this polysurface.");
                        return;
                    }
                    result = Offset(inside[0], 2 * distance, true);
                }
                else if (both)
                    result = Offset(source, distance, false).Concat(Offset(source, -distance, false)).ToArray();
                else if (source.IsSolid && solid)
                    result = new[] { source.DuplicateBrep() }.Concat(Offset(source, distance, false)).ToArray();
                else result = Offset(source, distance, solid);
            }
            if (result.Length == 0 || result.Any(piece => piece == null || !piece.IsValid))
            {
                Report("The offset failed or returned invalid geometry.");
                return;
            }
            foreach (var piece in result)
            {
                if (merge) piece.MergeCoplanarFaces(tol, RhinoDoc.ActiveDoc?.ModelAngleToleranceRadians ?? RhinoMath.ToRadians(1));
                var opposed = distance > 0 ? BrepSolidOrientation.Outward : BrepSolidOrientation.Inward;
                if (source.Faces.Count == 1 && solid && piece.SolidOrientation == opposed)
                    piece.Flip();
            }
            if (solid && result.Any(piece => !piece.IsSolid)) Report("The offset yielded an open result.");
            da.SetDataList(0, result);
        }
    }
}
