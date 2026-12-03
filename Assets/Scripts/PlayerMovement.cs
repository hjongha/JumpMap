using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerMovement : MonoBehaviour
{
    private float inputX, inputZ;
    private bool jumpPressed;
    private new Rigidbody rigidbody;
    private Animator animator;

    [SerializeField] private float movementSpeed;
    [SerializeField] private float jumpPower;
    [SerializeField] private AudioSource stepSfx;

    PlayerAnimatorController playerAnimatorController;
    private Camera main3dCamera;
    private PlayerHealth playerHealth;

    private static bool isGameEnd;

    private int groundMask;
    private int propellerMask;

    // Start is called before the first frame update
    void Start()
    {
        groundMask = 1 << LayerMask.NameToLayer("Ground") | 1 << LayerMask.NameToLayer("StickablePlatform");
        propellerMask = 1 << LayerMask.NameToLayer("Propeller");

        rigidbody = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        playerAnimatorController = GetComponent<PlayerAnimatorController>();
        main3dCamera = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
        playerHealth = GetComponent<PlayerHealth>();

        GameManager.Instance.IsGameEnd = false;
    }

    private void Update()
    {
        if (GameManager.Instance.IsGameEnd) return;

        GetInput();
        CheckIfFallen();
        StickToPlatform();
        OnPropeller();
        if (jumpPressed) Jump();
    }

    private void CheckIfFallen()
    {
        bool isFallen = Physics.Raycast(transform.position - Vector3.down * 0.5f, Vector3.down, 0.75f, 1 << LayerMask.NameToLayer("Fall"));
        if (!isFallen) return;

        // 떨어졌다면 다시 GameManager의 currentSavePoint로 다시 보냄
        transform.position = GameManager.Instance.currentSavePoint;
        // 가끔 너무 빠르게 떨어지다가 이상하게 되는 이슈가 있을 수 있어 속도를 초기화함
        rigidbody.linearVelocity = Vector3.zero;
        playerHealth.DecreaseHP();
    }

    private void GetInput()
    {
        inputX = Input.GetAxis("Horizontal");
        inputZ = Input.GetAxis("Vertical");
        // 화면을 클릭해도 점프가 되고 스페이스바를 눌러도 됨
        jumpPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
    }

    private void StickToPlatform()
    {
        bool isGrounded = Physics.Raycast(transform.position - Vector3.down * 0.5f, Vector3.down, out var hit, 0.75f, 1 << LayerMask.NameToLayer("StickablePlatform"));
        if (hit.collider != null)
        {
            transform.SetParent(hit.transform);
        }
        else
        {
            transform.SetParent(null);
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        //var forward = transform.forward;
        //var right = transform.right;
        //
        //forward.y = 0f;
        //right.y = 0f;
        //
        //Vector3 moveDirection = (forward * inputZ + right * inputX) * movementSpeed;
        //moveDirection.y = rigidbody.linearVelocity.y;
        //rigidbody.linearVelocity = moveDirection;
        //applyMovementAnimationStatus();

        // 캐릭터를 회전시킵니다.
        //transform.Rotate(Vector3.up * Input.GetAxis("Mouse X") * 90f * Time.deltaTime);


        // 카메라 기준 이동 방향 만들기
        Vector3 camForward = main3dCamera.transform.forward;
        Vector3 camRight = main3dCamera.transform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        // 입력 방향 벡터 (카메라 기준)
        Vector3 moveDir = (camForward * inputZ + camRight * inputX);

        // 움직임 적용
        Vector3 velocity = moveDir.normalized * movementSpeed;
        velocity.y = rigidbody.linearVelocity.y;

        rigidbody.linearVelocity = velocity;

        ApplyMovementAnimationStatus();

        // ★★★ 이동 방향으로 캐릭터 바라보게 만들기 ★★★
        if (moveDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation =
                Quaternion.Slerp(transform.rotation, targetRot, 15f * Time.deltaTime);
        }
    }

    private void ApplyMovementAnimationStatus()
    {
        if (inputX != 0 || inputZ != 0)
        {
            playerAnimatorController.SetRunning(true);
        }
        else
        {
            playerAnimatorController.SetRunning(false);
        }
    }

    private void Jump()
    {
        bool isGrounded = Physics.Raycast(transform.position - Vector3.down * 0.5f, Vector3.down, 0.75f, groundMask);
        if (!isGrounded) return;
        rigidbody.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
        playerAnimatorController.TriggerJump();
    }

    void Animator_MovementSound()
    {
        bool isGrounded = Physics.Raycast(transform.position - Vector3.down * 0.5f, Vector3.down, 0.75f, groundMask);
        if (!isGrounded) return;
        if (!playerAnimatorController.IsRunning()) return;
        stepSfx.Play();
    }

    private void OnPropeller()
    {
        bool isOnPropeller = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 2f, propellerMask);
        if (!isOnPropeller) return;

        rigidbody.AddForce(Vector3.up * 10f, ForceMode.Acceleration);
    }
}