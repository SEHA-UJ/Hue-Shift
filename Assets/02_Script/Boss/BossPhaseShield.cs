using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BossController))]
[RequireComponent(typeof(BossState))]
public class BossPhaseShield : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private Transform shieldAnchor;

    [Header("프리팹")]
    [SerializeField] private ColorSet<GameObject> loopShields;
    [SerializeField] private ColorSet<GameObject> hitRipples;
    [SerializeField] private ColorSet<GameObject> breakEffects;

    [Header("타이밍")]
    [SerializeField] private float colorShiftDelay = 1.5f;   // 쉴드 생성 → 다음 색으로 교체
    [SerializeField] private float rippleLifetime = 1f;      // 울렁임 삭제까지
    [SerializeField] private float breakLifetime = 3f;       // 깨짐 삭제까지

    private BossController controller;
    private BossState state;

    private GameObject currentShield;
    private GameObject currentRipple;
    private ColorType shieldColor;
    private Coroutine shiftRoutine;

    void Awake()
    {
        controller = GetComponent<BossController>();
        state = GetComponent<BossState>();
    }

    void OnEnable()
    {
        controller.OnActionChanged += HandleActionChanged;
        state.OnBlockedHit += PlayRipple;
        state.OnPhaseAdvanced += BreakShield;
    }

    void OnDisable()
    {
        controller.OnActionChanged -= HandleActionChanged;
        state.OnBlockedHit -= PlayRipple;
        state.OnPhaseAdvanced -= BreakShield;
    }

    private void HandleActionChanged(BossAction action)
    {
        if (action != BossAction.PhaseChange) return;

        ShowShield(state.CurrentColor);
        shiftRoutine = StartCoroutine(ShiftColorRoutine());
    }

    private IEnumerator ShiftColorRoutine()
    {
        yield return GameFlow.Wait(colorShiftDelay);

        ShowShield(state.NextColor);
        PlayRipple();
        shiftRoutine = null;
    }

    private void ShowShield(ColorType color)
    {
        if (currentShield != null)
            Destroy(currentShield);

        GameObject prefab = loopShields.Get(color);
        if (prefab == null) return;

        // 보스 자식으로 생성
        currentShield = Instantiate(prefab, shieldAnchor);
        shieldColor = color;
    }

    private void PlayRipple()
    {
        if (currentShield == null) return;

        // 연속으로 맞아도 울렁임이 겹겹이 쌓이지 않게 이전 것은 지움
        if (currentRipple != null)
            Destroy(currentRipple);

        GameObject prefab = hitRipples.Get(shieldColor);
        if (prefab == null) return;

        currentRipple = Instantiate(prefab, shieldAnchor);
        Destroy(currentRipple, rippleLifetime);
    }

    private void BreakShield()
    {
        if (shiftRoutine != null)
        {
            StopCoroutine(shiftRoutine);
            shiftRoutine = null;
        }

        if (currentShield != null)
            Destroy(currentShield);

        if (currentRipple != null)
            Destroy(currentRipple);

        // 이미 다음 페이즈로 넘어간 뒤라 CurrentColor = 새 색
        GameObject prefab = breakEffects.Get(state.CurrentColor);
        if (prefab == null) return;

        GameObject breakEffect = Instantiate(prefab, shieldAnchor);
        Destroy(breakEffect, breakLifetime);
    }
}
