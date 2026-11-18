using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
public class WindowButtonDragger : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler{

    [Header("Content: ")]
    public Color[] buttonColour;
    public Image buttonObject;
    public RectTransform buttonDragger;
    public TextMeshProUGUI buttonText;

    [Header("References: ")]
    
    public WindowObject window;

    [Header("Memory: ")]
    public WindowTilingObject currentParent;

    private CanvasGroup canvasGroup;
    private Canvas parentCanvas;

    void Awake(){
        parentCanvas = GetComponentInParent<Canvas>(); 
        SetButtonVisualState(false);
    }

    public void OnBeginDrag(PointerEventData eventData){
        RectTransform floatingParent = window.manager.floatingWindowOutput as RectTransform;
        buttonDragger.SetParent(floatingParent);
        window.windowRect.SetParent(floatingParent);

        buttonDragger.anchorMin = new Vector2(0, 1);
        buttonDragger.anchorMax = new Vector2(0, 1);
        buttonDragger.pivot = new Vector2(0, 1);
        buttonDragger.sizeDelta = new Vector2(window.tiler.size.x, 40f);


        window.windowRect.anchorMin = new Vector2(0, 1);
        window.windowRect.anchorMax = new Vector2(0, 1);
        window.windowRect.pivot = new Vector2(0, 1);
        window.windowRect.anchoredPosition = buttonDragger.anchoredPosition - new Vector2(0, buttonDragger.sizeDelta.y);
        

        currentParent = window.tilerObject;
        currentParent.RemoveWindow(window);
        currentParent.EnsureOneActiveWindow();

        /*canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;*/
    }

    public void OnDrag(PointerEventData eventData){
        buttonDragger.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
        window.windowRect.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData){
        Vector2 endPos = new Vector2(Mathf.Clamp(buttonDragger.anchoredPosition.x,0f,1920f),Mathf.Clamp(-buttonDragger.anchoredPosition.y,0f,1080f));
        
        foreach(WindowTilingObject tiler in window.manager.windowTilingObjects){
            Vector2 p = tiler.tiler.position;
            Vector2 s = tiler.tiler.size;

            Debug.Log("Checking values p"+ p.ToString()+" s"+s.ToString()+" w"+endPos.ToString());
            if(p.x <= endPos.x && p.x+s.x >= endPos.x){
                if(p.y <= endPos.y && p.y + s.y >= endPos.y){
                    //Debug.Log("Ps" + (p.y+s.y).ToString() +" e"+endPos.y.ToString());
                    tiler.AddWindow(window,this);
                    return;
                }
            }
        }

        currentParent.EnsureOneActiveWindow();
        currentParent.AddWindow(window,this);
        window.OpenWindow();
        /*canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;*/
    }


    // Control Settings
    
    public void DeleteWindow(){
        window.manager.DeleteWindow(currentParent.tiler,window.window);
        currentParent.RemoveWindow(window);
        currentParent.EnsureOneActiveWindow();
        Destroy(window.windowRect.gameObject);
        Destroy(gameObject);
        return;
    }

    public void ClickWindow(){
        window.OpenWindow();
    }
    public void SetButtonVisualState(bool value){
        buttonObject.color = buttonColour[value ? 1 : 0];
    }
}   