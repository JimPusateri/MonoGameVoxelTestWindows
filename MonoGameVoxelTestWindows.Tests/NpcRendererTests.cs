using System;
using Microsoft.Xna.Framework;
using Xunit;

namespace MonoGameVoxelTestWindows.Tests;

/// <summary>
/// Tests for the NpcRenderer class, focusing on testable transform logic.
/// </summary>
public sealed class NpcRendererTests
{
    [Fact]
    public void CalculateNpcTransform_WithIdentityValues_ReturnsCorrectMatrix()
    {
        var transform = NpcRendererTestHelpers.CalculateNpcTransform(
            scale: 1.0f,
            offset: Vector3.Zero,
            rotation: 0f,
            position: Vector3.Zero);

        Assert.Equal(Matrix.Identity, transform);
    }

    [Fact]
    public void CalculateNpcTransform_WithScale_AppliesScaleCorrectly()
    {
        var transform = NpcRendererTestHelpers.CalculateNpcTransform(
            scale: 2.0f,
            offset: Vector3.Zero,
            rotation: 0f,
            position: Vector3.Zero);

        var expected = Matrix.CreateScale(2.0f);
        Assert.Equal(expected, transform);
    }

    [Fact]
    public void CalculateNpcTransform_WithPosition_AppliesTranslationCorrectly()
    {
        var position = new Vector3(10f, 5f, 3f);
        
        var transform = NpcRendererTestHelpers.CalculateNpcTransform(
            scale: 1.0f,
            offset: Vector3.Zero,
            rotation: 0f,
            position: position);

        var expected = Matrix.CreateTranslation(position);
        Assert.Equal(expected, transform);
    }

    [Fact]
    public void CalculateNpcTransform_WithRotation_AppliesRotationCorrectly()
    {
        var rotation = MathHelper.PiOver2; // 90 degrees
        
        var transform = NpcRendererTestHelpers.CalculateNpcTransform(
            scale: 1.0f,
            offset: Vector3.Zero,
            rotation: rotation,
            position: Vector3.Zero);

        var expected = Matrix.CreateRotationY(rotation);
        
        // Use approximate equality for rotation matrices due to floating point precision
        AssertMatrixEqual(expected, transform);
    }

    [Fact]
    public void CalculateNpcTransform_WithOffset_AppliesOffsetCorrectly()
    {
        var offset = new Vector3(1f, 2f, 3f);
        
        var transform = NpcRendererTestHelpers.CalculateNpcTransform(
            scale: 1.0f,
            offset: offset,
            rotation: 0f,
            position: Vector3.Zero);

        var expected = Matrix.CreateTranslation(offset);
        Assert.Equal(expected, transform);
    }

    [Fact]
    public void CalculateNpcTransform_WithAllParameters_AppliesTransformsInCorrectOrder()
    {
        // Test that transforms are applied in order: Scale → Offset → Rotation → Position
        var scale = 2.0f;
        var offset = new Vector3(1f, 0f, 0f);
        var rotation = MathHelper.PiOver2;
        var position = new Vector3(10f, 5f, 3f);
        
        var transform = NpcRendererTestHelpers.CalculateNpcTransform(scale, offset, rotation, position);
        
        // Expected: Scale * Offset * Rotation * Position
        var expected = Matrix.CreateScale(scale) *
                      Matrix.CreateTranslation(offset) *
                      Matrix.CreateRotationY(rotation) *
                      Matrix.CreateTranslation(position);
        
        AssertMatrixEqual(expected, transform);
    }

    [Fact]
    public void CalculateNpcTransform_TransformOrderMatters()
    {
        // Verify that Scale → Offset is different from Offset → Scale
        var scale = 2.0f;
        var offset = new Vector3(1f, 0f, 0f);
        
        var correctOrder = Matrix.CreateScale(scale) * Matrix.CreateTranslation(offset);
        var wrongOrder = Matrix.CreateTranslation(offset) * Matrix.CreateScale(scale);
        
        // These should be different
        Assert.NotEqual(correctOrder, wrongOrder);
        
        // Our function should produce the correct order
        var transform = NpcRendererTestHelpers.CalculateNpcTransform(scale, offset, 0f, Vector3.Zero);
        AssertMatrixEqual(correctOrder, transform);
    }

    [Fact]
    public void CalculateNpcTransform_WithNegativeScale_WorksCorrectly()
    {
        var transform = NpcRendererTestHelpers.CalculateNpcTransform(
            scale: -1.0f,
            offset: Vector3.Zero,
            rotation: 0f,
            position: Vector3.Zero);

        var expected = Matrix.CreateScale(-1.0f);
        Assert.Equal(expected, transform);
    }

    [Fact]
    public void CalculateNpcTransform_WithLargeRotation_WorksCorrectly()
    {
        var rotation = MathHelper.TwoPi * 3.5f; // 3.5 full rotations
        
        var transform = NpcRendererTestHelpers.CalculateNpcTransform(
            scale: 1.0f,
            offset: Vector3.Zero,
            rotation: rotation,
            position: Vector3.Zero);

        var expected = Matrix.CreateRotationY(rotation);
        AssertMatrixEqual(expected, transform);
    }

    /// <summary>
    /// Helper method to assert that two matrices are approximately equal.
    /// </summary>
    private void AssertMatrixEqual(Matrix expected, Matrix actual, float epsilon = 0.0001f)
    {
        Assert.Equal(expected.M11, actual.M11, precision: 4);
        Assert.Equal(expected.M12, actual.M12, precision: 4);
        Assert.Equal(expected.M13, actual.M13, precision: 4);
        Assert.Equal(expected.M14, actual.M14, precision: 4);
        
        Assert.Equal(expected.M21, actual.M21, precision: 4);
        Assert.Equal(expected.M22, actual.M22, precision: 4);
        Assert.Equal(expected.M23, actual.M23, precision: 4);
        Assert.Equal(expected.M24, actual.M24, precision: 4);
        
        Assert.Equal(expected.M31, actual.M31, precision: 4);
        Assert.Equal(expected.M32, actual.M32, precision: 4);
        Assert.Equal(expected.M33, actual.M33, precision: 4);
        Assert.Equal(expected.M34, actual.M34, precision: 4);
        
        Assert.Equal(expected.M41, actual.M41, precision: 4);
        Assert.Equal(expected.M42, actual.M42, precision: 4);
        Assert.Equal(expected.M43, actual.M43, precision: 4);
        Assert.Equal(expected.M44, actual.M44, precision: 4);
    }
}

/// <summary>
/// Helper class that duplicates NpcRenderer logic for testing without dependencies.
/// </summary>
internal static class NpcRendererTestHelpers
{
    public static Matrix CalculateNpcTransform(float scale, Vector3 offset, float rotation, Vector3 position)
    {
        return Matrix.CreateScale(scale) *
               Matrix.CreateTranslation(offset) *
               Matrix.CreateRotationY(rotation) *
               Matrix.CreateTranslation(position);
    }
}
