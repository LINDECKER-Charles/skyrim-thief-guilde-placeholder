#:package Mutagen.Bethesda.Skyrim
#:property PublishAot=false
#:property TreatWarningsAsErrors=false

// Writes what the pictures need, read from the game and from the built mod: the Cistern as Skyrim.esm furnishes it, the
// trophies in glass and for real, with the meshes and the textures they name. Everything goes to work/visuals/.
//   dotnet run tools/visuals/export.cs -- <folder of the game> <folder of the repository>
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Archives;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Aspects;
using Mutagen.Bethesda.Skyrim;

const uint Cistern = 0x016BD0;
const int Disabled = 0x800;
var data = Path.Combine(args[0], "Data");
var mod = Path.Combine(args[1], "dist", "Thieves Guild Trophy Placeholders");
var output = Path.Combine(args[1], "work", "visuals");

using var game = SkyrimMod.CreateFromBinaryOverlay(new ModPath(Path.Combine(data, "Skyrim.esm")), SkyrimRelease.SkyrimSE);
using var ours = SkyrimMod.CreateFromBinaryOverlay(new ModPath(Path.Combine(mod, "ThievesGuildTrophyPlaceholders.esp")), SkyrimRelease.SkyrimSE);
var forms = game.ToImmutableLinkCache();
var own = ours.ToImmutableLinkCache();
var cell = game.Cells.SelectMany(b => b.SubBlocks).SelectMany(s => s.Cells).Single(c => c.FormKey.ID == Cistern);
var placed = cell.Persistent.Concat(cell.Temporary).OfType<IPlacedObjectGetter>().ToDictionary(r => r.FormKey);

var objects = placed.Values.Where(IsShown).Select(Describe).OfType<Thing>().ToList();
var trophies = ours.EnumerateMajorRecords<IPlacedObjectGetter>()
    .Select(r => (Reference: r, Script: r.VirtualMachineAdapter?.Scripts.FirstOrDefault(s => s.Name == "TGTP_Placeholder")))
    .Where(t => t.Script is not null)
    .Select(t =>
    {
        var glass = own.Resolve<IActivatorGetter>(t.Reference.Base.FormKey);
        FormKey Property(string name) => t.Script!.Properties.OfType<IScriptObjectPropertyGetter>().Single(p => p.Name == name).Object.FormKey;
        var original = placed[Property("Original")];
        return new Trophy(Path.GetFileNameWithoutExtension(glass.Model!.File.GivenPath), Mesh(glass.Model)!, Mesh(forms.Resolve<IModeledGetter>(original.Base.FormKey).Model)!,
            Position(t.Reference), Rotation(t.Reference), t.Reference.Scale ?? 1, own.Resolve<IMessageGetter>(Property("Hint")).Description.String!);
    })
    .ToList();

var ambient = cell.Lighting?.AmbientColor ?? System.Drawing.Color.Gray;
if (forms.TryResolve<ILightingTemplateGetter>(cell.LightingTemplate.FormKey, out var template) && cell.Lighting?.Inherits.HasFlag(CellLighting.Inherit.AmbientColor) != false)
{
    ambient = template.AmbientColor;
}

Directory.CreateDirectory(output);
File.WriteAllText(Path.Combine(output, "cistern.json"), JsonSerializer.Serialize(
    new { ambient = new[] { ambient.R, ambient.G, ambient.B }.Select(c => (int)c), objects, trophies },
    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true }));

var archives = Directory.EnumerateFiles(data, "Skyrim - *.bsa").SelectMany(a => Archive.CreateReader(GameRelease.SkyrimSE, a).Files)
    .GroupBy(f => Clean(f.Path.ToString())).ToDictionary(g => g.Key, g => g.First());
var textures = objects.SelectMany(o => o.Swaps ?? []).SelectMany(s => s.Maps).OfType<string>().ToHashSet();
var missing = new List<string>();
foreach (var mesh in objects.Select(o => o.Model).Concat(trophies.SelectMany(t => new[] { t.Glass, t.Real })).OfType<string>().Distinct())
{
    if (Copy(mesh) is { } bytes)
    {
        textures.UnionWith(TexturePath().Matches(Encoding.Latin1.GetString(bytes)).Select(m => Under("textures/", m.Value)!));
    }
}

