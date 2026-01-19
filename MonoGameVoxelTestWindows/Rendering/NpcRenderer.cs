using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameVoxelTestWindows.Entities;
using MonoGameVoxelTestWindows.Input;

namespace MonoGameVoxelTestWindows.Rendering;

/// <summary>
/// Represents a command to render an NPC model.
/// Contains all data needed to render an NPC without requiring graphics state.
/// </summary>
public readonly record struct NpcRenderCommand
{
    /// <summary>
    /// The NPC model to render.
    /// </summary>
    public Model Model { get; init; }
    
    /// <summary>
    /// The world transform matrix for the NPC.
    /// </summary>
    public Matrix WorldTransform { get; init; }
}

/// <summary>
/// Renders NPCs using a command pattern approach.
/// Separates decision logic (what to render) from execution (how to render).
/// </summary>
public sealed class NpcRenderer : INpcRenderer
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly FpsCamera _camera;
    private readonly List<NpcEntity> _npcs;

    /// <summary>
    /// Initializes a new instance of the NpcRenderer class.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device for rendering.</param>
    /// <param name="camera">The camera for view and projection matrices.</param>
    /// <param name="npcs">The list of NPCs to render.</param>
    public NpcRenderer(
        GraphicsDevice graphicsDevice,
        FpsCamera camera,
        List<NpcEntity> npcs)
    {
        _graphicsDevice = graphicsDevice ?? throw new ArgumentNullException(nameof(graphicsDevice));
        _camera = camera ?? throw new ArgumentNullException(nameof(camera));
        _npcs = npcs ?? throw new ArgumentNullException(nameof(npcs));
    }

    /// <inheritdoc/>
    public void Draw()
    {
        var commands = PrepareRenderCommands();
        ExecuteRenderCommands(commands);
    }

    /// <summary>
    /// Prepares all NPC rendering commands for the current frame.
    /// This method contains the testable logic for determining what to render.
    /// </summary>
    /// <returns>A list of NPC render commands.</returns>
    private List<NpcRenderCommand> PrepareRenderCommands()
    {
        var commands = new List<NpcRenderCommand>(_npcs.Count);

        foreach (var npc in _npcs)
        {
            var worldTransform = CalculateNpcTransform(
                npc.Scale,
                npc.ModelOffset,
                npc.Rotation,
                npc.Position);

            commands.Add(new NpcRenderCommand
            {
                Model = npc.Model,
                WorldTransform = worldTransform
            });
        }

        return commands;
    }

    /// <summary>
    /// Executes the render commands to draw NPCs.
    /// This is the thin rendering layer that calls MonoGame APIs.
    /// </summary>
    private void ExecuteRenderCommands(List<NpcRenderCommand> commands)
    {
        foreach (var cmd in commands)
        {
            DrawNpc(cmd);
        }
    }

    /// <summary>
    /// Draws a single NPC using the provided render command.
    /// </summary>
    private void DrawNpc(NpcRenderCommand cmd)
    {
        foreach (var mesh in cmd.Model.Meshes)
        {
            foreach (BasicEffect effect in mesh.Effects)
            {
                effect.World = cmd.WorldTransform;
                effect.View = _camera.View;
                effect.Projection = _camera.Projection;
                effect.TextureEnabled = true;
                effect.LightingEnabled = true;
                effect.EnableDefaultLighting();
            }
            mesh.Draw();
        }
    }

    /// <inheritdoc/>
    public Matrix CalculateNpcTransform(float scale, Vector3 offset, float rotation, Vector3 position)
    {
        // Apply transforms: Scale → Offset → Rotation → Position
        return Matrix.CreateScale(scale) *
               Matrix.CreateTranslation(offset) *
               Matrix.CreateRotationY(rotation) *
               Matrix.CreateTranslation(position);
    }
}
