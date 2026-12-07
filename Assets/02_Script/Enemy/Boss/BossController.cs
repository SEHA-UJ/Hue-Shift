using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BossState))]
public class BossController : MonoBehaviour
{
    [Header("연출 및 전투 대기 시간")]
    [SerializeField] private float encounterDuration = 3f;
    [SerializeField] private float deathDuration = 3f;
    [SerializeField] private float staggerDuration = 3f;
    [SerializeField] private float phaseChangeDuration  = 3f;

    private bool hasStarted;

    private BossState state;
    private BossAction currentAction = BossAction.Encounter;
    private Coroutine actionRoutine;

    public BossAction CurrentAction { get { return currentAction; } }

    public event Action<BossAction> OnActionChanged;
    public event Action OnEncounterFinished;
    public event Action OnDeathFinished;

    void Awake()
    {
        state = GetComponent<BossState>();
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
    public void StartEncounter()
    {
        if (hasStarted) return;

        hasStarted = true;
        ChangeAction(BossAction.Encounter);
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
            case BossAction.Encounter: 
                actionRoutine = StartCoroutine(EncounterRoutine());
                break;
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
                actionRoutine = StartCoroutine(DeadRoutine());
                break;
        }
        
    }

    private IEnumerator EncounterRoutine()
    {
        state.SetInvincible(true);

        yield return new WaitForSeconds(encounterDuration);

        state.SetInvincible(false);
        OnEncounterFinished?.Invoke();
        ChangeAction(BossAction.Combat);
    }

    private IEnumerator CombatRoutine()
    {
        while (true)
        {
            // 스킬 패턴
            yield return GameFlow.Wait(2f);
        }
    }

    private IEnumerator StaggerRoutine()
    {
        state.SetStaggered(true);

        yield return GameFlow.Wait(staggerDuration);

        state.SetInvincible(false);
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

    private IEnumerator DeadRoutine()
    {
        yield return new WaitForSeconds(deathDuration);

        OnDeathFinished?.Invoke();
    }
}
