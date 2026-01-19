using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameVoxelTestWindows.Blocks;
using MonoGameVoxelTestWindows.Input;
using MonoGameVoxelTestWindows.World;

namespace MonoGameVoxelTestWindows.Rendering;

/// <summary>
/// Renders the voxel world using a command pattern approach.
/// Separates decision logic (what to render) from execution (how to render).
/// </summary>
public sealed class WorldRenderer : IWorldRenderer
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly IContentLoader _contentLoader;
    private readonly ChunkManager _chunkManager;
    private readonly DestructibleBlockLayer _destructibleLayer;
    private readonly FpsCamera _camera;

    /// <summary>
    /// Initializes a new instance of the WorldRenderer class.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device for rendering.</param>
    /// <param name="contentLoader">The content loader for accessing models and textures.</param>
    /// <param name="chunkManager">The chunk manager for accessing world chunks.</param>
    /// <param name="destructibleLayer">The destructible block layer for damage information.</param>
    /// <param name="camera">The camera for view and projection matrices.</param>
    public WorldRenderer(
        GraphicsDevice graphicsDevice,
        IContentLoader contentLoader,
        ChunkManager chunkManager,
        DestructibleBlockLayer destructibleLayer,
        FpsCamera camera)
    {
        _graphicsDevice = graphicsDevice ?? throw new ArgumentNullException(nameof(graphicsDevice));
        _contentLoader = contentLoader ?? throw new ArgumentNullException(nameof(contentLoader));
        _chunkManager = chunkManager ?? throw new ArgumentNullException(nameof(chunkManager));
        _destructibleLayer = destructibleLayer ?? throw new ArgumentNullException(nameof(destructibleLayer));
        _camera = camera ?? throw new ArgumentNullException(nameof(camera));
    }

    /// <inheritdoc/>
    public void Draw()
    {
        // Prepare render commands
        var (blockCommands, crackCommands) = PrepareRenderCommands();
        
        // Execute render commands
        ExecuteRenderCommands(blockCommands, crackCommands);
    }

    /// <summary>
    /// Prepares all rendering commands for the current frame.
    /// This method contains the testable logic for determining what to render.
    /// </summary>
    /// <returns>A tuple containing lists of block and crack render commands.</returns>
    private (List<BlockRenderCommand> blocks, List<CrackRenderCommand> cracks) PrepareRenderCommands()
    {
        var blockCommands = new List<BlockRenderCommand>();
        var crackCommands = new List<CrackRenderCommand>();

        foreach (var chunk in _chunkManager.GetAllChunks())
        {
            foreach (var instance in chunk.BlockInstances)
            {
                if (!_contentLoader.BlockModels.TryGetValue(instance.Type, out var model))
                    continue;

                float damagePercent = _destructibleLayer.GetDamagePercent(instance.Position);
                float scale = _contentLoader.BlockModelScales[instance.Type];
                Vector3 offset = _contentLoader.BlockModelOffsets[instance.Type];
                Color blockColor = GetBlockColor(instance.Type);

                // Add block render command
                blockCommands.Add(new BlockRenderCommand
                {
                    Type = instance.Type,
                    Position = instance.Position,
                    Scale = scale,
                    Offset = offset,
                    BaseColor = blockColor,
                    DamagePercent = damagePercent,
                    Model = model
                });

                // Add crack overlay command if damaged
                if (damagePercent > 0)
                {
                    int crackIndex = GetCrackIndex(damagePercent);
                    crackCommands.Add(new CrackRenderCommand
                    {
                        Position = instance.Position,
                        Scale = scale,
                        Offset = offset,
                        CrackTexture = _contentLoader.CrackTextures[crackIndex],
                        Model = model
                    });
                }
            }
        }

        return (blockCommands, crackCommands);
    }

    /// <summary>
    /// Executes the render commands to draw blocks and crack overlays.
    /// This is the thin rendering layer that calls MonoGame APIs.
    /// </summary>
    private void ExecuteRenderCommands(List<BlockRenderCommand> blockCommands, List<CrackRenderCommand> crackCommands)
    {
        // Set up graphics state
        _graphicsDevice.BlendState = BlendState.Opaque;
        _graphicsDevice.DepthStencilState = DepthStencilState.Default;
        _graphicsDevice.RasterizerState = RasterizerState.CullCounterClockwise;
        _graphicsDevice.SamplerStates[0] = SamplerState.PointClamp;

        _contentLoader.VoxelEffect.View = _camera.View;
        _contentLoader.VoxelEffect.Projection = _camera.Projection;

        // Draw all blocks
        foreach (var cmd in blockCommands)
        {
            DrawBlock(cmd);
        }

        // Draw all crack overlays
        foreach (var cmd in crackCommands)
        {
            DrawCrack(cmd);
        }

        // Restore render states after crack overlays
        _graphicsDevice.BlendState = BlendState.Opaque;
        _graphicsDevice.DepthStencilState = DepthStencilState.Default;
    }

    /// <summary>
    /// Draws a single block using the provided render command.
    /// </summary>
    private void DrawBlock(BlockRenderCommand cmd)
    {
        Vector3 cellCenter = new Vector3(0.5f, 0.5f, 0.5f);

        foreach (var mesh in cmd.Model.Meshes)
        {
            foreach (BasicEffect effect in mesh.Effects)
            {
                // Apply transforms: scale first, then translate
                effect.World = Matrix.CreateScale(cmd.Scale) *
                              Matrix.CreateTranslation(cmd.Offset) *
                              Matrix.CreateTranslation(cellCenter + cmd.Position);
                effect.View = _camera.View;
                effect.Projection = _camera.Projection;
                effect.TextureEnabled = true;
                effect.LightingEnabled = true;
                effect.EnableDefaultLighting();

                // Convert block color to Vector3 (0-1 range)
                Vector3 baseColor = new Vector3(
                    cmd.BaseColor.R / 255f,
                    cmd.BaseColor.G / 255f,
                    cmd.BaseColor.B / 255f);

                // Apply damage tinting (base color -> darker version)
                effect.DiffuseColor = Vector3.Lerp(baseColor, baseColor * 0.5f, cmd.DamagePercent);
            }
            mesh.Draw();
        }
    }

    /// <summary>
    /// Draws a crack overlay on a damaged block.
    /// </summary>
    private void DrawCrack(CrackRenderCommand cmd)
    {
        // Enable alpha blending for crack overlay
        _graphicsDevice.BlendState = BlendState.AlphaBlend;
        _graphicsDevice.DepthStencilState = new DepthStencilState
        {
            DepthBufferEnable = true,
            DepthBufferWriteEnable = false // Don't write to depth buffer for overlay
        };

        Vector3 cellCenter = new Vector3(0.5f, 0.5f, 0.5f);

        foreach (var mesh in cmd.Model.Meshes)
        {
            foreach (BasicEffect effect in mesh.Effects)
            {
                // Save original properties
                var originalTexture = effect.Texture;
                var originalLightingEnabled = effect.LightingEnabled;
                var originalDiffuseColor = effect.DiffuseColor;

                // Scale slightly larger (1.001x) to prevent z-fighting
                effect.World = Matrix.CreateScale(cmd.Scale * 1.001f) *
                              Matrix.CreateTranslation(cmd.Offset) *
                              Matrix.CreateTranslation(cellCenter + cmd.Position);
                effect.View = _camera.View;
                effect.Projection = _camera.Projection;
                effect.TextureEnabled = true;
                effect.Texture = cmd.CrackTexture;
                effect.LightingEnabled = false;
                effect.DiffuseColor = Vector3.One; // Full white for crack texture

                mesh.Draw();

                // Restore original properties
                effect.Texture = originalTexture;
                effect.LightingEnabled = originalLightingEnabled;
                effect.DiffuseColor = originalDiffuseColor;
            }
        }
    }

    /// <inheritdoc/>
    public Color GetBlockColor(BlockType blockType)
    {
        return blockType switch
        {
            BlockType.Dirt => BlockTiles.GetTileColor(2, 0),
            BlockType.Stone => BlockTiles.GetTileColor(2, 1),
            BlockType.Grass => BlockTiles.GetTileColor(0, 0),
            BlockType.CrystalBlue => BlockTiles.GetTileColor(0, 1),
            BlockType.CrystalRed => BlockTiles.GetTileColor(1, 1),
            BlockType.CrystalGreen => BlockTiles.GetTileColor(0, 2),
            _ => BlockTiles.GetTileColor(0, 0) // Default
        };
    }

    /// <inheritdoc/>
    public int GetCrackIndex(float damagePercent)
    {
        return Math.Min((int)(damagePercent * 5), 4);
    }
}
