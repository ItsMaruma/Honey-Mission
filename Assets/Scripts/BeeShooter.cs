using System.Collections.Generic;
using UnityEngine;

public class BeeShooter : MonoBehaviour
{
    [Header("Настройки Стрельбы")]
    // [SerializeField] private float shootForce = 15f;
    [SerializeField] private float fireRate = 0.15f;
    [SerializeField] private Transform shootPoint;

    [Header("Настройки Пунктирного Прицела")]
    [SerializeField] private GameObject dotPrefab; // Префаб маленькой белой точки
    [SerializeField] private int dotCount = 10; // Количество точек
    [SerializeField] private float dotSpacing = 0.3f; // Расстояние между точками
    [SerializeField] private float dotScale = 0.5f; // Размер точек

    [SerializeField] private LayerMask wallLayer; // Выберите тут слой Wall в Инспекторе!
    [SerializeField] private float maxShootDistance = 10f; // Макс. дальность (например, speed * lifetime пчелы)

    [SerializeField] private float startOffset = 0.5f;

    private List<GameObject> activeSwarm;
    private List<GameObject> dotsList = new List<GameObject>();
    private float nextFireTime = 0f;
    private bool isAiming = false;

    private void Start()
    {
        activeSwarm = BeeData.Instance.activeSwarm;
        if (shootPoint == null) shootPoint = transform;

        // Предсоздаем пуличный пул точек, чтобы не нагружать память
        InitDots();
    }

    private void InitDots()
    {
        for (int i = 0; i < dotCount; i++)
        {
            GameObject dot = Instantiate(dotPrefab, transform);
            dot.transform.localScale = Vector3.one * dotScale;
            dot.SetActive(false); // Прячем до прицеливания
            dotsList.Add(dot);
        }
    }

    private void Update()
    {
        if (activeSwarm == null || activeSwarm.Count == 0)
        {
            if (isAiming) HideDots();
            return;
        }

        // 1. ЗАЖАЛИ ЛКМ
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            isAiming = true;
        }

        // 2. ДЕРЖИМ ЛКМ — РИСУЕМ ТОЧКИ
        if (Input.GetMouseButton(0) && isAiming)
        {
            UpdateDotsTrajectory();
        }

        // 3. ОТПУСТИЛИ ЛКМ — ВЫСТРЕЛ
        if (Input.GetMouseButtonUp(0) && isAiming)
        {
            SoundManager.Instance.PlayTadam();
            HideDots();
            isAiming = false;
            nextFireTime = Time.time + fireRate;
            ShootBee();
        }
    }

    private void UpdateDotsTrajectory()
    {
        // 1. Получаем стартовую позицию и ОБЯЗАТЕЛЬНО обнуляем Z
        Vector3 rawStartPos = shootPoint != null ? shootPoint.position : transform.position;
        Vector3 startPos = new Vector3(rawStartPos.x, rawStartPos.y, 0f); // 2D физике нужен Z=0

        // 2. Получаем позицию мыши и тоже обнуляем Z
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        // 3. Вычисляем направление
        Vector3 direction = (mouseWorldPos - startPos).normalized;

        // 4. Временно отключаем коллайдер игрока, чтобы луч не врезался в нас самих
        Collider2D myCollider = GetComponent<Collider2D>();
        bool previousColliderState = false;
        if (myCollider != null)
        {
            previousColliderState = myCollider.enabled;
            myCollider.enabled = false; 
        }

        // 5. По умолчанию максимальная дистанция
        float currentMaxDist = maxShootDistance;

        // 6. Кидаем Raycast ТОЛЬКО по стенам
        RaycastHit2D hit = Physics2D.Raycast(startPos, direction, maxShootDistance, wallLayer);

        // Включаем коллайдер обратно, физика посчитана
        if (myCollider != null) myCollider.enabled = previousColliderState;

        // 7. Если врезались — ограничиваем дистанцию
        if (hit.collider != null)
        {
            currentMaxDist = hit.distance;
        }

        // 8. Расставляем точки
        for (int i = 0; i < dotCount; i++)
        {
            // Расстояние для текущей точки
            float currentDotDist = startOffset + (i * dotSpacing);

            // Если точка выходит за пределы (стены или макс. дальности) — скрываем
            if (currentDotDist > currentMaxDist)
            {
                dotsList[i].SetActive(false);
                continue;
            }

            // Вычисляем мировую позицию точки с Z=0
            Vector3 rawDotPos = startPos + direction * currentDotDist;
            Vector3 finalDotPos = new Vector3(rawDotPos.x, rawDotPos.y, 0f);

            // Задаем позицию ( dotsList[i] дочерний, но transform.position это мировые координаты, так что ок)
            dotsList[i].transform.position = finalDotPos;

            // Затухание размера ( fadeScale )
            float fadeProgress = (float)i / dotCount;
            float fadeScale = dotScale * (1f - fadeProgress * 0.5f);
            dotsList[i].transform.localScale = Vector3.one * fadeScale;

            dotsList[i].SetActive(true);
        }
    }

    private void HideDots()
    {
        foreach (var dot in dotsList)
        {
            dot.SetActive(false);
        }
    }

    private void ShootBee()
    {
        if (activeSwarm.Count == 0) return;

        int lastIndex = activeSwarm.Count - 1;
        GameObject beeToShoot = activeSwarm[lastIndex];

        if (beeToShoot == null)
        {
            activeSwarm.RemoveAt(lastIndex);
            return;
        }

        // Определяем стартовую позицию выстрела
        Vector3 startPos = shootPoint != null ? shootPoint.position : transform.position;

        FollowBee followScript = beeToShoot.GetComponent<FollowBee>();
        if (followScript != null) Destroy(followScript);

        // Мгновенно перемещаем пчелу-снаряд в точку выстрела
        beeToShoot.transform.position = startPos;

        // Расчет направления к мыши (теперь гарантированно от shootPoint)
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        Vector2 launchDirection = (mouseWorldPos - startPos).normalized;

        BeeProjectile projectile = beeToShoot.GetComponent<BeeProjectile>();
        if (projectile == null) projectile = beeToShoot.AddComponent<BeeProjectile>();

        projectile.Launch(launchDirection, maxShootDistance);

        activeSwarm.RemoveAt(lastIndex);
        BeeData.Instance.swarmCount--;
    }
}
