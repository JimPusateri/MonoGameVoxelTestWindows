using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameVoxelTestWindows.Blocks;
using MonoGameVoxelTestWindows.Entities;
using MonoGameVoxelTestWindows.Gameplay;
using MonoGameVoxelTestWindows.Input;
using MonoGameVoxelTestWindows.Rendering;
using MonoGameVoxelTestWindows.World;

namespace MonoGameVoxelTestWindows.Systems;

/// <summary>
/// Handles mouse input for UI interactions and block destruction.
/// </summary>
public sealed class InputHandler : IInputHandler
{
    private readonly IRayProvider _rayProvider;
    private readonly BlockDestructionSystem _destructionSystem;
    private readonly Inventory _inventory;
    private readonly List<NpcEntity> _npcs;
    private readonly IUIRenderer _uiRenderer;
    private readonly DestructibleBlockLayer _destructibleLayer;
    
    private MouseState _previousMouseState;
    private const float RaycastDistance = 100f;

    /// <summary>
    /// Initializes a new instance of the InputHandler class.
    /// </summary>
    public InputHandler(
        IRayProvider rayProvider,
        BlockDestructionSystem destructionSystem,
        Inventory inventory,
        List<NpcEntity> npcs,
        IUIRenderer uiRenderer,
        DestructibleBlockLayer destructibleLayer)
    {
        _rayProvider = rayProvider ?? throw new ArgumentNullException(nameof(rayProvider));
        _destructionSystem = destructionSystem ?? throw new ArgumentNullException(nameof(destructionSystem));
        _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
        _npcs = npcs ?? throw new ArgumentNullException(nameof(npcs));
        _uiRenderer = uiRenderer ?? throw new ArgumentNullException(nameof(uiRenderer));
        _destructibleLayer = destructibleLayer ?? throw new ArgumentNullException(nameof(destructibleLayer));
        
        _previousMouseState = Mouse.GetState();
    }

    /// <inheritdoc/>
    public void ProcessMouseInput(GameTime gameTime, bool isWindowActive)
    {
        var currentMouseState = Mouse.GetState();
        
        // Handle UI button clicks and block destruction on left mouse click
        if (isWindowActive && 
            currentMouseState.LeftButton == ButtonState.Pressed && 
            _previousMouseState.LeftButton == ButtonState.Released)
        {
            Point mousePos = new Point(currentMouseState.X, currentMouseState.Y);
            
            bool clickedUI = ProcessUIButtonClicks(mousePos);
            
            // Only process block destruction if didn't click UI
            if (!clickedUI)
            {
                ProcessBlockDestruction(currentMouseState);
            }
        }
        
        _previousMouseState = currentMouseState;
    }

    /// <inheritdoc/>
    public bool AllBlocksDestroyed()
    {
        return _destructibleLayer.Count == 0;
    }

    private bool ProcessUIButtonClicks(Point mousePos)
    {
        bool clickedUI = false;
        
        if (_uiRenderer.GetUpgradeStrengthButtonRect().Contains(mousePos))
        {
            clickedUI = true;
            if (_npcs.Count > 0 && _npcs[0].UpgradeStrength(_inventory))
            {
                _uiRenderer.ShowFeedback("Strength upgraded!", Color.LimeGreen);
            }
            else
            {
                _uiRenderer.ShowFeedback("Insufficient materials!", Color.Red);
            }
        }
        else if (_uiRenderer.GetUpgradeStorageButtonRect().Contains(mousePos))
        {
            clickedUI = true;
            if (_npcs.Count > 0 && _npcs[0].UpgradeStorage(_inventory))
            {
                _uiRenderer.ShowFeedback("Storage upgraded!", Color.LimeGreen);
            }
            else
            {
                _uiRenderer.ShowFeedback("Insufficient materials!", Color.Red);
            }
        }
        else if (_uiRenderer.GetConvertBlueToRedButtonRect().Contains(mousePos))
        {
            clickedUI = true;
            int converted = _inventory.ConvertBlocks(BlockType.CrystalBlue, BlockType.CrystalRed);
            if (converted > 0)
            {
                _uiRenderer.ShowFeedback($"Converted {converted * 100} Blue to {converted} Red!", Color.LimeGreen);
            }
            else
            {
                _uiRenderer.ShowFeedback("Need at least 100 Blue crystals!", Color.Red);
            }
        }
        else if (_uiRenderer.GetConvertRedToGreenButtonRect().Contains(mousePos))
        {
            clickedUI = true;
            int converted = _inventory.ConvertBlocks(BlockType.CrystalRed, BlockType.CrystalGreen);
            if (converted > 0)
            {
                _uiRenderer.ShowFeedback($"Converted {converted * 100} Red to {converted} Green!", Color.LimeGreen);
            }
            else
            {
                _uiRenderer.ShowFeedback("Need at least 100 Red crystals!", Color.Red);
            }
        }
        
        return clickedUI;
    }

    private void ProcessBlockDestruction(MouseState mouseState)
    {
        Console.WriteLine($"Mouse clicked for block destruction");
        
        Ray ray = _rayProvider.CreateRay(new Vector2(mouseState.X, mouseState.Y));
        
        var result = _destructionSystem.TryDestroyBlock(ray, RaycastDistance);
        if (result.Hit)
        {
            Console.WriteLine($"Hit block at: {result.Position.Value.X}, {result.Position.Value.Y}, {result.Position.Value.Z}");
        }
    }
}
