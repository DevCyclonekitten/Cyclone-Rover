using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/*
    This is for the context menu created on right click
    It recieves data from ContextMenuClick class, and displays it,
    It can store some basic ones, but can handle custom ones.


*/
public class ContextMenuManager : MonoBehaviour {
    [Header("Content: ")]
    public int frameCounter = 0;
    public RectTransform contentBar;
    public GameObject contentElementButton;
    public GameObject contentElementBar;
    public List<GameObject> contentBarObjects;

    [Header("References: ")]
    public WindowManager windowManager;
    public WindowButtonDragger referenceDragger;

    [Header("Context Menus")]
    public List<ContextMenu> basicContextMenus;


    /////////////// CONTEXT MENUING ////////////////
    void Start(){
        OnStartupContextMenuFill();
    }
    void Update(){
        frameCounter-=1;
        if(Input.GetMouseButtonDown(1)&&frameCounter<0) HideContextMenu();
        
    }








    public void CreateCustomContextMenu(ContextMenu menu, Vector2 position){
        
        frameCounter=5;
        contentBarObjects = App.Utils.DestroyList(contentBarObjects);
        foreach(ContextMenuItem item in menu.items){
            if(item.isCategory){
                AddContentElementBar(item.name);
            }
            else{
                Button b = AddContentElement(item.name);
                b.onClick.AddListener(() => item.onClicked.Invoke());
            }
            
        }
        DisplayContextMenu(position);
    }
    public void CreateContextMenu(ContextMenuType type,Vector2 position){
        CreateCustomContextMenu(basicContextMenus[(int)type],position);
    }
    public void DisplayContextMenu(Vector2 position){
        int inverted = 0;
        contentBar.anchorMin = new Vector2(0,1-inverted);
        contentBar.anchorMax = new Vector2(0,1-inverted);
        contentBar.pivot = new Vector2(0,1-inverted);
        //.pressEventCamera;
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(GetComponent<RectTransform>(), position, Camera.main, out Vector2 localPoint)){
            contentBar.anchoredPosition = localPoint + new Vector2(1920/2,-1080/2);
        }

        contentBar.gameObject.SetActive(true);
    }


    ///////////////// DIALOG MENUBOXING /////////////////
    






    ///////////////// HELPER FUNCTIONS  /////////////////
    public Button AddContentElement(string text){
        GameObject btn = Instantiate(contentElementButton,contentBar);
        contentBarObjects.Add(btn);
        btn.transform.GetChild(0).GetComponent<TextMeshProUGUI>().SetText(text);
        Button b = btn.GetComponent<Button>();
        b.onClick.AddListener(HideContextMenu);
        return b;
    }
    public void AddContentElementBar(string textCategory){
        GameObject line = Instantiate(contentElementBar,contentBar);

        contentBarObjects.Add(line);
        line.transform.GetChild(0).GetComponent<TextMeshProUGUI>().SetText(textCategory);
    }



    //////////////// CustomInternal Functions ///////////////
    public void HideContextMenu(){
        contentBar.gameObject.SetActive(false);
    }
    public void _DeleteWindow(){
        referenceDragger.DeleteWindow();
    }
    

    //////////////// Startup ContextMenu Creator////////////
    public void OnStartupContextMenuFill(){
        // Topbar Files
        ContextMenu mF = new ContextMenu();
        mF.items.Add(new ContextMenuItem{name="File: ",isCategory=true});
        mF.items.Add(new ContextMenuItem{name="Export Console Log"});
        mF.items.Add(new ContextMenuItem{name="Directory: ",isCategory=true});
        mF.items.Add(new ContextMenuItem{name="Commands: ",isCategory=true});
        mF.items.Add(new ContextMenuItem{name="Exit"});
        basicContextMenus.Insert(0,mF);

        // Topbar Settings
        ContextMenu mS = new ContextMenu();
        mS.items.Add(new ContextMenuItem{name="Settings: ",isCategory=true});
        mS.items.Add(new ContextMenuItem{name="Change Preferences"});
        basicContextMenus.Insert(1,mS);

        // TopbarConnection
        ContextMenu mC = new ContextMenu();
        mC.items.Add(new ContextMenuItem{name="Communcation",isCategory=true});
        mC.items.Add(new ContextMenuItem{name="Change Protocol"});
        basicContextMenus.Insert(2,mC);

        //Topbar Plugins
        ContextMenu mP = new ContextMenu();
        mP.items.Add(new ContextMenuItem{name="Plugins: ",isCategory=true});
        mP.items.Add(new ContextMenuItem{name="Config Rover"});
        mP.items.Add(new ContextMenuItem{name="Configure Plugins"});
        basicContextMenus.Insert(3,mP);


        // Topbar Windows
        ContextMenu m = new ContextMenu();
        m.items.Add(new ContextMenuItem{name="Layouts: ",isCategory=true});
        m.items.Add(new ContextMenuItem{name="Reset Layout"});

        m.items.Add(new ContextMenuItem{name="Windows: ",isCategory=true});
        for(int id=1; id<App.Windows.windowPrefabs.Length; id++){
            string n = App.Windows.windowPrefabs[id].GetComponent<BasicWindow>().windowName;
            ContextMenuItem item = new ContextMenuItem {name=n, isCategory=false};

            int currentId = id; //stupid lambda c# stuff
            
            item.onClicked.AddListener(() => { windowManager.CreateNewWindowFromID(currentId);});
            m.items.Add(item);
        }
        basicContextMenus.Insert(4,m);

        
    }
    
    
}

public enum ContextMenuType {
    TopbarFile,
    TopbarSettings,
    TopbarConnection,
    TopbarComponents,
    TopbarWindows,
    WindowBar,
    
}