using Microsoft.Xna.Framework;

namespace MonoGameVoxelTestWindows.Input;

/// <summary>
/// Interface for creating rays from screen coordinates.
/// Abstracts Viewport.Unproject to enable testability.
/// </summary>
public interface IRayProvider
{
    /// <summary>
    /// Creates a ray from a screen coordinate.
    /// </summary>
    /// <param name="screenPoint">The screen coordinate (X, Y).</param>
    /// <returns>A ray in world space originating from the screen point.</returns>
    Ray CreateRay(Vector2 screenPoint);
}
