using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AppUtilities : MonoBehaviour{
    [Header("Themes: ")]
    public Color[] colours;


    public Color GetColour(ColourTheme t){
        return colours[(int)t];
    }
    public List<GameObject> DestroyList(List<GameObject> l){
        foreach(GameObject g in l){
            Destroy(g);
        }
        l.Clear();
        return l;
    }

}