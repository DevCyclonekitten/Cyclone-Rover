using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIAspectRatioFitter : MonoBehaviour
{
    public BasicWindow window;
    public WindowTilingObject tilingObject;

    public Vector2 aspectRatio;
    public RectTransform rect;
    void Start(){
        if(window==null){
            window = GetComponentInParent<BasicWindow>();
        }
        tilingObject=window.window.tilerObject;
    }
    void Update(){
        
        if(tilingObject!=null && tilingObject.rectTransform.sizeDelta.y < rect.sizeDelta.y){ //Flip to clamp X to Y rather than Y to X
            float rAR = rect.sizeDelta.y / rect.sizeDelta.x;
            float tAR = aspectRatio.y / aspectRatio.x;
            if(!Mathf.Approximately(rAR, tAR)){
                Vector2 size = rect.sizeDelta;
                size.x = size.y * (1/tAR);
                rect.sizeDelta = size;
            }
            Debug.Log("Size was too large in y axis");
        }
        else{
            float rAR = rect.sizeDelta.x / rect.sizeDelta.y;
            float tAR = aspectRatio.x / aspectRatio.y;
            if(!Mathf.Approximately(rAR, tAR)){
                Vector2 size = rect.sizeDelta;
                size.y = size.x * (1/tAR);
                rect.sizeDelta = size;
            }
        }

    }
}
