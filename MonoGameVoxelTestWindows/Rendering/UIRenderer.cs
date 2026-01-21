using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameVoxelTestWindows.Blocks;
using MonoGameVoxelTestWindows.Entities;
using MonoGameVoxelTestWindows.Gameplay;
using MonoGameVoxelTestWindows.Input;
using MonoGameVoxelTestWindows.World;

namespace MonoGameVoxelTestWindows.Rendering;

/// <summary>
/// Renders all UI elements including debug HUD, inventory display, miner stats, and interactive buttons.
/// Implements IDisposable to manage the white pixel texture resource.
/// </summary>
public sealed class UIRenderer : IUIRenderer
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly IContentLoader _contentLoader;
    private readonly FpsCamera _camera;
    private readonly Inventory _inventory;
    private readonly List<NpcEntity> _npcs;
    private readonly DestructibleBlockLayer _destructibleLayer;
    
    private readonly Texture2D _whitePixel;
    
    // UI feedback system
    private string _feedbackMessage = "";
    private float _feedbackTimer = 0f;
    private Color _feedbackColor = Color.White;
    private const float FeedbackDuration = 2.0f;
    
    // Button layout constants
    private const int ButtonStartX = 310;
    private const int ButtonRow1Y = 720;
    private const int ButtonRow2Y = 760;
    private const int ButtonWidth = 250;
    private const int ButtonHeight = 30;
    private const int ButtonSpacingX = 260;

    /// <summary>
    /// Initializes a new instance of the UIRenderer class.
    /// </summary>
    public UIRenderer(
        GraphicsDevice graphicsDevice,
        IContentLoader contentLoader,
        FpsCamera camera,
        Inventory inventory,
        List<NpcEntity> npcs,
        DestructibleBlockLayer destructibleLayer)
    {
        _graphicsDevice = graphicsDevice ?? throw new ArgumentNullException(nameof(graphicsDevice));
        _contentLoader = contentLoader ?? throw new ArgumentNullException(nameof(contentLoader));
        _camera = camera ?? throw new ArgumentNullException(nameof(camera));
        _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
        _npcs = npcs ?? throw new ArgumentNullException(nameof(npcs));
        _destructibleLayer = destructibleLayer ?? throw new ArgumentNullException(nameof(destructibleLayer));
        
        // Create white pixel texture for UI rendering (1x1 white texture)
        _whitePixel = new Texture2D(_graphicsDevice, 1, 1);
        _whitePixel.SetData(new[] { Color.White });
    }

    /// <inheritdoc/>
    public void Draw()
    {
        DrawDebugHud();
        DrawInventory();
        DrawMinerStatsAndControls();
    }

    /// <inheritdoc/>
    public void UpdateFeedbackTimer(GameTime gameTime)
    {
        if (_feedbackTimer > 0)
        {
            _feedbackTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_feedbackTimer < 0)
                _feedbackTimer = 0;
        }
    }

    /// <inheritdoc/>
    public void ShowFeedback(string message, Color color)
    {
        _feedbackMessage = message;
        _feedbackColor = color;
        _feedbackTimer = FeedbackDuration;
    }

    private void DrawDebugHud()
    {
        var pos = _camera.Position;
        float yawDeg = MathHelper.ToDegrees(_camera.Yaw);
        float pitchDeg = MathHelper.ToDegrees(_camera.Pitch);
        var fwd = _camera.Forward();

        string text =
            $"Pos:  X={pos.X:0.00}  Y={pos.Y:0.00}  Z={pos.Z:0.00}\n" +
            $"Yaw:  {yawDeg:0.00}   Pitch: {pitchDeg:0.00}\n" +
            $"Fwd:  X={fwd.X:0.00}  Y={fwd.Y:0.00}  Z={fwd.Z:0.00}";

        _contentLoader.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _contentLoader.SpriteBatch.DrawString(_contentLoader.DebugFont, text, new Vector2(12, 12), Color.White);
        _contentLoader.SpriteBatch.End();
    }

    private void DrawInventory()
    {
        int blueCount = _inventory.GetCount(BlockType.CrystalBlue);
        int redCount = _inventory.GetCount(BlockType.CrystalRed);
        int greenCount = _inventory.GetCount(BlockType.CrystalGreen);

        string inventoryText =
            $"Inventory:\n" +
            $"Blue:  {blueCount}\n" +
            $"Red:   {redCount}\n" +
            $"Green: {greenCount}";

        _contentLoader.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _contentLoader.SpriteBatch.DrawString(_contentLoader.DebugFont, inventoryText, new Vector2(1400, 12), Color.White);
        _contentLoader.SpriteBatch.End();
    }

    private void DrawMinerStatsAndControls()
    {
        if (_npcs.Count == 0) return;
        var miner = _npcs[0];

        string strengthCostDisplay = NpcEntity.GetUpgradeCostDisplay(miner.StrengthLevel);
        string storageCostDisplay = NpcEntity.GetUpgradeCostDisplay(miner.StorageLevel);

        string statsText =
            $"=== MINER STATS ===\n" +
            $"Strength: {miner.Strength} (Level {miner.StrengthLevel})\n" +
            $"Storage: {miner.StorageCapacity} (Level {miner.StorageLevel})\n" +
            $"Difficulty: {_destructibleLayer.DifficultyMultiplier:F2}x\n" +
            $"\n" +
            $"=== UPGRADES ===\n" +
            $"[1] Strength [{strengthCostDisplay}]\n" +
            $"[2] Storage [{storageCostDisplay}]\n" +
            $"\n" +
            $"=== CONVERT ===\n" +
            $"[3] Blue->Red (100:1)\n" +
            $"[4] Red->Green (100:1)";

        _contentLoader.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);

        // Draw stats at bottom-left
        _contentLoader.SpriteBatch.DrawString(_contentLoader.DebugFont, statsText, new Vector2(10, 620), Color.White);

        // Draw clickable buttons
        DrawButton(GetUpgradeStrengthButtonRect(), $"Upgrade Strength [{strengthCostDisplay}]", Color.DarkBlue);
        DrawButton(GetUpgradeStorageButtonRect(), $"Upgrade Storage [{storageCostDisplay}]", Color.DarkGreen);
        DrawButton(GetConvertBlueToRedButtonRect(), "Blue->Red (100:1)", Color.DarkCyan);
        DrawButton(GetConvertRedToGreenButtonRect(), "Red->Green (100:1)", Color.DarkMagenta);

        // Draw feedback message if active
        if (_feedbackTimer > 0)
        {
            Vector2 feedbackPos = new Vector2(ButtonStartX, 800);
            _contentLoader.SpriteBatch.DrawString(_contentLoader.DebugFont, _feedbackMessage, feedbackPos, _feedbackColor);
        }

        _contentLoader.SpriteBatch.End();
    }

    private void DrawButton(Rectangle rect, string text, Color bgColor)
    {
        var spriteBatch = _contentLoader.SpriteBatch;
        var font = _contentLoader.DebugFont;

        // Draw background
        spriteBatch.Draw(_whitePixel, rect, bgColor);

        // Draw border
        spriteBatch.Draw(_whitePixel, new Rectangle(rect.X, rect.Y, rect.Width, 2), Color.White); // Top
        spriteBatch.Draw(_whitePixel, new Rectangle(rect.X, rect.Bottom - 2, rect.Width, 2), Color.White); // Bottom
        spriteBatch.Draw(_whitePixel, new Rectangle(rect.X, rect.Y, 2, rect.Height), Color.White); // Left
        spriteBatch.Draw(_whitePixel, new Rectangle(rect.Right - 2, rect.Y, 2, rect.Height), Color.White); // Right

        // Draw text centered
        Vector2 textSize = font.MeasureString(text);
        Vector2 textPos = new Vector2(
            rect.X + (rect.Width - textSize.X) / 2,
            rect.Y + (rect.Height - textSize.Y) / 2
        );
        spriteBatch.DrawString(font, text, textPos, Color.White);
    }

    /// <inheritdoc/>
    public Rectangle GetUpgradeStrengthButtonRect()
    {
        return new Rectangle(ButtonStartX, ButtonRow1Y, ButtonWidth, ButtonHeight);
    }

    /// <inheritdoc/>
    public Rectangle GetUpgradeStorageButtonRect()
    {
        return new Rectangle(ButtonStartX + ButtonSpacingX, ButtonRow1Y, ButtonWidth, ButtonHeight);
    }

    /// <inheritdoc/>
    public Rectangle GetConvertBlueToRedButtonRect()
    {
        return new Rectangle(ButtonStartX, ButtonRow2Y, ButtonWidth, ButtonHeight);
    }

    /// <inheritdoc/>
    public Rectangle GetConvertRedToGreenButtonRect()
    {
        return new Rectangle(ButtonStartX + ButtonSpacingX, ButtonRow2Y, ButtonWidth, ButtonHeight);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _whitePixel?.Dispose();
    }
}
