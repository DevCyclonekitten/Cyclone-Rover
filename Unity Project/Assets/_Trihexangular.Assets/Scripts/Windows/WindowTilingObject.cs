using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WindowTilingObject : MonoBehaviour
{
    public WindowTiler tiler;
    public WindowManager manager;

    [Header("Content: ")]
    public RectTransform rectTransform;
    public RectTransform contentTransform;
    public RectTransform buttonTransform;

    public GameObject windowObject;
    public GameObject windowButtonObject;
    public List<WindowButtonPair> windowObjects = new List<WindowButtonPair>();
    public HorizontalLayoutLimiter limiter;
    void Start(){

    }
    public void RemoveWindow(WindowObject w){
        foreach(WindowButtonPair wbP in windowObjects){
            if(wbP.window == w){
                windowObjects.Remove(wbP);
                break;
            }
        }
        foreach(Window searched in tiler.windows){
            if(searched==w.window){
                tiler.windows.Remove(searched);
                break;
            }
        }
    }
    public void AddWindow(WindowObject w,WindowButtonDragger dragger){
        dragger.buttonDragger.SetParent(buttonTransform);
        w.windowRect.SetParent(contentTransform);
        w.tiler = tiler;
        w.tilerObject = this;

        tiler.windows.Add(w.window);
        windowObjects.Add(new WindowButtonPair {window=w,button=dragger});

        foreach(WindowButtonPair wp in windowObjects){
            wp.window.UpdateWindow();
        }
        limiter.FitChildren();

        
    }
    
    public void UpdateTiler(){
        rectTransform.anchorMin = new Vector2(0,1);
        rectTransform.anchorMax = new Vector2(0,1);
        rectTransform.pivot = new Vector2(0,1);
        rectTransform.anchoredPosition = new Vector2(tiler.position.x, -tiler.position.y);
        rectTransform.sizeDelta = tiler.size;


        List<Window> wSheduled = new List<Window>();
        foreach(Window w in tiler.windows){
            bool created = false;
            foreach(WindowButtonPair wbp in windowObjects){
                if(wbp.window.window ==w){
                    created=true;
                }
            }
            if(!created){
                wSheduled.Add(w);
            }
        }

        foreach(Window obj in wSheduled){
            // Generate Window
            GameObject w = Instantiate(windowObject,contentTransform.transform);
            WindowObject winScr = w.GetComponent<WindowObject>();
            winScr.manager = manager;
            winScr.window = obj;
            winScr.tiler = tiler;
            winScr.tilerObject = this;

            // Generate Button
            GameObject b = Instantiate(windowButtonObject,buttonTransform.transform);
            WindowButtonDragger winBtn = b.GetComponent<WindowButtonDragger>();
            winBtn.window = winScr;
            winBtn.currentParent = this;
            WindowButtonPair pair = new WindowButtonPair();
            pair.window = winScr;
            pair.button = winBtn;
            winScr.button = winBtn;

            windowObjects.Add(pair);
        }

        EnsureOneActiveWindow();


        
    }
    public void EnsureOneActiveWindow(){
        limiter.FitChildren();
        foreach(WindowButtonPair wbp in windowObjects){
            wbp.window.UpdateWindow();
            wbp.window.Hide();
        }
        if(windowObjects.Count>0) OpenWindow(windowObjects[0].window.window);
    }

    public void OpenWindow(Window w){
        manager.lastClickedTiler=this;
        foreach(WindowButtonPair wbp in windowObjects){
            if(wbp.window.window==w){
                wbp.window.Show();
            }
            else{
                wbp.window.Hide();
            
            }
        }
    }
}

[System.Serializable]
public class WindowButtonPair {
    public WindowObject window;
    public WindowButtonDragger button;
}