using System;
using System.Collections.Generic;
using MonoGameVoxelTestWindows.Blocks;

namespace MonoGameVoxelTestWindows.Gameplay;

public class Inventory
{
    private readonly Dictionary<BlockType, int> _blockCounts = new();

    public Inventory()
    {
        // Initialize all mineable block types to 0
        _blockCounts[BlockType.CrystalBlue] = 0;
        _blockCounts[BlockType.CrystalRed] = 0;
        _blockCounts[BlockType.CrystalGreen] = 0;
    }

    public void AddBlock(BlockType blockType)
    {
        if (_blockCounts.ContainsKey(blockType))
        {
            _blockCounts[blockType]++;
        }
    }

    public int GetCount(BlockType blockType)
    {
        return _blockCounts.TryGetValue(blockType, out int count) ? count : 0;
    }

    public IEnumerable<KeyValuePair<BlockType, int>> GetAllCounts()
    {
        return _blockCounts;
    }
    
    /// <summary>
    /// Checks if the inventory contains at least the specified quantity of a block type.
    /// </summary>
    /// <param name="blockType">The type of block to check.</param>
    /// <param name="quantity">The required quantity.</param>
    /// <returns>True if the inventory has enough blocks; otherwise false.</returns>
    public bool HasEnoughBlocks(BlockType blockType, int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("Quantity cannot be negative.", nameof(quantity));
        
        return GetCount(blockType) >= quantity;
    }
    
    /// <summary>
    /// Attempts to consume the specified quantity of a block type.
    /// </summary>
    /// <param name="blockType">The type of block to consume.</param>
    /// <param name="quantity">The number of blocks to consume.</param>
    /// <returns>True if the blocks were consumed; false if insufficient quantity available.</returns>
    public bool TryConsumeBlocks(BlockType blockType, int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("Quantity cannot be negative.", nameof(quantity));
        
        if (!HasEnoughBlocks(blockType, quantity))
            return false;
        
        _blockCounts[blockType] -= quantity;
        return true;
    }
    
    /// <summary>
    /// Converts blocks from one type to another at a 100:1 ratio.
    /// Converts all available complete batches of 100 blocks.
    /// </summary>
    /// <param name="fromType">The source block type (must be CrystalBlue or CrystalRed).</param>
    /// <param name="toType">The destination block type (must be CrystalRed or CrystalGreen).</param>
    /// <returns>The number of batches converted (e.g., 2 if 200+ blocks were available).</returns>
    /// <exception cref="ArgumentException">Thrown when conversion direction is invalid.</exception>
    public int ConvertBlocks(BlockType fromType, BlockType toType)
    {
        // Validate conversion directions
        bool validConversion = (fromType == BlockType.CrystalBlue && toType == BlockType.CrystalRed) ||
                               (fromType == BlockType.CrystalRed && toType == BlockType.CrystalGreen);
        
        if (!validConversion)
        {
            throw new ArgumentException($"Invalid conversion from {fromType} to {toType}. " +
                                      "Only Blue→Red and Red→Green conversions are allowed.");
        }
        
        int available = GetCount(fromType);
        int batches = available / 100;
        
        if (batches == 0)
            return 0;
        
        int toConvert = batches * 100;
        _blockCounts[fromType] -= toConvert;
        _blockCounts[toType] += batches;
        
        return batches;
    }
    
    /// <summary>
    /// Calculates the total wealth in base Blue crystals across all currency types.
    /// Conversion: 1 Red = 100 Blue, 1 Green = 10,000 Blue.
    /// </summary>
    /// <returns>The total wealth in Blue crystal equivalents.</returns>
    public int GetTotalWealthInBlue()
    {
        return GetCount(BlockType.CrystalBlue) +
               GetCount(BlockType.CrystalRed) * 100 +
               GetCount(BlockType.CrystalGreen) * 10000;
    }
    
    /// <summary>
    /// Checks if the player can afford a cost, considering all currency types.
    /// </summary>
    /// <param name="costInBlue">The cost in base Blue crystals.</param>
    /// <returns>True if total wealth is sufficient; otherwise false.</returns>
    public bool CanAffordMultiCurrency(int costInBlue)
    {
        if (costInBlue < 0)
            throw new ArgumentException("Cost cannot be negative.", nameof(costInBlue));
        
        return GetTotalWealthInBlue() >= costInBlue;
    }
    
    /// <summary>
    /// Attempts to consume currency to pay a cost, using multi-currency logic.
    /// Automatically breaks down higher denominations if needed to make change.
    /// </summary>
    /// <param name="costInBlue">The cost to pay in base Blue crystals.</param>
    /// <returns>True if payment succeeded; false if insufficient funds.</returns>
    public bool TryConsumeMultiCurrency(int costInBlue)
    {
        if (costInBlue < 0)
            throw new ArgumentException("Cost cannot be negative.", nameof(costInBlue));
        
        if (!CanAffordMultiCurrency(costInBlue))
            return false;
        
        int remaining = costInBlue;
        
        // Pay with Green first (10,000 Blue each)
        int greenToUse = Math.Min(remaining / 10000, GetCount(BlockType.CrystalGreen));
        _blockCounts[BlockType.CrystalGreen] -= greenToUse;
        remaining -= greenToUse * 10000;
        
        // Pay with Red (100 Blue each)
        int redToUse = Math.Min(remaining / 100, GetCount(BlockType.CrystalRed));
        _blockCounts[BlockType.CrystalRed] -= redToUse;
        remaining -= redToUse * 100;
        
        // Pay with Blue
        if (remaining <= GetCount(BlockType.CrystalBlue))
        {
            _blockCounts[BlockType.CrystalBlue] -= remaining;
            return true;
        }
        
        // Need to break down a Red into Blue
        if (GetCount(BlockType.CrystalRed) > 0)
        {
            _blockCounts[BlockType.CrystalRed] -= 1;
            _blockCounts[BlockType.CrystalBlue] += 100 - remaining;
            return true;
        }
        
        // Need to break down a Green into Red and Blue
        if (GetCount(BlockType.CrystalGreen) > 0)
        {
            _blockCounts[BlockType.CrystalGreen] -= 1;
            int change = 10000 - remaining;
            _blockCounts[BlockType.CrystalRed] += change / 100;
            _blockCounts[BlockType.CrystalBlue] += change % 100;
            return true;
        }
        
        return false;
    }
}
