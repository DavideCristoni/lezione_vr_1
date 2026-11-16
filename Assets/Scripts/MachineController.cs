using UnityEngine;

public class MachineController : MonoBehaviour
{
    [SerializeField] private Color poweredColor;
    private Color originalColor;

    private void Start()
    {
        originalColor = GetComponent<Renderer>().material.color;
    }

    public void SetPowered(bool powered)
    {
        if (powered)
        {
            GetComponent<Renderer>().material.color = poweredColor;
        }
        else
        {
            GetComponent<Renderer>().material.color = originalColor;
        }
    }

}
