using System;
using UnityEngine;

[RequireComponent (typeof(NewPlayerMovement))]
[RequireComponent (typeof(Shooter))]
[RequireComponent (typeof (Animator))]
public class NewPlayerInput : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private NewPlayerMovement playerMovement;
    private Shooter shooter;
    private Animator animator;
    public static event Action OnPlayerInteract;

    private void Awake()
    {
        levelManager = GameObject.Find("LevelManager").GetComponent<LevelManager>();

        playerMovement = GetComponent<NewPlayerMovement>();
        shooter = GetComponent<Shooter>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        float horizontalDirection = Input.GetAxis(GlobalStringVars.HORIZONTAL_AXIS);
        bool isJumpButtonPressed = Input.GetButtonDown(GlobalStringVars.JUMP);
        bool isFire1ButtonPressed = Input.GetButtonDown(GlobalStringVars.FIRE_1);
        bool isInteractButtonPressed = Input.GetButtonDown(GlobalStringVars.INTERACT);
        if (isInteractButtonPressed)
        {
            OnPlayerInteract?.Invoke();
        }


        playerMovement.Move(horizontalDirection, isJumpButtonPressed);
        if (isFire1ButtonPressed)
        {
            shooter.Shoot(horizontalDirection);
        }
    }
}
