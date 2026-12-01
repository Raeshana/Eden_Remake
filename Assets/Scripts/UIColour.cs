using UnityEngine;
using UnityEngine.UI;

public class UIColour : MonoBehaviour
{
    [SerializeField] Slider slider;
    [SerializeField] Color fullColour;
    [SerializeField] Color lowColour;
    [SerializeField] Image icon;
    private Image image;

    void Awake()
    {
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        image.color = Color.Lerp(lowColour, fullColour, slider.value/slider.maxValue);
        icon.color = Color.Lerp(lowColour, fullColour, slider.value/slider.maxValue);
        // colour.red = 1 - percentage;
        // colour.green = percentage;
    }
}
