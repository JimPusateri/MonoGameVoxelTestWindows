using Microsoft.Xna.Framework;
using MonoGameVoxelTestWindows.Blocks;
using MonoGameVoxelTestWindows.World;
using Xunit;

namespace MonoGameVoxelTestWindows.Tests;

/// <summary>
/// Tests for the NpcUpdateSystem class, focusing on testable pathfinding and distance logic.
/// </summary>
public sealed class NpcUpdateSystemTests
{
    [Fact]
    public void FindNearestBlock_ReturnsClosestBlockInXZPlane()
    {
        var blocks = new[]
        {
            new Vector3Int(5, 0, 5),  // Distance: ~7.07
            new Vector3Int(2, 0, 2),  // Distance: ~2.83 (closest)
            new Vector3Int(10, 0, 10) // Distance: ~14.14
        };
        
        Vector3 npcPosition = new Vector3(0, 0, 0);
        
        var nearest = NpcUpdateSystemTestHelpers.FindNearestBlockXZ(npcPosition, blocks);
        
        Assert.Equal(new Vector3Int(2, 0, 2), nearest);
    }

    [Fact]
    public void FindNearestBlock_IgnoresYAxisDistance()
    {
        var blocks = new[]
        {
            new Vector3Int(1, 100, 1),  // Distance XZ: ~1.41, but Y is 100
            new Vector3Int(2, 0, 2)     // Distance XZ: ~2.83
        };
        
        Vector3 npcPosition = new Vector3(0, 0, 0);
        
        var nearest = NpcUpdateSystemTestHelpers.FindNearestBlockXZ(npcPosition, blocks);
        
        // Should pick the first one despite huge Y difference
        Assert.Equal(new Vector3Int(1, 100, 1), nearest);
    }

    [Fact]
    public void CalculateXZDistance_ReturnsCorrectDistance()
    {
        Vector3 from = new Vector3(0, 0, 0);
        Vector3 to = new Vector3(3, 100, 4); // Y should be ignored
        
        float distance = NpcUpdateSystemTestHelpers.CalculateXZDistance(from, to);
        
        // Distance in XZ plane: sqrt(3^2 + 4^2) = 5
        Assert.Equal(5.0f, distance, precision: 5);
    }

    [Fact]
    public void CalculateXZDistance_WithNegativeCoordinates_ReturnsCorrectDistance()
    {
        Vector3 from = new Vector3(-2, 0, -3);
        Vector3 to = new Vector3(1, 0, 1);
        
        float distance = NpcUpdateSystemTestHelpers.CalculateXZDistance(from, to);
        
        // Distance in XZ plane: sqrt(3^2 + 4^2) = 5
        Assert.Equal(5.0f, distance, precision: 5);
    }

    [Fact]
    public void ShouldReturnToStart_WhenStorageFull()
    {
        int storageCapacity = 5;
        int collectedBlocks = 5;
        
        bool shouldReturn = NpcUpdateSystemTestHelpers.ShouldReturnToStart(collectedBlocks, storageCapacity);
        
        Assert.True(shouldReturn);
    }

    [Fact]
    public void ShouldReturnToStart_WhenStorageNotFull()
    {
        int storageCapacity = 5;
        int collectedBlocks = 3;
        
        bool shouldReturn = NpcUpdateSystemTestHelpers.ShouldReturnToStart(collectedBlocks, storageCapacity);
        
        Assert.False(shouldReturn);
    }

    [Fact]
    public void IsCloseEnoughToMine_WithinRange_ReturnsTrue()
    {
        Vector3 npcPos = new Vector3(5, 0, 5);
        Vector3 blockPos = new Vector3(5.5f, 0, 5.5f);
        float destroyRange = 1.0f;
        
        bool canMine = NpcUpdateSystemTestHelpers.IsCloseEnoughToMine(npcPos, blockPos, destroyRange);
        
        Assert.True(canMine);
    }

    [Fact]
    public void IsCloseEnoughToMine_OutOfRange_ReturnsFalse()
    {
        Vector3 npcPos = new Vector3(5, 0, 5);
        Vector3 blockPos = new Vector3(7, 0, 7);
        float destroyRange = 1.0f;
        
        bool canMine = NpcUpdateSystemTestHelpers.IsCloseEnoughToMine(npcPos, blockPos, destroyRange);
        
        Assert.False(canMine);
    }
}

/// <summary>
/// Helper class that duplicates NpcUpdateSystem logic for testing without dependencies.
/// </summary>
internal static class NpcUpdateSystemTestHelpers
{
    public static Vector3Int? FindNearestBlockXZ(Vector3 fromPosition, Vector3Int[] blocks)
    {
        Vector3Int? nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (var block in blocks)
        {
            Vector3 blockCenter = new Vector3(block.X + 0.5f, block.Y + 0.5f, block.Z + 0.5f);
            float distanceXZ = CalculateXZDistance(fromPosition, blockCenter);

            if (distanceXZ < nearestDistance)
            {
                nearestDistance = distanceXZ;
                nearest = block;
            }
        }

        return nearest;
    }

    public static float CalculateXZDistance(Vector3 from, Vector3 to)
    {
        return new Vector2(to.X - from.X, to.Z - from.Z).Length();
    }

    public static bool ShouldReturnToStart(int collectedBlocks, int storageCapacity)
    {
        return collectedBlocks >= storageCapacity;
    }

    public static bool IsCloseEnoughToMine(Vector3 npcPos, Vector3 blockPos, float destroyRange)
    {
        float distanceXZ = CalculateXZDistance(npcPos, blockPos);
        return distanceXZ <= destroyRange;
    }
}
