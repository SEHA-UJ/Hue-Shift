using UnityEngine;

[CreateAssetMenu(menuName = "Hue Shift/Boss Skill/Pattern")]
public class BossPatternData : ScriptableObject
{
    [Header("순서")]
    [SerializeField] private BossSkillData[] pattern;

    [Header("스킬 사이 대기")]
    [SerializeField] private float skillInterval = 1.5f;

    public int PatternCount { get { return pattern.Length; } }
    public float SkillInterval { get { return skillInterval; } }

    // 배열을 통째로 내주지 않게 → 밖에서 에셋 순서를 바꿀 수 없게
    public BossSkillData GetSkillData(int index)
    {
        return pattern[index];
    }
}
