using UnityEngine;
using TMPro;
public class CountBees : MonoBehaviour
{
    private TextMeshProUGUI textCount;

    void Start()
    {
        textCount = GetComponentInChildren<TextMeshProUGUI>();
        UpdateBeeCount(SpawnSwarmOfBees.Instance.swarmCount); // Инициализация текста при старте
    }

    public void UpdateBeeCount(int count)
    {
        textCount.text = "Bees: " + count.ToString();
    }
}
