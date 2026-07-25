using UnityEngine;

public class SpawnSwarmOfBees : MonoBehaviour
{   
    public static SpawnSwarmOfBees Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    [Header("Настройки Роя")]
    public int swarmCount = 5;

    [SerializeField] private GameObject minionBeePrefab; // Сюда перетащи префаб младшей пчелы
    [SerializeField] private float followSpeed = 6f;

    private void Start()
    {
        SpawnSwarm(GameObject.FindGameObjectWithTag("Player").transform);
    }

    public void SpawnSwarm(Transform target)
    {
        Transform currentTarget = target; // Первая пчела следит за игроком

        for (int i = 0; i < swarmCount; i++)
        {
            GameObject bee = Instantiate(minionBeePrefab, transform.position, Quaternion.identity);
            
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
