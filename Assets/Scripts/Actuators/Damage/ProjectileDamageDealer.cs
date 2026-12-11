using UnityEngine;

public class ProjectileDamageDealer : DamageDealer
{
    protected override void DealDamage(GameEntity gameEntity)
    {
        gameEntity.DealDamage(damage);
    }

    protected override void DestroySelfIfNeeded(Collider2D collision)
    {
        if (!(collision.CompareTag("ProjectileTransparent")))
        {
            Destroy(transform.gameObject);
        }
    }
}
