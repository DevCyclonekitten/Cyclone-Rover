using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetColour : MonoBehaviour{
    public Image image;
    public ColourTheme theme;
    void Awake(){
        if(image==null)image=GetComponent<Image>();
        image.color = App.Utils.GetColour(theme);
        Destroy(this);
    }
}
public enum ColourTheme{
    TilerColour,
    WindowColour,
    PrimaryButton,
    SecondaryButton
}