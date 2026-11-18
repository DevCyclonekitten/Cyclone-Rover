using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine.Events;


public class UIBuilder : MonoBehaviour {


    public UIMenu currentMenu;

    [Header("Menu Assets: ")]
    public GameObject kvp;
    public Transform kvpOutput;
    public List<GameObject> kvpObjects = new List<GameObject>();

    void Start(){

    }
    public void ConstructMenu(UIMenu m){
        ClearMenu();
        currentMenu = m;
        
        foreach(UIField field in currentMenu.fields){
            GameObject fkvp = Instantiate(kvp,kvpOutput);
            KVP mkvp = fkvp.GetComponent<KVP>();
            mkvp.Configure(this, field);
            Debug.Log("Should have the menufield of "+field.fieldValue);
            kvpObjects.Add(fkvp);
        }

    }

    public void MenuButtonCallback(KVP kvpObject){
        Debug.Log("[UIBuilder] Button click on "+kvpObject.field.fieldName);
        if(kvpObject.field.fieldMetaFunction=="Submit"){
            currentMenu.fieldEventCallback.Invoke(currentMenu);
        }
    }
    public void MenuValueChangedCallback(KVP kvpObject, string value){
        Debug.Log("[UIBuilder] Recieved value change "+value+" on object "+kvpObject.field.fieldName);
        kvpObject.field.fieldValue = value;
    }
    public void ClearMenu(){
        kvpObjects = App.Utils.DestroyList(kvpObjects);
    }
}

[System.Serializable]
public class UIMenu {
    public List<UIField> fields = new List<UIField>();
    public UIMenuEvent fieldEventCallback;

    public UIField GetField(string name){
        foreach(UIField f in fields){
            if(f.fieldName==name){
                return f;
            }
        }
        return null;
    }
    public string GetFieldValue(string name){
        foreach(UIField f in fields){
            if(f.fieldName==name){
                return f.fieldValue;
            }
        }
        return "";
    }
}

[System.Serializable]
public class UIField {
    public string fieldName = "";
    public string fieldAccessoryText = "Run";
    public string fieldMetaFunction = "Submit";
    public string fieldValue = "DEADBEEF";
    public KVPType fieldType;
    
    
}


[System.Serializable]
public class UIMenuEvent : UnityEvent<UIMenu> {
    
}