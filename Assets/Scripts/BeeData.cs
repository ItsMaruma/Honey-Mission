using System.Collections.Generic;
using UnityEngine;

public class BeeData : MonoBehaviour
{
    public static BeeData Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    
    [Header("количсетво пчёл в рое")]
    public int swarmCount; // Количество пчёл в рое активно
    public List<GameObject> activeSwarm = new List<GameObject>();
}
