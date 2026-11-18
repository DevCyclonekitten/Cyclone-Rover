using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.Events;

/*
    This class simply enacts any context menu clicks (right or left click)
    Sending that context menu to the manager to then display,
    I wish it was simpler, but it should be fine for a small coding project

*/

public class ContextMenuClick : MonoBehaviour, IPointerClickHandler
{
    public ContextMenuType type;

    [Header("Click mode: ")]
    public ContextMenuClickMode clickMode;

    [Header("Context Menu: ")]
    public bool overrideCustomContextMenuCreator;
    public ContextMenu overridedContextMenu;

    [Header("Sent references: ")]
    public WindowButtonDragger referenceDragger;



    public void OnPointerClick(PointerEventData eventData){
        if(clickMode==ContextMenuClickMode.RightClick && eventData.button == PointerEventData.InputButton.Right){
            OnClickCreateContextMenu();
        }
        else if(clickMode==ContextMenuClickMode.LeftClick && eventData.button == PointerEventData.InputButton.Left){
            OnClickCreateContextMenu();
        }

    }

    public void OnClickCreateContextMenu(){
        if(overrideCustomContextMenuCreator){
            App.ContextMenu.CreateCustomContextMenu(overridedContextMenu,eventData);
        }
        else{
            App.ContextMenu.referenceDragger=referenceDragger;
            App.ContextMenu.CreateContextMenu(type,eventData);
        }
    }
    
}   

public enum ContextMenuClickMode {
    RightClick,
    LeftClick,
    Custom
}

public enum ContextMenuType {
    WindowBar
}

[System.Serializable]
public class ContextMenu {
    public List<ContextMenuItem> items = new List<ContextMenuItem>();
}

[System.Serializable]
public class ContextMenuItem {
    public string name;
    public bool isCategory;
    public UnityEvent onClicked;
    
}