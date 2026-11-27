using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoverManager : MonoBehaviour
{
    public RoverData rover;
    public List<AdvancedRenderTexture> renderTextures;
    
    [Header("References: ")]
    public Texture2D noCamSignalTex;


    void Start(){
        foreach(RoverCamera c in rover.cameraSystem.cameras){
            c.InitializeCamera();
        }
    }
    void OnDestroy()
    {
        foreach(AdvancedRenderTexture art in renderTextures){
            art.CloseRT();
        }

    }
    public AdvancedRenderTexture GetRenderTexture(RoverCamera camera){
        
        if(camera.renderTextureID<=0){
            camera.renderTextureID=renderTextures.Count+1;
            return GetRenderTexture(camera);
        }
        if(camera.renderTextureID>renderTextures.Count){
            var tex = new AdvancedRenderTexture();
            tex.CreateRT(camera,noCamSignalTex);
            renderTextures.Add(tex);
            Debug.Log("Created new render texture");
            return tex;
        }
        else{
            return renderTextures[camera.renderTextureID-1];
        }
        
    }
}
// Dataside
[System.Serializable]
public class RoverData {
    public RoverDataIMU imu;
    public RoverDataCameras cameraSystem;
}

[System.Serializable]
public class RoverDataIMU {
    public Vector3 bearings;
    public Vector3 position;
    public Vector3 velocity;
    public Vector3 acceleration;
}

[System.Serializable]
public class RoverDataCameras {
    public List<RoverCamera> cameras = new List<RoverCamera>();
}

[System.Serializable]
public class RoverCamera{
    public string cameraName;
    public Vector2 dimensions;
    public string packetID;
    public int renderTextureID=-1;
    public int targetFPS;

    public void InitializeCamera(){ //startup to delete hook between RT and Camera
        renderTextureID=-1;
    }

    
    
}
// UnityProjectside
[System.Serializable]
public class AdvancedRenderTexture{
    public RenderTexture texture;

    public void CreateRT(RoverCamera camera,Texture2D sourceImage){
        texture = new RenderTexture((int)camera.dimensions.x, (int)camera.dimensions.y, 24);
        texture.format = RenderTextureFormat.ARGB32;


        texture.antiAliasing = 1;
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.anisoLevel = 0;

        Graphics.Blit(sourceImage, texture);
        texture.Create();
    }
    public void CloseRT(){
        texture.Release();
    }
}