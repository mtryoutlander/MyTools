//enums and classes for stats and their values
//enum can be changed to whatever stats you want to for the game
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
// use to store both a max and current value for a stat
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
// Serializable class to hold a stat key and its corresponding StatValue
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