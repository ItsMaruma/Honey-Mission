using UnityEngine;

public class BeeProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private GameObject explosionEffectPrefab;

    private bool isLaunched = false;
    private Vector3 startPosition;
    private float maxFlyDistance;

    public void Launch(Vector2 direction, float distance)
    {
        if (TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = Vector2.zero;
        }

        isLaunched = true;
        startPosition = transform.position;
        maxFlyDistance = distance;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void Update()
    {
        if (!isLaunched) return;

        transform.Translate(Vector3.right * speed * Time.deltaTime);

        float traveledDistance = Vector3.Distance(startPosition, transform.position);
        if (traveledDistance >= maxFlyDistance)
        {
            OnImpact(null);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (ShouldIgnore(collision.gameObject) || collision.GetComponent<FinishCollider>() != null) return;
        OnImpact(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (ShouldIgnore(collision.gameObject)) return;
        OnImpact(collision.gameObject);
    }

    private static bool ShouldIgnore(GameObject other)
    {
        return other.CompareTag("Player") || other.CompareTag("Bee Mini");
    }

    private void OnImpact(GameObject hitObject = null)
    {
        if (!isLaunched) return;
        isLaunched = false;

        if (hitObject != null && hitObject.CompareTag("Rock"))
        {
            SoundManager.Instance?.PlayRockBreak();
            Destroy(hitObject);
        }
        else if (hitObject != null)
        {
            SoundManager.Instance?.PlayImpact();
        }

        if (explosionEffectPrefab != null)
        {
            GameObject effect = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 1f);
        }

        Destroy(gameObject);
    }
}
