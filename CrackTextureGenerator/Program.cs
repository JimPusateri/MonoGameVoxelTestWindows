using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace CrackTextureGenerator;

/// <summary>
/// Generates crack texture overlays for block damage visualization.
/// Creates 3 programmatic crack textures (stages 0-2) with increasing damage intensity.
/// </summary>
internal class Program
{
    private const int TextureSize = 128;
    private static readonly Random Random = new Random(42); // Fixed seed for reproducibility

    static void Main(string[] args)
    {
        // Determine output directory
        string outputDir = args.Length > 0 
            ? args[0] 
            : Path.Combine("..", "MonoGameVoxelTestWindows", "Content", "images");

        Directory.CreateDirectory(outputDir);

        Console.WriteLine($"Generating crack textures to: {outputDir}");
        Console.WriteLine();

        // Generate 3 programmatic crack textures with increasing intensity
        GenerateCrackTexture(0, 3, 1, outputDir);  // Stage 0: Very light cracks (0-20% damage)
        GenerateCrackTexture(1, 5, 2, outputDir);  // Stage 1: Light cracks (20-40% damage)
        GenerateCrackTexture(2, 8, 3, outputDir);  // Stage 2: Medium cracks (40-60% damage)
        
        // Generate "manual" crack textures with heavier damage (more intense patterns)
        GenerateCrackTexture(3, 12, 5, outputDir); // Stage 3: Heavy cracks (60-80% damage)
        GenerateCrackTexture(4, 18, 7, outputDir); // Stage 4: Severe cracks (80-100% damage)

        Console.WriteLine();
        Console.WriteLine("All crack textures generated successfully!");
        Console.WriteLine("Stages 0-2: Programmatic (lighter cracks)");
        Console.WriteLine("Stages 3-4: Manual-style (heavier damage patterns)");
    }

    /// <summary>
    /// Generates a single crack texture with specified complexity.
    /// </summary>
    /// <param name="stage">Crack stage (0-2).</param>
    /// <param name="numLines">Number of crack lines to generate.</param>
    /// <param name="maxBranches">Maximum number of branches per crack line.</param>
    /// <param name="outputDir">Output directory path.</param>
    static void GenerateCrackTexture(int stage, int numLines, int maxBranches, string outputDir)
    {
        using var image = new Image<Rgba32>(TextureSize, TextureSize, new Rgba32(0, 0, 0, 0));

        // Generate crack lines
        for (int i = 0; i < numLines; i++)
        {
            DrawCrackLine(image, maxBranches);
        }

        string filename = Path.Combine(outputDir, $"crack_{stage}.png");
        image.SaveAsPng(filename);
        Console.WriteLine($"Generated: crack_{stage}.png ({numLines} lines, up to {maxBranches} branches each)");
    }

    /// <summary>
    /// Draws a single crack line with optional branches using random walk algorithm.
    /// </summary>
    static void DrawCrackLine(Image<Rgba32> image, int maxBranches)
    {
        // Start from a random position
        float x = Random.Next(0, TextureSize);
        float y = Random.Next(0, TextureSize);

        // Random initial direction
        float angle = (float)(Random.NextDouble() * Math.PI * 2);
        int segments = Random.Next(15, 35);

        DrawCrackSegments(image, x, y, angle, segments, 255);

        // Add branches
        int numBranches = Random.Next(1, maxBranches + 1);
        for (int i = 0; i < numBranches; i++)
        {
            // Branch off at a random point along the main line
            float branchX = x;
            float branchY = y;
            float branchAngle = angle + (float)((Random.NextDouble() - 0.5) * Math.PI / 2);
            int branchSegments = Random.Next(8, 20);

            DrawCrackSegments(image, branchX, branchY, branchAngle, branchSegments, 180);
        }
    }

    /// <summary>
    /// Draws crack segments using a random walk algorithm.
    /// </summary>
    static void DrawCrackSegments(Image<Rgba32> image, float startX, float startY, float startAngle, int segments, byte alpha)
    {
        float x = startX;
        float y = startY;
        float angle = startAngle;

        for (int i = 0; i < segments; i++)
        {
            // Random walk with slight angle variation
            angle += (float)((Random.NextDouble() - 0.5) * 0.3);

            // Step length
            float stepLength = Random.Next(2, 5);
            float newX = x + (float)Math.Cos(angle) * stepLength;
            float newY = y + (float)Math.Sin(angle) * stepLength;

            // Draw line segment
            DrawLine(image, (int)x, (int)y, (int)newX, (int)newY, alpha);

            x = newX;
            y = newY;

            // Stop if we go out of bounds
            if (x < 0 || x >= TextureSize || y < 0 || y >= TextureSize)
                break;
        }
    }

    /// <summary>
    /// Draws a line between two points using Bresenham's line algorithm.
    /// </summary>
    static void DrawLine(Image<Rgba32> image, int x0, int y0, int x1, int y1, byte alpha)
    {
        int dx = Math.Abs(x1 - x0);
        int dy = Math.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            // Draw pixel with some thickness
            SetPixelSafe(image, x0, y0, alpha);
            SetPixelSafe(image, x0 + 1, y0, (byte)(alpha * 0.7));
            SetPixelSafe(image, x0, y0 + 1, (byte)(alpha * 0.7));
            SetPixelSafe(image, x0 - 1, y0, (byte)(alpha * 0.5));
            SetPixelSafe(image, x0, y0 - 1, (byte)(alpha * 0.5));

            if (x0 == x1 && y0 == y1) break;

            int e2 = 2 * err;
            if (e2 > -dy)
            {
                err -= dy;
                x0 += sx;
            }
            if (e2 < dx)
            {
                err += dx;
                y0 += sy;
            }
        }
    }

    /// <summary>
    /// Sets a pixel safely (checks bounds) with specified alpha.
    /// </summary>
    static void SetPixelSafe(Image<Rgba32> image, int x, int y, byte alpha)
    {
        if (x >= 0 && x < TextureSize && y >= 0 && y < TextureSize)
        {
            // Dark gray cracks with alpha transparency
            image[x, y] = new Rgba32(40, 40, 40, alpha);
        }
    }
}
