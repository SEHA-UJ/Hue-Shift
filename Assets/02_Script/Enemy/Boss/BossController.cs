using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BossState))]
[RequireComponent(typeof(BossSkillRunner))]
public class BossController : MonoBehaviour
{
    [Header("연출 및 전투 대기 시간")]
    [SerializeField] private float staggerDuration = 3f;
    [SerializeField] private float phaseChangeDuration  = 3f;

    private BossState state;
    private BossSkillRunner skillRunner;

    private BossAction currentAction = BossAction.Standby;
    private Coroutine actionRoutine;

    public BossAction CurrentAction { get { return currentAction; } }

    public event Action<BossAction> OnActionChanged;

    void Awake()
    {
        state = GetComponent<BossState>();
        skillRunner = GetComponent<BossSkillRunner>();
    }

    void OnEnable()
    {
        state.OnSubHpDepleted += HandleSubHpDepleted;
        state.OnDied += HandleDied;
    }

    void OnDisable()
    {
        state.OnSubHpDepleted -= HandleSubHpDepleted;
        state.OnDied -= HandleDied;
    }

    [ContextMenu("테스트: 조우 시작")]
    public void StartCombat()
    {
        if (currentAction != BossAction.Standby) return;

        ChangeAction(BossAction.Combat);
    }

    public void SetArena(BossArena arena)
    {
        skillRunner.SetArena(arena);
    }

    private void HandleSubHpDepleted()
    {
        if (currentAction != BossAction.Combat) return;
        ChangeAction(BossAction.Stagger);
    }
    
    private void HandleDied() => ChangeAction(BossAction.Dead);

    private void ChangeAction(BossAction newAction)
    {
        if (currentAction == BossAction.Dead) return;

        if (currentAction == BossAction.Combat)
            skillRunner.Interrupt();

        if (actionRoutine != null)
        {
            StopCoroutine(actionRoutine);
            actionRoutine = null;
        }

        currentAction = newAction;
        Debug.Log($"[Boss] 행동 변경: {newAction}", this);
        OnActionChanged?.Invoke(newAction);

        switch (currentAction)
        {
            case BossAction.Combat: 
                actionRoutine = StartCoroutine(CombatRoutine());
                break;
            case BossAction.Stagger: 
                actionRoutine = StartCoroutine(StaggerRoutine());
                break;
            case BossAction.PhaseChange: 
                actionRoutine = StartCoroutine(PhaseChangeRoutine());
                break;
            case BossAction.Dead: 
                skillRunner.Interrupt();
                break;
        }
        
    }

    private IEnumerator CombatRoutine()
    {
        while (true)
        {
            yield return skillRunner.RunPattern();
        }
    }

    private IEnumerator StaggerRoutine()
    {
        state.SetStaggered(true);

        yield return GameFlow.Wait(staggerDuration);

        state.SetStaggered(false);
        ChangeAction(BossAction.PhaseChange);
    }

    private IEnumerator PhaseChangeRoutine()
    {
        state.SetInvincible(true);

        yield return GameFlow.Wait(phaseChangeDuration);

        state.AdvancePhase();
        state.SetInvincible(false);
        ChangeAction(BossAction.Combat);
    }
}
