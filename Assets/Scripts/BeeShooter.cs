using System.Collections.Generic;
using UnityEngine;

public class BeeShooter : MonoBehaviour
{
    [Header("Настройки Стрельбы")]
    [SerializeField] private float shootForce = 15f;
    [SerializeField] private float fireRate = 0.15f; // Задержка между выстрелами

    private List<GameObject> activeSwarm;
    private float nextFireTime = 0f;

    private void Start()
    {
        activeSwarm = BeeData.Instance.activeSwarm;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            ShootBee();
        }
    }

    private void ShootBee()
    {
        // Если пчёл в рое больше нет то стрелять нечем
        if (activeSwarm.Count == 0) return;

        // Берем последнюю пчелу из хвоста
        int lastIndex = activeSwarm.Count - 1;
        GameObject beeToShoot = activeSwarm[lastIndex];

        if (beeToShoot == null) 
        {
            activeSwarm.RemoveAt(lastIndex);
            return;
        }

        // Отключаем скрипт следования FollowBee, чтобы она больше не летела за хвостом
        FollowBee followScript = beeToShoot.GetComponent<FollowBee>();
        if (followScript != null)
        {
            Destroy(followScript);
        }

        // Направление выстрела: от пчелы в сторону курсора мыши
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        Vector2 launchDirection = (mouseWorldPos - beeToShoot.transform.position).normalized;

        // Добавляем логику камикадзе-снаряда
        BeeProjectile projectile = beeToShoot.AddComponent<BeeProjectile>();
        projectile.Launch(launchDirection);

        // Удаляем пчелу из списка роя
        activeSwarm.RemoveAt(lastIndex);
        BeeData.Instance.swarmCount--;
    }
}