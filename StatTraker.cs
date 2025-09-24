using System.Collections.Generic;
using UnityEngine;


public class StatTracker : MonoBehaviour
{

    // The serializable list for Inspector visibility
    [SerializeField] private List<Stats> mySerializableList = new List<Stats>();

    // Public property to access the dictionary (optional)
    public Dictionary<string, StatValue> statValues = new Dictionary<string, StatValue>();
    private void Awake()
    {
        // Initialize the dictionary from the serializable list
        foreach (var stat in mySerializableList)
        {
            statValues[stat.Key.ToString()] = stat.Value;
        }
    }

    private void Start()
    {
        //debug all stats in the dictionary
        foreach (var stat in statValues)
        {
            Debug.Log(stat + ": " + stat.Value);
        }
    }
    public int GetStatValue(string stat)
    {
        return statValues.ContainsKey(stat) ? statValues[stat].Current : 0;
    }
    public int GetStatMaxValue(string stat)
    {
        return statValues.ContainsKey(stat) ? statValues[stat].Max : 0;
    }
    public void SetStatValue(string stat, int value)
    {
        statValues[stat].Current = value;
    }
    public void SetStatMaxValue(string stat, int value)
    {
        statValues[stat].Max = value;
    }
}