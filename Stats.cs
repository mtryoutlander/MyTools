using UnityEngine;
using UnityEngine.PlayerLoop;
[System.Serializable]
public enum stats
{
    Health,
    Mana,
    Stamina,
    Strength,
    Agility,
    Intelligence,
    Defense,
    Speed,
    Luck
}

[System.Serializable]
public class StatValue
{
    public int Current;
    public int Max;

    public StatValue(int current, int max)
    {
        Current = current;
        Max = max;
    }
    public void UpdateStat(int current)
    {
        Current = current;
    }
}

[System.Serializable]
public class Stats
{
    public stats Key;
    public StatValue Value;

    public Stats(stats key, int current, int max)
    {
        Key = key;
        Value = new StatValue(current, max);
    }
    
}