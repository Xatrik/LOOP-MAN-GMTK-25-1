using UnityEngine;

public class Cam : MonoBehaviour
{
    [SerializeField]
    Transform target;
    [SerializeField]
    float currentY;
    [SerializeField]
    float min, max;
    bool follow;
    public bool toverride = false; // Flag to indicate if the camera should override its position
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentY = 5;
    }

    // Update is called once per frame
    void Update()
    {

        // toverride = ((Mathf.Abs(transform.position.y - (currentY - 5)) > 0.001f) && currentY > min && currentY < max);
        // if (toverride) // Check if the camera's Y position is close to the target's Y position
        // {
            
        //     Time.timeScale = 0f; // Slow down time while drawing
        //     Time.fixedDeltaTime = 0.02f * Time.timeScale; // Adjust fixed time step
        // }
        transform.position += new Vector3(0, currentY - 5 - transform.position.y, 0) * 0.05f; // Smoothly follow the target
        ComparetargetPosition(); // Check if the target's position is above or below the camera
        
        transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, min, max), transform.position.z); // Clamp the camera's Y position
        
       
       
    }
    void FixedUpdate()
    {
        // toverride = ((Mathf.Abs(transform.position.y - (currentY - 5)) > 0.001f) && currentY > min && currentY < max);
        //  if (toverride) // Check if the camera's Y position is close to the target's Y position
        // {
            
        //     Time.timeScale = 0f; // Slow down time while drawing
        //     Time.fixedDeltaTime = 0.02f * Time.timeScale; // Adjust fixed time step
        // }

        ComparetargetPosition(); // Check if the target's position is above or below the camera
        Debug.Log(toverride);
        transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, min, max), transform.position.z); // Clamp the camera's Y position
        
        
        
    }
    
    void ComparetargetPosition()
    {
        if (target != null)
        {
            if (target.position.y > transform.position.y + 8f && follow)
            {
                currentY += 10; // Update currentY to follow the target's Y position
                follow = false;
            }
            else if (target.position.y < transform.position.y - 8f && follow)
            {
                currentY -= 10; // Update currentY to follow the target's Y position
                follow = false; // Stop following if the target is below the camera
            }
            else
            {
                follow = true; // Update currentY to follow the target's Y position
            }
        }
        else
        {
            Debug.LogWarning("Target is not assigned in Cam script.");  
        }
    }
}
