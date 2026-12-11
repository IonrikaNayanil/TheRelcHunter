using UnityEngine;


public class SliderScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    SliderJoint2D sliderJoint;
    void Start()
    {
        sliderJoint = GetComponent<SliderJoint2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (((sliderJoint.jointTranslation >= sliderJoint.limits.max)&&(sliderJoint.motor.motorSpeed > 0)) ||
                ((sliderJoint.jointTranslation <= sliderJoint.limits.min)&&(sliderJoint.motor.motorSpeed < 0)))
        {
            JointMotor2D motor = sliderJoint.motor;

            // 4. Update the target speed (Positive moves right/up, Negative moves left/down)
            motor.motorSpeed = -sliderJoint.motor.motorSpeed;

            // 5. Reassign the modified struct back to the joint
            sliderJoint.motor = motor;
        }
    }

    public void MoveStart()
    {
        sliderJoint.useMotor = true;
    }

    public void MoveStop()
    {
        sliderJoint.useMotor = false;
    }

}
