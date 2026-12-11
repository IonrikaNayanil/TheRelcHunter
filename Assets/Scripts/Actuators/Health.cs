using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth;
    [SerializeField] private float health;
    [SerializeField] public bool isAlive;

   
    void Awake()
    {
        health = maxHealth;
        isAlive = true;
    }
    public void DealDamage(float damage)
    {
        health = (damage >= health) ? 0 : (health - damage);
        CheckIsAlive();
    }

    public void LooseAll()        
    {
        health = 0;
        isAlive = false;
    }

    private void CheckIsAlive()
    {
        if (health == 0)
        {
            isAlive = false;
        }
        else
        {
            isAlive = true;
        }
    }

    public bool GetAliveStatus()
    {
        return isAlive; 
    }

    public float GetCurrentHealth()
    {
        return health;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }
}
