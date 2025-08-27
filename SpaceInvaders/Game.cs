using SpaceInvaders.Models;

namespace SpaceInvaders;

public class Game
{
    private int _playerX;
    private int _playerY;

    private readonly List<Bullet> _bullets = new();
    private readonly int _width;
    private readonly int _height;
    private DateTime _lastShotTime = DateTime.Now;
    private const int ShotDelayMs = 200;

    public Game(int width, int height)
    {
        _width = width;
        _height = height;
        _playerX = width / 2;
        _playerY = height - 2;
    }

    public void Update(TimeSpan delta)
    {
        // Process input
        if (Console.KeyAvailable)
        {
            var key = Console.ReadKey(true).Key;

            switch (key)
            {
            case ConsoleKey.LeftArrow when _playerX > 1:
                _playerX--;
                break;
            case ConsoleKey.RightArrow when _playerX < _width - 2:
                _playerX++;
                break;
            case ConsoleKey.Spacebar when (DateTime.Now - _lastShotTime).TotalMilliseconds > ShotDelayMs:
                _bullets.Add(new Bullet(_playerX, _playerY - 1));
                _lastShotTime = DateTime.Now;
                break;
            }
        }

        // Update bullets
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            _bullets[i].Update();

            if (_bullets[i].IsDead || _bullets[i].Y < 1)
                _bullets.RemoveAt(i);
        }
    }

    public void Render()
    {
        // Draw top border
        Console.SetCursorPosition(0, 0);
        Console.Write('+');

        for (var i = 0; i < _width - 2; i++)
            Console.Write('=');

        Console.Write('+');

        // Draw game area
        for (var y = 1; y < _height - 1; y++)
        {
            Console.SetCursorPosition(0, y);
            Console.Write('|');

            for (var x = 1; x < _width - 1; x++)
            {
                var isBullet = false;

                foreach (var bullet in _bullets)
                    if (bullet.X == x && bullet.Y == y)
                    {
                        Console.Write('*');
                        isBullet = true;
                        break;
                    }

                if (!isBullet)
                    Console.Write(' ');
            }

            Console.Write('|');
        }

        // Draw bottom border
        Console.SetCursorPosition(0, _height - 1);
        Console.Write('+');

        for (var i = 0; i < _width - 2; i++)
            Console.Write('=');

        Console.Write('+');

        // Draw player
        Console.SetCursorPosition(_playerX, _playerY);
        Console.Write('^');

        // Draw controls
        Console.SetCursorPosition(0, _height);
        Console.Write("Management: ← → Moving, gap - shot, ESC - exit");

        // Debug info
        Console.SetCursorPosition(0, _height + 1);
        Console.Write($"Player: ({_playerX}, {_playerY})  Bullets: {_bullets.Count}    ");
    }
}