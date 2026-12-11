using UnityEngine;

public abstract class Treasure : MonoBehaviour
{
    [SerializeField] protected LevelManager levelManager;
    public void Start()
    {
        levelManager = GameObject.Find("LevelManager").GetComponent<LevelManager>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.isTrigger)
        {
            if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                transform.gameObject.SetActive(false);
                TakeTreasure(collision);
                Destroy(transform.gameObject);
            }
        }
    }

    public abstract void TakeTreasure (Collider2D collision);
}
