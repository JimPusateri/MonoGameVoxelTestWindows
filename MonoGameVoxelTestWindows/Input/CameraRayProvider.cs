using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameVoxelTestWindows.Input;

/// <summary>
/// Provides ray creation from screen coordinates using the camera's viewport and matrices.
/// </summary>
public sealed class CameraRayProvider : IRayProvider
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly FpsCamera _camera;

    /// <summary>
    /// Initializes a new instance of the CameraRayProvider class.
    /// </summary>
    public CameraRayProvider(GraphicsDevice graphicsDevice, FpsCamera camera)
    {
        _graphicsDevice = graphicsDevice;
        _camera = camera;
    }

    /// <inheritdoc/>
    public Ray CreateRay(Vector2 screenPoint)
    {
        Vector3 nearPoint = _graphicsDevice.Viewport.Unproject(
            new Vector3(screenPoint.X, screenPoint.Y, 0),
            _camera.Projection,
            _camera.View,
            Matrix.Identity);
        Vector3 farPoint = _graphicsDevice.Viewport.Unproject(
            new Vector3(screenPoint.X, screenPoint.Y, 1),
            _camera.Projection,
            _camera.View,
            Matrix.Identity);
        Vector3 rayDirection = Vector3.Normalize(farPoint - nearPoint);
        return new Ray(nearPoint, rayDirection);
    }
}
