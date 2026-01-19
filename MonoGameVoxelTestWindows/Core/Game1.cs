using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameVoxelTestWindows.Blocks;
using MonoGameVoxelTestWindows.Entities;
using MonoGameVoxelTestWindows.Gameplay;
using MonoGameVoxelTestWindows.Infrastructure;
using MonoGameVoxelTestWindows.Input;
using MonoGameVoxelTestWindows.Rendering;
using MonoGameVoxelTestWindows.Systems;
using MonoGameVoxelTestWindows.World;

namespace MonoGameVoxelTestWindows.Core;

/// <summary>
/// Main game class that orchestrates all game systems.
/// Refactored to act as a coordinator rather than handling implementation details.
/// </summary>
public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    
    // Extracted systems
    private IContentLoader _contentLoader;
    private IWorldRenderer _worldRenderer;
    private INpcRenderer _npcRenderer;
    private IUIRenderer _uiRenderer;
    private IInputHandler _inputHandler;
    private INpcUpdateSystem _npcUpdateSystem;
    
    // Core game systems
    private FpsCamera _camera;
    private ICameraInput _cameraInput;
    private ServiceContainer _services;
    private ChunkManager _chunkManager;
    private BlockDestructionSystem _destructionSystem;
    private ArrayWorld _world;
    private DestructibleBlockLayer _destructibleLayer;
    private CompositeBlockAccessor _compositeAccessor;
    private Inventory _inventory;
    private List<NpcEntity> _npcs;
    
    // Respawn system
    private double? _respawnTimer;
    private const double RespawnDelay = 5.0;
    private static readonly Vector3Int PileOrigin = new Vector3Int(4, 4, 5);

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = 1600;
        _graphics.PreferredBackBufferHeight = 900;

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        // Create content loader and load all content
        _contentLoader = new ContentLoader(Content, GraphicsDevice);
        _contentLoader.LoadAllContent();
        
        // Initialize core systems
        _inventory = new Inventory();
        _services = new ServiceContainer();
        ConfigureServices(_services);
        
        _camera = new FpsCamera(GraphicsDevice);
        _camera.CenterMouse();
        _cameraInput = _services.Resolve<ICameraInput>();
        
        // Initialize world
        int worldX = 16, worldY = 16, worldZ = 32;
        var blocks = new BlockType[worldX, worldY, worldZ];

        // Fill world with dirt and grass
        for (int x = 0; x < worldX; x++)
            for (int z = 0; z < worldZ; z++)
            {
                for (int y = 0; y < VoxelConstants.ChunkSize / 2; y++)
                    blocks[x, y, z] = BlockType.Dirt;
                for (int y = VoxelConstants.ChunkSize / 2; y < VoxelConstants.ChunkSize; y++)
                    blocks[x, y, z] = BlockType.Grass;
            }
        
        // Add stone column
        for (int x = worldX - 2; x < worldX; x++)
            for (int z = 0; z < worldZ; z++)
                for (int y = 0; y < worldY; y++)
                    blocks[x, y, z] = BlockType.Stone;

        _world = new ArrayWorld(blocks);
        _destructibleLayer = new DestructibleBlockLayer(_services.Resolve<IRandom>());
        _compositeAccessor = new CompositeBlockAccessor(_destructibleLayer, _world);
        _chunkManager = new ChunkManager(_compositeAccessor);
        
        // Spawn initial pile
        _destructibleLayer.AddPile(PileOrigin);
        
        // Load and initialize NPCs
        _npcs = new List<NpcEntity>();
        var (keeperModel, keeperScale, keeperOffset) = _contentLoader.GetNpcModel("keeper");
        
        Vector3 keeperPosition = new Vector3(8f, 4.5f, 1f);
        Vector3 pilePosition = new Vector3(PileOrigin.X, PileOrigin.Y, PileOrigin.Z);
        Vector3 directionToPile = pilePosition - keeperPosition;
        float keeperRotation = (float)Math.Atan2(directionToPile.X, directionToPile.Z);
        
        var keeper = new NpcEntity(keeperModel, keeperPosition, keeperRotation, keeperScale, keeperOffset);
        _npcs.Add(keeper);
        
        // Build chunks
        int chunksX = (worldX + VoxelConstants.ChunkSize - 1) / VoxelConstants.ChunkSize;
        int chunksY = (worldY + VoxelConstants.ChunkSize - 1) / VoxelConstants.ChunkSize;
        int chunksZ = (worldZ + VoxelConstants.ChunkSize - 1) / VoxelConstants.ChunkSize;

        for (int cz = 0; cz < chunksZ; cz++)
            for (int cy = 0; cy < chunksY; cy++)
                for (int cx = 0; cx < chunksX; cx++)
                {
                    var chunk = new Chunk(cx, cy, cz);
                    chunk.GenerateFromWorld(_compositeAccessor);
                    chunk.RebuildMesh(_compositeAccessor);
                    _chunkManager.AddChunk(chunk);
                }
        
        // Initialize systems
        _destructionSystem = new BlockDestructionSystem(
            _chunkManager,
            _destructibleLayer,
            _inventory,
            _contentLoader.BlockModelScales,
            _contentLoader.BlockModelOffsets);
        
        _worldRenderer = new WorldRenderer(
            GraphicsDevice,
            _contentLoader,
            _chunkManager,
            _destructibleLayer,
            _camera);
        
        _npcRenderer = new NpcRenderer(GraphicsDevice, _camera, _npcs);
        
        _uiRenderer = new UIRenderer(
            GraphicsDevice,
            _contentLoader,
            _camera,
            _inventory,
            _npcs,
            _destructibleLayer);
        
        var rayProvider = new CameraRayProvider(GraphicsDevice, _camera);
        
        _inputHandler = new InputHandler(
            rayProvider,
            _destructionSystem,
            _inventory,
            _npcs,
            _uiRenderer,
            _destructibleLayer);
        
        _npcUpdateSystem = new NpcUpdateSystem(
            _npcs,
            _destructibleLayer,
            _chunkManager,
            _inventory);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // Update camera
        _camera.Update(gameTime, _cameraInput);

        // Process input (mouse clicks for UI and block destruction)
        _inputHandler.ProcessMouseInput(gameTime, IsActive);
        
        // Update feedback timer
        _uiRenderer.UpdateFeedbackTimer(gameTime);
        
        // Update NPCs
        _npcUpdateSystem.UpdateNpcs(gameTime);

        // Handle respawn timer if all blocks destroyed
        if (_inputHandler.AllBlocksDestroyed() || _npcUpdateSystem.AllBlocksDestroyedByNpcs())
        {
            if (!_respawnTimer.HasValue)
            {
                Console.WriteLine("All blocks destroyed, starting respawn timer");
                _respawnTimer = gameTime.TotalGameTime.TotalSeconds + RespawnDelay;
            }
        }
        
        HandleRespawnTimer(gameTime);
        RebuildDirtyChunks();

        base.Update(gameTime);
    }

    private void HandleRespawnTimer(GameTime gameTime)
    {
        if (_respawnTimer.HasValue)
        {
            if (gameTime.TotalGameTime.TotalSeconds >= _respawnTimer.Value)
            {
                // Respawn pile
                _destructibleLayer.AddPile(PileOrigin);
                _respawnTimer = null;
                
                // Mark affected chunks dirty in the pile region
                for (int x = PileOrigin.X; x < PileOrigin.X + 6; x++)
                    for (int y = PileOrigin.Y; y < PileOrigin.Y + 4; y++)
                        for (int z = PileOrigin.Z; z < PileOrigin.Z + 10; z++)
                        {
                            var chunk = _chunkManager.GetChunkAt(x, y, z);
                            if (chunk != null) _chunkManager.MarkChunkDirty(chunk);
                        }
            }
        }
    }

    private void RebuildDirtyChunks()
    {
        foreach (var chunk in _chunkManager.GetDirtyChunks())
        {
            chunk.GenerateFromWorld(_compositeAccessor);
            chunk.RebuildMesh(_compositeAccessor);
            _chunkManager.ClearDirtyFlag(chunk);
        }
    }

    private void ConfigureServices(ServiceContainer services)
    {
        services.RegisterSingleton<IRandom>(new SystemRandom());
        services.RegisterSingleton<IWorldGenerator>(new WorldGenerator());
        services.RegisterSingleton<ICameraInput>(new MonoGameCameraInput(this));
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _worldRenderer.Draw();
        _npcRenderer.Draw();
        _uiRenderer.Draw();

        base.Draw(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _contentLoader?.Dispose();
            _uiRenderer?.Dispose();
        }
        base.Dispose(disposing);
    }
}
