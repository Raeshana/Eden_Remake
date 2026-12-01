using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HungerStat : Stat
{
    private Color currColour;
    
    void Start()
    {
        statSlider = GameObject.FindWithTag("HungerSlider").GetComponent<Slider>();
        InitializeStat();   
    }

    void Update()
    {
        if (statSlider.value <= 0f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
        }

    }
}
