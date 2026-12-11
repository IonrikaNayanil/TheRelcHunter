using System.Collections;
using UnityEngine;

public class EnemyDamageDealer : DamageDealer
{
    [SerializeField] private float damageDelay;
    protected override void DealDamage(GameEntity gameEntity)
    {
        if (isDamageDelayed == false)
        {
            gameEntity.DealDamage(damage);
            StartCoroutine(DamageDelayRoutine());
        }
        
    }
    //Enter2D(Collider2D collision)
    /*private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Damageable"))
        {
            GameEntity gameEntity = collision.gameObject.GetComponent<GameEntity>();
            if (gameEntity != null)
            {
                DealDamage(gameEntity);
            }
        }
    }*/


    private IEnumerator DamageDelayRoutine()
    {
        isDamageDelayed = true;
        yield return new WaitForSeconds(damageDelay);
        isDamageDelayed = false;
    }

    protected override void DestroySelfIfNeeded(Collider2D collision)
    {
    }

    public void SetDamageDelay(float _damageDelay)
    {
        damageDelay = _damageDelay;
    }
}
