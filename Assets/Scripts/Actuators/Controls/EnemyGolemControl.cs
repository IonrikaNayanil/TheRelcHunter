using System.Collections;
using Unity.AppUI.Core;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyGolemControl : MonoBehaviour
{
    private const int IDLE_STATE = 0;
    private const int WALK_STATE = 1;
    private const int RESET_STATE = 2;
    private const int REVERT_STATE = 3;

    [SerializeField] private float idleTimer;
    [SerializeField] private float speed;

    [SerializeField] private int currentState;

    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidbody;
    private Animator _animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        _animator.SetBool("isRunning", true);
        currentState = WALK_STATE;
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case IDLE_STATE:
                {
                }
                break;
            case WALK_STATE:
                {
                    _rigidbody.linearVelocity = Vector2.right * speed;
                }
                break;
            case RESET_STATE:
                break;
            case REVERT_STATE:
                {
                    _spriteRenderer.flipX = !_spriteRenderer.flipX;
                    speed *= -1;
                    _animator.SetBool("isRunning", true);
                    currentState = WALK_STATE;
                }
                break;

        }
    }

    private IEnumerator IdlePause()
    {
        yield return new WaitForSeconds(idleTimer);
        _animator.SetTrigger("Reset");
        currentState = RESET_STATE;
    }
    public void OnAnimationEnded()
    {
        if (currentState == RESET_STATE)
        {
            currentState = REVERT_STATE;
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (currentState == WALK_STATE)
        {
            if ((collision.gameObject.layer == LayerMask.NameToLayer("EnemyBorder"))
                && (collision.gameObject.name == "LeftBorder")
                && (_spriteRenderer.flipX))
            {
                _animator.SetBool("isRunning", false);
                currentState = IDLE_STATE;
                StartCoroutine(IdlePause());
            }
            else
            {
                if ((collision.gameObject.layer == LayerMask.NameToLayer("EnemyBorder"))
                    && (collision.gameObject.name == "RightBorder")
                    && (!_spriteRenderer.flipX))
                {
                    _animator.SetBool("isRunning", false);
                    currentState = IDLE_STATE;
                    StartCoroutine(IdlePause());
                }
            }
        }
    }
}
