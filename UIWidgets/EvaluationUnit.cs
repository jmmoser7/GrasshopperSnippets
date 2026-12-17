using GH_IO.Serialization;
using Grasshopper.Kernel;
using System.Collections.Generic;
using System.Drawing;

namespace GrasshopperSnipets.UIWidgets
{
    public class EvaluationUnit
    {
        private string name;
        private string displayName;
        private string description;
        private Bitmap icon;
        private GH_SwitcherComponent component;
        private bool active;
        private List<ExtendedPlug> inputs;
        private List<ExtendedPlug> outputs;
        private EvaluationUnitContext context;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string DisplayName
        {
            get { return displayName; }
            set { displayName = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public Bitmap Icon
        {
            get { return icon; }
            set { icon = value; }
        }

        public GH_SwitcherComponent Component
        {
            get { return component; }
            set { component = value; }
        }

        public bool Active
        {
            get { return active; }
            set { active = value; }
        }

        public List<ExtendedPlug> Inputs
        {
            get { return inputs; }
        }

        public List<ExtendedPlug> Outputs
        {
            get { return outputs; }
        }

        public EvaluationUnitContext Context
        {
            get { return context; }
        }

        public EvaluationUnit(string name, string displayName, string description)
        {
            this.name = name;
            this.displayName = displayName;
            this.description = description;
            this.inputs = new List<ExtendedPlug>();
            this.outputs = new List<ExtendedPlug>();
            this.context = new EvaluationUnitContext(this);
        }

        public void RegisterInputParam(IGH_Param param, string name, string nickname, string description, GH_ParamAccess access)
        {
            param.Name = name;
            param.NickName = nickname;
            param.Description = description;
            param.Access = access;
            ExtendedPlug extendedPlug = new ExtendedPlug(param);
            extendedPlug.Unit = this;
            inputs.Add(extendedPlug);
        }

        public void RegisterOutputParam(IGH_Param param, string name, string nickname, string description)
        {
            param.Name = name;
            param.NickName = nickname;
            param.Description = description;
            ExtendedPlug extendedPlug = new ExtendedPlug(param);
            extendedPlug.Unit = this;
            outputs.Add(extendedPlug);
        }

        public void AddMenu(GH_ExtendableMenu menu)
        {
            context.Collection.AddMenu(menu);
        }

        public void Write(GH_IWriter writer)
        {
            context.Collection.Write(writer);
        }

        public void Read(GH_IReader reader)
        {
            context.Collection.Read(reader);
        }

        public void NewParameterIds()
        {
            foreach (ExtendedPlug input in inputs)
            {
                input.Parameter.NewInstanceGuid();
            }
            foreach (ExtendedPlug output in outputs)
            {
                output.Parameter.NewInstanceGuid();
            }
        }
    }
}

