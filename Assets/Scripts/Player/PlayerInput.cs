using UnityEngine;

[RequireComponent (typeof(PlayerMovement))]
[RequireComponent (typeof(Shooter))]
[RequireComponent (typeof (Animator))]
public class PlayerInput : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private PlayerMovement playerMovement;
    private Shooter shooter;
    private Animator animator;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        shooter = GetComponent<Shooter>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        float horizontalDirection = Input.GetAxis(GlobalStringVars.HORIZONTAL_AXIS);
        bool isJumpButtonPressed = Input.GetButtonDown(GlobalStringVars.JUMP);
        bool isFire1ButtonPressed = Input.GetButtonDown(GlobalStringVars.FIRE_1);
        bool isFire2ButtonPressed = Input.GetButtonDown(GlobalStringVars.INTERACT);

        playerMovement.Move(horizontalDirection, isJumpButtonPressed);
        if (isFire1ButtonPressed)
        {
            shooter.Shoot(horizontalDirection);
            animator.SetTrigger("Attack");
        }
    }
}
