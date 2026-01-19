using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameVoxelTestWindows.Blocks;

namespace MonoGameVoxelTestWindows.Rendering;

/// <summary>
/// Represents a command to render a block model in the world.
/// Contains all data needed to render a block without requiring graphics state.
/// </summary>
public readonly record struct BlockRenderCommand
{
    /// <summary>
    /// The block type to render.
    /// </summary>
    public BlockType Type { get; init; }
    
    /// <summary>
    /// The world position of the block.
    /// </summary>
    public Vector3 Position { get; init; }
    
    /// <summary>
    /// The scale factor for the block model.
    /// </summary>
    public float Scale { get; init; }
    
    /// <summary>
    /// The offset to center the model at origin.
    /// </summary>
    public Vector3 Offset { get; init; }
    
    /// <summary>
    /// The base color of the block.
    /// </summary>
    public Color BaseColor { get; init; }
    
    /// <summary>
    /// The damage percentage (0.0 to 1.0) for visual tinting.
    /// </summary>
    public float DamagePercent { get; init; }
    
    /// <summary>
    /// The model to render.
    /// </summary>
    public Model Model { get; init; }
}

/// <summary>
/// Represents a command to render a damage crack overlay on a block.
/// </summary>
public readonly record struct CrackRenderCommand
{
    /// <summary>
    /// The world position of the block.
    /// </summary>
    public Vector3 Position { get; init; }
    
    /// <summary>
    /// The scale factor for the block model.
    /// </summary>
    public float Scale { get; init; }
    
    /// <summary>
    /// The offset to center the model at origin.
    /// </summary>
    public Vector3 Offset { get; init; }
    
    /// <summary>
    /// The crack texture to overlay (index 0-4).
    /// </summary>
    public Texture2D CrackTexture { get; init; }
    
    /// <summary>
    /// The model to render the crack on.
    /// </summary>
    public Model Model { get; init; }
}
