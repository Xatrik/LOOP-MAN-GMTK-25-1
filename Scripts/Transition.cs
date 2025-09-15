using UnityEngine;
using UnityEngine.SceneManagement;

public class Transition : MonoBehaviour
{
    [SerializeField]
    public bool closed;
    public Vector3 targetScale;
    [SerializeField]
    Transform target; // Reference to the target transform for scaling
    [SerializeField]
    public bool LoadScene = true;
    [SerializeField]
    public string scene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(LoadScene && transform.localScale.x < 0.005f)
        {
            Debug.Log("Transition complete, loading scene: " + scene);
            LoadScene = false; // Prevent multiple loads
            SceneManager.LoadScene(scene); // Load the main menu scene when the transition is complete
        }
    }
    void FixedUpdate()
    {
        transform.position = target.position; // Keep the transition object at the target's position
        if (closed)
        {
            targetScale = new Vector3(0f, 0f, 1f); // Scale down
        }
        else
        {
            targetScale = new Vector3(50f, 50f, 1f); // Reset scale to original

        }
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * 5f); // Smoothly transition to target scale
        
    }
}
