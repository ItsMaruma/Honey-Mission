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
            OnImpact(null); // Улетел слишком далеко
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnImpact(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        OnImpact(collision.gameObject);
    }

    private void OnImpact(GameObject hitObject = null)
    {
        if (!isLaunched) return;
        isLaunched = false;

        // Если врезались в камень — уничтожаем его СНАЧАЛА
        if (hitObject != null && hitObject.CompareTag("Rock"))
        {
            Destroy(hitObject);
        }

        // Спавним эффект
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        // Уничтожаем сам снаряд
        Destroy(gameObject);
    }
}