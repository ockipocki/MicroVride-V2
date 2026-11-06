using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class RobotKeyboardTest : MonoBehaviour
{
    private RobotController robot;

    private void Awake()
    {
        robot = GetComponent<RobotController>();
    }

    private void Update()
    {
        float throttle = Input.GetAxisRaw("Vertical");
        float steering = Input.GetAxisRaw("Horizontal");

        if (Mathf.Abs(throttle) > 0.01f ||
            Mathf.Abs(steering) > 0.01f)
        {
            robot.StartMoving();
            robot.SetDriveInput(throttle, steering);
        }
        else
        {
            robot.StopMoving();
        }
    }
}

