using UnityEngine;
using UnityEngine.UI;

public class HorizontalLayoutLimiter : MonoBehaviour {
    public RectTransform parentRect;
    public float maxFixedWidth = 200f;
    public float paddingRoom = 20f;
    public float paddingPerElement = 10f;
    void Start(){
        parentRect=GetComponent<RectTransform>();
    }
    public void FitChildren(){

        int childCount = parentRect.childCount;
        if(childCount == 0) return;

        RectTransform[] children = new RectTransform[childCount];
        for(int i = 0; i < childCount; i++){
            children[i] = parentRect.GetChild(i) as RectTransform;
        }

        float totalWidth = 0f;
        foreach (var child in children)
        {
            if (child == null || !child.gameObject.activeSelf) continue;

            Vector2 size = child.sizeDelta;
            size.x = maxFixedWidth;
            child.sizeDelta = size;

            totalWidth += maxFixedWidth;
        }

        float parentWidth = parentRect.rect.width - paddingRoom - paddingPerElement*(childCount-1);
        if(totalWidth > parentWidth && totalWidth > 0f){
            float scaleFactor = parentWidth / totalWidth;

            foreach (var child in children){
                if (child == null || !child.gameObject.activeSelf) continue;

                Vector2 size = child.sizeDelta;
                size.x *= scaleFactor;
                child.sizeDelta = size;
            }
        }
    }
}