using System;

public interface IGameParticipant
{
    void AddCard(Card card);
    int GetScore();
    string GetName();
}
