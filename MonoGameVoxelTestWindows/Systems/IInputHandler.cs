using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace MonoGameVoxelTestWindows.Systems;

/// <summary>
/// Interface for input handling functionality.
/// </summary>
public interface IInputHandler
{
    /// <summary>
    /// Processes mouse input including UI button clicks and block destruction.
    /// </summary>
    /// <param name="gameTime">The game time information.</param>
    /// <param name="isWindowActive">Whether the game window is currently active.</param>
    void ProcessMouseInput(GameTime gameTime, bool isWindowActive);
    
    /// <summary>
    /// Returns true if all destructible blocks have been destroyed.
    /// </summary>
    bool AllBlocksDestroyed();
}
