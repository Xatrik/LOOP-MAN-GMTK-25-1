using UnityEngine;

public class Clamp : MonoBehaviour
{
    [SerializeField]
    float minX, maxX, minY, maxY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 position = transform.localPosition;
        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);
        transform.localPosition = position; // Apply clamping to the object's position
    }
}