foreach (var texture in textures)
{
    Copy(texture);
}

Console.WriteLine($"{objects.Count} objects, {trophies.Count} trophies, {textures.Count} textures, missing: {(missing.Count == 0 ? "none" : string.Join(", ", missing))}");
return 0;

bool IsShown(IPlacedObjectGetter reference)
{
    var parent = reference.EnableParent;
    if (parent is null || !placed.TryGetValue(parent.Reference.FormKey, out var marker))
    {
        return (reference.MajorRecordFlagsRaw & Disabled) == 0;
    }

    return IsShown(marker) != parent.Flags.HasFlag(EnableParent.Flag.SetEnableStateToOppositeOfParent);
}

Thing? Describe(IPlacedObjectGetter reference)
{
    if (reference.Placement is null || !forms.TryResolve<ISkyrimMajorRecordGetter>(reference.Base.FormKey, out var form))
    {
        return null;
    }

    var light = form is ILightGetter l ? new Lamp(l.Radius + (reference.Radius ?? 0), l.FadeValue, [l.Color.R, l.Color.G, l.Color.B]) : null;
    var model = (form as IModeledGetter)?.Model;
    var mesh = Mesh(model) is { } file && !Helper().IsMatch(file) ? file : null;
    var swaps = model?.AlternateTextures?.Select(s => new Swap(s.Name, Maps(s.NewTexture.FormKey))).ToList();
    return mesh is null && light is null ? null
        : new Thing(reference.FormKey.IDString(), form.EditorID ?? "", mesh, Position(reference), Rotation(reference), reference.Scale ?? 1, swaps, light);
}

string?[] Maps(FormKey set) => forms.TryResolve<ITextureSetGetter>(set, out var t)
    ? [Under("textures/", t.Diffuse?.GivenPath), Under("textures/", t.NormalOrGloss?.GivenPath)]
    : [];

byte[]? Copy(string path)
{
    var loose = Path.Combine(mod, path);
    var bytes = File.Exists(loose) ? File.ReadAllBytes(loose) : archives.TryGetValue(path, out var file) ? file.GetBytes() : null;
    if (bytes is null)
    {
        missing.Add(path);
        return null;
    }

    var target = Path.GetFullPath(Path.Combine(output, "data", path));
    if (!target.StartsWith(Path.GetFullPath(output), StringComparison.OrdinalIgnoreCase))
    {
        throw new InvalidOperationException($"path out of the work folder: {path}");
    }

    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
    File.WriteAllBytes(target, bytes);
    return bytes;
}

static float[] Position(IPlacedObjectGetter r) => [r.Placement!.Position.X, r.Placement.Position.Y, r.Placement.Position.Z];

static float[] Rotation(IPlacedObjectGetter r) => [r.Placement!.Rotation.X, r.Placement.Rotation.Y, r.Placement.Rotation.Z];

static string? Mesh(IModelGetter? model) => Under("meshes/", model?.File.GivenPath);

static string Clean(string path) => path.Trim().Replace('\\', '/').ToLowerInvariant();

static string? Under(string root, string? path)
{
    if (string.IsNullOrWhiteSpace(path))
    {
        return null;
    }

    var clean = Clean(path);
    var at = clean.LastIndexOf(root, StringComparison.Ordinal);
    return at >= 0 ? clean[at..] : root + clean.TrimStart('/');
}

internal sealed record Lamp(float Radius, float Fade, int[] Color);

internal sealed record Swap(string Shape, string?[] Maps);

internal sealed record Thing(string Id, string EditorId, string? Model, float[] Position, float[] Rotation, float Scale, List<Swap>? Swaps, Lamp? Light);

internal sealed record Trophy(string Name, string Glass, string Real, float[] Position, float[] Rotation, float Scale, string Hint);

internal static partial class Program
{
    // Markers of the editor: never seen in game.
    [GeneratedRegex(@"(^|/)(marker|effects/fxcameraattach)|marker[^/]*\.nif$")]
    private static partial Regex Helper();

    [GeneratedRegex(@"[\x20-\x7e]{3,}?\.dds", RegexOptions.IgnoreCase)]
    private static partial Regex TexturePath();
}
