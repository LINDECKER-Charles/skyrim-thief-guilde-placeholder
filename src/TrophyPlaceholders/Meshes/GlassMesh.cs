using nifly;

namespace TrophyPlaceholders.Meshes;

/// <summary>
/// Turns a mesh of the base game into its glass twin: same shapes and same relief, see-through and without a colour of its
/// own, with the reflections of the glass of the game and a faint cold light. Nothing moves it, and it stops nobody: only
/// the crosshair meets it.
/// </summary>
internal static class GlassMesh
{
    /// <summary>Share of what is behind that stays hidden.</summary>
    public const float Opacity = 0.22f;

    /// <summary>A plain dark blue-grey of the game, in place of the picture: gold in glass must not pass for gold. A lighter one looks like china.</summary>
    public const string Picture = @"textures\effects\IceSpellDiffuseColor.dds";

    /// <summary>Reflections of the alchemy glass, over the whole shape.</summary>
    public const string Reflection = @"textures\cubemaps\ShinyGlass_e.dds", ReflectionMask = @"textures\White_em.dds";

    private const float ReflectionStrength = 3f;

    /// <summary>The Cistern is dark: without a light of its own, the glass would not be seen on its shelf.</summary>
    private const float LightRed = 0.55f, LightGreen = 0.75f, LightBlue = 1f, Light = 1f;

    /// <summary>
    /// A shape cut out by its picture needs it for its outline: the map, the label of the decanter. This tint brings the
    /// picture down to the plain one, so that the drawing is left as an engraving.
    /// </summary>
    private const float EngravedRed = 0.43f, EngravedGreen = 0.55f, EngravedBlue = 0.62f;

    /// <summary>Value of the fixed objects of the game that have a collision.</summary>
    public const uint FixedWithCollision = 0x82;

    /// <summary>Collision layer of the flowers of the game: the crosshair meets it, nothing bumps into it.</summary>
    public const byte NonCollidable = 15;

    public const uint EnvironmentMap = 1;

    /// <summary>Blended by opacity; and the same, drawn only where the picture is not cut out.</summary>
    public const ushort Blended = 0x10ED, BlendedAndCut = 0x12ED;
    private const ushort Cut = 0x0200;

    /// <summary>The colours painted on the shape itself: the gold and the jewels are there as much as in the pictures.</summary>
    public const uint VertexColours = 1 << 5;

    private const uint Specular = 1, EnvironmentMapping = 1 << 7, ReceiveShadows = 1 << 8, OwnEmit = 1 << 22, RemappableTextures = 1 << 25, ZBufferTest = 1u << 31;
    private const uint ZBufferWrite = 1, DoubleSided = 1 << 4, EnvironmentMapLightFade = 1 << 15;
    private const uint ColourSlot = 0, NormalSlot = 1, ReflectionSlot = 4, MaskSlot = 5, TextureSlots = 9;

    /// <summary>Game units in a Havok unit, and thickness of the skin Havok keeps around a hull.</summary>
    private const float HavokScale = 69.99125f, HavokSkin = 0.01f;

    /// <param name="withoutShapes">Ends of the names of the shapes to leave out.</param>
    public static byte[] Make(byte[] vanilla, IReadOnlyList<string> withoutShapes)
    {
        using var nif = new NifFile(new vectoruchar(vanilla));
        foreach (var nameEnd in withoutShapes)
        {
            RemoveShapes(nif, nameEnd);
        }

        foreach (var shape in nif.GetShapes())
        {
            MakeGlass(nif, shape);
        }

        HoldStill(nif, fitToShapes: withoutShapes.Count > 0);
        RemoveOrphans(nif.GetHeader());
        return Save(nif);
    }

    private static void RemoveShapes(NifFile nif, string nameEnd)
    {
        var removed = nif.GetShapes().Where(s => s.name.get().EndsWith(nameEnd, StringComparison.Ordinal)).ToList();
        if (removed.Count == 0 || removed.Count == nif.GetShapes().Count)
        {
            throw new BuildException($"« {nameEnd} » devait désigner une partie des formes : {string.Join(", ", nif.GetShapes().Select(s => s.name.get()))}.");
        }

        foreach (var shape in removed)
        {
            nif.DeleteShape(shape);
        }
    }

    private static void MakeGlass(NifFile nif, NiShape shape)
    {
        if (nif.GetHeader().GetBlockById(nif.GetHeader().GetBlockID(nif.GetShader(shape))) is not BSLightingShaderProperty shader)
        {
            throw new BuildException($"{shape.name.get()} : matériau inattendu, seul un matériau éclairé peut devenir du verre.");
        }

        shader.controllerRef.Clear();
        shader.SetShaderType(EnvironmentMap);
        shader.shaderFlags1 = Specular | EnvironmentMapping | ReceiveShadows | OwnEmit | RemappableTextures | ZBufferTest;
        shader.shaderFlags2 = (shader.shaderFlags2 & DoubleSided) | ZBufferWrite | EnvironmentMapLightFade;
        shader.alpha = Opacity;
        shader.environmentMapScale = ReflectionStrength;
        shader.emissiveColor = new Vector3(LightRed, LightGreen, LightBlue);
        shader.emissiveMultiple = Light;
        shader.specularColor = new Vector3(1, 1, 1);
        shader.specularStrength = 1;

        for (uint slot = 0; slot < TextureSlots; slot++)
        {
            if (slot is not (ColourSlot or NormalSlot))
            {
                nif.SetTextureSlot(shape, string.Empty, slot);
            }
        }

        nif.SetTextureSlot(shape, Reflection, ReflectionSlot);
        nif.SetTextureSlot(shape, ReflectionMask, MaskSlot);
        var isCut = nif.GetAlphaProperty(shape) is { } known && (known.flags & Cut) != 0;
        if (isCut)
        {
            Engrave(nif, shape, shader);
        }
        else
        {
            nif.SetTextureSlot(shape, Picture, ColourSlot);
            shape.SetVertexColors(false);
        }

        Blend(nif, shape, isCut);
    }

