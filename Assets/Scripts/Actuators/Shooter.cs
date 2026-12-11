using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Shooter : MonoBehaviour
{
    [SerializeField] public GameObject _bullet;
    [SerializeField] private float firespeed;
    [SerializeField] private Transform firepoint;
    [SerializeField] private bool isActive = true;
    [SerializeField] private float shootDelay;
    [SerializeField] private bool isShootDelayed;

    private Coroutine shootDelayCoroutine;
    private Animator _animator;

    public void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    public void Shoot(float direction)
    {
        if ((isActive)&&(isShootDelayed == false))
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
            shootDelayCoroutine = StartCoroutine(ShootDelayCoroutine());
            _animator.SetTrigger("Attack");
        }
    }
    private IEnumerator ShootDelayCoroutine()
    {
        isShootDelayed = true;
        yield return new WaitForSeconds(shootDelay); 
        isShootDelayed = false;  
    }


    public void SetActive(bool isActive)
    {
        this.isActive = isActive;   
    }

    public void SetShootDelaySec(float _shootDelay)
    {
        shootDelay = _shootDelay;   
    }


}
