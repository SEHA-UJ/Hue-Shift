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
    private Coroutine actionRoutin;

    public BossAction CurrentAction { get { return currentAction; } }

    public event Action<BossAction> OnActionChanged;
    public event Action OnEncounterFinisted;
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

        if (actionRoutin != null)
        {
            StopCoroutine(actionRoutin);
            actionRoutin = null;
        }

        currentAction = newAction;
        Debug.Log($"[Boss] 행동 변경: {newAction}", this);
        OnActionChanged?.Invoke(newAction);

        switch (currentAction)
        {
            case BossAction.Encounter: 
                StartCoroutine(EncounterRoutine());
                break;
            case BossAction.Combat: 
                StartCoroutine(CombatRoutin());
                break;
            case BossAction.Stagger: 
                StartCoroutine(StaggerRoutin());
                break;
            case BossAction.PhaseChange: 
                StartCoroutine(PhaseChangeRoutine());
                break;
            case BossAction.Dead: 
                StartCoroutine(DeadRoutine());
                break;
        }
        
    }

    private IEnumerator EncounterRoutine()
    {
        state.SetInvincible(true);

        yield return new WaitForSeconds(encounterDuration);

        state.SetInvincible(false);
        OnEncounterFinisted?.Invoke();
        ChangeAction(BossAction.Combat);
    }

    private IEnumerator CombatRoutin()
    {
        while (true)
        {
            // 스킬 패턴
            yield return GameFlow.Wait(2f);
        }
    }

    private IEnumerator StaggerRoutin()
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
