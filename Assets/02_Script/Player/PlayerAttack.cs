using System;
using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerState))]
public class PlayerAttack : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private Transform shotPoint;
    [SerializeField] private Transform aimCam;

    [Header("조준")]
    [SerializeField] private LayerMask aimLayers;     // 조준 광선이 맞는 대상: Ground, Obstacle, Enemy
    
    [Header("투사체")]
    [SerializeField] private ColorSet<GameObject> projectilePrefab;
    [SerializeField] private ProjectileStats projectileStats;

    [Header("공격 조건")]
    [SerializeField] private float attackCooldown = 1.5f;

    private PlayerController controller;
    private PlayerState state;
    private PlayerInputHandler inputHandler;
    
    private float lastAttackTime = -999f;

    public event Action OnAttacked;

    void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        controller = GetComponent<PlayerController>();
        state = GetComponent<PlayerState>();
    }

    void Update()
    {
        // 쿨타운 중 누른 건 쌓지 않고 버리기
        if (!inputHandler.ConsumeAttack()) return;
        if (Time.time - lastAttackTime < attackCooldown ) return;
        if (!controller.IsGrounded) return;

        Shot();
        lastAttackTime = Time.time;
        OnAttacked?.Invoke();
    }

    private void Shot()
    {
        ColorType color = state.CurrentColor;
        GameObject prefab = projectilePrefab.Get(color);

        if (prefab == null)
        {
            Debug.LogWarning("투사체 프리팹이 비었습니다.");
            return;
        }

        Vector3 dir = GetAimDirection();
        GameObject obj = Instantiate(prefab, shotPoint.position, Quaternion.LookRotation(dir));

        Projectile projectile = obj.GetComponent<Projectile>();
        if (projectile != null)
            projectile.Launch(dir, color, projectileStats);
    }

    private Vector3 GetAimDirection()
    {
        Vector3 rayStart = aimCam.position;
        Vector3 rayDir = aimCam.forward;

        // 카메라와 플레이어 사이의 물체는 무시하고 플레이어 위치 검사
        float distanceToPlayer = Vector3.Dot(shotPoint.position - rayStart, rayDir);
        rayStart += rayDir * distanceToPlayer;

        // 아무것도 안 맞으면 사거리 끝 지점을 조준
        float range = projectileStats.maxDistance;
        Vector3 aimPoint = rayStart + rayDir * range;

        RaycastHit hit;
        if (Physics.Raycast(rayStart, rayDir, out hit, range, aimLayers, QueryTriggerInteraction.Ignore))
            aimPoint = hit.point;

        Vector3 dir = aimPoint - shotPoint.position;

        // 조준점이 발사 위치에 너무 가까우면(바로 앞 벽 등) 방향이 튀므로 카메라 방향 그대로
        if (dir.sqrMagnitude < 1f)
         return rayDir;

        return dir.normalized;
    }
}
