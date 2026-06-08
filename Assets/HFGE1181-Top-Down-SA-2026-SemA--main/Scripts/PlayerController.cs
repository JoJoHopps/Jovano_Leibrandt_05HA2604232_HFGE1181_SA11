using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintMultiplier = 1.5f;

    [Header("Knockback Settings")]
    private float knockbackDistanceLimit = 0.5f;
    private float knockbackSpeed = 15f;

    [Header("Animator")]
    private Animator playerAnimator;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private PlayerHealth playerHealth;
    private PlayerWeaponManager playerWeaponManager;

    private Vector2 lastMoveDirection;
    private Vector2 moveInput;
    private Vector2 mousePosition;
    private bool isKnockedBack = false;
    private Vector2 knockbackDirection;
    private Vector2 knockbackStartPos;
    private bool isSprinting = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        playerHealth = GetComponent<PlayerHealth>();
        playerWeaponManager = GetComponent<PlayerWeaponManager>();
        playerAnimator = GetComponentInParent<Animator>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
       
#if !UNITY_ANDROID && !UNITY_IOS
        moveInput = context.ReadValue<Vector2>();
#endif
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        mousePosition = context.ReadValue<Vector2>();
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isSprinting = true;
            playerAnimator.SetBool("IsSprinting", true);
            WeaponData weaponData = playerWeaponManager.currentWeaponGameObject.GetComponent<WeaponData>();
            playerAnimator.SetTrigger(weaponData.sprintTrigger);
        }
        else if (context.canceled)
        {
            isSprinting = false;
            playerAnimator.SetBool("IsSprinting", false);
        }
    }
    public void MobileSprintPressed()
    {
        isSprinting = true;
        playerAnimator.SetBool("IsSprinting", true);

        if (playerWeaponManager.currentWeaponGameObject != null)
        {
            WeaponData weaponData = playerWeaponManager.currentWeaponGameObject.GetComponent<WeaponData>();
            if (weaponData != null)
            {
                playerAnimator.SetTrigger(weaponData.sprintTrigger);
            }
        }

        Debug.Log("Mobile sprint ON");
    }

    public void MobileSprintReleased()
    {
        isSprinting = false;
        playerAnimator.SetBool("IsSprinting", false);
        Debug.Log("Mobile sprint OFF");
    }

   private void FixedUpdate()
    {
        // READ MOBILE JOYSTICK FIRST!
#if UNITY_ANDROID || UNITY_IOS
    if (MobileInputManager.Instance != null)
    {
        Vector2 mobileInput = MobileInputManager.Instance.GetMovementInput();
        // ALWAYS update moveInput, even if it's zero!
        moveInput = mobileInput;
    }
#endif

        // FOR TESTING IN EDITOR - Use mobile input
        if (MobileInputManager.Instance != null)
        {
            Vector2 mobileInput = MobileInputManager.Instance.GetMovementInput();
            // ALWAYS update moveInput, even if it's zero!
            moveInput = mobileInput;
        }

        // FOR TESTING IN EDITOR - ALWAYS USE MOBILE INPUT
        // Remove this after testing on real phone!
        if (MobileInputManager.Instance != null)
        {
            Vector2 mobileInput = MobileInputManager.Instance.GetMovementInput();
            if (mobileInput.magnitude > 0.01f)
            {
                moveInput = mobileInput;
                Debug.Log("🎮 EDITOR: Using mobile input: " + moveInput);
            }
        }

        RotateTowardsMouse();

        if (isKnockedBack)
        {
            float distTravelled = Vector2.Distance(rb.position, knockbackStartPos);
            if (distTravelled >= knockbackDistanceLimit)
            {
                isKnockedBack = false;
                rb.linearVelocity = Vector2.zero;
            }
            else
            {
                rb.linearVelocity = knockbackDirection * knockbackSpeed;
                return;
            }
        }

        MoveRelativeToScreen();
    }
    private void RotateTowardsMouse()
    {
        if (playerHealth.isPlayerDead)
        {
            return;
        }

        // Check if we're using mobile controls
        bool usingMobileControls = false;
        Vector2 mobileMove = Vector2.zero;

        if (MobileInputManager.Instance != null)
        {
            mobileMove = MobileInputManager.Instance.GetMovementInput();
            if (mobileMove.magnitude > 0.1f)
            {
                usingMobileControls = true;
                // Remember this direction!
                lastMoveDirection = mobileMove;
            }
        }

        if (usingMobileControls)
        {
            // MOBILE: Rotate towards movement direction
            float angle = Mathf.Atan2(mobileMove.y, mobileMove.x) * Mathf.Rad2Deg - 90f;
            rb.rotation = angle;
        }
        else if (lastMoveDirection.magnitude > 0.1f)
        {
            // MOBILE (not moving): Keep facing last direction
            float angle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg - 90f;
            rb.rotation = angle;
        }
        else
        {
            // PC: Rotate towards mouse
            Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mousePosition);
            Vector2 direction = mouseWorldPos - rb.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            rb.rotation = angle;
        }
    }

    private void MoveRelativeToScreen()
    {
        float speed = isSprinting ? moveSpeed * sprintMultiplier : moveSpeed;
        Vector2 moveDirection = moveInput;
        rb.linearVelocity = moveDirection.normalized * speed;
    }
    public void ApplyKnockback(Vector2 forceDirection)
    {
        isKnockedBack = true;
        knockbackStartPos = rb.position;
        knockbackDirection = forceDirection.normalized;
    }
}
