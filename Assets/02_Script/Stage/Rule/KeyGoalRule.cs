using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(StageManager))]
public class KeyGoalRule : MonoBehaviour
{
    [Header("씬 오브젝트")]
    [SerializeField] private KeyItem key;
    [SerializeField] private GoalPoint goal;

    private StageManager stage;
    private bool hasKey;

    void Awake()
    {
        stage = GetComponent<StageManager>();
    }

    void OnEnable()
    {
        if (key != null)
            key.OnCollected += HandleKeyCollected;

        if (goal != null)
            goal.OnPlayerEntered += HandleGoalEntered;

    }

    void OnDisable()
    {
        if (key != null)
            key.OnCollected -= HandleKeyCollected;

        if (goal != null)
            goal.OnPlayerEntered -= HandleGoalEntered;
    }

    private void HandleKeyCollected()
    {
        hasKey = true;
        Debug.Log("[StageManager] 열쇠 획득");
    }

    private void HandleGoalEntered()
    {
        if (!hasKey)
        {
            // "열쇠가 필요합니다" 안내 UI로 바꿀 자리
            Debug.Log("[StageManager] 열쇠가 필요합니다");
            return;
        }

        stage.CompleteStage();
    }
}
