using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent (typeof(Shooter))]
public class PlayerEntity : GameEntity
{
    [SerializeField] private UIController controller;

    private Animator animator;
    private Shooter shooter;

    private void Start()
    {
        controller = GameObject.Find("UI").GetComponent<UIController>();
        health = GetComponent<Health>();
        animator = GetComponent<Animator>();
        shooter = GetComponent<Shooter>();
        controller.ChangePlayerCurrentHealth(health.GetCurrentHealth());
        controller.ChangePlayerMaxHealth(health.GetMaxHealth());  
    }


    protected override void LastWordCall()
    {
        shooter.SetActive(false);
        animator.SetTrigger("Death");
        controller.ShowGameOver();
        StartCoroutine(DieDelay());
        
    }

    private IEnumerator DieDelay()
    {
        yield return new WaitForSeconds(1f);
        Destroy(transform.gameObject);

    }

    protected override void UpdateHealthUI()
    {
        animator.SetTrigger("TakeHit");
        controller.ApplyPlayerCurrentHealth(health.GetCurrentHealth().ToString());
    }
}
