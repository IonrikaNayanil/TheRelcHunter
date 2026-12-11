using UnityEngine;

public class MagnetPlatformControl : MonoBehaviour
{

    [SerializeField] protected PointEffector2D pointEffector;

    [SerializeField] private bool playerIsNear;
    public void Start()
    {
        pointEffector = GetComponentInChildren<PointEffector2D>();//GameObject.FInd //GetComponent<PointEffector2D>();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!playerIsNear)
        {
            if (collision.isTrigger)
            {
                if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
                {
                    LevelManager.PlayerInteract += MagnetOnOff;
                    playerIsNear = true;
                }
            }
        }
    }


    public void OnTriggerExit2D(Collider2D collision)
    {
        if (playerIsNear)
        {
            if (collision.isTrigger)
            {
                if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
                {
                    LevelManager.PlayerInteract -= MagnetOnOff;
                    playerIsNear = false;
                }
            }
        }
    }
    private void MagnetOnOff()
    {
        pointEffector.enabled = !pointEffector.enabled;
    }
}
