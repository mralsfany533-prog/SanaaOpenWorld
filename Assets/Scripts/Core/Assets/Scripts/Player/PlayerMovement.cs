using UnityEngine;
using SanaaOpenWorld.Core;

namespace SanaaOpenWorld.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("سرعات الحركة والقفز")]
        [SerializeField] private float walkSpeed = 4.5f;
        [SerializeField] private float sprintSpeed = 8.0f;
        [SerializeField] private float jumpHeight = 1.3f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float rotationSmoothTime = 0.1f;

        [Header("الربط مع الكاميرا وإحصائيات اللاعب")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private PlayerStats playerStats;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private float turnSmoothVelocity;
        private Vector2 mobileMoveInput;
        private bool mobileSprintHeld;
        private bool mobileJumpRequested;

        public bool IsMoving { get; private set; }
        public bool IsSprinting { get; private set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();

            if (playerStats == null)
            {
                playerStats = GetComponent<PlayerStats>();
            }

            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void Update()
        {
            HandleMovementAndGravity();
        }

        private void HandleMovementAndGravity()
        {
            bool grounded = controller.isGrounded;
            if (grounded && verticalVelocity.y < 0f)
            {
                verticalVelocity.y = -2f;
            }

            float horizontal = Mathf.Abs(mobileMoveInput.x) > 0.01f ? mobileMoveInput.x : Input.GetAxisRaw("Horizontal");
            float vertical = Mathf.Abs(mobileMoveInput.y) > 0.01f ? mobileMoveInput.y : Input.GetAxisRaw("Vertical");

            Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;
            IsMoving = inputDir.magnitude >= 0.1f;

            bool wantsSprint = mobileSprintHeld || Input.GetKey(KeyCode.LeftShift);
            bool canSprint = IsMoving && wantsSprint && (playerStats == null || playerStats.CurrentStamina > 1f);
            IsSprinting = canSprint;

            if (playerStats != null)
            {
                playerStats.UpdateSprintStamina(IsSprinting, Time.deltaTime);
            }

            Vector3 moveDirection = Vector3.zero;

            if (IsMoving)
            {
                float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg;
                if (cameraTransform != null)
                {
                    targetAngle += cameraTransform.eulerAngles.y;
                }

                float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, angle, 0f);

                moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            }

            bool jumpPressed = mobileJumpRequested || Input.GetButtonDown("Jump");
            mobileJumpRequested = false;

            if (jumpPressed && grounded)
            {
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            verticalVelocity.y += gravity * Time.deltaTime;

            float currentSpeed = IsSprinting ? sprintSpeed : walkSpeed;
            Vector3 finalVelocity = (moveDirection * currentSpeed) + verticalVelocity;

            controller.Move(finalVelocity * Time.deltaTime);
        }

        // دوال جاهزة للربط مع أزرار اللمس في الجوال
        public void SetMobileMoveInput(Vector2 moveAxis)
        {
            mobileMoveInput = Vector2.ClampMagnitude(moveAxis, 1f);
        }

        public void SetMobileSprint(bool isHeld)
        {
            mobileSprintHeld = isHeld;
        }

        public void TriggerMobileJump()
        {
            mobileJumpRequested = true;
        }
    }
}
