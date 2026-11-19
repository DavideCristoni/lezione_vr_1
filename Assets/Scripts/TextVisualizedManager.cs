using UnityEngine;
using UnityEngine.EventSystems;

// Mostra il valore dello slider mentre viene premuto/trascinato e lo nasconde al rilascio.
// Va messo sullo stesso GameObject del componente Slider: PointerDown/PointerUp vengono
// inviati a quell'oggetto, quindi arrivano anche a questo script.
public class TextVisualizedManager : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private GameObject intensityTextObject;
    private TMPro.TextMeshProUGUI intensityText;

    private void Awake()
    {
        intensityText = intensityTextObject.GetComponent<TMPro.TextMeshProUGUI>();
        intensityTextObject.SetActive(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        intensityTextObject.SetActive(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        intensityTextObject.SetActive(false);
    }

    public void UpdateIntensityText(float value)
    {
        intensityText.text = value.ToString("F2");
    }
}
