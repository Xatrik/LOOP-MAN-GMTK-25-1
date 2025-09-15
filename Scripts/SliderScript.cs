using UnityEngine;
using UnityEngine.UI;

public class SliderScript : MonoBehaviour
{
    [SerializeField]
    Slider sensitivitySlider;
    [SerializeField]
    Slider volumeSlider;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sensitivitySlider.value = SettingsVars.Sensitivity;
        volumeSlider.value = SettingsVars.Volume;

        sensitivitySlider.onValueChanged.AddListener(OnSensitivitySliderChanged);
        volumeSlider.onValueChanged.AddListener(OnVolumeSliderChanged);
    }

    private void OnSensitivitySliderChanged(float value)
    {
        SettingsVars.Sensitivity = value;
    }

    private void OnVolumeSliderChanged(float value)
    {
        SettingsVars.Volume = value;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
