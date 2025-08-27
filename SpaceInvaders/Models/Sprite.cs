namespace SpaceInvaders.Models;

public class Sprite
{
    public string[] Lines { get; }
    public int Width { get; }
    public int Height => Lines.Length;

    public Sprite(string[] lines)
    {
        Lines = lines;
        Width = lines[0].Length;
    }

    public void Draw(int x, int y)
    {
        foreach (string line in Lines)
        {
            Console.SetCursorPosition(x, y++);
            Console.Write(line);
        }
    }
}

public static class Sprites
{
    // Player ship with triangle top (2x2)
    public static readonly Sprite Player = new(new[]
    {
        "◢◣", // Top part with triangles
        "▀▀"  // Bottom part remains the same
    });

    // Alien (2x2)
    public static readonly Sprite Alien = new(new[]
    {
        "▄▄",
        "▀▀"
    });

    // Bullet (1x1 character, 2x2 pixels using Braille)
    public static readonly Sprite Bullet = new(new[]
    {
        "⣿" // Single Braille character (2x2 filled)
    });
}