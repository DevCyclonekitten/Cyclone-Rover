using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class MovementWindow : BasicWindow{

    [Header("Bearings: ")]
    


    [Header("IMU Settings: ")]
    public RectTransform pitchAngleRotationPin;
    public RectTransform yawAngleRotationPin;
    public TextMeshProUGUI roverYawText;
    public TextMeshProUGUI roverPitchText;

    [Header("Movement Settings: ")]
    public List<MovementCommand> movements = new List<MovementCommand>();
    public TextMeshProUGUI cmdMoveText;
    public TextMeshProUGUI cmdRotateText;
    public TMP_Dropdown movementDropdown;
    public TMP_Dropdown rotateDropdown;
    public float[] movementDropdownValues;
    public float[] rotateDropdownValues;
    
    public override void OnWindowAwake(){
        List<string> mV = new List<string>();
        foreach(float v in movementDropdownValues){
            mV.Add(v+"m");
        }
        List<string> rV = new List<string>();
        foreach(float v in rotateDropdownValues){
            rV.Add(v+"deg");
        }

        movementDropdown.ClearOptions();
        movementDropdown.AddOptions(mV);

        rotateDropdown.ClearOptions();
        rotateDropdown.AddOptions(rV);
    }
    public override void OnWindowUpdate(){
        var imu = App.Rover.rover.imu;
        Vector3 bearings = imu.bearings * (180f/3.14159f); 

        float yaw = Mathf.Round(bearings.y*100f)/100f;
        float pitch = Mathf.Round(bearings.x*100f)/100f;

        roverYawText.SetText("Yaw: "+ yaw +" rad");
        roverPitchText.SetText("Pitch: "+ pitch+" rad");

        pitchAngleRotationPin.eulerAngles = new Vector3(0f,0f,pitch);
        yawAngleRotationPin.eulerAngles = new Vector3(0f,0f,yaw);

        App.Rover.rover.imu.bearings.x += Time.deltaTime;
        App.Rover.rover.imu.bearings.y += Time.deltaTime;
    }

    public void MoveInDirection(int dir){
        MovementCommand cmd = new MovementCommand();
        cmd.direction = (CardinalDirection)dir;
        cmd.distance = 0.1f;
        movements.Add(cmd);

        
    }
    public void ClearMoveOrder(){
        movements.Clear();
    }
    public void ExecuteMoveOrder(){
        Debug.Log("[WINDOW] Move rover");
        ClearMoveOrder();
    }
}

[System.Serializable]
public class MovementCommand {
    public float distance;
    public CardinalDirection direction;
}
public enum CardinalDirection {
    North,
    East,
    South,
    West
}


