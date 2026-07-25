using System.Collections.Generic;
using UnityEngine;

public class BeeShooter : MonoBehaviour
{
    [Header("Настройки Стрельбы")]
    [SerializeField] private float shootForce = 15f;
    [SerializeField] private float fireRate = 0.15f;
    [SerializeField] private Transform shootPoint; // Твоя Main Bee

    [Header("Настройки Пунктирного Прицела")]
    [SerializeField] private GameObject dotPrefab; // Префаб маленькой белой точки
    [SerializeField] private int dotCount = 10; // Количество точек
    [SerializeField] private float dotSpacing = 0.3f; // Расстояние между точками
    [SerializeField] private float dotScale = 0.5f; // Размер точек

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
            HideDots();
            isAiming = false;
            nextFireTime = Time.time + fireRate;
            ShootBee();
        }
    }

    private void UpdateDotsTrajectory()
    {
        Vector3 startPos = shootPoint != null ? shootPoint.position : transform.position;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        // Вычисляем чистое направление от игрока к мыши
        Vector3 direction = (mouseWorldPos - startPos).normalized;

        for (int i = 0; i < dotCount; i++)
        {
            // Добавляем startOffset, чтобы первая точка не лепилась к центру
            Vector3 dotPosition = startPos + direction * (startOffset + (i * dotSpacing));
            dotsList[i].transform.position = dotPosition;
            
            float fadeScale = dotScale * (1f - ((float)i / dotCount) * 0.5f);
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

        projectile.Launch(launchDirection);

        activeSwarm.RemoveAt(lastIndex);
        BeeData.Instance.swarmCount--;
    }
}
