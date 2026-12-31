using UnityEngine;

[CreateAssetMenu(menuName = "Hue Shift/Boss Skill/Orb")]
public class OrbSkillData : BossSkillData
{
    [Header("발사")]
    [SerializeField] private int orbCount = 3;
    [SerializeField] private float fireInterval = 0.4f;
    [SerializeField] private float target = 1f; // 플레이어 발밑에서 이만큼 위를 조준 (몸통)

    [Header("오브")]
    [SerializeField] private ProjectileStats orbStats;
    [SerializeField] private ColorSet<Projectile> orbPrefabs;

    [Header("스킬 예고 VFX")]
    [SerializeField] private ColorSet<GameObject> castPrefabs;

    public int OrbCount { get { return orbCount; } }
    public float FireInterval { get { return fireInterval; } }
    public float Target { get { return target; } }
    public ProjectileStats OrbStats { get { return orbStats; } }
    public ColorSet<Projectile> OrbPrefabs { get { return orbPrefabs; } }
    public ColorSet<GameObject> CastPrefabs { get { return castPrefabs; } }
}
