using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class BasicWindow : MonoBehaviour
{   
    [Header("Basic Details: ")]
    public string windowName;
    public int windowID;

    public WindowObject window;
    public RoverManager roverManager;

    void Start(){
        Destroy(GetComponent<Image>());
        roverManager = App.Rover;
        
        if(window.window.windowName=="New Window") window.window.windowName = windowName;

        OnWindowAwake();
        window.UpdateWindow();
    }
    void Update(){
        OnWindowUpdate();
    }
    public virtual void OnWindowAwake(){

    }

    public virtual void OnWindowOpen(){

    }
    public virtual void OnWindowUpdate(){

    }
    public virtual void OnWindowClose(){

    }

    [Header("Custom Window Data")]
    public TextMeshProUGUI largeTitle;
}
