using System.Collections;
using UnityEngine;

public class DebugSkill : BossSkill
{
    [SerializeField] private string label = "TestA";
    [SerializeField] private int markerCount = 3;
    [SerializeField] private float duration = 2f;
    [SerializeField] private bool useSummonArea;
    [SerializeField] private bool removeOnInterrupt;

    public override IEnumerator Execute()
    {
        if (context.Arena == null)
        {
            Debug.LogError("DebugSkill: 아레나가 없습니다. BossRule에 Arena를 연결하세요.", this);
            yield break;
        }

        ColorType attackColor = PickAttackColor();
        Debug.Log($"[Skill] {label} 시작 (보스 {context.State.CurrentColor} / 공격 {attackColor})", this);

        for (int i = 0; i < markerCount; i++)
        {
            Vector3 point;

            if (useSummonArea)
            {
                point = context.Arena.GetSummonPoint();
            }
            else
            {
                point = context.Arena.GetFieldPoint();
            }

            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(marker.GetComponent<Collider>());
            marker.transform.position = point + Vector3.up * 0.5f;
            marker.GetComponent<Renderer>().material.color = GetDebugColor(attackColor);
            Register(marker);
        }

        yield return GameFlow.Wait(duration);

        Debug.Log($"[Skill] {label} 끝", this);
    }

    protected override void OnInterrupted()
    {
        Debug.Log($"[Skill] {label} 무력화로 중단", this);

        if (removeOnInterrupt)
        {
            ClearSpawned();
        }
    }

    private Color GetDebugColor(ColorType color)
    {
        switch (color)
        {
            case ColorType.Red: return Color.red;
            case ColorType.Blue: return Color.blue;
            default: return Color.green;
        }
    }
}
