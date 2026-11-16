using UnityEngine;
using UnityEngine.EventSystems;

public class TextVisualizedManager : MonoBehaviour, ISelectHandler, IDeselectHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{

    [SerializeField] private GameObject intensityTextObject;
    private TMPro.TextMeshProUGUI intensityText;

    private void Start()
    {
        intensityText = intensityTextObject.GetComponent<TMPro.TextMeshProUGUI>();

    }

    public void OnSelect(BaseEventData eventData)
    {
        intensityTextObject.SetActive(true);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        intensityTextObject.SetActive(false);
    }

    public void OnBeginDrag(PointerEventData eventData){
        intensityTextObject.SetActive(true);
    }

    public void OnDrag(PointerEventData eventData){
        intensityTextObject.SetActive(true);
    }

    public void OnEndDrag  (PointerEventData eventData){
        intensityTextObject.SetActive(false);
    }

    public void UpdateIntensityText(float value)
    {
        intensityText.text = value.ToString("F2");
    }
}
