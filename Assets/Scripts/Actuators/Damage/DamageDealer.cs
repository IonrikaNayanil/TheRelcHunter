using System.Collections;
using UnityEngine;

public abstract class DamageDealer : MonoBehaviour
{
    [SerializeField] protected float damage;
    protected bool isDamageDelayed;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Damageable"))
        {
            GameEntity gameEntity = collision.gameObject.GetComponent<GameEntity>();
            if (gameEntity != null)
            {
                DealDamage(gameEntity);
            }
            
        }
        DestroySelfIfNeeded(collision);
    }

    protected abstract void DealDamage(GameEntity gameEntity);

    protected abstract void DestroySelfIfNeeded(Collider2D collision);
}
