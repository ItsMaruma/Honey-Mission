using System.Collections;
using UnityEngine;

public class FollowBee : MonoBehaviour
{
    public Transform target;
    public float followSpeed = 5f;
    public Vector2 offset;

    private Rigidbody2D rb;

    [Header("Настройки хаотичности роя")]
    [Tooltip("Как часто пчела меняет направление внутри роя (в секундах)")]
    [SerializeField] private float changeOffsetInterval = 0.3f;
    [Tooltip("Радиус случайного отклонения вокруг цели")]
    [SerializeField] private float jitterRadius = 0.8f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(RandomOffsetRoutine());
    }

    private void FixedUpdate()
    {
        if (target == null || rb == null) return;

        Vector3 targetPosition = target.position + (Vector3)offset;
        Vector2 newPos = Vector2.Lerp(rb.position, targetPosition, Time.fixedDeltaTime * followSpeed);
        
        // MovePosition учитывает коллизии и не дает объекту телепортироваться сквозь стены
        rb.MovePosition(newPos); 
    }

    private IEnumerator RandomOffsetRoutine()
    {
        while (true)
        {
            offset = Random.insideUnitCircle * jitterRadius;

            float randomDelay = changeOffsetInterval + Random.Range(-0.1f, 0.1f);
            yield return new WaitForSeconds(Mathf.Max(0.05f, randomDelay));
        }
    }
}