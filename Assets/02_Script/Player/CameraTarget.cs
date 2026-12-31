using UnityEngine;

[DefaultExecutionOrder(100)]
public class CameraTarget : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerInputHandler inputHandler;

    [Header("시점")]
    [SerializeField] private float pitchSensitivity  = 0.2f;
    [SerializeField] private float startPitch = 20f;
    [SerializeField] private float minPitch = -25f; // 위로 올려다보는 한계
    [SerializeField] private float maxPitch = 50f; // 아래로 내려다보는 한계

    private float pitch;

    void Awake()
    {
        pitch = startPitch;
    }

    void Update()
    {
        // 마우스를 위로 올리면(+) 올려다봐야 하므로 빼준다
        pitch -= inputHandler.LookInput.y * pitchSensitivity * ControlSettings.Sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, player.Yaw, 0f);
    }
}
