using System;
using UnityEditor.Animations;
using UnityEngine;


[RequireComponent (typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent (typeof(NewPlayerEntity))]
public class NewPlayerMovement : MonoBehaviour
{
    [Header("Movement vars")]
    [SerializeField] private float jumpForce;
    [SerializeField] private bool isGrounded;
    [SerializeField] private bool isFallingDown;
    [SerializeField] private float speed;

    [Header("Other settings")]
    [SerializeField] private Transform groundColliderTransform;
    [SerializeField] private AnimationCurve curve;
    [SerializeField] private float groundTouchRadius;
    [SerializeField] private LayerMask groundMask;

    private NewPlayerEntity _playerEntity;
    private Rigidbody2D _rigidbody;
    private Animator _animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _playerEntity = GetComponent<NewPlayerEntity>();
    }


    public void Move(float direction, bool isJumpButtonPressed)
    {
        if (_playerEntity.CheckAlive())
        {
            if (isJumpButtonPressed)
            {
                TryToJump();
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
    }
    public void ForceStop()
    {
        _rigidbody.linearVelocity = new Vector2(0f, 0f);
    }

    private void FixedUpdate()
    {
        Vector3 overlapCirclePosition = groundColliderTransform.position;
        bool _isGrounded = Physics2D.OverlapCircle(overlapCirclePosition, groundTouchRadius, groundMask);
        if (_isGrounded != isGrounded)
        {
            if (_isGrounded)
            {
                _playerEntity.FindGround();
            }
            else
            {
                _playerEntity.LooseGround();
            }
            isGrounded = _isGrounded;
        }
        _animator.SetBool("isGrounded", isGrounded);
        if (isGrounded == false)
        {
            if (_rigidbody.linearVelocityY < 0)
            {
                _animator.SetBool("isFallingDown", true);
            }
            else
            {
                if (_rigidbody.linearVelocityY >= 0)
                {
                    _animator.SetBool("isFallingDown", false);
                }
            }
        }
        else
        {
            _animator.SetBool("isFallingDown", false);
        }
    }

    private void TryToJump()
    {
        _playerEntity.TryToJump(isGrounded);
    }

    public void Jump()
    {
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocityX, jumpForce);
        _animator.SetTrigger("Jump");
    }
    private void HorizontalMovement(float direction)
    {
        if (isGrounded)
        {
            _rigidbody.linearVelocity = new Vector2(curve.Evaluate(direction), _rigidbody.linearVelocityY);
        }
        else
        {
            _rigidbody.linearVelocity = new Vector2(curve.Evaluate(direction * 0.5f), _rigidbody.linearVelocityY);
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

    public void SetJumpForce(float _jumpForce)
    {
        jumpForce = _jumpForce;
    }
}
