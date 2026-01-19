using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameVoxelTestWindows.Blocks;

namespace MonoGameVoxelTestWindows.Rendering;

/// <summary>
/// Interface for world rendering functionality.
/// Separates rendering logic from rendering execution using command pattern.
/// </summary>
public interface IWorldRenderer
{
    /// <summary>
    /// Renders all visible blocks in the world with damage overlays.
    /// </summary>
    void Draw();
    
    /// <summary>
    /// Gets the color for a specific block type from the tile mapping.
    /// </summary>
    /// <param name="blockType">The block type to get the color for.</param>
    /// <returns>The color associated with the block type.</returns>
    Color GetBlockColor(BlockType blockType);
    
    /// <summary>
    /// Calculates the crack texture index based on damage percentage.
    /// </summary>
    /// <param name="damagePercent">The damage percentage (0.0 to 1.0).</param>
    /// <returns>The crack texture index (0-4).</returns>
    int GetCrackIndex(float damagePercent);
}
