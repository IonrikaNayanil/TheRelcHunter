using UnityEngine;

public class Gem : Treasure
{
    public override void TakeTreasure(Collider2D collision)
    {
        levelManager.AddGemNum(1);
    }
}
