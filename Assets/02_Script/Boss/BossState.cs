using System;
using UnityEngine;

public class BossState : MonoBehaviour, IDamageable
{
    [Header("체력")]
    [SerializeField] private int maxHp = 60;
    [SerializeField] private int maxSubHp = 10;

    [Header("무력화")]
    [SerializeField] private int staggerDamageMultiplier = 3;

    [Header("페이즈 (위에서부터 순서대로, 끝나면 처음으로)")]
    [SerializeField] private ColorType[] phaseColors = { ColorType.Red, ColorType.Blue, ColorType.Green };

    private int currentHp;
    private int currentSubHp;
    private int phaseIndex;

    private bool isStaggered;
    private bool isInvincible;
    private bool isDead;

    public int CurrentHp { get { return currentHp; } }
    public int MaxHp { get { return maxHp; } }
    public int CurrentSubHp { get { return currentSubHp; } }
    public int MaxSubHp { get { return maxSubHp; } }
    public bool IsStaggered { get { return isStaggered; } }
    public bool IsDead { get { return isDead; } }

    // 현재 페이즈 색 = 보스 몸 색 = 판정 색
    public ColorType CurrentColor { get { return phaseColors[phaseIndex]; } }

    // 다음 페이즈 색. 페이즈 전환 아우라(8단계)가 미리 보여줄 때 쓴다
    public ColorType NextColor { get { return phaseColors[GetNextPhaseIndex()]; } }

    public event Action OnDamaged;
    public event Action<int, int> OnHpChanged;
    public event Action<int, int> OnSubHpChanged;
    public event Action<ColorType> OnColorChanged;
    public event Action OnSubHpDepleted; // // 서브 HP가 0이 된 순간 → BossController가 무력화로
    public event Action OnDied;
    public event Action OnBlockedHit;
    public event Action OnPhaseAdvanced;

    void Awake()
    {
        if (phaseColors == null || phaseColors.Length == 0)
        {
            Debug.LogError("BossState: Phase Colors가 비어 있습니다. 색을 하나 이상 넣으세요.", this);
            phaseColors = new ColorType[] { ColorType.Red };
        }

        currentHp = maxHp;
        currentSubHp = maxSubHp;
        phaseIndex = 0;
    }

    void Start()
    {
        NotifyColorChanged();
        OnHpChanged?.Invoke(currentHp, maxHp);
        OnSubHpChanged?.Invoke(currentSubHp, maxSubHp);
    }

    public bool TakeDamage(int amount, ColorType attackColor)
    {
        if (isDead) return false;

        if (isInvincible)
        {
            OnBlockedHit?.Invoke();
            return false;
        }

        if (!ColorRule.CanDamageEnemy(attackColor, CurrentColor)) return false;

        if (isStaggered)
            currentHp = Mathf.Max(currentHp - amount * staggerDamageMultiplier, 0);
        else
        {
            currentHp = Mathf.Max(currentHp - amount, 0);
            currentSubHp = Mathf.Max(currentSubHp - amount, 0);
            OnSubHpChanged?.Invoke(currentSubHp, maxSubHp);
        }
        
        OnHpChanged?.Invoke(currentHp, maxHp);
        OnDamaged?.Invoke();

        if (currentHp == 0)
        {
            Die();
            return true;
        }

        if (!isStaggered && currentSubHp == 0)
            OnSubHpDepleted?.Invoke();

        return true;
    }

    private void Die()
    {
        isDead = true;
        OnDied?.Invoke();
    }

    public void SetInvincible(bool invincible)
    {
        isInvincible = invincible;
    }

    public void SetStaggered(bool staggered)
    {
        isStaggered = staggered;
    }

    public void AdvancePhase()
    {
        phaseIndex = GetNextPhaseIndex();
        currentSubHp = maxSubHp;

        NotifyColorChanged();
        OnSubHpChanged?.Invoke(CurrentSubHp, MaxSubHp);
        OnPhaseAdvanced?.Invoke();
    }

    private int GetNextPhaseIndex()
    {
        // % (나머지): 3개짜리 배열이면 0 → 1 → 2 → 0 → 1 ... 으로 돌아간다
        return (phaseIndex + 1) % phaseColors.Length;
    }

    private void NotifyColorChanged()
    {
        OnColorChanged?.Invoke(CurrentColor);
    }

}
