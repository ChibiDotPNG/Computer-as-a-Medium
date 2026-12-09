using UnityEngine;
using UnityEngine.InputSystem;

public class stamina : MonoBehaviour
{
    [Header("Components & Sprites")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public Sprite kLeft;
    public Sprite kRight;
    public Sprite kBack;
    public Sprite kFront;

    [Header("Movement & Sprint")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 9f;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float currentStamina = 100f;
    public float staminaDrainRate = 10f; // 10 stamina per second
    public float staminaRegenRate = 5f;

    private float inputX;
    private float inputY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentStamina = maxStamina;
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }
void Movement()
{
if (Keyboard.current.aKey.isPressed)
        {
            inputX = -1f;
            spriteRenderer.sprite = kLeft;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            inputX = 1f;
            spriteRenderer.sprite = kRight;
        }
        else
        {
            inputX = 0f;
        }

        // Y input
        if (Keyboard.current.wKey.isPressed)
        {
            inputY = 1f;
            spriteRenderer.sprite = kBack;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            inputY = -1f;
            spriteRenderer.sprite = kFront;
        }
        else
        {
            inputY = 0f;
        }

        bool wantsToSprint = Keyboard.current.leftShiftKey.isPressed;
        bool isMoving = inputX != 0f || inputY != 0f;
        bool isSprinting = wantsToSprint && isMoving && currentStamina > 0f;

        if (isSprinting)
        {
            currentStamina = Mathf.Max(0f, currentStamina - staminaDrainRate * Time.deltaTime);

            if (currentStamina <= 0f)
            {
                isSprinting = false;
            }
        }
        else if (!wantsToSprint)
        {
            currentStamina = Mathf.Min(maxStamina, currentStamina + staminaRegenRate * Time.deltaTime);
        }

        float activeSpeed = isSprinting ? sprintSpeed : moveSpeed;
        rb.linearVelocity = new Vector2(inputX * activeSpeed, inputY * activeSpeed);
    }
}

