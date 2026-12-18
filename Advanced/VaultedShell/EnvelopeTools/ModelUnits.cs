using System;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Types;
using Rhino;
using Rhino.DocObjects;
using Rhino.Geometry;
using Rhino.Input;

namespace EnvelopeTools
{
    public abstract class UtilityComponent : GH_Component
    {
        protected UtilityComponent(string name, string nick, string description)
            : base(name, nick, description, "Envelope", "Utilities") { }
        public sealed override GH_Exposure Exposure => GH_Exposure.hidden;
        protected void Report(string message) => AddRuntimeMessage(GH_RuntimeMessageLevel.Warning, message);
    }

    public sealed class DocumentUnits : UtilityComponent
    {
        public DocumentUnits() : base("Convert To Document Units", "DocUnits", "Parse a length using Rhino's current model units.") { }
        public override Guid ComponentGuid => new Guid("1be5b1d8-9f06-5a2e-a811-51663be38535");
        protected override void RegisterInputParams(GH_InputParamManager p) =>
            p.AddTextParameter("Value string", "V", "Formatted distance", GH_ParamAccess.item);
        protected override void RegisterOutputParams(GH_OutputParamManager p) =>
            p.AddNumberParameter("Value in Document Units", "V", "Length in model units", GH_ParamAccess.item);

        protected override void SolveInstance(IGH_DataAccess da)
        {
            string raw = null;
            if (!da.GetData(0, ref raw) || string.IsNullOrWhiteSpace(raw)) return;
            string s = raw.Trim().Replace('′', '\'').Replace('″', '"').Replace('’', '\'').Replace('”', '"');
            s = System.Text.RegularExpressions.Regex.Replace(s, @"(?<=\d)\s+(?=\d+/\d+)", "-");
            var units = RhinoDoc.ActiveDoc?.ModelUnitSystem ?? UnitSystem.Millimeters;
            using var settings = new StringParserSettings { DefaultLengthUnitSystem = units };
            int n = StringParser.ParseLengthExpession(s, settings, units, out double length);
            if (n != s.Length || !RhinoMath.IsValidDouble(length)) { Report("Could not read length " + s); return; }
            da.SetData(0, length);
        }
    }

    public sealed class DimensionBuilder : UtilityComponent
    {
        public DimensionBuilder() : base("Define Linear Dimension", "Linear Dim", "Construct an aligned or rotated Rhino dimension.") { }
        public override Guid ComponentGuid => new Guid("0c104e80-ec8e-5dfb-b273-5073ec9fd054");
        protected override void RegisterInputParams(GH_InputParamManager p)
        {
            p.AddPointParameter("Point 1", "P1", "First point", GH_ParamAccess.item);
            p.AddPointParameter("Point 2", "P2", "Second point", GH_ParamAccess.item);
            p.AddPlaneParameter("Plane", "Pl", "Projection plane. Omit for aligned dimensions.", GH_ParamAccess.item);
            p.AddNumberParameter("Offset", "O", "Dimension line offset", GH_ParamAccess.item);
            p.AddGenericParameter("Dimension style", "DS", "Style name or Rhino dimension style", GH_ParamAccess.item);
            p.AddTextParameter("Overwrite Text", "T", "Optional text override", GH_ParamAccess.item);
            for (int i = 2; i < 6; ++i) p[i].Optional = true;
        }

        protected override void RegisterOutputParams(GH_OutputParamManager p) =>
            p.AddGenericParameter("Linear Dimension", "LD", "Rhino linear dimension", GH_ParamAccess.item);

        protected override void SolveInstance(IGH_DataAccess da)
        {
            Point3d a = Point3d.Unset, b = Point3d.Unset;
            if (!da.GetData(0, ref a) || !da.GetData(1, ref b)) return;
            var x = b - a;
            if (!x.Unitize()) { Report("Dimension endpoints coincide."); return; }
            var plane = Plane.Unset;
            bool rotated = da.GetData(2, ref plane) && plane.IsValid;
            if (!rotated)
            {
                var normal = Math.Abs(x.Z) < 0.9999 ? Vector3d.ZAxis : Vector3d.YAxis;
                plane = new Plane(a, x, Vector3d.CrossProduct(normal, x));
            }
            double offset = 0;
            da.GetData(3, ref offset);
            IGH_Goo input = null;
            da.GetData(4, ref input);
            var doc = RhinoDoc.ActiveDoc;
            var style = input?.ScriptVariable() as DimensionStyle;
            if (style == null && input != null) style = doc?.DimStyles.FindName(input.ToString());
            style ??= doc?.DimStyles.Current;
            if (style == null) { Report("No dimension style available."); return; }
            var dim = LinearDimension.Create(rotated ? AnnotationType.Rotated : AnnotationType.Aligned,
                style, plane, plane.XAxis, a, b, a + plane.YAxis * offset, 0);
            if (dim == null || !dim.IsValid) { Report("Cannot dimension this pair of points."); return; }
            string text = null;
            if (da.GetData(5, ref text) && !string.IsNullOrEmpty(text)) dim.TextFormula = text;
            da.SetData(0, new GH_ObjectWrapper(dim));
        }
    }
}
