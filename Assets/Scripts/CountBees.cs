using UnityEngine;
using TMPro;
public class CountBees : MonoBehaviour
{
    private TextMeshProUGUI textCount;

    void Start()
    {
        textCount = GetComponentInChildren<TextMeshProUGUI>();
    }

    void Update()
    {
        UpdateBeeCount(BeeData.Instance.swarmCount);
    }

    public void UpdateBeeCount(int count)
    {
        textCount.text = "Bees: " + count.ToString();
    }
}
