using System;
using UnityEngine;

[RequireComponent(typeof(StageManager))]
public class KeyGoalRule : MonoBehaviour
{
    [Header("씬 오브젝트")]
    [SerializeField] private KeyItem[] keys;
    [SerializeField] private GoalPoint goal;

    private StageManager stage;

    private int collectedCount;
    public int CollectedCount { get { return collectedCount; } }

    public int RequiredCount { get {return keys.Length; } }

    public event Action<int, int> OnKeyCountChanged; // 모은 수, 필요 수
    public event Action OnGoalDenied; // 열쇠가 모자란 채로 골에 들어올 경우

    void Awake()
    {
        stage = GetComponent<StageManager>();
    }

    void OnEnable()
    {
        for (int i = 0; i < keys.Length; i++)
        {
            if (keys[i] == null)
            {
                Debug.LogWarning($"KeyGoalRule: 열쇠 목록 {i}번이 비어 있습니다.", this);
                continue;
            }

            keys[i].OnCollected += HandleKeyCollected;
        }

        if (goal != null)
            goal.OnPlayerEntered += HandleGoalEntered;
    }

    void OnDisable()
    {
        for (int i = 0; i < keys.Length; i++)
        {
            if (keys[i] != null)
                keys[i].OnCollected -= HandleKeyCollected;
        }

        if (goal != null)
            goal.OnPlayerEntered -= HandleGoalEntered;
    }

    private void HandleKeyCollected()
    {
        collectedCount++;
        OnKeyCountChanged?.Invoke(collectedCount, RequiredCount);
    }

    private void HandleGoalEntered()
    {
        if (collectedCount < RequiredCount)
        {
            OnGoalDenied?.Invoke();
            return;
        }

        stage.CompleteStage();
    }
}