    private static void Engrave(NifFile nif, NiShape shape, BSLightingShaderProperty shader)
    {
        using var tint = new Color4(EngravedRed, EngravedGreen, EngravedBlue, 1);
        using var colours = new vectorColor4(Enumerable.Repeat(tint, shape.GetNumVertices()));
        shape.SetVertexColors(true);
        nif.SetColorsForShape(shape, colours);
        shader.shaderFlags2 |= VertexColours;
    }

    /// <summary>The mesh keeps its colours in bytes.</summary>
    public static bool IsEngraving(Color4 colour) =>
        Math.Abs(colour.r - EngravedRed) < 0.01f && Math.Abs(colour.g - EngravedGreen) < 0.01f && Math.Abs(colour.b - EngravedBlue) < 0.01f;

    /// <summary>A shape cut out by its picture stays so. The game compares the opacity of the whole material: the limit follows it.</summary>
    private static void Blend(NifFile nif, NiShape shape, bool isCut)
    {
        var known = nif.GetAlphaProperty(shape);
        using var alpha = new NiAlphaProperty
        {
            flags = isCut ? BlendedAndCut : Blended,
            threshold = isCut ? (byte)(known!.threshold * Opacity) : (byte)0,
        };
        shape.SetAlphaPropertyRef(nif.GetHeader().AddBlock(alpha.Clone()));
    }

    /// <summary>The body of the fixed objects of the game, around the hull the mesh already has.</summary>
    /// <param name="fitToShapes">The hull was made for more than what is left: a box around the shapes replaces it.</param>
    private static void HoldStill(NifFile nif, bool fitToShapes)
    {
        var blocks = Blocks(nif.GetHeader()).ToList();
        blocks.OfType<BSXFlags>().Single().integerData = FixedWithCollision;

        var body = blocks.OfType<bhkRigidBody>().Single();
        body.collisionFilter = new HavokFilter { layer = NonCollidable };
        body.collisionFilterCopy = new HavokFilter { layer = NonCollidable };
        body.mass = 0;
        body.motionSystem = 5;
        body.qualityType = 0;
        body.deactivatorType = 1;
        body.solverDeactivation = 1;

        if (fitToShapes)
        {
            var (low, high) = Bounds(nif);
            Box(blocks.OfType<bhkConvexVerticesShape>().Single(), low, high);
        }
    }

    private static void Box(bhkConvexVerticesShape hull, Vector3 low, Vector3 high)
    {
        using var corners = new vectorVector4();
        foreach (var x in new[] { low.x, high.x })
        {
            foreach (var y in new[] { low.y, high.y })
            {
                foreach (var z in new[] { low.z, high.z })
                {
                    corners.Add(new Vector4 { x = x / HavokScale, y = y / HavokScale, z = z / HavokScale, w = 0 });
                }
            }
        }

        using var planes = new vectorVector4();
        void Side(float x, float y, float z, float distance) => planes.Add(new Vector4 { x = x, y = y, z = z, w = (-distance / HavokScale) - HavokSkin });
        Side(1, 0, 0, high.x);
        Side(-1, 0, 0, -low.x);
        Side(0, 1, 0, high.y);
        Side(0, -1, 0, -low.y);
        Side(0, 0, 1, high.z);
        Side(0, 0, -1, -low.z);

        hull.radius = HavokSkin;
        hull.verts.SetItems(corners);
        hull.normals.SetItems(planes);
    }

    /// <summary>Box around everything the mesh shows.</summary>
    public static (Vector3 Low, Vector3 High) Bounds(NifFile nif)
    {
        var points = nif.GetShapes().SelectMany(s =>
        {
            var place = s.GetTransformToParent();
            return nif.GetVertsForShape(s).Select(place.ApplyTransform);
        }).ToList();
        return (new(points.Min(p => p.x), points.Min(p => p.y), points.Min(p => p.z)), new(points.Max(p => p.x), points.Max(p => p.y), points.Max(p => p.z)));
    }

    public static IEnumerable<NiObject> Blocks(NiHeader header) => Enumerable.Range(0, (int)header.GetNumBlocks()).Select(i => header.GetBlockById((uint)i));

    /// <summary>What nothing refers to any more: the pulse of a shader, the material of a removed shape.</summary>
    private static void RemoveOrphans(NiHeader header)
    {
        for (var again = true; again;)
        {
            again = false;
            for (var id = header.GetNumBlocks() - 1; id > 0; id--)
            {
                if (!header.IsBlockReferenced(id, false))
                {
                    header.DeleteBlock(id);
                    again = true;
                }
            }
        }
    }

    /// <summary>The library only writes to a file.</summary>
    private static byte[] Save(NifFile nif)
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            return nif.Save(path) == 0 ? File.ReadAllBytes(path) : throw new BuildException("Écriture du mesh en verre impossible.");
        }
        finally
        {
            File.Delete(path);
        }
    }
}
