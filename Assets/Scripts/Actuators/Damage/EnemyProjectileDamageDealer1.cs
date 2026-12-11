using UnityEngine;

public class EnemyProjectileDamageDealer : DamageDealer
{
    protected override void DealDamage(GameEntity gameEntity)
    {
        if (gameEntity is NewPlayerEntity player)// .gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            gameEntity.DealDamage(damage);
        }
    }

    protected override void DestroySelfIfNeeded(Collider2D collision)
    {
        if (!(collision.CompareTag("ProjectileTransparent")))
        {
            Destroy(transform.gameObject);
        }
    }
}
