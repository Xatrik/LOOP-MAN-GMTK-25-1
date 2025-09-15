using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{

    [SerializeField]
    float topSpd, acceleration, decceleration, fallingGravity, jumpingGravity, jumpForce;
    float speed;
    InputAction moveAction;
    InputAction jumpAction;

    [SerializeField]
    LayerMask ground;
    [SerializeField]
    Vector2 boxSize, boxOffset;

    Vector2 movement;
    [SerializeField]
    Rigidbody2D rig;
    bool looped;
    Vector2 targetPosition;
    [SerializeField]
    LineRenderer lineRenderer;
    [SerializeField]
    Animator animator;
    [SerializeField]
    Transform playerCharacter;
    bool flung;
    float distance;
    Vector2 direction;
    public bool dead;
    [SerializeField]
    Transition transition;
    [SerializeField]
    string nextScene;
    [SerializeField]
    AudioSource[] audio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rig = GetComponent<Rigidbody2D>();
        rig.linearVelocity = new Vector2(2, 0); // Initialize velocity
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        for(int i = 0; i < audio.Length; i++)
        {
            audio[i].volume = SettingsVars.Volume / 100; // Set volume from SettingsVars
            if (audio[i] == null)
            {
                Debug.LogError("Audio source at index " + i + " is not assigned in the Player script.");
            }
        }
    }

    // Update is called once per frame

    public void addLoopVel(Vector2 vel)
    {
        audio[1].Play(); // Play start sound
        looped = true;
        flung = false;
        targetPosition = vel;
        //store the direction of vel and distance
        direction = (targetPosition - (Vector2)transform.position).normalized;
        distance = Vector2.Distance(targetPosition, transform.position);
    }


    void Update()
    {
        if (!dead)
        {
            handleMovement();
            HandleAnimation();
        }

    }

    void handleMovement()
    {
        if (!flung && !looped)
        {
            animator.SetBool("Looped", false);
            movement = new Vector2(speed, rig.linearVelocity.y);
            rig.linearVelocity = movement;

        }
        if (jumpAction.WasPressedThisFrame() && !looped && isGrounded())
        {

            
            addVel(new Vector2(0, jumpForce));
            animator.SetBool("Jumping", true);

        }
    }
    void HandleAnimation()
    {
        if (!looped)
        {
            if (rig.linearVelocity.y < 0)
            {
                rig.gravityScale = fallingGravity;
            }
            else
            {
                rig.gravityScale = jumpingGravity;
            }
        }
        else if (!flung)
        {
            animator.SetBool("Looped", true);
            animator.SetBool("Running", false);

            rig.linearVelocity = Vector2.zero; // Stop movement after looping
            if (Input.GetKeyDown(KeyCode.Space))
            {
                addVel(new Vector2(0, jumpForce));
                looped = false; // Reset loop state
            }
        }

        if (isGrounded() && flung)
        {
            looped = false; // Reset loop state after landing
            animator.SetBool("Looped", false);
            flung = false; // Reset flung state
        }

        if (!isGrounded() && !looped)
        {
            animator.SetBool("Looped", false);
            animator.SetBool("Running", false);
            animator.SetBool("Jumping", true);

        }
        else
        {
            animator.SetBool("Jumping", false);
        }
    }
    void FixedUpdate()
    {
       float moveInput = moveAction.ReadValue<Vector2>().x;
            if (moveInput == 0)
            {
                speed -= speed / decceleration;
                animator.SetBool("Running", false);

            }
            else
            {
                playerCharacter.localScale = new Vector3(moveInput, 1, 1);
                speed += (topSpd * moveInput - speed) / acceleration;
                animator.SetBool("Running", true);
            }
        
        lineRenderer.SetPosition(0, transform.position);
        //linePos = transform;
        if (looped && !flung)
        {
            transform.position = Vector3.Lerp(transform.position, (Vector3)targetPosition, Time.fixedDeltaTime * 5f);

            lineRenderer.SetPosition(1, targetPosition);
            playerCharacter.eulerAngles += new Vector3(0, 0, 720 * Time.fixedDeltaTime);
            if (Vector2.Distance(transform.position, targetPosition) < 1f)
            {
                audio[2].Play(); // Play loop sound
                flung = true;
                rig.AddForce(direction * Mathf.Clamp(distance, 30f, 50f), ForceMode2D.Impulse);
            }

        }
        else if (!looped)
        {
            lineRenderer.SetPosition(1, transform.position);
            playerCharacter.eulerAngles = new Vector3(0, 0, rig.linearVelocity.x);
        }
        else if (looped && flung)
        {
            if (dead)
            {
                playerCharacter.eulerAngles += new Vector3(0, 0, 3600 * Time.fixedDeltaTime);
            }
            else
            {
                playerCharacter.eulerAngles += new Vector3(0, 0, 720 * Time.fixedDeltaTime);
            }
        }
        if (isGrounded() && !looped)
        {
            looped = false; // Reset loop state after landing
            animator.SetBool("Looped", false);
        }
        if (dead)
        {
            playerCharacter.eulerAngles += new Vector3(0, 0, 3600 * Time.fixedDeltaTime);
        }
    }

    bool isGrounded()
    {
        if (dead)
        {
            return false; // If dead, do not check for ground
        }
        Collider2D[] colliders = Physics2D.OverlapBoxAll((Vector2)transform.position + boxOffset, boxSize, 0f, ground);
        foreach (var collider in colliders)
        {
            if (collider.gameObject != gameObject)
            {
                return true;

            }
        }
        return false;
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube((Vector2)transform.position + boxOffset, boxSize);
    }

    public void addVel(Vector2 vel)
    {
        speed += vel.x;
        rig.linearVelocity = new Vector2(rig.linearVelocity.x, vel.y);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Death"))
        {
            audio[2].Play(); // Play start sound
            dead = true;
            transition.LoadScene = true; // Enable scene loading
            transition.closed = true; // Trigger transition effect
            animator.SetBool("Dead", true); // Set dead animation
            animator.SetBool("Running", false); // Stop running animation
            animator.SetBool("Looped", false); // Stop looping animation
            animator.SetBool("Jumping", false); // Stop jumping animation

            rig.linearVelocity = new Vector2(Random.Range(-15f, 15f), 12); // Stop movement on death
        }
        else if (other.CompareTag("Finish") && !dead)
        {
            audio[0].Play(); // Play finish sound
            animator.SetBool("Running", false); // Stop running animation
            animator.SetBool("Looped", true); // Stop looping animation
            animator.SetBool("Jumping", false); // Stop jumping animation
            dead = true; // Set dead state to true
            transition.LoadScene = true; // Enable scene loading
            transition.scene = nextScene; // Set the next scene to load
            transition.closed = true; // Trigger transition effect
            looped = true;
            flung = true;
            addLoopVel(other.transform.position); // Set target position for looping
            this.gameObject.GetComponent<Collider2D>().enabled = false; // Disable player collider to prevent further interactions
            this.gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero; // Stop player movement
            this.gameObject.GetComponent<Rigidbody2D>().isKinematic = true; // Disable gravity to prevent falling

        }else if (other.CompareTag("Boss"))
        {
            if (!looped && !flung)
            {
                audio[2].Play(); // Play start sound
                dead = true;
                transition.LoadScene = true; // Enable scene loading
                transition.closed = true; // Trigger transition effect
                animator.SetBool("Dead", true); // Set dead animation
                animator.SetBool("Running", false); // Stop running animation
                animator.SetBool("Looped", false); // Stop looping animation
                animator.SetBool("Jumping", false); // Stop jumping animation
            }
            else
            {
                other.gameObject.GetComponent<Boss>().State = -1;
                other.gameObject.GetComponent<Boss>().health--;
            }

            rig.linearVelocity = new Vector2(Random.Range(-15f, 15f), 15); // Stop movement on death
        }
    }

}
