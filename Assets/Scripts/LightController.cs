using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
 
public class LightController : MonoBehaviour
{
    [SerializeField] private Light targetLight;
    [SerializeField] private Slider slider;

    private float sliderValue;
    private float initialIntensity;

    public void Start() {
        sliderValue = slider.value;
        initialIntensity = targetLight.intensity;
    }

    public void ToggleLight(bool value)
    {
        targetLight.enabled = value;
    }

    public void SetIntensity(float value)
    {
        targetLight.intensity = value;
    }

    public void ResetLight()
    {
        targetLight.enabled = true;
        targetLight.intensity = initialIntensity;
        slider.value = sliderValue;
    }

}
