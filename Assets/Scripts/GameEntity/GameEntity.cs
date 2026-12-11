using UnityEngine;

[RequireComponent (typeof(Health))]
public abstract class GameEntity : MonoBehaviour
{
    [SerializeField] protected Health health;

    protected virtual void Awake()
    {
        health = GetComponent<Health>();
    }

    public void DealDamage(float damage)
    {
        health.DealDamage(damage);
        UpdateHealthUI();
        if (health.isAlive == false)
        {
            LastWordCall();
        }
    }

    public void Die()
    {
        health.LooseAll();
        LastWordCall();

    }
    protected abstract void LastWordCall();
    protected abstract void UpdateHealthUI();
}
