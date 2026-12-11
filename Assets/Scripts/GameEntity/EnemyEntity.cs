using UnityEngine;

public class EnemyEntity : GameEntity
{
    private Animator _animator;

    [SerializeField] protected LevelManager levelManager;
    public void Start()
    {
        levelManager = GameObject.Find("LevelManager").GetComponent<LevelManager>();
    }
    protected override void Awake()
    {
        base.Awake();
        _animator = GetComponent<Animator>();
    }
    protected override void LastWordCall()
    {
        if (_animator != null)
        {
            _animator.SetTrigger("Death");
        }
        else
        {
            Destroy(transform.gameObject);
        }
        levelManager.AddEnemiesNum(1);
    }

    protected override void UpdateHealthUI()
    {
        //May be enemy Damage Animation?
    }

    public void OnDeathAnimationEnd()
    {
        Destroy(transform.gameObject);
    }
}
