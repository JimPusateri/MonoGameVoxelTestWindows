using System;
using Microsoft.Xna.Framework;

namespace MonoGameVoxelTestWindows.Rendering;

/// <summary>
/// Interface for UI rendering functionality.
/// </summary>
public interface IUIRenderer : IDisposable
{
    /// <summary>
    /// Renders all UI elements (debug HUD, inventory, miner stats, controls, feedback).
    /// </summary>
    void Draw();
    
    /// <summary>
    /// Updates the feedback timer. Should be called every frame in Update().
    /// </summary>
    /// <param name="gameTime">The game time information.</param>
    void UpdateFeedbackTimer(GameTime gameTime);
    
    /// <summary>
    /// Shows a feedback message to the user.
    /// </summary>
    /// <param name="message">The message to display.</param>
    /// <param name="color">The color of the message.</param>
    void ShowFeedback(string message, Color color);
    
    /// <summary>
    /// Gets the rectangle bounds for the upgrade strength button.
    /// </summary>
    Rectangle GetUpgradeStrengthButtonRect();
    
    /// <summary>
    /// Gets the rectangle bounds for the upgrade storage button.
    /// </summary>
    Rectangle GetUpgradeStorageButtonRect();
    
    /// <summary>
    /// Gets the rectangle bounds for the convert blue to red button.
    /// </summary>
    Rectangle GetConvertBlueToRedButtonRect();
    
    /// <summary>
    /// Gets the rectangle bounds for the convert red to green button.
    /// </summary>
    Rectangle GetConvertRedToGreenButtonRect();
}
