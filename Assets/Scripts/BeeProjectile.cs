using UnityEngine;

public class BeeProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private GameObject explosionEffectPrefab; // Сюда можно сунуть эффект взрыва

    private Vector2 flyDirection;
    private bool isLaunched = false;
    private Vector3 startPosition;
    private float maxFlyDistance; // Лимит, полученный от стрелка

    public void Launch(Vector2 direction, float distance)
    {
        isLaunched = true;
        startPosition = transform.position; // Запоминаем старт
        maxFlyDistance = distance;         // Запоминаем лимит

        // Поворот (твоя логика, всё ок)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void Update()
    {
        if (!isLaunched) return;

        // Твоя логика полёта через Translate
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        // Проверяем, не улетели ли мы слишком далеко
        float traveledDistance = Vector3.Distance(startPosition, transform.position);
        if (traveledDistance >= maxFlyDistance)
        {
            OnImpact(); // Умираем от старости на пределе прицела
        }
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
        isLaunched = false; // Чтобы не взорваться дважды за кадр

        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}