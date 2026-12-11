using System;
using UnityEditor.Animations;
using UnityEngine;


[RequireComponent (typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement vars")]
    [SerializeField] private float jumpForce;
    [SerializeField] private bool isGrounded;
    [SerializeField] private float speed;

    [Header("Other settings")]
    [SerializeField] private Transform groundColliderTransform;
    [SerializeField] private AnimationCurve curve;
    [SerializeField] private float groundTouchRadius;
    [SerializeField] private LayerMask groundMask;

    private Rigidbody2D _rigidbody;
    private Animator _animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Move(float direction, bool isJumpButtonPressed)
    {
        if (isJumpButtonPressed)
        {
            Jump();
            _animator.SetTrigger("Jump");
        }

        if (MathF.Abs(direction) >= 0.01)
        {
            HorizontalRotation(direction);
            HorizontalMovement(direction);
            _animator.SetBool("isRunning", true);
        }
        else
        {
            _animator.SetBool("isRunning", false);
        }
    }

    private void FixedUpdate()
    {
        Vector3 overlapCirclePosition = groundColliderTransform.position;
        isGrounded = Physics2D.OverlapCircle(overlapCirclePosition, groundTouchRadius, groundMask);
        _animator.SetBool("isGrounded", isGrounded);
    }

    private void Jump()
    {
        if (isGrounded)
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocityX, jumpForce);
        }
    }
    private void HorizontalMovement(float direction)
    {
        if (isGrounded)
        {
            _rigidbody.linearVelocity = new Vector2(curve.Evaluate(direction), _rigidbody.linearVelocityY);
        }
        else
        {
            _rigidbody.linearVelocity = new Vector2(curve.Evaluate(direction*0.01f), _rigidbody.linearVelocityY);
        }
    }

    private void HorizontalRotation(float direction)
    {
        if (direction < (-0.01))
        {
            if (transform.rotation.y != (-180))
            {
                transform.rotation = Quaternion.Euler(0, -180, 0);
            }
        }
        else
        {
            if (direction > (-0.01))
            {
                if (transform.rotation.y != (0))
                {
                    transform.rotation = Quaternion.Euler(0, 0, 0);
                }
            }
        }
    }
}
