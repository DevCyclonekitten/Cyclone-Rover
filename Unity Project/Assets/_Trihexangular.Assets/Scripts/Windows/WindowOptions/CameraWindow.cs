using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CameraWindow : BasicWindow{
    public RoverCamera roverCamera;
    public AdvancedRenderTexture cameraRT;
    public RawImage renderTextureImage;

    [Header("Camera Selecting: ")]
    public Texture2D noCameraSelectedTexture;
    public Texture2D noRenderTextureTexture;
    public TMP_Dropdown cameraDropdown;

    [Header("Camera Properties: ")]
    public TextMeshProUGUI cameraTitle;
    public TextMeshProUGUI cameraResolution;
    public TextMeshProUGUI cameraCommsInterface;

    public override void OnWindowAwake(){
        CameraSelectionSetup();
    }
    public override void OnWindowUpdate(){
        
    }
    public void LoadRTFromCamera(){
        if(roverCamera!=null){
            cameraRT = App.Rover.GetRenderTexture(roverCamera);
            renderTextureImage.texture = noRenderTextureTexture;
            if(cameraRT!=null){
                renderTextureImage.texture = cameraRT.texture;
            }

            cameraTitle.SetText(roverCamera.cameraName);
            cameraResolution.SetText(roverCamera.dimensions.y +"p " + roverCamera.targetFPS+"fps");
            cameraCommsInterface.SetText("uart"+roverCamera.packetID);
            window.window.windowName = roverCamera.cameraName;
            window.UpdateWindow();
        
        }
    }
    public void CameraSelectionSetup(){
        renderTextureImage.texture = noCameraSelectedTexture;

        List<string> cameras = new List<string>();
        cameras.Add("None");
        foreach(RoverCamera c in App.Rover.rover.cameraSystem.cameras){
            cameras.Add(c.cameraName);
        }
        
        cameraDropdown.ClearOptions();
        cameraDropdown.AddOptions(cameras);
    }
    public void CameraSelectionChanged(int selection){
        if(selection==0){
            renderTextureImage.texture = noCameraSelectedTexture;

            cameraTitle.SetText("No Camera Selected");
            cameraResolution.SetText("");
            cameraCommsInterface.SetText("");
            return; //Turned off camera
        }

        selection-=1;
        Debug.Log("[WINDOW] User changed camera selection");
        roverCamera = App.Rover.rover.cameraSystem.cameras[selection];
        LoadRTFromCamera();

    }
}


