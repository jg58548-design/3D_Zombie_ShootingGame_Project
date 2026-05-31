using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 8f;      // 걷는 속도
    public float runSpeed = 15f;      // 뛰는 속도
    public float rotationSpeed = 15f; // 회전 속도

    [Header("점프 & 중력")]
    public float jumpHeight = 2.0f;   // 점프 높이
    public float gravity = -20f;      // 중력

    [Header("오디오 설정")]
    public AudioClip footstepClip;    // 발소리 파일 
    public float footstepRate = 0.4f; // 발소리 간격

    [Range(0f, 1f)]
    public float footstepVolume = 0.3f;

    private float nextStepTime = 0f;
    private AudioSource audioSource;

    [Header("참조")]
    public Transform cameraTransform;

    private Animator anim;
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        anim = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // 카메라 자동 연결
        if (cameraTransform == null)
        {
            if (Camera.main != null)
                cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        // 1. 땅 체크
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }

        // 2. 키보드 입력
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // 3. 카메라 기준 방향 계산
        Vector3 camForward = Vector3.forward;
        Vector3 camRight = Vector3.right;

        if (cameraTransform != null)
        {
            camForward = cameraTransform.forward;
            camRight = cameraTransform.right;
            camForward.y = 0;
            camRight.y = 0;
            camForward.Normalize();
            camRight.Normalize();
        }

        Vector3 moveDir = (camForward * v + camRight * h).normalized;

        float currentSpeed = moveSpeed;
        float animValue = 0f;

        // 4. 움직임 처리
        if (moveDir.magnitude >= 0.1f)
        {
            // 달리기 체크 (Shift 키)
            if (Input.GetKey(KeyCode.LeftShift))
            {
                currentSpeed = runSpeed;
                animValue = 1.0f;
            }
            else
            {
                animValue = 0.5f;
            }

            // 캐릭터 회전
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // 실제 이동
            controller.Move(moveDir * currentSpeed * Time.deltaTime);

            if (isGrounded && Time.time >= nextStepTime)
            {
                float rate = Input.GetKey(KeyCode.LeftShift) ? footstepRate * 0.6f : footstepRate;
                nextStepTime = Time.time + rate;

                if (footstepClip != null)
                {
                    audioSource.PlayOneShot(footstepClip, footstepVolume);
                }
            }
        }

        // 5. 점프
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (anim != null) anim.SetTrigger("Jump");
        }

        // 6. 중력 적용
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // 7. 애니메이션
        if (anim != null)
            anim.SetFloat("Speed", moveDir.magnitude * animValue, 0.1f, Time.deltaTime);
    }
}