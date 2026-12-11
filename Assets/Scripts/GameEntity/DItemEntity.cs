using UnityEngine;

public class DItemEntity : GameEntity
{
    protected override void LastWordCall()
    {
        Destroy(transform.gameObject);
    }

    protected override void UpdateHealthUI()
    {
        
    }

}
