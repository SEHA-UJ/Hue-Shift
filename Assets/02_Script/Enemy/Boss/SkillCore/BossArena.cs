using UnityEngine;

public class BossArena : MonoBehaviour
{
    [Header("구역")]
    [SerializeField] private ArenaArea summonArea;
    [SerializeField] private ArenaArea fieldArea;

    // 필드 바닥 높이 (FieldArea 오브젝트의 Y)
    public float FieldHeight { get { return fieldArea.transform.position.y; } }

    public Vector3 GetSummonPoint()
    {
        return summonArea.GetRandomPoint();
    }

    public Vector3 GetFieldPoint()
    {
        return fieldArea.GetRandomPoint();
    }
}
