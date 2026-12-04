using UnityEngine;

public readonly struct RebirthRequestedEvent
{
    
}

public readonly struct RebirthPerformedEvent
{
    public readonly int Reward;
    public RebirthPerformedEvent(int reward)
    {
        Reward = reward;
    }
}
public readonly struct RebirthPointsChangedEvent
{
    public readonly int Points;
    public RebirthPointsChangedEvent(int points) => Points = points;
}
