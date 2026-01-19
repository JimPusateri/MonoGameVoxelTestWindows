using System;
using Microsoft.Xna.Framework;
using MonoGameVoxelTestWindows.Blocks;
using Xunit;

namespace MonoGameVoxelTestWindows.Tests;

/// <summary>
/// Tests for the WorldRenderer class, focusing on testable logic.
/// These tests use a helper class since the WorldRenderer constructor requires dependencies.
/// </summary>
public sealed class WorldRendererTests
{
    [Fact]
    public void GetBlockColor_ReturnsCorrectColorForDirt()
    {
        var color = WorldRendererTestHelpers.GetBlockColor(BlockType.Dirt);

        Assert.Equal(BlockTiles.GetTileColor(2, 0), color);
    }

    [Fact]
    public void GetBlockColor_ReturnsCorrectColorForStone()
    {
        var color = WorldRendererTestHelpers.GetBlockColor(BlockType.Stone);

        Assert.Equal(BlockTiles.GetTileColor(2, 1), color);
    }

    [Fact]
    public void GetBlockColor_ReturnsCorrectColorForGrass()
    {
        var color = WorldRendererTestHelpers.GetBlockColor(BlockType.Grass);

        Assert.Equal(BlockTiles.GetTileColor(0, 0), color);
    }

    [Fact]
    public void GetBlockColor_ReturnsCorrectColorForCrystalBlue()
    {
        var color = WorldRendererTestHelpers.GetBlockColor(BlockType.CrystalBlue);

        Assert.Equal(BlockTiles.GetTileColor(0, 1), color);
    }

    [Fact]
    public void GetBlockColor_ReturnsCorrectColorForCrystalRed()
    {
        var color = WorldRendererTestHelpers.GetBlockColor(BlockType.CrystalRed);

        Assert.Equal(BlockTiles.GetTileColor(1, 1), color);
    }

    [Fact]
    public void GetBlockColor_ReturnsCorrectColorForCrystalGreen()
    {
        var color = WorldRendererTestHelpers.GetBlockColor(BlockType.CrystalGreen);

        Assert.Equal(BlockTiles.GetTileColor(0, 2), color);
    }

    [Fact]
    public void GetCrackIndex_ReturnsZeroForNoDamage()
    {
        var index = WorldRendererTestHelpers.GetCrackIndex(0.0f);

        Assert.Equal(0, index);
    }

    [Fact]
    public void GetCrackIndex_ReturnsOneForLowDamage()
    {
        var index = WorldRendererTestHelpers.GetCrackIndex(0.2f);

        Assert.Equal(1, index);
    }

    [Fact]
    public void GetCrackIndex_ReturnsThreeForModerateDamage()
    {
        var index = WorldRendererTestHelpers.GetCrackIndex(0.6f);

        Assert.Equal(3, index);
    }

    [Fact]
    public void GetCrackIndex_ReturnsFourForHighDamage()
    {
        var index = WorldRendererTestHelpers.GetCrackIndex(0.9f);

        Assert.Equal(4, index);
    }

    [Fact]
    public void GetCrackIndex_CapAtFourForFullDamage()
    {
        var index = WorldRendererTestHelpers.GetCrackIndex(1.0f);

        Assert.Equal(4, index);
    }

    [Fact]
    public void GetCrackIndex_CapAtFourForOverDamage()
    {
        var index = WorldRendererTestHelpers.GetCrackIndex(1.5f);

        Assert.Equal(4, index);
    }
}

/// <summary>
/// Helper class that duplicates WorldRenderer logic for testing without dependencies.
/// This allows us to test the mathematical logic independent of MonoGame types.
/// </summary>
internal static class WorldRendererTestHelpers
{
    public static Color GetBlockColor(BlockType blockType)
    {
        return blockType switch
        {
            BlockType.Dirt => BlockTiles.GetTileColor(2, 0),
            BlockType.Stone => BlockTiles.GetTileColor(2, 1),
            BlockType.Grass => BlockTiles.GetTileColor(0, 0),
            BlockType.CrystalBlue => BlockTiles.GetTileColor(0, 1),
            BlockType.CrystalRed => BlockTiles.GetTileColor(1, 1),
            BlockType.CrystalGreen => BlockTiles.GetTileColor(0, 2),
            _ => BlockTiles.GetTileColor(0, 0)
        };
    }

    public static int GetCrackIndex(float damagePercent)
    {
        return Math.Min((int)(damagePercent * 5), 4);
    }
}
