using System.Collections;
using UnityEngine;

public class SpringActuatorControl : MonoBehaviour
{

    [SerializeField] protected PointEffector2D pointEffector;

    [SerializeField] private bool playerIsNear;

    [SerializeField] private float springForceTime;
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
                    LevelManager.PlayerInteract += UseSpring;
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
                    LevelManager.PlayerInteract -= UseSpring;
                    playerIsNear = false;
                }
            }
        }
    }
    private void UseSpring()
    {
        pointEffector.enabled = true;//!pointEffector.enabled;
        StartCoroutine(EffectorDelayOff());
    }

    private IEnumerator EffectorDelayOff()
    {
        yield return new WaitForSeconds(springForceTime);
        pointEffector.enabled = false;
    }
}
