// 9/24/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatBarUI : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Slider statBar; // The UI Slider to represent the bar
    [SerializeField] private TMP_Text statText; // Optional: Text to display current/max values

    [Header("Target Settings")]
    [SerializeField] private GameObject targetObject; // The object with the StatTracker component
    [SerializeField] private stats statName; // The name of the stat to track

    private StatTracker statTracker; // Reference to the StatTracker component

    private void Start()
    {
        // Validate and initialize the StatTracker reference
        if (targetObject != null)
        {
            statTracker = targetObject.GetComponent<StatTracker>();
            if (statTracker == null)
            {
                Debug.LogError($"StatTracker component not found on the target object: {targetObject.name}");
            }
        }
        else
        {
            Debug.LogError("Target object is not assigned in the Inspector.");
        }

        UpdateUI(); // Update the UI immediately
    }

    private void Update()
    {
        if (statTracker != null)
        {
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        // Assuming StatTracker has methods GetCurrentStat and GetMaxStat
        float currentStat = statTracker.GetStatValue(statName.ToString());
        float maxStat = statTracker.GetStatMaxValue(statName.ToString());

        if (statBar != null)
        {
            statBar.maxValue = maxStat;
            statBar.value = currentStat;
        }

        if (statText != null)
        {
            statText.text = $"{currentStat} / {maxStat}";
        }
    }

    // Optional: Public method to dynamically set the target object and stat name at runtime
    public void SetTarget(GameObject newTargetObject, stats newStatName)
    {
        targetObject = newTargetObject;
        statName = newStatName;

        if (targetObject != null)
        {
            statTracker = targetObject.GetComponent<StatTracker>();
            if (statTracker == null)
            {
                Debug.LogError($"StatTracker component not found on the target object: {targetObject.name}");
            }
        }
        else
        {
            Debug.LogError("Target object is null.");
        }

        UpdateUI();
    }
}