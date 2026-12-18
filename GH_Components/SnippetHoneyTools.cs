using System;
using System.Collections.Generic;
using System.Linq;
using GH_IO.Serialization;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Data;
using Grasshopper.Kernel.Types;
using Rhino.Geometry;

namespace GrasshopperSnipets.Examples
{
    // Embedded building blocks for the included examples. Preserve saved settings
    // through a copy, paste or save while keeping the normal toolbar uncluttered.
    public abstract class ExampleTool : GH_Component
    {
        protected int Mode;

        protected ExampleTool(string name, string tag, string summary, int mode = 0)
            : base(name, tag, summary, "Templates", "Examples") => Mode = mode;

        public sealed override GH_Exposure Exposure => GH_Exposure.hidden;

        public override bool Read(GH_IReader reader)
        {
            if (!reader.TryGetInt32("ModeIndex", ref Mode))
                reader.TryGetInt32("RadioButtonMode", ref Mode);
            return base.Read(reader);
        }

        public override bool Write(GH_IWriter writer)
        {
            writer.SetInt32("ModeIndex", Mode);
            return base.Write(writer);
        }

        protected void Warn(string message) => AddRuntimeMessage(GH_RuntimeMessageLevel.Warning, message);
    }

    // These examples store ports inside ParameterData. Grasshopper reads this
    // structure for variable-parameter components, even with a fixed port count.
    public abstract class ExampleWithSavedPorts : ExampleTool, IGH_VariableParameterComponent
    {
        protected ExampleWithSavedPorts(string name, string tag, string summary, int mode = 0)
            : base(name, tag, summary, mode) { }
        public bool CanInsertParameter(GH_ParameterSide side, int index) => false;
        public bool CanRemoveParameter(GH_ParameterSide side, int index) => false;
        public IGH_Param CreateParameter(GH_ParameterSide side, int index) => null;
        public bool DestroyParameter(GH_ParameterSide side, int index) => false;
        public void VariableParameterMaintenance() { }
    }

    public abstract class ExampleAxis : ExampleTool
    {
        private readonly int axis;

        protected ExampleAxis(int coordinate) : base(coordinate == 1 ? "GetY" : "GetZ",
            coordinate == 1 ? "Y" : "Z", "Get an axis direction, coordinate, extent or scaled vector.")
        {
            axis = coordinate;
        }

        protected override void RegisterInputParams(GH_InputParamManager input)
        {
            input.AddGenericParameter("geo", "d", "Input geometry or scale. Leave empty for a unit vector.", GH_ParamAccess.item);
            input[0].Optional = true;
        }

        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddGenericParameter("out", "o", "Result for this axis.", GH_ParamAccess.item);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            double sign = Mode == 1 ? -1 : 1;
            Vector3d direction = (axis == 1 ? Vector3d.YAxis : Vector3d.ZAxis) * sign;
            IGH_Goo input = null;
            if (!data.GetData(0, ref input) || input == null)
            {
                if (Params.Input[0].SourceCount == 0) data.SetData(0, direction);
                return;
            }

