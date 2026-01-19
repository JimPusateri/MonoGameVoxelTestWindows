using Microsoft.Xna.Framework;
using Xunit;

namespace MonoGameVoxelTestWindows.Tests;

/// <summary>
/// Tests for the UIRenderer class, focusing on testable layout and logic.
/// </summary>
public sealed class UIRendererTests
{
    [Fact]
    public void GetUpgradeStrengthButtonRect_ReturnsCorrectBounds()
    {
        var rect = UIRendererTestHelpers.GetUpgradeStrengthButtonRect();

        Assert.Equal(310, rect.X);
        Assert.Equal(720, rect.Y);
        Assert.Equal(250, rect.Width);
        Assert.Equal(30, rect.Height);
    }

    [Fact]
    public void GetUpgradeStorageButtonRect_ReturnsCorrectBounds()
    {
        var rect = UIRendererTestHelpers.GetUpgradeStorageButtonRect();

        Assert.Equal(570, rect.X); // 310 + 260 spacing
        Assert.Equal(720, rect.Y);
        Assert.Equal(250, rect.Width);
        Assert.Equal(30, rect.Height);
    }

    [Fact]
    public void GetConvertBlueToRedButtonRect_ReturnsCorrectBounds()
    {
        var rect = UIRendererTestHelpers.GetConvertBlueToRedButtonRect();

        Assert.Equal(310, rect.X);
        Assert.Equal(760, rect.Y); // Second row
        Assert.Equal(250, rect.Width);
        Assert.Equal(30, rect.Height);
    }

    [Fact]
    public void GetConvertRedToGreenButtonRect_ReturnsCorrectBounds()
    {
        var rect = UIRendererTestHelpers.GetConvertRedToGreenButtonRect();

        Assert.Equal(570, rect.X); // 310 + 260 spacing
        Assert.Equal(760, rect.Y); // Second row
        Assert.Equal(250, rect.Width);
        Assert.Equal(30, rect.Height);
    }

    [Fact]
    public void ButtonRects_DoNotOverlap()
    {
        var button1 = UIRendererTestHelpers.GetUpgradeStrengthButtonRect();
        var button2 = UIRendererTestHelpers.GetUpgradeStorageButtonRect();
        var button3 = UIRendererTestHelpers.GetConvertBlueToRedButtonRect();
        var button4 = UIRendererTestHelpers.GetConvertRedToGreenButtonRect();

        // Check that adjacent buttons don't overlap
        Assert.False(button1.Intersects(button2));
        Assert.False(button1.Intersects(button3));
        Assert.False(button2.Intersects(button4));
        Assert.False(button3.Intersects(button4));
    }

    [Fact]
    public void ButtonRects_Row1Aligned()
    {
        var button1 = UIRendererTestHelpers.GetUpgradeStrengthButtonRect();
        var button2 = UIRendererTestHelpers.GetUpgradeStorageButtonRect();

        // Both buttons in row 1 should have same Y coordinate
        Assert.Equal(button1.Y, button2.Y);
        Assert.Equal(button1.Height, button2.Height);
    }

    [Fact]
    public void ButtonRects_Row2Aligned()
    {
        var button3 = UIRendererTestHelpers.GetConvertBlueToRedButtonRect();
        var button4 = UIRendererTestHelpers.GetConvertRedToGreenButtonRect();

        // Both buttons in row 2 should have same Y coordinate
        Assert.Equal(button3.Y, button4.Y);
        Assert.Equal(button3.Height, button4.Height);
    }

    [Fact]
    public void ButtonRects_ColumnsAligned()
    {
        var button1 = UIRendererTestHelpers.GetUpgradeStrengthButtonRect();
        var button2 = UIRendererTestHelpers.GetUpgradeStorageButtonRect();
        var button3 = UIRendererTestHelpers.GetConvertBlueToRedButtonRect();
        var button4 = UIRendererTestHelpers.GetConvertRedToGreenButtonRect();

        // Buttons in same column should have same X coordinate
        Assert.Equal(button1.X, button3.X);
        Assert.Equal(button2.X, button4.X);
    }

    [Fact]
    public void ButtonRects_ConsistentSpacing()
    {
        var button1 = UIRendererTestHelpers.GetUpgradeStrengthButtonRect();
        var button2 = UIRendererTestHelpers.GetUpgradeStorageButtonRect();

        int horizontalSpacing = button2.X - (button1.X + button1.Width);
        
        // Spacing between buttons should be 10px (260 - 250)
        Assert.Equal(10, horizontalSpacing);
    }

    [Fact]
    public void FeedbackTimer_DecreasesOverTime()
    {
        float initialTimer = 2.0f;
        float elapsedSeconds = 0.5f;

        float newTimer = UIRendererTestHelpers.UpdateFeedbackTimer(initialTimer, elapsedSeconds);

        Assert.Equal(1.5f, newTimer, precision: 5);
    }

    [Fact]
    public void FeedbackTimer_ClampedAtZero()
    {
        float initialTimer = 0.5f;
        float elapsedSeconds = 1.0f;

        float newTimer = UIRendererTestHelpers.UpdateFeedbackTimer(initialTimer, elapsedSeconds);

        Assert.Equal(0f, newTimer);
    }

    [Fact]
    public void FeedbackTimer_RemainsZero()
    {
        float initialTimer = 0f;
        float elapsedSeconds = 1.0f;

        float newTimer = UIRendererTestHelpers.UpdateFeedbackTimer(initialTimer, elapsedSeconds);

        Assert.Equal(0f, newTimer);
    }
}

/// <summary>
/// Helper class that duplicates UIRenderer logic for testing without dependencies.
/// </summary>
internal static class UIRendererTestHelpers
{
    private const int ButtonStartX = 310;
    private const int ButtonRow1Y = 720;
    private const int ButtonRow2Y = 760;
    private const int ButtonWidth = 250;
    private const int ButtonHeight = 30;
    private const int ButtonSpacingX = 260;

    public static Rectangle GetUpgradeStrengthButtonRect()
    {
        return new Rectangle(ButtonStartX, ButtonRow1Y, ButtonWidth, ButtonHeight);
    }

    public static Rectangle GetUpgradeStorageButtonRect()
    {
        return new Rectangle(ButtonStartX + ButtonSpacingX, ButtonRow1Y, ButtonWidth, ButtonHeight);
    }

    public static Rectangle GetConvertBlueToRedButtonRect()
    {
        return new Rectangle(ButtonStartX, ButtonRow2Y, ButtonWidth, ButtonHeight);
    }

    public static Rectangle GetConvertRedToGreenButtonRect()
    {
        return new Rectangle(ButtonStartX + ButtonSpacingX, ButtonRow2Y, ButtonWidth, ButtonHeight);
    }

    public static float UpdateFeedbackTimer(float currentTimer, float elapsedSeconds)
    {
        if (currentTimer > 0)
        {
            currentTimer -= elapsedSeconds;
            if (currentTimer < 0)
                currentTimer = 0;
        }
        return currentTimer;
    }
}
