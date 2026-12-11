using UnityEngine;

public class ElevatorPlatformControl : MonoBehaviour
{

    [SerializeField] private SliderJoint2D sliderJoint;

    [SerializeField] private bool playerIsNear;

    [SerializeField] private float springForceTime;

    private float speedSaved = 0f;
    public void Start()
    {
        sliderJoint = GetComponentInChildren<SliderJoint2D>();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!playerIsNear)
        {
            if (collision.isTrigger)
            {
                if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
                {
                    LevelManager.PlayerInteract += ElevatorOnOff;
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
                    LevelManager.PlayerInteract -= ElevatorOnOff;
                    playerIsNear = false;
                }
            }
        }
    }

    private void ElevatorOnOff()
    {
        if (sliderJoint.motor.motorSpeed == 0f)
        {
            JointMotor2D motor = sliderJoint.motor;

            // 4. Update the target speed (Positive moves right/up, Negative moves left/down)
            motor.motorSpeed = speedSaved;

            // 5. Reassign the modified struct back to the joint
            sliderJoint.motor = motor;
        }
        else
        {
            speedSaved = sliderJoint.motor.motorSpeed;

            JointMotor2D motor = sliderJoint.motor;

            // 4. Update the target speed (Positive moves right/up, Negative moves left/down)
            motor.motorSpeed = 0;

            // 5. Reassign the modified struct back to the joint
            sliderJoint.motor = motor;

        }
    }
}