            Interval Range(Interval domain) => sign < 0 ? new Interval(-domain.Max, -domain.Min) : domain;
            object value;
            switch (input)
            {
                case GH_Plane frame:
                    Vector3d unit = axis == 1 ? frame.Value.YAxis : frame.Value.ZAxis;
                    unit.Unitize();
                    value = unit * sign;
                    break;
                case GH_Point point: value = sign * point.Value[axis]; break;
                case GH_Vector vector: value = sign * vector.Value[axis]; break;
                case GH_Interval domain: value = domain.Value.Length; break;
                case GH_Box box: value = Range(axis == 1 ? box.Value.Y : box.Value.Z); break;
                case IGH_GeometricGoo geometry:
                    BoundingBox bounds = geometry.Boundingbox;
                    value = Range(new Interval(bounds.Min[axis], bounds.Max[axis]));
                    break;
                case GH_Colour color:
                    int channel = axis == 1 ? color.Value.G : color.Value.B;
                    value = (double)(sign < 0 ? 255 - channel : channel);
                    break;
                case GH_Boolean toggle: value = toggle.Value ? direction : Vector3d.Zero; break;
                default:
                    if (!GH_Convert.ToDouble(input, out double scale, GH_Conversion.Both))
                    {
                        Warn("Use geometry or a numeric scale.");
                        return;
                    }
                    value = direction * scale;
                    break;
            }
            data.SetData(0, value);
        }
    }

    public sealed class ExampleZ : ExampleAxis
    {
        public ExampleZ() : base(2) { }
        public override Guid ComponentGuid => new Guid("1ae51544-1a6f-438c-ad73-bd73fd3c15c0");
    }

    public sealed class ExampleY : ExampleAxis
    {
        public ExampleY() : base(1) { }
        public override Guid ComponentGuid => new Guid("dc9b7d2e-e8c8-4d23-8eb2-198ab0bee97e");
    }

    public sealed class ExampleInflections : ExampleWithSavedPorts
    {
        public ExampleInflections() : base("Inflection Points", "Inflect",
            "Locate reversals in the bending direction of a curve.", 1) { }
        public override Guid ComponentGuid => new Guid("86b2d895-b740-444a-8397-4d632cc1e9e9");

        protected override void RegisterInputParams(GH_InputParamManager input)
            => input.AddCurveParameter("Curve", "C", "Curve to inspect.", GH_ParamAccess.item);

        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddPointParameter("Inflection Points", "I", "Points in curve order.", GH_ParamAccess.list);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            Curve curve = null;
            if (!data.GetData(0, ref curve) || !curve.IsValid) return;
            var hits = new List<Point3d>();
            int count = (int)Math.Clamp(20 * curve.GetLength(), 100, 2000);
            Interval range = curve.Domain;
            double start = range.T0;
            Vector3d prior = curve.CurvatureAt(start);
            for (int i = 1; i <= count; ++i)
            {
                double end = range.ParameterAt((double)i / count);
                Vector3d next = curve.CurvatureAt(end);
                if (prior * next < 0 || (prior.Length > 1e-9 && next.Length < 1e-12))
                    hits.Add(Locate(curve, start, end, prior));
                start = end;
                prior = next;
            }
            data.SetDataList(0, hits);
        }

        private static Point3d Locate(Curve curve, double left, double right, Vector3d reference)
        {
            double best = left, minimum = double.PositiveInfinity;
            for (int step = 0; step < 20; ++step)
            {
                double t = 0.5 * (left + right);
                Vector3d k = curve.CurvatureAt(t);
                if (k.Length < minimum)
                {
                    best = t;
                    minimum = k.Length;
                    if (minimum < 1e-10) break;
                }
                if (reference * k < 0) right = t;
                else { left = t; reference = k; }
            }
            return curve.PointAt(best);
        }
    }

    public sealed class ExamplePointOrder : ExampleWithSavedPorts
    {
        public ExamplePointOrder() : base("ShortSort", "ss", "Order points along a path or curves along a vector.") { }
        public override Guid ComponentGuid => new Guid("fbdc52df-d8ab-40f5-984b-5564a7ac9241");

        protected override void RegisterInputParams(GH_InputParamManager input)
        {
            input.AddGenericParameter("dataToBeSorted", "D", "Points to order.", GH_ParamAccess.list);
            input[0].Optional = true;
        }

        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddGenericParameter("SortedData", "D", "Ordered points.", GH_ParamAccess.list);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            if (Params.Input.Count > 1)
            {
                // The column examples group line segments by branch, then
                // order their midpoints by height along one supplied axis.
                var curves = new List<Curve>();
                var keys = new List<Vector3d>();
                if (!data.GetDataList(0, curves) || !data.GetDataList(1, keys) || keys.Count == 0) return;
                Vector3d axis = keys[0];
                if (!axis.Unitize())
                {
                    Warn("Use a nonzero direction to sort the curves.");
                    return;
                }
                var order = Enumerable.Range(0, curves.Count)
                    .OrderBy(i => (Vector3d)curves[i].PointAt(curves[i].Domain.Mid) * axis).ToArray();
                data.SetDataList(0, order.Select(i => curves[i]));
                if (Params.Output.Count > 1) data.SetDataList(1, order.Select(i => (double)i));
                return;
            }
            var points = new List<Point3d>();
            if (!data.GetDataList(0, points) || points.Count == 0) return;
            var distinct = Point3d.SortAndCullPointList(points, 0.001);
            if (distinct.Length < 2)
            {
                data.SetDataList(0, points);
                return;
            }

            // Retain duplicate points, including the coincident ends of neighboring segments.
            using var route = new PolylineCurve(distinct);
            data.SetDataList(0, points.OrderBy(p => route.ClosestPoint(p, out double t) ? t : double.MaxValue));
        }
    }

    public sealed class ExampleTween : ExampleWithSavedPorts
    {
        public ExampleTween() : base("Tween (Any)", "Tween", "Interpolate corresponding numbers in two data trees.") { }
        public override Guid ComponentGuid => new Guid("29393a7a-c6eb-428e-87db-db85df7143b0");

        protected override void RegisterInputParams(GH_InputParamManager input)
        {
            input.AddGenericParameter("A", "A", "First values.", GH_ParamAccess.tree);
            input.AddGenericParameter("B", "B", "Second values.", GH_ParamAccess.tree);
            input[1].Optional = true;
            input.AddNumberParameter("t", "t", "Fractions from 0 to 1.", GH_ParamAccess.tree, 0.5);
        }

        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddGenericParameter("G", "G", "Interpolated values, grouped by source pair.", GH_ParamAccess.tree);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            if (!data.GetDataTree(0, out GH_Structure<IGH_Goo> a) ||
                !data.GetDataTree(1, out GH_Structure<IGH_Goo> b) ||
                !data.GetDataTree(2, out GH_Structure<GH_Number> factors)) return;

            var result = new GH_Structure<GH_Number>();
            int branches = Math.Max(a.PathCount, b.PathCount);
            if (!Fits(a.PathCount, branches) || !Fits(b.PathCount, branches))
            {
                Warn("Provide matching branch counts or a single branch to repeat.");
                return;
            }
            var paths = a.PathCount == branches ? a.Paths : b.Paths;
            bool graft = !Fits(factors.PathCount, branches);
            for (int branch = 0; branch < branches; branch++)
            {
                var first = a.Branches[a.PathCount == 1 ? 0 : branch];
                var second = b.Branches[b.PathCount == 1 ? 0 : branch];
                int pairs = Math.Max(first.Count, second.Count);
                if (!Fits(first.Count, pairs) || !Fits(second.Count, pairs))
                {
                    Warn("Pair equal numbers of values or repeat one value against a list.");
                    continue;
                }
                for (int j = 0; j < (graft ? factors.PathCount : 1); j++)
                {
                    int k = graft ? j : factors.PathCount == 1 ? 0 : branch;
                    GH_Path path = graft ? factors.Paths[j] : paths[branch];
                    for (int i = 0; i < pairs; i++)
                    {
                        if (!GH_Convert.ToDouble(first[first.Count == 1 ? 0 : i], out double x, GH_Conversion.Both) ||
                            !GH_Convert.ToDouble(second[second.Count == 1 ? 0 : i], out double y, GH_Conversion.Both))
                        {
                            Warn("This example requires numeric inputs.");
                            continue;
                        }
                        GH_Path target = pairs == 1 ? path : path.AppendElement(i);
                        foreach (var factor in factors.Branches[k])
                            result.Append(new GH_Number(x + (y - x) * Math.Clamp(factor.Value, 0, 1)), target);
                    }
                }
            }
            data.SetDataTree(0, result);
        }

        private static bool Fits(int n, int count) => n == 1 || n == count;
    }

    public sealed class ExampleCurveDirections : ExampleWithSavedPorts
    {
        public ExampleCurveDirections() : base("Universal Flipper", "UFlip",
            "Align directions of curves in a list, starting with an optional guide.", 1) { }
        public override Guid ComponentGuid => new Guid("e14106dd-9f6a-4f16-80bb-e219faf43944");

        protected override void RegisterInputParams(GH_InputParamManager input)
        {
            input.AddGenericParameter("Geometry", "G", "Curves.", GH_ParamAccess.list);
            input.AddGenericParameter("Guide", "Gd", "Initial direction reference.", GH_ParamAccess.item);
            input[1].Optional = true;
        }

        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddGenericParameter("Flipped", "F", "Aligned curves.", GH_ParamAccess.list);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            var curves = new List<Curve>();
            if (!data.GetDataList(0, curves)) return;
            Curve prior = null;
            data.GetData(1, ref prior);
            for (int i = 0; i < curves.Count; i++)
            {
                Curve current = curves[i];
                if (prior != null)
                {
                    double agreement = Mode == 1 && i > 0
                        ? (current.PointAtEnd - current.PointAtStart) * (prior.PointAtEnd - prior.PointAtStart)
                        : current.TangentAtStart * prior.TangentAtStart;
                    if (agreement < 0)
                    {
                        current = current.DuplicateCurve();
                        current.Reverse();
                        curves[i] = current;
                    }
                }
                if (Mode == 1) prior = current;
            }
            data.SetDataList(0, curves);
        }
    }

    public sealed class ExampleCurveEnds : ExampleWithSavedPorts
    {
        private int extensionMethod;
        public ExampleCurveEnds() : base("ExtendCurve", "ExtendCrv", "Trim or lengthen the ends of a curve.") { }
        public override Guid ComponentGuid => new Guid("e0feec7a-9ca6-4006-9279-10821e9d29ec");

        public override bool Read(GH_IReader reader)
        {
            reader.TryGetInt32("ExtensionMethod", ref extensionMethod);
            return base.Read(reader);
        }

        public override bool Write(GH_IWriter writer)
        {
            writer.SetInt32("ExtensionMethod", extensionMethod);
            return base.Write(writer);
        }

        protected override void RegisterInputParams(GH_InputParamManager input)
        {
            input.AddCurveParameter("Curve", "C", "Open curve.", GH_ParamAccess.item);
            input.AddIntegerParameter("Method", "T", "For positive lengths use 0 for arc, 1 for smooth or 4 for linear.", GH_ParamAccess.item);
            input.AddNumberParameter("Side A", "A", "Change at the start. Negative trims.", GH_ParamAccess.item);
            input.AddNumberParameter("Side B", "B", "Change at the end. Negative trims.", GH_ParamAccess.item);
            for (int i = 1; i < 4; i++) input[i].Optional = true;
        }

        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddCurveParameter("Extended Curve", "E", "Adjusted curve.", GH_ParamAccess.item);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            Curve curve = null;
            if (!data.GetData(0, ref curve)) return;
            int method = extensionMethod;
            double a = 0, b = 0;
            data.GetData(1, ref method);
            data.GetData(2, ref a);
            data.GetData(3, ref b);
            if (Mode == 1)
            {
                double length = curve.GetLength();
                a *= length;
                b *= length;
            }

            Curve result = TrimEnd(curve, true, a);
            if (result != null) result = TrimEnd(result, false, b);
            if (result != null && (a > 0 || b > 0))
            {
                if (method != 0 && method != 1 && method != 4)
                {
                    Warn("Use arc (0), smooth (1) or linear (4) extension.");
                    return;
                }
                CurveExtensionStyle style = method == 0 ? CurveExtensionStyle.Arc :
                    method == 1 ? CurveExtensionStyle.Smooth : CurveExtensionStyle.Line;
                if (a > 0) result = result.Extend(CurveEnd.Start, a, style);
                if (b > 0) result = result?.Extend(CurveEnd.End, b, style);
            }
            if (result == null) Warn("The end distances would remove the curve or could not be applied.");
            else data.SetData(0, result);
        }

        private static Curve TrimEnd(Curve curve, bool start, double amount)
        {
            if (amount >= 0) return curve;
            double distance = start ? -amount : curve.GetLength() + amount;
            if (!curve.LengthParameter(distance, out double t)) return null;
            // The example uses normalized domains and applies each trim in turn.
            // Preserve its fractional offset in the remaining domain for end B.
            if (!start && curve.Domain.Min >= 0 && curve.Domain.Max <= 1)
                t = curve.Domain.ParameterAt(t);
            return start ? curve.Trim(t, curve.Domain.T1) : curve.Trim(curve.Domain.T0, t);
        }
    }

    public sealed class ExampleSmooth : ExampleWithSavedPorts
    {
        public ExampleSmooth() : base("Smooth", "Smooth",
            "Smooth a polyline, with optional fixed vertices and resistance to stretching.", 3) { }
        public override Guid ComponentGuid => new Guid("8c632cb0-ae3b-4834-bff6-9809604a2f25");

        protected override void RegisterInputParams(GH_InputParamManager input)
        {
            input.AddCurveParameter("Polyline", "P", "Polyline to smooth.", GH_ParamAccess.item);
            input.AddNumberParameter("Strength", "S", "Resistance to bending.", GH_ParamAccess.item, 0.5);
            input.AddIntegerParameter("Iterations", "I", "Number of relaxation passes.", GH_ParamAccess.item, 10);
            input.AddPointParameter("Anchors", "A", "Fix the vertex closest to each of up to four points.", GH_ParamAccess.list);
            input[3].Optional = true;
        }

        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddCurveParameter("Polyline", "P", "Relaxed polyline.", GH_ParamAccess.item);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            Curve curve = null;
            double strength = 0.5;
            int steps = 10;
            if (!data.GetData(0, ref curve) || !data.GetData(1, ref strength) || !data.GetData(2, ref steps)) return;
            if (!curve.TryGetPolyline(out Polyline line))
            {
                Warn("Provide a polyline.");
                return;
            }
            if (Mode == 0)
            {
                data.SetData(0, SmoothWithRhino(line, steps, Math.Clamp(strength, 0, 1)));
                return;
            }
            var anchors = new List<Point3d>();
            if (Params.Input.Count > 3) data.GetDataList(3, anchors);
            Point3d[] vertices = line.Take(line.IsClosed ? line.Count - 1 : line.Count).ToArray();
            var pinned = new bool[vertices.Length];
            foreach (var anchor in anchors.Take(4))
            {
                int nearest = 0;
                for (int i = 1; i < vertices.Length; ++i)
                    if (anchor.DistanceToSquared(vertices[i]) < anchor.DistanceToSquared(vertices[nearest])) nearest = i;
                pinned[nearest] = true;
            }
            if (vertices.Length >= 5 && steps > 0)
                PolylineRelaxation.Apply(vertices, pinned, steps, strength, line.IsClosed);
            data.SetData(0, new PolylineCurve(line.IsClosed ? vertices.Append(vertices[0]) : vertices));
        }

        // Keep the same fraction of the path at each vertex after smoothing.
        private static PolylineCurve SmoothWithRhino(Polyline input, int steps, double strength)
        {
            Curve smooth = new PolylineCurve(input);
            try
            {
                for (int i = 0; i < steps; i++)
                {
                    Curve next = smooth.Smooth(strength, true, true, true, !input.IsClosed,
                        SmoothingCoordinateSystem.World);
                    if (next == null) break;
                    smooth.Dispose();
                    smooth = next;
                }
                double total = input.Length, length = smooth.GetLength(), walked = 0;
                if (total <= 1e-12 || length <= 1e-12 || steps <= 0) return new PolylineCurve(input);
                var sampled = new Point3d[input.Count];
                sampled[0] = smooth.PointAtStart;
                for (int i = 1; i < input.Count - 1; ++i)
                {
                    walked += input[i - 1].DistanceTo(input[i]);
                    double fraction = walked / total;
                    if (!smooth.LengthParameter(length * fraction, out double t))
                        t = smooth.Domain.ParameterAt(fraction);
                    sampled[i] = smooth.PointAt(t);
                }
                sampled[^1] = input.IsClosed ? sampled[0] : smooth.PointAtEnd;
                return new PolylineCurve(sampled);
            }
            finally { smooth.Dispose(); }
        }
    }

    internal static class PolylineRelaxation
    {
        // Alternate distance constraints with an implicit bending step. D denotes
        // the second difference of neighboring vertices. I + w D^T D has bandwidth
        // two, so its Cholesky factors can be cached in three arrays for all passes.
        internal static void Apply(Point3d[] points, bool[] pinned, int steps, double strength, bool closed = false)
        {
            int n = points.Length;
            double weight = 0.05 + 0.95 * Math.Max(0, strength);
            var lengths = new double[closed ? n : n - 1];
            for (int i = 0; i < lengths.Length; i++)
                lengths[i] = Math.Max(1e-9, points[i].DistanceTo(points[(i + 1) % n]));
            var diagonal = new double[n];
            var near = new double[n];
            var far = new double[n];
            var fixedTerms = new Vector3d[n];
            var rhs = new Vector3d[n];
            for (int i = 0; !closed && i < n; i++)
            {
                double center = 1;
                if (!pinned[i])
                {
                    // Each [1, -2, 1] stencil overlapping this vertex contributes a row.
                    for (int middle = Math.Max(1, i - 1); middle <= Math.Min(n - 2, i + 1); middle++)
                    {
                        double row = weight * (i == middle ? -2 : 1);
                        for (int j = middle - 1; j <= middle + 1; j++)
                        {
                            double coefficient = row * (j == middle ? -2 : 1);
                            if (pinned[j]) fixedTerms[i] -= coefficient * (Vector3d)points[j];
                            else if (j == i) center += coefficient;
                            else if (j == i - 1) near[i] += coefficient;
                            else if (j == i - 2) far[i] += coefficient;
                        }
                    }
                }
                if (i >= 2) far[i] /= diagonal[i - 2];
                if (i >= 1) near[i] = (near[i] - far[i] * near[i - 1]) / diagonal[i - 1];
                diagonal[i] = Math.Sqrt(center - near[i] * near[i] - far[i] * far[i]);
            }

            for (int step = 0; step < steps; step++)
            {
                // A sweep in each direction avoids consistently favoring one end.
                for (int edge = 0; edge < lengths.Length; edge++) Adjust(edge);
                for (int edge = lengths.Length - 1; edge >= 0; edge--) Adjust(edge);
                if (closed)
                {
                    // Across a closed seam use symmetric Gauss-Seidel sweeps of
                    // the cyclic bending matrix, with no distinguished endpoints.
                    for (int i = 0; i < n; i++) rhs[i] = (Vector3d)points[i];
                    for (int pass = 0; pass < 2; pass++)
                    {
                        for (int i = 0; i < n; i++) Bend(i);
                        for (int i = n - 1; i >= 0; i--) Bend(i);
                    }
                    continue;
                }
                for (int i = 0; i < n; i++)
                {
                    Vector3d v = (Vector3d)points[i] + fixedTerms[i];
                    if (i >= 1) v -= near[i] * rhs[i - 1];
                    if (i >= 2) v -= far[i] * rhs[i - 2];
                    rhs[i] = v / diagonal[i];
                }
                for (int i = n - 1; i >= 0; i--)
                {
                    Vector3d v = rhs[i];
                    if (i + 1 < n) v -= near[i + 1] * (Vector3d)points[i + 1];
                    if (i + 2 < n) v -= far[i + 2] * (Vector3d)points[i + 2];
                    points[i] = (Point3d)(v / diagonal[i]);
                }
            }

            void Bend(int i)
            {
                if (pinned[i]) return;
                Vector3d Neighbor(int shift) => (Vector3d)points[(i + n + shift) % n];
                Vector3d adjacent = Neighbor(1) + Neighbor(-1);
                Vector3d outer = Neighbor(2) + Neighbor(-2);
                points[i] = (Point3d)((rhs[i] + weight * (4 * adjacent - outer)) / (1 + 6 * weight));
            }

            void Adjust(int i)
            {
                int j = (i + 1) % n;
                if (pinned[i] && pinned[j]) return;
                Vector3d edge = points[j] - points[i];
                double length = edge.Length;
                if (length <= 1e-12) return;
                double fraction = (length - lengths[i]) / length;
                Vector3d change = edge * (pinned[i] || pinned[j] ? fraction : fraction * 0.5);
                if (!pinned[i]) points[i] += change;
                if (!pinned[j]) points[j] -= change;
            }
        }
    }
}

