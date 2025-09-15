using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LineDrawer : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private List<Vector3> points = new List<Vector3>();
    public float pointSpacing = 0.1f; // Minimum distance between points
    [SerializeField]
    Transform cursorTransform;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 0;
        lineRenderer.widthMultiplier = 0.5f; // Line thickness
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Start a new line
            points.Clear();
            lineRenderer.positionCount = 0;
            AddPoint();
        }
        if (Input.GetMouseButtonUp(0))
        {
            points.Clear(); // Clear points on mouse release
            lineRenderer.positionCount = 0; // Reset line renderer
            Time.timeScale = 1f; // Reset time scale
        }

        if (Input.GetMouseButton(0))
        {
            
            // Add points while dragging
            if (Vector3.Distance(points[points.Count - 1], cursorTransform.position) > pointSpacing)
            {
                AddPoint();
            }
        }
    }

    void AddPoint()
    {
        points.Add(cursorTransform.position);
        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPosition(points.Count - 1, cursorTransform.position);
    }

    
}
