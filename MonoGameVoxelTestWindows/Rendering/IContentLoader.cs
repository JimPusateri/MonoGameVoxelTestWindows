using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameVoxelTestWindows.Blocks;

namespace MonoGameVoxelTestWindows.Rendering;

/// <summary>
/// Interface for content loading and management.
/// Provides access to all game assets including models, textures, fonts, and effects.
/// </summary>
public interface IContentLoader : IDisposable
{
    /// <summary>
    /// Loads all game content. Must be called once during initialization.
    /// </summary>
    void LoadAllContent();

    /// <summary>
    /// Gets the SpriteBatch for 2D rendering.
    /// </summary>
    SpriteBatch SpriteBatch { get; }

    /// <summary>
    /// Gets the debug font for UI text rendering.
    /// </summary>
    SpriteFont DebugFont { get; }

    /// <summary>
    /// Gets the BasicEffect used for voxel rendering.
    /// </summary>
    BasicEffect VoxelEffect { get; }

    /// <summary>
    /// Gets the array of crack textures for damage visualization (indices 0-4).
    /// </summary>
    Texture2D[] CrackTextures { get; }

    /// <summary>
    /// Gets the read-only dictionary of block models by block type.
    /// </summary>
    IReadOnlyDictionary<BlockType, Model> BlockModels { get; }

    /// <summary>
    /// Gets the read-only dictionary of block model scale factors.
    /// </summary>
    IReadOnlyDictionary<BlockType, float> BlockModelScales { get; }

    /// <summary>
    /// Gets the read-only dictionary of block model offsets for centering.
    /// </summary>
    IReadOnlyDictionary<BlockType, Vector3> BlockModelOffsets { get; }

    /// <summary>
    /// Gets the model, scale, and offset for a specific NPC type.
    /// </summary>
    /// <param name="npcType">The NPC type identifier (e.g., "keeper").</param>
    /// <returns>A tuple containing the model, scale factor, and offset vector.</returns>
    (Model model, float scale, Vector3 offset) GetNpcModel(string npcType);

    /// <summary>
    /// Calculates the scale and offset needed to fit a model into a 1x1x1 unit cube.
    /// </summary>
    /// <param name="model">The model to calculate transforms for.</param>
    /// <returns>A tuple containing the scale factor and offset vector.</returns>
    (float scale, Vector3 offset) CalculateModelTransform(Model model);
}
