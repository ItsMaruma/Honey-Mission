using UnityEngine;

public class BeeProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private GameObject explosionEffectPrefab; // Сюда можно сунуть эффект взрыва

    private Vector2 flyDirection;
    private bool isLaunched = false;

    public void Launch(Vector2 direction)
    {
        flyDirection = direction.normalized;
        isLaunched = true;

        // Поворачиваем пчелу в сторону полёта
        float angle = Mathf.Atan2(flyDirection.y, flyDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        // Уничтожаем через 3 секунды, если ни во что не врезалась
        Destroy(gameObject, 3f);
    }

    private void Update()
    {
        if (!isLaunched) return;

        // Летим прямо в заданную сторону
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем столкновение со стенами или врагами
        OnImpact();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        OnImpact();
    }

    private void OnImpact()
    {
        if (!isLaunched) return;

        // Спавним эффект взрыва/смерти, если есть
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        // Камикадзе! Удаляем пчелу
        Destroy(gameObject);
    }
}