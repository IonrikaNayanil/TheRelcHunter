using UnityEngine;

public class Chest : Treasure
{
    public override void TakeTreasure(Collider2D collision)
    {
        levelManager.AddChestNum(1);
    }

}
