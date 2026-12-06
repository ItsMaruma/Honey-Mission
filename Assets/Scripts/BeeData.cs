using System;
using System.Collections.Generic;
using UnityEngine;

public class BeeData : MonoBehaviour
{
    public static BeeData Instance { get; private set; }

    [Header("Количество пчёл в рое")]
    [SerializeField] private int swarmCount;

    private readonly List<GameObject> activeSwarm = new();
    private Transform swarmLeader;

    public event Action<int> OnSwarmCountChanged;

    public int SwarmCount => swarmCount;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void RegisterSwarm(Transform leader, List<GameObject> bees)
    {
        swarmLeader = leader;
        activeSwarm.Clear();
        if (bees != null)
        {
            activeSwarm.AddRange(bees);
        }

        swarmCount = activeSwarm.Count;
        OnSwarmCountChanged?.Invoke(swarmCount);
    }

    public void RemoveBee(GameObject bee)
    {
        int index = activeSwarm.IndexOf(bee);
        if (index < 0) return;

        activeSwarm.RemoveAt(index);

        // Relink the trailing bee so losing one in a hazard doesn't freeze the rest of the swarm
        if (index < activeSwarm.Count && activeSwarm[index] != null && activeSwarm[index].TryGetComponent(out FollowBee nextFollow))
        {
            Transform newTarget = index > 0 && activeSwarm[index - 1] != null
                ? activeSwarm[index - 1].transform
                : swarmLeader;
            nextFollow.target = newTarget;
        }

        swarmCount = activeSwarm.Count;
        OnSwarmCountChanged?.Invoke(swarmCount);
    }

    public GameObject PopLastBee()
    {
        GameObject popped = null;
        while (activeSwarm.Count > 0)
        {
            int lastIndex = activeSwarm.Count - 1;
            GameObject candidate = activeSwarm[lastIndex];
            activeSwarm.RemoveAt(lastIndex);
            if (candidate != null)
            {
                popped = candidate;
                break;
            }
        }

        swarmCount = activeSwarm.Count;
        OnSwarmCountChanged?.Invoke(swarmCount);
        return popped;
    }
}
