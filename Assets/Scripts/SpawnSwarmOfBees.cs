using UnityEngine;

public class SpawnSwarmOfBees : MonoBehaviour
{   
    [Header("Настройки Роя")]
    [SerializeField] private GameObject minionBeePrefab; // Сюда перетащи префаб младшей пчелы
    [SerializeField] private float followSpeed = 6f;

    private void Start()
    {
        SpawnSwarm(GameObject.FindGameObjectWithTag("Player").transform); // пока временно
    }

    public void SpawnSwarm(Transform target)
    {
        Transform currentTarget = target; // Первая пчела следит за игроком

        for (int i = 0; i < BeeData.Instance.swarmCount; i++)
        {
            GameObject bee = Instantiate(minionBeePrefab, transform.position, Quaternion.identity);
            BeeData.Instance.activeSwarm.Add(bee);

            FollowBee followScript = bee.GetComponent<FollowBee>();
            if (followScript != null)
            {
                followScript.target = currentTarget;
                followScript.followSpeed = followSpeed;
                
                currentTarget = bee.transform; 
            }
        }
    }
}
