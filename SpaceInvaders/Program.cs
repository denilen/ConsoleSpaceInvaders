using SpaceInvaders.Models;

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
            var playerX = 25;
            var playerY = 16; // Player Y position (slightly lower than before)
            var score = 0;
            var bullets = new List<(int x, int y)>();
            var aliens = new List<(int x, int y, bool alive)>();
            var alienDirection = 1; // 1 for right, -1 for left
            var alienSpeed = 50;    // Lower is faster
            var alienMoveCounter = 0;

            // Set console encoding for special characters
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Initialize aliens (4 rows of 8 aliens, centered at the top)
            const int AlienCols = 8;
            const int AlienRows = 4;
            const int AlienWidth = 2; // Width of each alien in characters
            const int SpacingX = 4;   // Horizontal spacing between aliens

            // Calculate total width of alien formation
            int totalWidth = (AlienCols * (AlienWidth + SpacingX)) - SpacingX;
            // Calculate starting x position to center the formation
            int startX = (60 - totalWidth) / 2;

            for (var row = 0; row < AlienRows; row++)
            for (var col = 0; col < AlienCols; col++)
                aliens.Add((startX + col * (AlienWidth + SpacingX), row * 2, true));

            Console.Clear();

            // Game loop
            while (true)
            {
                // Process input
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;

                    if (key == ConsoleKey.LeftArrow && playerX > 2)
                        playerX -= 2;                                      // Move by 2 to keep alignment
                    else if (key == ConsoleKey.RightArrow && playerX < 56) // 60 - 4 (2 for sprite width + 2 for border)
                        playerX += 2;                                      // Move by 2 to keep alignment
                    else if (key == ConsoleKey.Spacebar)
                        bullets.Add((playerX, 16)); // Add bullet above player
                    else if (key == ConsoleKey.Escape)
                        break;
                }

                // Update aliens
                var shouldMoveDown = false;

                alienMoveCounter++;

                // Check if any alien hits the side (accounting for 2x2 sprite width)
                var hitSide = false;

                foreach (var alien in aliens)
                    if (alien.alive && (alien.x <= 1 || alien.x >= 56)) // 60 - 4 (2 for sprite width + 2 for border)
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

                    // Check collision with aliens (bullet is now 1x1 character)
                    var hit = false;
                    
                    for (var a = 0; a < aliens.Count; a++)
                    {
                        var alien = aliens[a];
                        
                        if (!alien.alive) 
                            continue;

                        // Check if bullet (1x1) collides with alien (2x2)
                        if (bullet.x >= alien.x && bullet.x < alien.x + 2 &&
                            bullet.y >= alien.y && bullet.y < alien.y + 2)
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

                // Clear screen and draw border
                Console.Clear();
                Console.WriteLine(new string('═', 60));

                // Draw game area
                var buffer = new char[60][];
                
                for (var y = 0; y < 18; y++)
                {
                    buffer[y] = new string(' ', 60).ToCharArray();
                    buffer[y][0] = '║';
                    buffer[y][59] = '║';
                }

                // Draw player
                DrawSprite(buffer, Sprites.Player, playerX, playerY);

                // Draw bullets
                foreach (var bullet in bullets) 
                    DrawSprite(buffer, Sprites.Bullet, bullet.x, bullet.y);

                // Draw aliens
                foreach (var alien in aliens.Where(a => a.alive)) 
                    DrawSprite(buffer, Sprites.Alien, alien.x, alien.y);

                // Render the buffer
                for (var y = 0; y < 18; y++) 
                    Console.WriteLine(new string(buffer[y]));

                // Helper method to draw sprites into the buffer
                static void DrawSprite(char[][] buffer, Sprite sprite, int x, int y)
                {
                    if (y < 0 || y + sprite.Height > 18) return;

                    for (var dy = 0; dy < sprite.Height; dy++)
                        if (y + dy >= 0 && y + dy < 18)
                            for (var dx = 0; dx < sprite.Lines[dy].Length; dx++)
                            {
                                int px = x + dx + 1; // +1 to account for border
                                
                                if (px > 0 && px < 59 && sprite.Lines[dy][dx] != ' ') 
                                    buffer[y + dy][px] = sprite.Lines[dy][dx];
                            }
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