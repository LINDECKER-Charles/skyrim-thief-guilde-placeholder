using nifly;
using TrophyPlaceholders.Meshes;

namespace TrophyPlaceholders.Verification;

/// <summary>Reads a glass mesh back: see-through, still, and with nothing left of what moved the original.</summary>
internal static class GlassVerifier
{
    public static IReadOnlyList<string> Verify(string name, byte[] mesh)
    {
        using var nif = new NifFile(new vectoruchar(mesh));
        var problems = new List<string>();
        void Check(bool condition, string problem)
        {
            if (!condition)
            {
                problems.Add($"{name} : {problem}");
            }
        }

        var header = nif.GetHeader();
        var blocks = GlassMesh.Blocks(header).ToList();
        Check(nif.IsValid() && !nif.HasUnknown(), "mesh illisible");
        Check(!blocks.Any(b => b is NiTimeController or NiInterpolator), "contient encore une animation");
        Check(blocks.OfType<BSXFlags>().All(f => f.integerData == GlassMesh.FixedWithCollision), "n'est pas déclaré fixe");

        var bodies = blocks.OfType<bhkRigidBody>().ToList();
        Check(bodies.Count == 1 && bodies.All(b => b.mass == 0 && b.collisionFilter.layer == GlassMesh.NonCollidable), "collision qui bouge, ou qui arrête quelque chose");

        var shapes = nif.GetShapes().ToList();
        Check(shapes.Count > 0, "aucune forme");
        foreach (var shape in shapes)
        {
            var shader = header.GetBlockById(header.GetBlockID(nif.GetShader(shape))) as BSLightingShaderProperty;
            Check(shader is not null && Math.Abs(shader.alpha - GlassMesh.Opacity) < 0.001f, $"{shape.name.get()} n'est pas transparent");
            Check(nif.GetAlphaProperty(shape)?.flags is GlassMesh.Blended or GlassMesh.BlendedAndCut, $"{shape.name.get()} n'est pas mélangé au fond");
            Check(nif.GetTexturePathByIndex(shape, 0).Length > 0 && nif.GetTexturePathByIndex(shape, 1).Length > 0, $"{shape.name.get()} a perdu ses textures");
        }

        for (uint id = 0; id < blocks.Count; id++)
        {
            using var links = new setNiRef();
            blocks[(int)id].GetChildRefs(links);
            blocks[(int)id].GetPtrs(links);
            Check(links.All(l => l.IsEmpty() || l.index < blocks.Count), $"bloc {id} lié à un bloc absent");
        }

        return problems;
    }
}
