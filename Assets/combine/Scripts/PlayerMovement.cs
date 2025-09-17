using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    // References
    private Rigidbody2D rb;
    private float horizontalInput;
    private bool facingRight = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Get horizontal input (A and D keys)
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // Flip character when changing direction
        FlipCharacter();
    }

    private void FixedUpdate()
    {
        // Move player horizontally
        Move();
    }

    private void Move()
    {
        // Set velocity based on input
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    private void FlipCharacter()
    {
        // Flip character when moving in opposite direction
        if ((horizontalInput > 0 && !facingRight) || (horizontalInput < 0 && facingRight))
        {
            facingRight = !facingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
} 