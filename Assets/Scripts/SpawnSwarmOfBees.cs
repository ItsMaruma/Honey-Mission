using System.Collections.Generic;
using UnityEngine;

public class SpawnSwarmOfBees : MonoBehaviour
{
    [Header("Настройки Роя")]
    [SerializeField] private GameObject minionBeePrefab;
    [SerializeField] private float followSpeed = 6f;

    private void Start()
    {
        if (minionBeePrefab == null || BeeData.Instance == null || BeeData.Instance.SwarmCount <= 0) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        SpawnSwarm(player.transform);
    }

    public void SpawnSwarm(Transform target)
    {
        if (target == null || minionBeePrefab == null || BeeData.Instance == null) return;

        int count = BeeData.Instance.SwarmCount;
        var spawnedBees = new List<GameObject>(count);
        Transform currentTarget = target;
        Vector3 basePos = new Vector3(transform.position.x, transform.position.y, 0f);

        for (int i = 0; i < count; i++)
        {
            Vector3 spawnOffset = count > 1 ? (Vector3)(Random.insideUnitCircle * 0.25f) : Vector3.zero;
            GameObject bee = Instantiate(minionBeePrefab, basePos + spawnOffset, Quaternion.identity);
            spawnedBees.Add(bee);

            if (bee.TryGetComponent(out FollowBee followScript))
            {
                followScript.target = currentTarget;
                followScript.followSpeed = followSpeed;
                currentTarget = bee.transform;
            }
        }

        BeeData.Instance.RegisterSwarm(target, spawnedBees);
    }
}
