using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class KVP : MonoBehaviour
{
    public UIField field;


    [Header("References: ")]
    public UIBuilder builder;
    [Header("UI Content: ")]
    public TextMeshProUGUI fieldNameText;
    public TMP_InputField inputField;
    public Toggle toggle;
    public Slider slider;
    public GameObject button;
    public TextMeshProUGUI buttonText;


    public void Configure(UIBuilder b,UIField f){
        builder = b;
        field = f;
        fieldNameText.SetText(field.fieldName);

        inputField.text = field.fieldValue;
        toggle.isOn = (field.fieldValue == "false");
        slider.value = 0f;

        Debug.Log("Field fieldValue: "+f.fieldValue);
        toggle.gameObject.SetActive(field.fieldType==KVPType.Toggle);
        slider.gameObject.SetActive(field.fieldType==KVPType.Slider);
        inputField.gameObject.SetActive(field.fieldType==KVPType.InputField);
        button.gameObject.SetActive(field.fieldType==KVPType.Button);
        buttonText.gameObject.SetActive(field.fieldType==KVPType.Button);
        buttonText.SetText(field.fieldAccessoryText);


    }
    public string GetKVPString(){
        if(field.fieldType==KVPType.InputField){
            return inputField.text;
        }
        return "";
    }

    public void KVPClickButton(){
        builder.MenuButtonCallback(this);
    }
    public void KVPOnValueChanged(string v){
        builder.MenuValueChangedCallback(this,v);
    }
    public void KVPOnValueChanged(float v){
        if(field.fieldType!=KVPType.Slider) return;
        builder.MenuValueChangedCallback(this,v.ToString());
    }
    public void KVPOnValueChanged(bool v){
        if(field.fieldType!=KVPType.Toggle) return;
        builder.MenuValueChangedCallback(this,v.ToString());
    }
}
public enum KVPType {
    InputField,
    Toggle,
    Slider,
    Button
}
