using UnityEngine;

[RequireComponent(typeof(Animator))]
public class BossAnimation : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private BossController controller;
    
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
    }

    void OnDisable()
    {
        controller.OnActionChanged -= HandleActionChanged;
    }

    private void HandleActionChanged(BossAction action)
    {
        string stateName = action.ToString();
        int stateHash = Animator.StringToHash(stateName);

        // 상태 이름이 틀렸거나 아직 안 만들었으면 바로 알 수 있도록
        if (!anim.HasState(0, stateHash))
        {
            Debug.LogWarning($"BossAnimation: Animator에 '{stateName}' 상태가 없습니다.", this);
            return;
        }

        // 마지막 0f = 처음부터 재생 (페이즈 전환이 반복돼도 CastSpell이 처음부터 나오게)
        anim.CrossFade(stateHash, crossFadeTime, 0, 0f);
    }
}
