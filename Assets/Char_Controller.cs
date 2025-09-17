using UnityEngine;

public class CharacterController2D : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private float moveInput;

    public GameObject flashlight;
    private bool flashlightOn = false;
    public LayerMask revealLayer; // Set this in the Inspector

    private InteractableMenu currentInteractable;
    
    // Reference to the child sprite object
    public GameObject spriteObject; // Assign this in inspector
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 1;
        
        // Get the Animator component from the sprite child object
        if (spriteObject != null)
        {
            animator = spriteObject.GetComponent<Animator>();
            if (animator == null)
            {
                Debug.LogError("No Animator component found on sprite object!");
            }
            
            // Set the initial scale of the sprite object
            spriteObject.transform.localScale = new Vector3(2f, 2f, 1f); // Adjust these values as needed
            
            // If you need a specific scale, use something like:
            // spriteObject.transform.localScale = new Vector3(5f, 5f, 1f); // For 5x scale
        }
        else
        {
            Debug.LogError("Sprite object not assigned! Please assign it in the inspector.");
        }

        if (flashlight != null)
        {
            flashlight.SetActive(false);
        }
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        // Handle walking animation
        if (animator != null && spriteObject != null)
        {
            // Set walking animation based on movement
            bool isWalking = Mathf.Abs(moveInput) > 0.01f;
            animator.SetBool("Walk", isWalking);
            
            // Flip sprite object based on movement direction while maintaining scale
            if (moveInput != 0)
            {
                float currentScale = Mathf.Abs(spriteObject.transform.localScale.x);
                spriteObject.transform.localScale = new Vector3(currentScale * Mathf.Sign(moveInput), currentScale, 1f);
            }
        }

     

        if (Input.GetKeyDown(KeyCode.Z) && currentInteractable != null)
        {
            Debug.Log("Interacting with menu object");
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void LateUpdate()
    {
        if (flashlightOn && flashlight != null)
        {
            MoveFlashlightToMouse();
            UpdateRevealedObjects();
        }
    }

    void MoveFlashlightToMouse()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        flashlight.transform.position = mousePosition;
    }

    void UpdateRevealedObjects()
    {
        Collider2D[] allColliders = Physics2D.OverlapAreaAll(
            Camera.main.ViewportToWorldPoint(new Vector2(0, 0)),
            Camera.main.ViewportToWorldPoint(new Vector2(1, 1)),
            revealLayer
        );

        foreach (Collider2D collider in allColliders)
        {
            SetObjectVisibility(collider.gameObject, false);
        }

        if (flashlightOn && flashlight != null)
        {
            Collider2D flashlightCollider = flashlight.GetComponent<Collider2D>();
            if (flashlightCollider != null)
            {
                Collider2D[] overlappingColliders = Physics2D.OverlapCircleAll(
                    flashlight.transform.position,
                    flashlightCollider.bounds.extents.x,
                    revealLayer
                );

                foreach (Collider2D collider in overlappingColliders)
                {
                    SetObjectVisibility(collider.gameObject, true);
                }
            }
        }
    }

    private void SetObjectVisibility(GameObject obj, bool visible)
    {
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.enabled = visible;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        InteractableMenu interactable = other.GetComponent<InteractableMenu>();
        if (interactable != null)
        {
            currentInteractable = interactable;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        InteractableMenu interactable = other.GetComponent<InteractableMenu>();
        if (interactable != null && interactable == currentInteractable)
        {
            currentInteractable = null;
        }
    }
}
