using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Types;
using Grasshopper.Rhinoceros;
using Grasshopper.Rhinoceros.Model;
using Rhino;
using Rhino.Geometry;
using Rhino.Runtime;

namespace EnvelopeTools;

// Local-space Breps only. The definitions exist entirely in the Grasshopper data stream.
public sealed class EmbeddedBlocks : UtilityComponent
{
    public EmbeddedBlocks() : base("Embedded Modules", "Modules",
        "Build a module from its embedded shapes without reading or changing the Rhino document.") { }

    public override Guid ComponentGuid => new Guid("11883520-b62c-4724-b3a6-a7ae2cb5e62c");

    protected override void RegisterInputParams(GH_InputParamManager p)
        => p.AddTextParameter("Name", "N", "Module name.", GH_ParamAccess.item);

    protected override void RegisterOutputParams(GH_OutputParamManager p)
        => p.AddGenericParameter("Block Definitions", "Bd", "Self-contained block definition.", GH_ParamAccess.list);

    private static readonly Lazy<Dictionary<string, string[]>> Data = new(ReadModules);
    private static Dictionary<string, string[]> ReadModules()
    {
        using var stream = typeof(EmbeddedBlocks).Assembly.GetManifestResourceStream("EnvelopeTools.Modules")
            ?? throw new InvalidDataException("Missing embedded modules.");
        using var unpack = new GZipStream(stream, CompressionMode.Decompress);
        return JsonSerializer.Deserialize<Dictionary<string, string[]>>(unpack)
            ?? throw new InvalidDataException("Empty module collection.");
    }

    // A freshly decoded instance owns its geometry. No source object IDs, layers or materials are referenced.
    public static ModelInstanceDefinition Build(string key)
    {
        if (!Data.Value.TryGetValue(key, out var payload))
            throw new ArgumentException("Choose an available module.");
        var parts = new List<ModelObject>(payload.Length);
        foreach (string json in payload)
        {
            if (CommonObject.FromJSON(json) is not Brep shape || !shape.IsValid)
                throw new InvalidDataException("Invalid module shape.");
            var part = ModelObject.Cast(new GH_Brep(shape));
            if (part == null || !part.IsValid)
                throw new InvalidDataException("Could not create a model object from an embedded shape.");
            parts.Add(part);
        }
        var attributes = new ModelInstanceDefinition.Attributes
        {
            Name = key,
            Units = new ModelUnitSystem.Value(UnitSystem.Feet, null),
            Objects = parts
        };
        var result = new ModelInstanceDefinition(attributes);
        if (!result.IsValid || result.Objects.Count != parts.Count)
            throw new InvalidDataException("Incomplete embedded module.");
        return result;
    }

    protected override void SolveInstance(IGH_DataAccess da)
    {
        string key = null;
        if (!da.GetData(0, ref key) || string.IsNullOrWhiteSpace(key)) return;
        try { da.SetDataList(0, new[] { Build(key) }); }
        catch (Exception ex) { AddRuntimeMessage(GH_RuntimeMessageLevel.Error, ex.Message); }
    }
}
