using UnityEngine;
using UnityEngine.InputSystem;

public class Loop : MonoBehaviour
{
    Transform cursorTransform;
    [SerializeField]
    float threshold = 2f; // Distance threshold to trigger the loop
    [SerializeField]
    Transform point;

    [SerializeField]
    Player player;
    private InputAction mouse;
    float lastAngle, currentAngle, deltaAngle, totalAngle;
    bool burst =false;
    [SerializeField]
    ParticleSystem burstEffect;
    Vector3 targetScale;
    Vector3 circleScale;
    [SerializeField]
    Transform circleTransform;
    Cam cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
        cursorTransform = GameObject.Find("Cursor").transform;
        cam = Camera.main.GetComponent<Cam>();
        mouse = InputSystem.actions.FindAction("Jump");
        mouse.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        transform.localScale += (targetScale - transform.localScale) / 20; // Smoothly scale the loop object
        circleTransform.localScale += (circleScale - circleTransform.localScale) / 20; // Smoothly scale the circle object
        loopCheck();
        if (Mathf.Abs(totalAngle) > 300 && !burst)
        {
            burst = true;
            burstEffect.Play();
        }
        Time.fixedDeltaTime = 0.02f * Time.timeScale; // Adjust fixed time step
        // if (!cam.toverride)
        // {
        //     Time.timeScale = 1f;
        //     Debug.Log("Time scale reset to 1");
        // }
        
        
    }

    void loopCheck()
    {
        if (raycastCheck())
        {
            targetScale = new Vector3(1.5f, 1.5f, 1f); // Reset scale to original
        }
        else
        {
            targetScale = new Vector3(1f, 1f, 1f); // Scale down
        }

        if (Vector2.Distance((Vector2)cursorTransform.position, (Vector2)transform.position) < threshold && raycastCheck())
        {
            circleScale = new Vector3(1.5f, 1.5f, 1f); // Reset scale to original
            if (Input.GetMouseButtonDown(0))
            {
                lastAngle = point.eulerAngles.z;
            }
            if (Mouse.current.leftButton.isPressed)
            {
                Vector2 direction = (Vector2)cursorTransform.position - (Vector2)point.position;
                point.rotation = Quaternion.FromToRotation(Vector2.up, direction);
                currentAngle = point.eulerAngles.z;

                deltaAngle = Mathf.DeltaAngle(lastAngle, currentAngle);
                totalAngle += deltaAngle;
                lastAngle = currentAngle;
                if (!cam.toverride)
                {
                    Time.timeScale = 0.2f; // Slow down time while drawing
                }
                Time.fixedDeltaTime = 0.02f * Time.timeScale; // Adjust fixed time step
            }

            if (Input.GetMouseButtonUp(0) && Mathf.Abs(totalAngle) > 270)
            {
                triggerLoop();
                totalAngle = 0f; // Reset total angle after triggering the loop
            }


        }
        else
        {
            burst = false;
            totalAngle = 0f; // Reset total angle if outside threshold
            circleScale = new Vector3(0.5f, 0.5f, 1f); // Scale down
        }
    }

    bool raycastCheck()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, player.transform.position - transform.position, Vector2.Distance(transform.position,player.transform.position));
        if (hit.collider != null && hit.collider.gameObject == player.gameObject)
        {
            return true;
        }
        return false;
    }

    void triggerLoop()
    {
        Debug.Log("Loop triggered!");
        // Implement the logic to trigger the loop here
        player.addLoopVel((Vector2)transform.position);
    }
}
