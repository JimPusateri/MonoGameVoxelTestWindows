using MonoGameVoxelTestWindows.Blocks;

namespace MonoGameVoxelTestWindows.World;

public interface IBlockAccessor
{
    BlockType GetBlock(int wx, int wy, int wz);
}
