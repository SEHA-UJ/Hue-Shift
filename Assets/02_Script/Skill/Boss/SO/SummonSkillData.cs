using UnityEngine;

[CreateAssetMenu(menuName = "Hue Shift/Boss Skill/Summon")]
public class SummonSkillData : BossSkillData
{
    [Header("소환")]
    [SerializeField] private int summonCount = 2;
    [SerializeField] private int maxAlive = 4;
    [SerializeField] private float spawnInterval = 0.1f;
    [SerializeField] private float navMeshSnapDistance = 2f;

    [Header("소환몹")]
    [SerializeField] private ColorSet<EnemyState> mobPrefabs;

    public int SummonCount { get { return summonCount; } }
    public int MaxAlive { get { return maxAlive; } }
    public float SpawnInterval { get { return spawnInterval; } }
    public float NavMeshSnapDistance { get { return navMeshSnapDistance; } }
    public ColorSet<EnemyState> MobPrefabs { get { return mobPrefabs; } }
}
