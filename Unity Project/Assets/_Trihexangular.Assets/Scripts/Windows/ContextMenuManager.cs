using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ContextMenuManager : MonoBehaviour {
    [Header("Content: ")]
    public int frameCounter = 0;
    public RectTransform contentBar;
    public GameObject contentElementButton;
    public GameObject contentElementBar;
    public List<GameObject> contentBarObjects;

    [Header("References: ")]
    public WindowButtonDragger referenceDragger;



    /////////////// CONTEXT MENUING ////////////////
    void Update(){
        frameCounter-=1;

        if(Input.GetMouseButtonDown(1)&&frameCounter<0){
            HideContextMenu();
        }
    }
    public void HideContextMenu(){
        contentBar.gameObject.SetActive(false);
    }
    public void CreateCustomContextMenu(ContextMenu menu, PointerEventData eventData){
        foreach(ContextMenuItem item in menu.items){
            
        }
        DisplayContextMenu(eventData);
    }
    public void CreateContextMenu(ContextMenuType type,PointerEventData eventData){
        frameCounter=5;
        contentBarObjects = App.Utils.DestroyList(contentBarObjects);

        if(type == ContextMenuType.WindowBar){
            AddContentElement("Rename").onClick.AddListener(RenameWindow);
            AddContentElement("Duplicate").onClick.AddListener(RenameWindow);
            AddContentElementBar("Dangerous");
            AddContentElement("Delete").onClick.AddListener(referenceDragger.DeleteWindow);
            

        }
        
        DisplayContextMenu(eventData);


    }
    public void DisplayContextMenu(PointerEventData data){
        int inverted = 0;
        contentBar.anchorMin = new Vector2(0,1-inverted);
        contentBar.anchorMax = new Vector2(0,1-inverted);
        contentBar.pivot = new Vector2(0,1-inverted);

        RectTransform rect = GetComponent<RectTransform>();
        Camera cam = eventData.pressEventCamera;

        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, cam, out Vector2 localPoint)){
            contentBar.anchoredPosition = localPoint + new Vector2(1920/2,-1080/2);
        }

        contentBar.gameObject.SetActive(true);
    }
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

    ///////////////// DIALOG MENUBOXING /////////////////
    ///////////////// HELPER FUNCTIONS  /////////////////
    public void RenameWindow(){
        
    }
    public void DuplicateWindow(){
        
    }
}