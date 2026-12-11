using System.Collections;
using UnityEngine;

public class DeathDamageDealer : DamageDealer
{
    protected override void DealDamage(GameEntity gameEntity)
    {
        gameEntity.Die();
    }
    protected override void DestroySelfIfNeeded(Collider2D collision)
    {
    }


}
