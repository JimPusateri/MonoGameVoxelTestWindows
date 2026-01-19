using Microsoft.Xna.Framework;

namespace MonoGameVoxelTestWindows.Systems;

/// <summary>
/// Interface for NPC update system functionality.
/// </summary>
public interface INpcUpdateSystem
{
    /// <summary>
    /// Updates all NPCs including movement, mining, and inventory collection.
    /// </summary>
    /// <param name="gameTime">The game time information.</param>
    void UpdateNpcs(GameTime gameTime);
    
    /// <summary>
    /// Returns true if NPCs have destroyed all blocks.
    /// </summary>
    bool AllBlocksDestroyedByNpcs();
}
