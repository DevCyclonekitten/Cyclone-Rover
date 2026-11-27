using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class WindowObject : MonoBehaviour
{
    
    [Header("Data: ")]
    public Window window;
    public WindowTiler tiler;

    [Header("Content: ")]
    public BasicWindow basicWindow;
    public RectTransform windowRect;
    public RectTransform contentRect;

    [Header("References: ")]
    public WindowButtonDragger button;
    public WindowTilingObject tilerObject;
    public WindowManager manager;
    void Start(){
        
        manager.ApplyWindowPrefab(this);
    }
    public void UpdateWindow(){
        if(windowRect==null)return;
        windowRect.anchorMin = new Vector2(0,1);
        windowRect.anchorMax = new Vector2(0,1);
        windowRect.pivot = new Vector2(0,1);
        windowRect.anchoredPosition = new Vector2(0f,0f);
        windowRect.sizeDelta = tiler.size-new Vector2(0,50f);

        if(basicWindow!=null){
            if(basicWindow.windowName!="" && window.windowName=="New Window"){
                window.windowName = basicWindow.windowName;
            }
        }

        button.buttonText.SetText(window.windowName);
        
    }

    public void OpenWindow(){
        tilerObject.OpenWindow(window);
    }
    public void Show(){
        contentRect.gameObject.SetActive(true);
        button.SetButtonVisualState(true);
        if(basicWindow!=null) basicWindow.OnWindowOpen();
    }
    public void Hide(){
        contentRect.gameObject.SetActive(false);
        button.SetButtonVisualState(false);
        if(basicWindow!=null) basicWindow.OnWindowClose();
    }
    [Header("Prefab creation")]
    public Transform prefabOutput;

    public void LoadPrefab(GameObject prefab){
        if(prefab==null){
            contentRect.GetComponent<Image>().color = new Color(Random.Range(0f,1f),Random.Range(0f,1f),Random.Range(0f,1f),0.25f);
            //Debug.Log("Loaded window prefab 'null'");
            return;
        }
        GameObject pref = Instantiate(prefab,prefabOutput);
        RectTransform rt = pref.GetComponent<RectTransform>();
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;


        basicWindow=pref.GetComponent<BasicWindow>();
        basicWindow.window = this;
        


    }

}
