using UnityEngine;

[CreateAssetMenu(menuName = "Hue Shift/Boss Skill/Falling Orb")]
public class FallingOrbSkillData : BossSkillData
{
    [Header("발동 타이밍")]
    [SerializeField] private float impactDelay = 0.2f;
    
    [Header("낙하")]
    [SerializeField] private int damage = 1;
    [SerializeField] private int orbCount = 5;
    [SerializeField] private float dropHeight = 12f; // 생성 높이
    [SerializeField, Range(30f, 90f)] private float fallAngle = 60f; // 낙하 각도
    [SerializeField] private float fallTime = 0.6f;
    [SerializeField] private float radius = 1.5f;   // 판정 반경 = 경고 원 반경
    [SerializeField] private bool includePlayerPosition = true; // 한 개는 플레이어 위치에 (가만히 있으면 맞게)

    [Header("프리팹")]
    [SerializeField] private ColorSet<GameObject> warningPrefabs; // 바닥 경고 원 (지름 1 기준으로 만들 것)
    [SerializeField] private ColorSet<FallingOrb> orbPrefabs;

    public float ImpactDelay { get { return impactDelay; } }
    public int Damage { get { return damage; } }
    public int OrbCount { get { return orbCount; } }
    public float DropHeight { get { return dropHeight; } }
    public float FallAngle { get { return fallAngle; } }
    public float FallTime { get { return fallTime; } }
    public float Radius { get { return radius; } }
    public bool IncludePlayerPosition { get { return includePlayerPosition; } }
    public ColorSet<GameObject> WarningPrefabs { get { return warningPrefabs; } }
    public ColorSet<FallingOrb> OrbPrefabs { get { return orbPrefabs; } }
}
