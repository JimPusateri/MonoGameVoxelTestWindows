using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGameVoxelTestWindows.Blocks;
using MonoGameVoxelTestWindows.Rendering;

namespace MonoGameVoxelTestWindows.Systems;

/// <summary>
/// Manages loading and disposal of all game content including models, textures, fonts, and effects.
/// Implements hybrid disposal pattern: disposes manually-created resources while allowing
/// ContentManager to handle content-loaded resources.
/// </summary>
public sealed class ContentLoader : IContentLoader
{
    private readonly ContentManager _content;
    private readonly GraphicsDevice _graphicsDevice;
    
    private SpriteBatch _spriteBatch;
    private SpriteFont _debugFont;
    private BasicEffect _voxelEffect;
    private TextureAtlas _atlas;
    private Texture2D[] _crackTextures;
    private readonly Dictionary<BlockType, Model> _blockModels = new();
    private readonly Dictionary<BlockType, float> _blockModelScales = new();
    private readonly Dictionary<BlockType, Vector3> _blockModelOffsets = new();
    private readonly Dictionary<string, (Model model, float scale, Vector3 offset)> _npcModels = new();

    /// <summary>
    /// Initializes a new instance of the ContentLoader class.
    /// </summary>
    /// <param name="content">The ContentManager for loading assets.</param>
    /// <param name="graphicsDevice">The GraphicsDevice for creating graphics resources.</param>
    public ContentLoader(ContentManager content, GraphicsDevice graphicsDevice)
    {
        _content = content ?? throw new ArgumentNullException(nameof(content));
        _graphicsDevice = graphicsDevice ?? throw new ArgumentNullException(nameof(graphicsDevice));
    }

    /// <inheritdoc/>
    public void LoadAllContent()
    {
        // Create SpriteBatch for 2D rendering
        _spriteBatch = new SpriteBatch(_graphicsDevice);
        
        // Load font
        _debugFont = _content.Load<SpriteFont>("DebugFont");
        
        // Create texture atlas procedurally
        _atlas = TextureAtlas.CreateColorAtlas(
            _graphicsDevice,
            tileSizePx: 16,
            tilesX: 3,
            tilesY: 2,
            BlockTiles.GetTileColor
        );
        
        // Create voxel effect
        _voxelEffect = new BasicEffect(_graphicsDevice)
        {
            World = Matrix.Identity,
            TextureEnabled = true,
            Texture = _atlas.Texture,
            LightingEnabled = false,
            VertexColorEnabled = true
        };
        
        // Set crisp pixel sampling
        _graphicsDevice.SamplerStates[0] = SamplerState.PointClamp;
        
        // Load crack textures for damage visualization
        _crackTextures = new Texture2D[5];
        for (int i = 0; i < 5; i++)
        {
            _crackTextures[i] = _content.Load<Texture2D>($"images/crack_{i}");
        }
        
        // Load block models
        LoadBlockModels();
        
        // Load NPC models
        LoadNpcModels();
    }

    private void LoadBlockModels()
    {
        // Load all block type models
        var blockTypes = new[]
        {
            BlockType.Grass,
            BlockType.Dirt,
            BlockType.Stone,
            BlockType.CrystalBlue,
            BlockType.CrystalRed,
            BlockType.CrystalGreen
        };
        
        foreach (var blockType in blockTypes)
        {
            var model = _content.Load<Model>("models/shape-cube-rounded");
            _blockModels[blockType] = model;
            
            var (scale, offset) = CalculateModelTransform(model);
            _blockModelScales[blockType] = scale;
            _blockModelOffsets[blockType] = offset;
            
            Console.WriteLine($"{blockType}: scale={scale:F4}, offset={offset}");
        }
    }

    private void LoadNpcModels()
    {
        // Load keeper NPC model
        var keeperModel = _content.Load<Model>("models/character-keeper");
        var (scale, offset) = CalculateModelTransform(keeperModel);
        _npcModels["keeper"] = (keeperModel, scale, offset);
    }

    /// <inheritdoc/>
    public SpriteBatch SpriteBatch => _spriteBatch;

    /// <inheritdoc/>
    public SpriteFont DebugFont => _debugFont;

    /// <inheritdoc/>
    public BasicEffect VoxelEffect => _voxelEffect;

    /// <inheritdoc/>
    public Texture2D[] CrackTextures => _crackTextures;

    /// <inheritdoc/>
    public IReadOnlyDictionary<BlockType, Model> BlockModels => _blockModels;

    /// <inheritdoc/>
    public IReadOnlyDictionary<BlockType, float> BlockModelScales => _blockModelScales;

    /// <inheritdoc/>
    public IReadOnlyDictionary<BlockType, Vector3> BlockModelOffsets => _blockModelOffsets;

    /// <inheritdoc/>
    public (Model model, float scale, Vector3 offset) GetNpcModel(string npcType)
    {
        if (!_npcModels.TryGetValue(npcType, out var modelData))
        {
            throw new ArgumentException($"NPC model not found for type: {npcType}", nameof(npcType));
        }
        return modelData;
    }

    /// <inheritdoc/>
    public (float scale, Vector3 offset) CalculateModelTransform(Model model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        // Calculate the actual bounding box by examining all vertices
        Vector3 min = new Vector3(float.MaxValue);
        Vector3 max = new Vector3(float.MinValue);

        foreach (var mesh in model.Meshes)
        {
            foreach (var meshPart in mesh.MeshParts)
            {
                var vertexBuffer = meshPart.VertexBuffer;
                var vertexData = new byte[vertexBuffer.VertexCount * vertexBuffer.VertexDeclaration.VertexStride];
                vertexBuffer.GetData(vertexData);

                // Parse positions (assuming first 3 floats are position)
                for (int i = 0; i < vertexBuffer.VertexCount; i++)
                {
                    int dataOffset = i * vertexBuffer.VertexDeclaration.VertexStride;
                    float x = BitConverter.ToSingle(vertexData, dataOffset);
                    float y = BitConverter.ToSingle(vertexData, dataOffset + 4);
                    float z = BitConverter.ToSingle(vertexData, dataOffset + 8);

                    Vector3 pos = new Vector3(x, y, z);
                    min = Vector3.Min(min, pos);
                    max = Vector3.Max(max, pos);
                }
            }
        }

        // Calculate center and size of the bounding box
        Vector3 center = (min + max) * 0.5f;
        Vector3 size = max - min;

        // Find the largest dimension
        float maxDimension = Math.Max(Math.Max(size.X, size.Y), size.Z);

        // Scale to fit in a 1x1x1 unit cube
        float scale = maxDimension > 0 ? 1.0f / maxDimension : 1.0f;

        // Offset to center the model at origin after scaling
        Vector3 offset = -center * scale;

        return (scale, offset);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        // Dispose manually-created resources
        _spriteBatch?.Dispose();
        _voxelEffect?.Dispose();
        _atlas?.Dispose();
        
        // ContentManager-loaded resources (models, crack textures, fonts) 
        // are disposed by ContentManager automatically
    }
}
