using Microsoft.Xna.Framework;

namespace MonoGameVoxelTestWindows.Rendering;

/// <summary>
/// Interface for NPC rendering functionality.
/// Separates rendering logic from rendering execution using command pattern.
/// </summary>
public interface INpcRenderer
{
    /// <summary>
    /// Renders all NPCs in the world.
    /// </summary>
    void Draw();
    
    /// <summary>
    /// Calculates the world transform matrix for an NPC.
    /// </summary>
    /// <param name="scale">The scale factor for the NPC model.</param>
    /// <param name="offset">The offset to center the model at origin.</param>
    /// <param name="rotation">The rotation angle in radians (around Y-axis).</param>
    /// <param name="position">The world position of the NPC.</param>
    /// <returns>The world transform matrix for the NPC.</returns>
    Matrix CalculateNpcTransform(float scale, Vector3 offset, float rotation, Vector3 position);
}
