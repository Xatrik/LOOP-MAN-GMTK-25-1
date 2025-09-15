using UnityEngine;

public class VolumeControl : MonoBehaviour
{
    [SerializeField]
    AudioSource[] audioSources; // Array of audio sources to control volume
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < audioSources.Length; i++)
        {
            audioSources[i].volume = SettingsVars.Volume / 100; // Set volume from SettingsVars
            if (audioSources[i] == null)
            {
                Debug.LogError("Audio source at index " + i + " is not assigned in the VolumeControl script.");
            }
        }
    }
}
