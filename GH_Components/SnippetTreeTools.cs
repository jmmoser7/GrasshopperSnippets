using System;
using System.Linq;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Data;
using Grasshopper.Kernel.Types;

namespace GrasshopperSnipets.GH_Components
{
    // Only the example graphs use these hidden nodes. Each node
    // has its own component ID so the original plug-ins may also be installed.
    public sealed class ShiftSnippetPaths : GH_Component
    {
        public ShiftSnippetPaths() : base("Shift snippet paths", "Shift",
            "Remove trailing levels for negative offsets and leading levels for positive offsets. Shallow paths flatten to {0}.",
            "Templates", "Data") { }

        public override GH_Exposure Exposure => GH_Exposure.hidden;
        public override Guid ComponentGuid => new("084ba2c5-d23e-42eb-ac49-a3bf28c1c80a");

        protected override void RegisterInputParams(GH_InputParamManager p)
        {
            p.AddGenericParameter("Data", "D", "Input tree", GH_ParamAccess.tree);
            p.AddIntegerParameter("Offset", "O", "Levels to shift", GH_ParamAccess.item, -1);
        }

        protected override void RegisterOutputParams(GH_OutputParamManager p) =>
            p.AddGenericParameter("Data", "D", "Shifted tree", GH_ParamAccess.tree);

        protected override void SolveInstance(IGH_DataAccess da)
        {
            int offset = -1;
            if (!da.GetDataTree(0, out GH_Structure<IGH_Goo> input) || !da.GetData(1, ref offset)) return;
            var output = new GH_Structure<IGH_Goo>();
            for (int i = 0; i < input.PathCount; i++)
            {
                var path = input.Paths[i].Indices;
                int[] shifted;
                if (offset <= -path.Length) shifted = new[] { 0 };
                else if (offset <= 0) shifted = path.Take(path.Length + offset).ToArray();
                else shifted = path.Skip(Math.Min(offset, path.Length - 1)).ToArray();
                var target = new GH_Path(shifted);
                output.EnsurePath(target);
                output.AppendRange(input.Branches[i], target);
            }
            da.SetDataTree(0, output);
        }
    }

    public sealed class TransposeSnippetBranches : GH_Component
    {
        public TransposeSnippetBranches() : base("Transpose snippet branches", "Transpose",
            "Exchange the last changing path index with the item index.", "Templates", "Data") { }

        public override GH_Exposure Exposure => GH_Exposure.hidden;
        public override Guid ComponentGuid => new("179f13d8-71f9-4c87-a8f4-79bbfb707473");
        protected override void RegisterInputParams(GH_InputParamManager p) =>
            p.AddGenericParameter("Data", "D", "Input tree", GH_ParamAccess.tree);
        protected override void RegisterOutputParams(GH_OutputParamManager p) =>
            p.AddGenericParameter("Data", "D", "Transposed tree", GH_ParamAccess.tree);

        protected override void SolveInstance(IGH_DataAccess da)
        {
            if (!da.GetDataTree(0, out GH_Structure<IGH_Goo> input) || input.PathCount == 0) return;
            var output = new GH_Structure<IGH_Goo>();
            int axis = input.Paths.Min(path => path.Length) - 1;
            while (axis > 0 && input.Paths.All(path => path[axis] == input.Paths[0][axis])) axis--;
            for (int i = 0; i < input.PathCount; i++)
            {
                var prefix = input.Paths[i].Indices.Take(axis).ToArray();
                var branch = input.Branches[i];
                for (int j = 0; j < branch.Count; j++)
                    output.Append(branch[j], new GH_Path(prefix.Append(j).ToArray()));
            }
            da.SetDataTree(0, output);
        }
    }

    public sealed class NormalizeSnippetTree : GH_Component
    {
        public NormalizeSnippetTree() : base("Normalize snippet tree", "Normalize",
            "Scale numbers to 0 through 1, using the saved whole-tree or per-branch range.", "Templates", "Data") { }

        public override GH_Exposure Exposure => GH_Exposure.hidden;
        public override Guid ComponentGuid => new("91f13df9-113e-4ee8-ac7c-1537635c7d86");
        protected override void RegisterInputParams(GH_InputParamManager p) =>
            p.AddNumberParameter("Numbers", "N", "Input numbers", GH_ParamAccess.tree);
        protected override void RegisterOutputParams(GH_OutputParamManager p) =>
            p.AddNumberParameter("Numbers", "N", "Normalized values", GH_ParamAccess.tree);

        protected override void SolveInstance(IGH_DataAccess da)
        {
            if (!da.GetDataTree(0, out GH_Structure<GH_Number> input) || input.DataCount == 0) return;
            bool wholeTree = GetValue("istree", true);
            var values = input.Branches.SelectMany(b => b).Where(n => n != null).Select(n => n.Value);
            double min = wholeTree ? values.DefaultIfEmpty().Min() : 0;
            double span = wholeTree ? values.DefaultIfEmpty().Max() - min : 0;
            var output = new GH_Structure<GH_Number>();
            for (int i = 0; i < input.PathCount; i++)
            {
                var path = input.Paths[i];
                if (!wholeTree)
                {
                    var branch = input.Branches[i].Where(n => n != null).Select(n => n.Value);
                    min = branch.DefaultIfEmpty().Min();
                    span = branch.DefaultIfEmpty().Max() - min;
                }
                output.EnsurePath(path);
                foreach (var n in input.Branches[i])
                    output.Append(n == null ? null : new GH_Number(span == 0 ? 0 : (n.Value - min) / span), path);
            }
            da.SetDataTree(0, output);
        }
    }
}

