using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BeeShooter : MonoBehaviour
{
    [Header("Настройки Стрельбы")]
    [SerializeField] private float fireRate = 0.15f;
    [SerializeField] private Transform shootPoint;

    [Header("Настройки Пунктирного Прицела")]
    [SerializeField] private GameObject dotPrefab;
    [SerializeField] private int dotCount = 10;
    [SerializeField] private float dotSpacing = 0.3f;
    [SerializeField] private float dotScale = 0.5f;

    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float maxShootDistance = 10f;
    [SerializeField] private float startOffset = 0.5f;

    private readonly List<GameObject> dotsList = new List<GameObject>();
    private Camera mainCamera;
    private float nextFireTime = 0f;
    private bool isAiming = false;

    private void Start()
    {
        mainCamera = Camera.main;
        if (shootPoint == null) shootPoint = transform;

        InitDots();
    }

    private void InitDots()
    {
        if (dotPrefab == null) return;

        for (int i = 0; i < dotCount; i++)
        {
            GameObject dot = Instantiate(dotPrefab, transform);
            dot.transform.localScale = Vector3.one * dotScale;
            dot.SetActive(false);
            dotsList.Add(dot);
        }
    }

    private void Update()
    {
        if (BeeData.Instance == null || BeeData.Instance.SwarmCount == 0)
        {
            if (isAiming)
            {
                HideDots();
                isAiming = false;
            }
            return;
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            isAiming = true;
        }

        if (Input.GetMouseButton(0) && isAiming)
        {
            UpdateDotsTrajectory();
        }

        if (Input.GetMouseButtonUp(0) && isAiming)
        {
            SoundManager.Instance?.PlayShoot();
            HideDots();
            isAiming = false;
            nextFireTime = Time.time + fireRate;
            ShootBee();
        }
    }

    private void UpdateDotsTrajectory()
    {
        if (mainCamera == null || dotsList.Count == 0) return;

        Vector3 rawStartPos = shootPoint != null ? shootPoint.position : transform.position;
        Vector3 startPos = new Vector3(rawStartPos.x, rawStartPos.y, 0f);

        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        Vector3 rawDir = mouseWorldPos - startPos;
        Vector3 direction = rawDir.sqrMagnitude < 0.0001f ? Vector3.right : rawDir.normalized;

        float currentMaxDist = maxShootDistance;
        RaycastHit2D hit = Physics2D.Raycast(startPos, direction, maxShootDistance, wallLayer);
        if (hit.collider != null)
        {
            currentMaxDist = hit.distance;
        }

        for (int i = 0; i < dotsList.Count; i++)
        {
            float currentDotDist = startOffset + (i * dotSpacing);
            if (currentDotDist > currentMaxDist)
            {
                dotsList[i].SetActive(false);
                continue;
            }

            Vector3 rawDotPos = startPos + direction * currentDotDist;
            dotsList[i].transform.position = new Vector3(rawDotPos.x, rawDotPos.y, 0f);

            float fadeProgress = (float)i / dotsList.Count;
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
        if (mainCamera == null) return;

        GameObject beeToShoot = BeeData.Instance?.PopLastBee();
        if (beeToShoot == null) return;

        Vector3 rawStartPos = shootPoint != null ? shootPoint.position : transform.position;
        Vector3 startPos = new Vector3(rawStartPos.x, rawStartPos.y, 0f);

        if (beeToShoot.TryGetComponent(out FollowBee followScript))
        {
            Destroy(followScript);
        }

        beeToShoot.transform.position = startPos;

        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        Vector3 rawLaunchDir = mouseWorldPos - startPos;
        Vector2 launchDirection = rawLaunchDir.sqrMagnitude < 0.0001f ? Vector2.right : ((Vector2)rawLaunchDir).normalized;

        if (!beeToShoot.TryGetComponent(out BeeProjectile projectile))
        {
            projectile = beeToShoot.AddComponent<BeeProjectile>();
        }

        projectile.Launch(launchDirection, maxShootDistance);
    }
}
