using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGameVoxelTestWindows.Blocks;
using MonoGameVoxelTestWindows.Entities;
using MonoGameVoxelTestWindows.Gameplay;
using MonoGameVoxelTestWindows.World;

namespace MonoGameVoxelTestWindows.Systems;

/// <summary>
/// Manages NPC AI, movement, mining, and inventory collection.
/// </summary>
public sealed class NpcUpdateSystem : INpcUpdateSystem
{
    private readonly List<NpcEntity> _npcs;
    private readonly DestructibleBlockLayer _destructibleLayer;
    private readonly ChunkManager _chunkManager;
    private readonly Inventory _inventory;

    /// <summary>
    /// Initializes a new instance of the NpcUpdateSystem class.
    /// </summary>
    public NpcUpdateSystem(
        List<NpcEntity> npcs,
        DestructibleBlockLayer destructibleLayer,
        ChunkManager chunkManager,
        Inventory inventory)
    {
        _npcs = npcs ?? throw new ArgumentNullException(nameof(npcs));
        _destructibleLayer = destructibleLayer ?? throw new ArgumentNullException(nameof(destructibleLayer));
        _chunkManager = chunkManager ?? throw new ArgumentNullException(nameof(chunkManager));
        _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
    }

    /// <inheritdoc/>
    public void UpdateNpcs(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        foreach (var npc in _npcs)
        {
            UpdateSingleNpc(npc, deltaTime, gameTime);
        }
    }

    /// <inheritdoc/>
    public bool AllBlocksDestroyedByNpcs()
    {
        return _destructibleLayer.Count == 0;
    }

    private void UpdateSingleNpc(NpcEntity npc, float deltaTime, GameTime gameTime)
    {
        // Check if NPC should return to start (storage full)
        if (!npc.ReturningToStart && npc.CollectedBlocks.Count >= npc.StorageCapacity)
        {
            npc.ReturningToStart = true;
            npc.TargetBlock = null;
        }

        if (npc.ReturningToStart)
        {
            UpdateNpcReturningToStart(npc, deltaTime);
        }
        else
        {
            UpdateNpcMining(npc, deltaTime, gameTime);
        }
    }

    private void UpdateNpcReturningToStart(NpcEntity npc, float deltaTime)
    {
        // Move back to starting position (X,Z plane only)
        Vector3 targetPos = new Vector3(npc.StartingPosition.X, npc.Position.Y, npc.StartingPosition.Z);
        Vector3 direction = targetPos - npc.Position;
        direction.Y = 0; // Constrain to X,Z plane
        float distanceXZ = new Vector2(direction.X, direction.Z).Length();

        if (distanceXZ <= 0.5f)
        {
            // Arrived at start - transfer collected blocks to inventory
            foreach (var blockType in npc.CollectedBlocks)
            {
                _inventory.AddBlock(blockType);
            }
            npc.CollectedBlocks.Clear();
            npc.ReturningToStart = false;
        }
        else
        {
            // Move towards start
            direction.Normalize();
            npc.Position += direction * npc.MoveSpeed * deltaTime;
            npc.Rotation = (float)Math.Atan2(direction.X, direction.Z);
        }
    }

    private void UpdateNpcMining(NpcEntity npc, float deltaTime, GameTime gameTime)
    {
        // Find nearest destructible block if we don't have a target
        if (!npc.TargetBlock.HasValue || 
            _destructibleLayer.GetBlock(npc.TargetBlock.Value.X, npc.TargetBlock.Value.Y, npc.TargetBlock.Value.Z) == BlockType.Air)
        {
            npc.TargetBlock = FindNearestDestructibleBlock(npc.Position);
        }

        // If we have a target, move towards it or mine it
        if (npc.TargetBlock.HasValue)
        {
            Vector3 targetCenter = new Vector3(
                npc.TargetBlock.Value.X + 0.5f,
                npc.TargetBlock.Value.Y + 0.5f,
                npc.TargetBlock.Value.Z + 0.5f
            );

            // Calculate distance in X,Z plane only
            Vector3 direction = targetCenter - npc.Position;
            direction.Y = 0; // Ignore height difference
            float distanceXZ = direction.Length();

            // Check if close enough to mine
            if (distanceXZ <= npc.DestroyRange)
            {
                MineBlock(npc, deltaTime, gameTime);
            }
            else
            {
                // Move towards target (X,Z plane only)
                direction.Normalize();
                npc.Position += direction * npc.MoveSpeed * deltaTime;
                npc.Rotation = (float)Math.Atan2(direction.X, direction.Z);
            }
        }
    }

    private void MineBlock(NpcEntity npc, float deltaTime, GameTime gameTime)
    {
        // Update mining timer
        npc.TimeSinceLastHit += deltaTime;

        // Only apply damage when timer exceeds mining speed interval
        if (npc.TimeSinceLastHit >= npc.MiningSpeed)
        {
            npc.TimeSinceLastHit = 0f; // Reset timer

            // Apply damage to the block
            var blockType = _destructibleLayer.GetBlock(
                npc.TargetBlock.Value.X, 
                npc.TargetBlock.Value.Y, 
                npc.TargetBlock.Value.Z);
            Vector3 blockPosition = new Vector3(
                npc.TargetBlock.Value.X, 
                npc.TargetBlock.Value.Y, 
                npc.TargetBlock.Value.Z);

            bool blockDestroyed = _destructibleLayer.DestroyBlock(blockPosition, npc.Strength);

            if (blockDestroyed)
            {
                // Block fully destroyed, add to NPC's collected blocks
                npc.CollectedBlocks.Add(blockType);
                MarkChunkDirtyAt(npc.TargetBlock.Value.X, npc.TargetBlock.Value.Y, npc.TargetBlock.Value.Z);

                // Clear target to find next block
                npc.TargetBlock = null;
            }
            else
            {
                // Block damaged but not destroyed - continue attacking same block
                MarkChunkDirtyAt(npc.TargetBlock.Value.X, npc.TargetBlock.Value.Y, npc.TargetBlock.Value.Z);
            }
        }
    }

    private Vector3Int? FindNearestDestructibleBlock(Vector3 fromPosition)
    {
        Vector3Int? nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (var kvp in _destructibleLayer.GetAllBlocks())
        {
            Vector3 blockCenter = new Vector3(kvp.Key.X + 0.5f, kvp.Key.Y + 0.5f, kvp.Key.Z + 0.5f);
            // Only consider X,Z distance (ignore height)
            float distanceXZ = new Vector2(blockCenter.X - fromPosition.X, blockCenter.Z - fromPosition.Z).Length();

            if (distanceXZ < nearestDistance)
            {
                nearestDistance = distanceXZ;
                nearest = kvp.Key;
            }
        }

        return nearest;
    }

    private void MarkChunkDirtyAt(int wx, int wy, int wz)
    {
        var chunk = _chunkManager.GetChunkAt(wx, wy, wz);
        if (chunk != null)
        {
            _chunkManager.MarkChunkDirty(chunk);
        }
    }
}
