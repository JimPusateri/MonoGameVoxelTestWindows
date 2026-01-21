using Xunit;
using MonoGameVoxelTestWindows.Blocks;
using MonoGameVoxelTestWindows.Gameplay;

namespace MonoGameVoxelTestWindows.Tests;

public class InventoryTests
{
    [Fact]
    public void AddBlock_IncrementsCount()
    {
        var inventory = new Inventory();
        
        inventory.AddBlock(BlockType.CrystalBlue);
        
        Assert.Equal(1, inventory.GetCount(BlockType.CrystalBlue));
    }

    [Fact]
    public void GetBlockCount_ReturnsZeroForUninitialized()
    {
        var inventory = new Inventory();
        
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalRed));
    }

    [Fact]
    public void AddBlock_MultipleTimesAccumulates()
    {
        var inventory = new Inventory();
        
        inventory.AddBlock(BlockType.CrystalGreen);
        inventory.AddBlock(BlockType.CrystalGreen);
        inventory.AddBlock(BlockType.CrystalGreen);
        
        Assert.Equal(3, inventory.GetCount(BlockType.CrystalGreen));
    }

    [Fact]
    public void AddBlock_DifferentTypesTrackedSeparately()
    {
        var inventory = new Inventory();
        
        inventory.AddBlock(BlockType.CrystalBlue);
        inventory.AddBlock(BlockType.CrystalBlue);
        inventory.AddBlock(BlockType.CrystalRed);
        
        Assert.Equal(2, inventory.GetCount(BlockType.CrystalBlue));
        Assert.Equal(1, inventory.GetCount(BlockType.CrystalRed));
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalGreen));
    }
    
    [Fact]
    public void HasEnoughBlocks_WithSufficientQuantity_ReturnsTrue()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalBlue);
        inventory.AddBlock(BlockType.CrystalBlue);
        
        bool result = inventory.HasEnoughBlocks(BlockType.CrystalBlue, 2);
        
        Assert.True(result);
    }
    
    [Fact]
    public void HasEnoughBlocks_WithInsufficientQuantity_ReturnsFalse()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalBlue);
        
        bool result = inventory.HasEnoughBlocks(BlockType.CrystalBlue, 2);
        
        Assert.False(result);
    }
    
    [Fact]
    public void HasEnoughBlocks_WithZeroQuantity_ReturnsTrue()
    {
        var inventory = new Inventory();
        
        bool result = inventory.HasEnoughBlocks(BlockType.CrystalBlue, 0);
        
        Assert.True(result);
    }
    
    [Fact]
    public void HasEnoughBlocks_WithNegativeQuantity_ThrowsException()
    {
        var inventory = new Inventory();
        
        Assert.Throws<System.ArgumentException>(() => 
            inventory.HasEnoughBlocks(BlockType.CrystalBlue, -1));
    }
    
    [Fact]
    public void TryConsumeBlocks_WithSufficientQuantity_ReturnsTrue()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalBlue);
        inventory.AddBlock(BlockType.CrystalBlue);
        
        bool result = inventory.TryConsumeBlocks(BlockType.CrystalBlue, 2);
        
        Assert.True(result);
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalBlue));
    }
    
    [Fact]
    public void TryConsumeBlocks_WithInsufficientQuantity_ReturnsFalse()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalBlue);
        
        bool result = inventory.TryConsumeBlocks(BlockType.CrystalBlue, 2);
        
        Assert.False(result);
        Assert.Equal(1, inventory.GetCount(BlockType.CrystalBlue)); // Not consumed
    }
    
    [Fact]
    public void TryConsumeBlocks_WithExactQuantity_Success()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 100; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        bool result = inventory.TryConsumeBlocks(BlockType.CrystalBlue, 100);
        
        Assert.True(result);
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalBlue));
    }
    
    [Fact]
    public void TryConsumeBlocks_WithNegativeQuantity_ThrowsException()
    {
        var inventory = new Inventory();
        
        Assert.Throws<System.ArgumentException>(() => 
            inventory.TryConsumeBlocks(BlockType.CrystalBlue, -5));
    }
    
    [Fact]
    public void ConvertBlocks_BlueToRed_WithExact100Blocks_Success()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 100; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        int batches = inventory.ConvertBlocks(BlockType.CrystalBlue, BlockType.CrystalRed);
        
        Assert.Equal(1, batches);
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalBlue));
        Assert.Equal(1, inventory.GetCount(BlockType.CrystalRed));
    }
    
    [Fact]
    public void ConvertBlocks_BlueToRed_With250Blocks_Converts2Batches()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 250; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        int batches = inventory.ConvertBlocks(BlockType.CrystalBlue, BlockType.CrystalRed);
        
        Assert.Equal(2, batches);
        Assert.Equal(50, inventory.GetCount(BlockType.CrystalBlue)); // 50 remaining
        Assert.Equal(2, inventory.GetCount(BlockType.CrystalRed));
    }
    
    [Fact]
    public void ConvertBlocks_RedToGreen_WithExact100Blocks_Success()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 100; i++)
            inventory.AddBlock(BlockType.CrystalRed);
        
        int batches = inventory.ConvertBlocks(BlockType.CrystalRed, BlockType.CrystalGreen);
        
        Assert.Equal(1, batches);
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalRed));
        Assert.Equal(1, inventory.GetCount(BlockType.CrystalGreen));
    }
    
    [Fact]
    public void ConvertBlocks_WithZeroBlocks_ReturnsZero()
    {
        var inventory = new Inventory();
        
        int batches = inventory.ConvertBlocks(BlockType.CrystalBlue, BlockType.CrystalRed);
        
        Assert.Equal(0, batches);
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalBlue));
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalRed));
    }
    
    [Fact]
    public void ConvertBlocks_WithLessThan100Blocks_ReturnsZero()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 99; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        int batches = inventory.ConvertBlocks(BlockType.CrystalBlue, BlockType.CrystalRed);
        
        Assert.Equal(0, batches);
        Assert.Equal(99, inventory.GetCount(BlockType.CrystalBlue)); // Unchanged
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalRed));
    }
    
    [Fact]
    public void ConvertBlocks_InvalidDirection_BlueToGreen_ThrowsException()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 100; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        Assert.Throws<System.ArgumentException>(() => 
            inventory.ConvertBlocks(BlockType.CrystalBlue, BlockType.CrystalGreen));
    }
    
    [Fact]
    public void ConvertBlocks_InvalidDirection_RedToBlue_ThrowsException()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 100; i++)
            inventory.AddBlock(BlockType.CrystalRed);
        
        Assert.Throws<System.ArgumentException>(() => 
            inventory.ConvertBlocks(BlockType.CrystalRed, BlockType.CrystalBlue));
    }
    
    [Fact]
    public void ConvertBlocks_InvalidDirection_GreenToRed_ThrowsException()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 100; i++)
            inventory.AddBlock(BlockType.CrystalGreen);
        
        Assert.Throws<System.ArgumentException>(() => 
            inventory.ConvertBlocks(BlockType.CrystalGreen, BlockType.CrystalRed));
    }
    
    [Fact]
    public void GetTotalWealthInBlue_EmptyInventory_ReturnsZero()
    {
        var inventory = new Inventory();
        
        Assert.Equal(0, inventory.GetTotalWealthInBlue());
    }
    
    [Fact]
    public void GetTotalWealthInBlue_OnlyBlue_ReturnsBlueCount()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 50; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        Assert.Equal(50, inventory.GetTotalWealthInBlue());
    }
    
    [Fact]
    public void GetTotalWealthInBlue_MixedCurrencies_CalculatesCorrectly()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalBlue);  // 1
        inventory.AddBlock(BlockType.CrystalRed);    // 100
        inventory.AddBlock(BlockType.CrystalGreen);  // 10,000
        
        Assert.Equal(10101, inventory.GetTotalWealthInBlue());
    }
    
    [Fact]
    public void GetTotalWealthInBlue_MultipleOfEach_CalculatesCorrectly()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 23; i++)
            inventory.AddBlock(BlockType.CrystalBlue);  // 23
        for (int i = 0; i < 5; i++)
            inventory.AddBlock(BlockType.CrystalRed);   // 500
        for (int i = 0; i < 2; i++)
            inventory.AddBlock(BlockType.CrystalGreen); // 20,000
        
        Assert.Equal(20523, inventory.GetTotalWealthInBlue());
    }
    
    [Fact]
    public void CanAffordMultiCurrency_HasExactAmount_ReturnsTrue()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 150; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        Assert.True(inventory.CanAffordMultiCurrency(150));
    }
    
    [Fact]
    public void CanAffordMultiCurrency_HasMoreThanNeeded_ReturnsTrue()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 200; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        Assert.True(inventory.CanAffordMultiCurrency(150));
    }
    
    [Fact]
    public void CanAffordMultiCurrency_HasLessThanNeeded_ReturnsFalse()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 100; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        Assert.False(inventory.CanAffordMultiCurrency(150));
    }
    
    [Fact]
    public void CanAffordMultiCurrency_MixedCurrencies_CalculatesCorrectly()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalRed);  // 100 Blue worth
        for (int i = 0; i < 50; i++)
            inventory.AddBlock(BlockType.CrystalBlue);  // 50 Blue
        
        Assert.True(inventory.CanAffordMultiCurrency(150));
        Assert.False(inventory.CanAffordMultiCurrency(151));
    }
    
    [Fact]
    public void CanAffordMultiCurrency_NegativeCost_ThrowsException()
    {
        var inventory = new Inventory();
        
        Assert.Throws<System.ArgumentException>(() => 
            inventory.CanAffordMultiCurrency(-10));
    }
    
    [Fact]
    public void TryConsumeMultiCurrency_OnlyBlue_ConsumesCorrectly()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 150; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        bool result = inventory.TryConsumeMultiCurrency(100);
        
        Assert.True(result);
        Assert.Equal(50, inventory.GetCount(BlockType.CrystalBlue));
    }
    
    [Fact]
    public void TryConsumeMultiCurrency_MixedPayment_ConsumesCorrectly()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalRed);  // 1 Red = 100 Blue
        for (int i = 0; i < 23; i++)
            inventory.AddBlock(BlockType.CrystalBlue);  // 23 Blue
        
        bool result = inventory.TryConsumeMultiCurrency(123);
        
        Assert.True(result);
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalRed));
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalBlue));
    }
    
    [Fact]
    public void TryConsumeMultiCurrency_NeedsBreakdown_BreaksDownRed()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalRed);  // 1 Red = 100 Blue
        
        bool result = inventory.TryConsumeMultiCurrency(50);
        
        Assert.True(result);
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalRed));
        Assert.Equal(50, inventory.GetCount(BlockType.CrystalBlue));  // Change
    }
    
    [Fact]
    public void TryConsumeMultiCurrency_NeedsBreakdown_BreaksDownGreen()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalGreen);  // 1 Green = 10,000 Blue
        
        bool result = inventory.TryConsumeMultiCurrency(5000);
        
        Assert.True(result);
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalGreen));
        Assert.Equal(50, inventory.GetCount(BlockType.CrystalRed));   // 5000 change = 50 Red
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalBlue));
    }
    
    [Fact]
    public void TryConsumeMultiCurrency_ComplexBreakdown_HandlesRedAndBlueChange()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalGreen);  // 1 Green = 10,000 Blue
        
        bool result = inventory.TryConsumeMultiCurrency(5523);
        
        Assert.True(result);
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalGreen));
        Assert.Equal(44, inventory.GetCount(BlockType.CrystalRed));   // 4400 Blue worth
        Assert.Equal(77, inventory.GetCount(BlockType.CrystalBlue));  // 77 Blue change
    }
    
    [Fact]
    public void TryConsumeMultiCurrency_InsufficientFunds_ReturnsFalse()
    {
        var inventory = new Inventory();
        for (int i = 0; i < 100; i++)
            inventory.AddBlock(BlockType.CrystalBlue);
        
        bool result = inventory.TryConsumeMultiCurrency(150);
        
        Assert.False(result);
        Assert.Equal(100, inventory.GetCount(BlockType.CrystalBlue));  // Unchanged
    }
    
    [Fact]
    public void TryConsumeMultiCurrency_PrefersHigherDenominations_ConsumesGreenFirst()
    {
        var inventory = new Inventory();
        inventory.AddBlock(BlockType.CrystalGreen);  // 10,000 Blue worth
        for (int i = 0; i < 100; i++)
            inventory.AddBlock(BlockType.CrystalRed);   // 10,000 Blue worth
        for (int i = 0; i < 100; i++)
            inventory.AddBlock(BlockType.CrystalBlue);  // 100 Blue worth
        
        bool result = inventory.TryConsumeMultiCurrency(10050);
        
        Assert.True(result);
        Assert.Equal(0, inventory.GetCount(BlockType.CrystalGreen));  // Used 1 Green
        Assert.Equal(100, inventory.GetCount(BlockType.CrystalRed));  // Didn't touch Red
        Assert.Equal(50, inventory.GetCount(BlockType.CrystalBlue));  // Used 50 Blue
    }
    
    [Fact]
    public void TryConsumeMultiCurrency_ExactlyZeroCost_ReturnsTrue()
    {
        var inventory = new Inventory();
        
        bool result = inventory.TryConsumeMultiCurrency(0);
        
        Assert.True(result);
    }
    
    [Fact]
    public void TryConsumeMultiCurrency_NegativeCost_ThrowsException()
    {
        var inventory = new Inventory();
        
        Assert.Throws<System.ArgumentException>(() => 
            inventory.TryConsumeMultiCurrency(-10));
    }
}
