using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class BossAnimation : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private BossController controller;
    [SerializeField] private BossSkillRunner skillRunner;
    
    [Header("전환")]
    [SerializeField] private float crossFadeTime = 0.2f;

    private Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void OnEnable()
    {
        controller.OnActionChanged += HandleActionChanged;
        skillRunner.OnAnimationRequested += HandleAnimationRequested;
    }

    void OnDisable()
    {
        controller.OnActionChanged -= HandleActionChanged;
        skillRunner.OnAnimationRequested -= HandleAnimationRequested;
    }

    private void HandleActionChanged(BossAction action)
    {
        Play(action.ToString());
    }

    private void HandleAnimationRequested(string stateName)
    {
        Play(stateName);
    }

    private void Play(string stateName)
    {
        int stateHash = Animator.StringToHash(stateName);

        // 상태 이름이 틀렸거나 아직 안 만들었으면 바로 알 수 있도록
        if (!anim.HasState(0, stateHash))
        {
            Debug.LogWarning($"BossAnimation: Animator에 '{stateName}' 상태가 없습니다.", this);
            return;
        }

        // 마지막 0f = 처음부터 재생 (같은 애니가 반복돼도 처음부터)
        anim.CrossFade(stateHash, crossFadeTime, 0, 0f);
    }
}
