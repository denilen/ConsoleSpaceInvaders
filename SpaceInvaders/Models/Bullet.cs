namespace SpaceInvaders.Models;

public class Bullet
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public bool IsDead { get; private set; }
    private DateTime _lastMove = DateTime.Now;
    private const int MoveDelayMs = 50;

    public Bullet(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Update()
    {
        if ((DateTime.Now - _lastMove).TotalMilliseconds >= MoveDelayMs)
        {
            Y--;
            _lastMove = DateTime.Now;
        }
    }
}