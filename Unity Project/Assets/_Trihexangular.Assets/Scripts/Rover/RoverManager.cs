using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoverManager : MonoBehaviour
{
    public RoverData rover;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

[System.Serializable]
public class RoverData {
    public RoverDataIMU imu;
}

[System.Serializable]
public class RoverDataIMU {
    public Vector3 bearings;
    public Vector3 position;
    public Vector3 velocity;
    public Vector3 acceleration;
}

