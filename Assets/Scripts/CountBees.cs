using TMPro;
using UnityEngine;

public class CountBees : MonoBehaviour
{
    private TextMeshProUGUI textCount;

    private void Start()
    {
        textCount = GetComponentInChildren<TextMeshProUGUI>();

        if (BeeData.Instance != null)
        {
            BeeData.Instance.OnSwarmCountChanged += UpdateBeeCount;
            UpdateBeeCount(BeeData.Instance.SwarmCount);
        }
    }

    private void OnDestroy()
    {
        if (BeeData.Instance != null)
        {
            BeeData.Instance.OnSwarmCountChanged -= UpdateBeeCount;
        }
    }

    public void UpdateBeeCount(int count)
    {
        if (textCount == null) return;
        textCount.text = "Bees: " + count;
    }
}
