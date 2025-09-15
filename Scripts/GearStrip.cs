using UnityEngine;

public class GearStrip : MonoBehaviour
{
    [SerializeField]
    GameObject gearPrefab; // Prefab for the gear
    [SerializeField]   
    int length = 10; // Number of gears in the strip
    [SerializeField]
    float gearSpacing = 1.0f; // Spacing between gears
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < length; i++)
        {
            GameObject gear = Instantiate(gearPrefab, transform);
            if(gear.GetComponent<Gear>() != null)
            {
                if (i % 2 == 0)
                {
                    gear.GetComponent<Gear>().inverted = true; // Alternate inversion for visual effect
                }
                else
                {
                    gear.GetComponent<Gear>().inverted = false;
                }
            }
            
            gear.transform.localPosition = new Vector3(i * gearSpacing, 0, 0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
