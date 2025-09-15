using UnityEngine;
using UnityEngine.SceneManagement;

public class CutScene : MonoBehaviour
{
    [SerializeField]
    string sceneName; // Name of the scene to load
    [SerializeField]
    bool load = false; // Flag to trigger scene loading
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (load)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
