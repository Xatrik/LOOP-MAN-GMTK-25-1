using UnityEngine;

public class Step : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    AudioSource[] audio;
    [SerializeField]
    bool playstep;

    void Start()
    {
        for(int i = 0; i < audio.Length; i++)
        {
            audio[i].volume = SettingsVars.Volume / 100; // Set volume from SettingsVars
            if (audio[i] == null)
            {
                Debug.LogError("Audio source at index " + i + " is not assigned in the Player script.");
            }
        }
    }
    void Update()
    {
        if (playstep)
        {
            step();
            playstep = false; // Reset playstep to prevent continuous stepping
        }
    }
    public void step()
    {
        audio[Random.Range(0, 2)].Play();
    }
}
