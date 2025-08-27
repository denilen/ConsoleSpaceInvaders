namespace SpaceInvaders;

public static class Program
{
    private static void Main(string[] args)
    {
        try
        {
            // Set up console
            Console.Title = "Space Invaders";
            Console.CursorVisible = false;

            // Game state
            var playerX = 30;
            var score = 0;
            var bullets = new List<(int x, int y)>();
            var aliens = new List<(int x, int y, bool alive)>();
            var alienDirection = 1; // 1 for right, -1 for left
            var alienSpeed = 20;    // Lower is faster
            var alienMoveCounter = 0;

            // Initialize aliens (3 rows of 10 aliens)
            for (var row = 0; row < 3; row++)
            for (var col = 0; col < 10; col++)
                aliens.Add((col * 5 + 5, row * 2 + 2, true));

            Console.Clear();

            // Game loop
            while (true)
            {
                // Process input
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;

                    if (key == ConsoleKey.LeftArrow && playerX > 1)
                        playerX--;
                    else if (key == ConsoleKey.RightArrow && playerX < 58)
                        playerX++;
                    else if (key == ConsoleKey.Spacebar)
                        bullets.Add((playerX, 16)); // Add bullet above player
                    else if (key == ConsoleKey.Escape)
                        break;
                }

                // Update aliens
                var shouldMoveDown = false;

                alienMoveCounter++;

                // Check if any alien hits the side
                var hitSide = false;

                foreach (var alien in aliens)
                    if (alien.alive && (alien.x <= 1 || alien.x >= 57))
                    {
                        hitSide = true;

                        break;
                    }

                if (hitSide)
                {
                    alienDirection *= -1;
                    shouldMoveDown = true;
                }

                // Move aliens
                if (alienMoveCounter >= alienSpeed)
                {
                    for (var i = 0; i < aliens.Count; i++)
                    {
                        var alien = aliens[i];

                        if (alien.alive)
                        {
                            int newX = alien.x + (shouldMoveDown ? 0 : alienDirection);
                            int newY = alien.y + (shouldMoveDown ? 1 : 0);
                            aliens[i] = (newX, newY, true);
                        }
                    }

                    alienMoveCounter = 0;
                }

                // Update bullets and check collisions
                for (int i = bullets.Count - 1; i >= 0; i--)
                {
                    var bullet = bullets[i];
                    // Move bullet up
                    bullets[i] = (bullet.x, bullet.y - 1);

                    // Remove bullet if it goes off screen
                    if (bullets[i].y < 0)
                    {
                        bullets.RemoveAt(i);
                        continue;
                    }

                    // Check collision with aliens
                    var hit = false;

                    for (var a = 0; a < aliens.Count; a++)
                    {
                        var alien = aliens[a];

                        if (alien.alive && alien.x == bullet.x && alien.y == bullet.y)
                        {
                            aliens[a] = (alien.x, alien.y, false);
                            score += 10;
                            hit = true;

                            break;
                        }
                    }

                    if (hit || bullets[i].y < 0)
                        bullets.RemoveAt(i);
                }

                // Draw game
                Console.Clear();

                // Draw top border
                Console.WriteLine(new string('=', 60));

                // Draw game area
                for (var y = 0; y < 18; y++)
                {
                    Console.Write("|");

                    for (var x = 0; x < 58; x++)
                    {
                        var isBullet = false;
                        var isAlien = false;

                        // Check for bullet
                        foreach (var bullet in bullets)
                            if (bullet.x == x && bullet.y == y)
                            {
                                isBullet = true;

                                break;
                            }

                        // Check for alien
                        foreach (var alien in aliens)
                            if (alien.alive && alien.x == x && alien.y == y)
                            {
                                isAlien = true;

                                break;
                            }

                        // Draw appropriate character
                        if (x == playerX && y == 17)
                            Console.Write("^"); // Player ship
                        else if (isBullet)
                            Console.Write("*"); // Bullet
                        else if (isAlien)
                            Console.Write("A"); // Alien
                        else
                            Console.Write(" "); // Empty space
                    }

                    Console.WriteLine("|");
                }

                // Draw bottom border and score
                Console.WriteLine(new string('=', 60));
                Console.WriteLine($"Score: {score}   Use arrows to move, SPACE to shoot, ESC to exit");

                // Small delay to control game speed
                Thread.Sleep(50);
            }

            // Game over screen
            Console.Clear();
            Console.WriteLine("Game Over!");
            Console.WriteLine($"Final Score: {score}");
            Console.CursorVisible = true;
        }
        catch (Exception ex)
        {
            // Error handling
            Console.Clear();
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex);
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}