using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class MotorWindow : BasicWindow{
    public TextMeshProUGUI[] speeds;


    public override void OnWindowUpdate(){
        string speed = roverManager.rover.imu.velocity.magnitude.ToString();
        string acceleration = roverManager.rover.imu.velocity.magnitude.ToString();

        speeds[0].SetText("Speed: "+speed +" m/s");
        speeds[1].SetText("Acceleration: "+acceleration +" m/s^2");
        speeds[2].SetText(roverManager.rover.imu.bearings.ToString() +" rad");
    }
}


