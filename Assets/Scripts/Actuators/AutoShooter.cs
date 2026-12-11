using System.Collections;
using UnityEngine;

public class AutoShooter : MonoBehaviour
{

    [SerializeField] public GameObject _bullet;
    [SerializeField] private float firespeed;
    [SerializeField] private Transform firepoint;
    [SerializeField] private bool isActive = true;
    [SerializeField] private float shootDelay;
    [SerializeField] private bool isShootDelayed;

    private Coroutine shootDelayCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isActive)
        {
            if (!isShootDelayed)
            {
                Shoot();
                isShootDelayed = true;
                StartCoroutine(ShootDelayTimer());
            }
        }
    }


    public void Shoot()
    {
        GameObject currentBullet = Instantiate(_bullet, firepoint.position, _bullet.transform.rotation);
        Rigidbody2D currentBulletRB = currentBullet.GetComponent<Rigidbody2D>();
        currentBulletRB.constraints = RigidbodyConstraints2D.FreezePositionY;

        if (transform.rotation.y == 0)
        {
            currentBulletRB.linearVelocity = new Vector2(firespeed * 1, currentBulletRB.linearVelocityY);
        }
        else
        {
            currentBulletRB.linearVelocity = new Vector2(firespeed * (-1), currentBulletRB.linearVelocityY);
        }
    }

    private IEnumerator ShootDelayTimer()
    {
        yield return new WaitForSeconds(shootDelay);
        isShootDelayed = false;
    }

}
