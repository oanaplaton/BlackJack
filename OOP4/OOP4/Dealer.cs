using System;

// Inheritance: Dealer inherits from Player
public class Dealer : Player
{
    public Dealer() : base("Dealer")
    {
    }

    public bool ShouldHit()
    {
        return GetScore() < 17;
    }
}

