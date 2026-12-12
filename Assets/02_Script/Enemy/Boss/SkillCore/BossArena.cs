using UnityEngine;

public class BossArena : MonoBehaviour
{
    [Header("구역")]
    [SerializeField] private ArenaArea summonArea;
    [SerializeField] private ArenaArea fieldArea;

    public Vector3 GetSummonPoint()
    {
        return summonArea.GetRandomPoint();
    }

    public Vector3 GetFieldPoint()
    {
        return fieldArea.GetRandomPoint();
    }
}
