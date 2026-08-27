class Player
{
    public int X { get; private set; }
    public int Y { get; private set; }

    public Player(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Move(int newX, int newY)
    {
        X = newX;
        Y = newY;
    }
}

