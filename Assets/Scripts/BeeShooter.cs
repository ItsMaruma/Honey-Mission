using System.Collections.Generic;
using UnityEngine;

public class BeeShooter : MonoBehaviour
{
    [Header("Настройки Стрельбы")]
    [SerializeField] private float shootForce = 15f;
    [SerializeField] private float fireRate = 0.15f;
    
    [Header("Настройки Прицела")]
    private LineRenderer lineRenderer;
    [SerializeField] private float aimLineLength = 3f; // длина линии прицела

    [SerializeField] private Transform shootPoint;

    private List<GameObject> activeSwarm;
    private float nextFireTime = 0f;
    private bool isAiming = false;

    private void Start()
    {
        activeSwarm = BeeData.Instance.activeSwarm;
    
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
    }

    private void Update()
    {
        if (activeSwarm == null || activeSwarm.Count == 0)
        {
            if (isAiming) StopAiming();
            return;
        }

        // 1. ЗАЖАЛИ ЛКМ — Начинаем прицеливаться
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            isAiming = true;
            if (lineRenderer != null) lineRenderer.enabled = true;
        }

        // 2. ДЕРЖИМ ЛКМ — Обновляем траекторию линии
        if (Input.GetMouseButton(0) && isAiming)
        {
            UpdateAimLine(shootPoint);
        }

        // 3. ОТПУСТИЛИ ЛКМ — Выстрел!
        if (Input.GetMouseButtonUp(0) && isAiming)
        {
            StopAiming();
            nextFireTime = Time.time + fireRate;
            ShootBee();
        }
    }

    private void UpdateAimLine(Transform shootPoint)
    {
        if (lineRenderer == null || activeSwarm.Count == 0) return;

        Vector3 startPos = shootPoint.position; 
        
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        Vector3 direction = (mouseWorldPos - startPos).normalized;

        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, startPos + direction * aimLineLength);
    }

    private void StopAiming()
    {
        isAiming = false;
        lineRenderer.enabled = false;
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
 
        // Отключаем FollowBee
        FollowBee followScript = beeToShoot.GetComponent<FollowBee>();
        if (followScript != null)
        {
            Destroy(followScript);
        }

        // Направление выстрела
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        Vector2 launchDirection = (mouseWorldPos - beeToShoot.transform.position).normalized;

        // Логика снаряда
        BeeProjectile projectile = beeToShoot.GetComponent<BeeProjectile>();
        if (projectile == null)
        {
            projectile = beeToShoot.AddComponent<BeeProjectile>();
        }
        
        projectile.Launch(launchDirection);

        activeSwarm.RemoveAt(lastIndex);
        BeeData.Instance.swarmCount--;
    }
}
