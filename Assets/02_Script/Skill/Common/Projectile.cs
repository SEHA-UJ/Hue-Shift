using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("이펙트")]
    [SerializeField] private GameObject hitEffect;

    private Rigidbody rb;

    private ColorType attackColor;
    private int damage;
    private float maxDistance;
    private Vector3 spawnPoint;
    private Vector3 moveDir;

    private bool isLaunched;
    private bool hasHit;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    public void Launch(Vector3 dir, ColorType color, ProjectileStats state)
    {
        attackColor = color;

        damage = state.damage;
        maxDistance = state.maxDistance;

        spawnPoint = transform.position;
        moveDir = dir.normalized;
        rb.linearVelocity = moveDir * state.speed;

        isLaunched = true;
    }

    void Update()
    {
        if (!isLaunched) return;

        if (Vector3.Distance(spawnPoint, transform.position) >= maxDistance)
            Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        // 오브젝트 삭제 직전 중복 타격 방지
        if (hasHit) return;

        if (other.isTrigger) return;

        hasHit  = true;

        IDamageable target = other.GetComponentInParent<IDamageable>();

        bool isBlocked = false;
        
        if (target != null)
            isBlocked = !target.TakeDamage(damage, attackColor);

        if (!isBlocked)
            SpawnHitEffect();
            
        Destroy(gameObject);
    }

    private void SpawnHitEffect()
    {
        if (hitEffect == null) return;

        Instantiate(hitEffect, transform.position, Quaternion.LookRotation(-moveDir));
    }
}
