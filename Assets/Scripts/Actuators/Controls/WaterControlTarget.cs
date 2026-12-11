using System.Runtime.CompilerServices;
using UnityEngine;


enum WaterDirection
{
    Left,
    Right
};

public class WaterControlTarget : MonoBehaviour
{
    [SerializeField] GameObject water;
    [SerializeField] WaterDirection direction;
    [SerializeField] float flowForce;

    private BuoyancyEffector2D buoyancyEffector;
    void Start()
    {
        buoyancyEffector = water.GetComponent<BuoyancyEffector2D>();
    }


    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("PlayerWeapon"))
        {
            if (direction == WaterDirection.Left)
            {
                buoyancyEffector.flowAngle = -180;
            }
            else
            {
                buoyancyEffector.flowAngle = 0;
            }
            buoyancyEffector.flowMagnitude = flowForce;
        }
    }
}
