using UnityEngine;

public class RockDamageDealer : DamageDealer
{
    protected override void DealDamage(GameEntity gameEntity)
    {
        gameEntity.DealDamage(damage);
    }

    protected override void DestroySelfIfNeeded(Collider2D collision)
    {

    }

}
