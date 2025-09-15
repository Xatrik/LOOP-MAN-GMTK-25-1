using UnityEngine;

public class IntroCam : MonoBehaviour
{
    [SerializeField]
    Vector3 targetPosition; // Target position for the camera
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Smoothly move the camera towards the target position
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime);
    }
}
