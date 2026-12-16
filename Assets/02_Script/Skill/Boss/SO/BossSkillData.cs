using UnityEngine;

public abstract class BossSkillData : ScriptableObject
{
    [Header("애니메이션")]
    [SerializeField] private string windupAnim;
    [SerializeField] private string performAnim;
    [SerializeField] private string recoveryAnim;

    [Header("타이밍")]
    [SerializeField] private float windupTime = 0.5f;   // 선딜레이: 예고 동작
    [SerializeField] private float recoveryTime = 0.5f; // 후딜레이: 마무리 동작

    [Header("무력화")]
    [SerializeField] private bool keepSpawnedOnStagger;

    public string WindupAnim { get { return windupAnim; } }
    public string PerformAnim { get { return performAnim; } }
    public string RecoveryAnim { get { return recoveryAnim; } }
    public float WindupTime { get { return windupTime; } }
    public float RecoveryTime { get { return recoveryTime; } }
    public bool KeepSpawnedOnStagger { get { return keepSpawnedOnStagger; } }
}
