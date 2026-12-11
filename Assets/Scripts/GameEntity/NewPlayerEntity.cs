using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;


[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Shooter))]
[RequireComponent (typeof(NewPlayerMovement))]
public class NewPlayerEntity : GameEntity
{
    [SerializeField] private UIController controller;
    [SerializeField] private int extraJumpsMax;
    [SerializeField] private int extraJumpsCur;
    [SerializeField] private float timeOfLoosingGroundMax;

    private Animator animator;
    private Shooter shooter;
    private NewPlayerMovement playerMovement;
    //private bool haveGround;
    private bool groundLoosedTooLong;
    private Coroutine _loosingGroundTimeCoroutine;

    protected override void Awake()
    {
        base.Awake();
        controller = GameObject.Find("UI").GetComponent<UIController>();
        animator = GetComponent<Animator>();
        shooter = GetComponent<Shooter>();
        playerMovement = GetComponent<NewPlayerMovement>();
    }

    private void Start()
    {
        controller.ChangePlayerCurrentHealth(health.GetCurrentHealth());
        controller.ChangePlayerMaxHealth(health.GetMaxHealth());
    }

    private IEnumerator LoosingGroundTime()
    {
        yield return new WaitForSeconds(timeOfLoosingGroundMax);
        groundLoosedTooLong = true;
    }

    public void TryToJump(bool isGrounded)
    {
        if (isGrounded)
        {
            playerMovement.Jump();
        }
        else
        {
            if (extraJumpsCur < extraJumpsMax)
            {
                if (groundLoosedTooLong == false)
                {
                    extraJumpsCur++;
                    playerMovement.Jump();
                }
            }
        }
    }

    public void LooseGround()
    {
        //haveGround = false;
        groundLoosedTooLong = false;
        _loosingGroundTimeCoroutine = StartCoroutine(LoosingGroundTime());
    }

    public void FindGround()
    {
        if (_loosingGroundTimeCoroutine != null)
        {
            StopCoroutine(_loosingGroundTimeCoroutine);
        }
        //haveGround = true;
        extraJumpsCur = 0;
    }

    public bool CheckAlive()
    {
        return health.GetAliveStatus();
    }

    protected override void LastWordCall()
    {
        controller.ApplyPlayerCurrentHealth(health.GetCurrentHealth().ToString());
        shooter.SetActive(false);
        playerMovement.ForceStop();
        animator.SetBool("isDead",true);
        controller.ShowGameOver();
        StartCoroutine(DieDelay());

    }

    private IEnumerator DieDelay()
    {
        yield return new WaitForSeconds(2f);
        Destroy(transform.gameObject);
    }

    protected override void UpdateHealthUI()
    {
        animator.SetTrigger("Hit");
        controller.ApplyPlayerCurrentHealth(health.GetCurrentHealth().ToString());
    }

}
