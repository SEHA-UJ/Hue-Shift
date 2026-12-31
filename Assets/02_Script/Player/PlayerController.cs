using System;
using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(CharacterController))] 
public class PlayerController : MonoBehaviour
{
    [Header("이동 및 시점")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float lookSeneitivity = 0.2f; // 감도

    [Header("점프")]
    [SerializeField] private float jumpPower = 5f;
    [SerializeField] private float checkRadius = 0.2f;
    [SerializeField] private Transform checkGround;
    [SerializeField] private LayerMask groundLayer;

    [Header("중력·경사")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundStickVelocity = -2f; // 서 있을 때 살짝 아래로 눌러둠
    [SerializeField] private float steepSlideSpeed = 6f; // 가파른 면에 올라섯을 때 미끄러지는 속도

    private PlayerInputHandler inputHandler;
    private CharacterController controller;

    private float vVelocity; // 위아래 속도
    private Vector3 groundNormal = Vector3.up; // 마지막으로 밟은 면의 방향

    private float yaw;
    public float Yaw { get { return yaw; } }

    private bool isGrounded;
    public bool IsGrounded { get { return isGrounded; } }

    public event Action OnJumped;

    void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        controller = GetComponent<CharacterController>(); 
        yaw = transform.eulerAngles.y;
    }

    void Update()
    {
        yaw += inputHandler.LookInput.x * lookSeneitivity * ControlSettings.Sensitivity;

        Rotate();
        CheckGround();
        Jump();
        ApplyGravity(); 
        Move();
    }

    private void Rotate() => transform.rotation = Quaternion.Euler(0f, yaw, 0f);

    // 바닥 판정
    private void CheckGround()
    {
        isGrounded = controller.isGrounded;

        if (!isGrounded)
            groundNormal = Vector3.up;
    }

    // 점프 가능 판정
    private bool CanJump()
    {
        if (!isGrounded) return false;

        return Physics.CheckSphere(checkGround.position, checkRadius, groundLayer);
    }

    // 실제 점프를 담당
    private void Jump()
    {
        // 이중에서 누른 점프가 쌓이지 않도록 방지
        if (!inputHandler.ConsumeJump()) return;

        if (!CanJump()) return;

        vVelocity = jumpPower; // 위쪽 속도를 직접 넣음

        OnJumped?.Invoke();
    }

    // 중력
    private void ApplyGravity()
    {
        if (isGrounded && vVelocity < 0f)
        {
            vVelocity = groundStickVelocity;
            return;
        }

        vVelocity += gravity * Time.deltaTime;
    }

    private void Move()
    {
        Vector2 input = inputHandler.MoveInput;
        Vector3 hVelocity = Vector3.zero;

        if (input.sqrMagnitude >= 0.01f)
        {
            // 바라보는 방향 기준으로 이동 방향 전환
            Vector3 inputDir = new Vector3(input.x, 0f, input.y);
            Vector3 moveDir = Quaternion.Euler(0f, yaw, 0f) * inputDir;

            moveDir = Vector3.ClampMagnitude(moveDir, 1f);
            hVelocity = moveDir * moveSpeed;
        }

        // 수평 이동 + 가파른 면 미끄러짐 + 위아래 속도를 한 번에 이동
        Vector3 velocity = hVelocity + GetSteepSlideVelocity() + Vector3.up * vVelocity;
        controller.Move(velocity * Time.deltaTime);

        // 천장에 머리를 박으면 위로 가던 속도를 제거
        if ((controller.collisionFlags & CollisionFlags.Above) != 0 && vVelocity > 0f)
            vVelocity = 0f;
    }

    // 가파른 벽에선 미끄러지게
    private Vector3 GetSteepSlideVelocity()
    {
        if (!isGrounded) return Vector3.zero;

        float slopeAngle = Vector3.Angle(groundNormal, Vector3.up);

        if (slopeAngle <= controller.slopeLimit)
            return Vector3.zero;

        // 면을 따라 내려가는 방향
        Vector3 downSlope = Vector3. ProjectOnPlane(Vector3.down, groundNormal).normalized;
        return downSlope * steepSlideSpeed;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        float footHeight = controller.bounds.min.y + controller.radius;

        if (hit.point.y <= footHeight)
            groundNormal = hit.normal;
    }
}
