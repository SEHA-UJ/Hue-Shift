using UnityEngine;

[DefaultExecutionOrder(100)]
public class CameraTarget : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private PlayerController player;

    [Header("각도")]
    [SerializeField] private float fixedPitch = 20f; // 내려다보는 각도

    void Update()
    {
        transform.rotation = Quaternion.Euler(fixedPitch, player.Yaw, 0f);
    }
}
