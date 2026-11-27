using System.IO;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WindowManager : MonoBehaviour
{

    [Header("Layouts: ")]
    public string layoutPath;
    public WindowLayout layout;

    
    [Header("Tiling Generator: ")]
    public GameObject windowTilingPrefab;
    public List<WindowTilingObject> windowTilingObjects = new List<WindowTilingObject>();

    public Transform tilingWindowOutput;
    public Transform floatingWindowOutput;

    [Header("References: ")]
    public Transform window;
    public WindowTilingObject lastClickedTiler;

    [Header("Window Prefabs: ")]
    public GameObject[] windowPrefabs;


    void Start(){
        layoutPath = Path.Combine(Application.persistentDataPath,"layout1.json");

        LoadLayout();
        GenerateLayout();

    }
    void Update(){
        if(Input.GetKeyDown("g")){
            SaveLayout();
        }
    }

    public void UpdateLayout(){
        GenerateLayout();
        foreach(WindowTilingObject wto in windowTilingObjects){
            wto.UpdateTiler();
        }
    }
    public void GenerateLayout(){
        List<WindowTiler> tSheduled = new List<WindowTiler>();
        
        foreach(WindowTiler t in layout.tilers){
            bool created = false;
            foreach(WindowTilingObject obj in windowTilingObjects){
                if(obj.tiler == t){
                    created=true;
                    obj.UpdateTiler();
                }
                
            }
            if(!created){
                tSheduled.Add(t);
            }
        }

        foreach(WindowTiler t in tSheduled){
            CreateWindowTiler(t);
        }
    }
    public void CreateWindowTiler(WindowTiler data){
        GameObject tiler = Instantiate(windowTilingPrefab,tilingWindowOutput);
        WindowTilingObject tilingObject = tiler.GetComponent<WindowTilingObject>();
        tilingObject.tiler = data;
        tilingObject.manager = this;
        tilingObject.UpdateTiler();
        windowTilingObjects.Add(tilingObject);
    }
    public void DeleteWindow(WindowTiler tiler, Window w){
        tiler.windows.Remove(w);
        UpdateLayout();
        
    }
    public void SetRect(){

    }


    public void ApplyWindowPrefab(WindowObject wO){
        if(wO.window.windowID<=0){
            wO.LoadPrefab(null);
        }
        else if(wO.window.windowID>=windowPrefabs.Length){
            wO.LoadPrefab(null);
        }
        else{
            wO.LoadPrefab(windowPrefabs[wO.window.windowID]);
        }
        
    }




    //////////////////// LAYOUTS //////////////////////////
    public void LoadLayout()
    {
        if(File.Exists(layoutPath)){
            string fs = File.ReadAllText(layoutPath);
            layout = JsonUtility.FromJson<WindowLayout>(fs);
            //UnityEngine.Debug.Log("Loaded layout from json file");

        }
        else{SaveLayout();}
    }
    public void SaveLayout(){
        if(layout.readOnlyLayout) return;
        string json = JsonUtility.ToJson(layout, true);
        System.IO.File.WriteAllText(layoutPath, json);
        //UnityEngine.Debug.Log("Saved layout to json file");
    }


    //////////////////// HELPER FUNCTIONS ///////////////////////
    public void CreateNewWindowFromID(int id){
        UnityEngine.Debug.Log("[WINDOW] Creating window from id "+id);
        Window w = new Window();
        w.windowID = id;
        AddNewWindow(w);
    }
    public void AddNewWindow(Window w){
        if(lastClickedTiler==null){
            WindowTiler t= layout.tilers[Random.Range(0,layout.tilers.Count)];
            t.windows.Add(w);

        }
        else{
            lastClickedTiler.tiler.windows.Add(w);
        }
        
        SaveLayout();
        UpdateLayout();
    }
    public void AddNewWindowToRandomTiler(){
        layout.tilers[Random.Range(0,layout.tilers.Count)].windows.Add(new Window{windowName="New window"});
        SaveLayout();
        UpdateLayout();
    }
}

[System.Serializable]
public class WindowLayout {
    public bool readOnlyLayout;
    public Vector2 windowSize = new Vector2(1920,1000);
    public List<WindowTiler> tilers = new List<WindowTiler>();

}

[System.Serializable]
public class WindowTiler{
    public string tilerName;
    private string GUID = System.Guid.NewGuid().ToString();
    public int tilerID=-1;
    public Vector2 position;
    public Vector2 size;
    public List<Window> windows = new List<Window>();
}

[System.Serializable]
public class Window{
    public string windowName = "New Window";
    private string GUID = System.Guid.NewGuid().ToString();
    public int windowID=-1;
}