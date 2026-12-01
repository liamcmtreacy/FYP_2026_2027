using UnityEngine;
public class PlayerController : MonoBehaviour
{
    // how fast Hank moves
    public float speed = 10f;

    // how high Hank can jump
    public float jumpHeight = 14f; // made higher with taller model

    // gravity pulling Hank down
    public float gravity = -9.81f;

    // how sensitive the mouse is
    public float mouseSensitivity = 0.4f;

    // where Hank goes if he touches the floor
    public Transform spawnPoint;

    // keeps track of Hank falling
    private float verticalVelocity;

    // gets the Character Controller
    private CharacterController controller;

    // keeps track of looking up and down
    private float cameraRotation = 0f;

    // This stores the camera that follows behind Hank.
    public Transform playerCamera;

    // NEW ADDITIONS 
    // These are for enemy knockback
    public float knockbackForce = 8f; 

    // how fast you recover from the KNOCKBACK
    public float knockbackRecovery = 10f; 

    public float damageCooldown = 1f;

    //KNOCKBACK MOVEMENT
    private Vector3 knockbackVelocity; // Knockback Movement

    private float nextDamageTime; 

    private PlayerHealthManager playerHealth; // from playerHealthmanaegr scipt i made

    // new addition (good for game feel)
    public float fallDeathHeight = -30f; // how far Hank can fall before dying
    private bool hasFallen = false; // stops the death trigger happening repeatedly


    void Start()
    {
        // gets the Character Controller attached to Hank
        controller = GetComponent<CharacterController>();
        playerHealth = GetComponentInChildren<PlayerHealthManager>();

        // makes sure the Character Controller is turned on
        controller.enabled = true;

        //Puts Hank at the spawn point when the game starts
        if (spawnPoint != null)
        {
        controller.enabled = false;
        transform.position = spawnPoint.position;
        transform.rotation = spawnPoint.rotation;
        controller.enabled = true;
        }

        // locks the mouse to the middle of the screen
        Cursor.lockState = CursorLockMode.None;

        // Finds Main Camera underneath Player if it hasn't been// assigned in the Inspector.
        if (playerCamera == null)
        {
            Camera childCamera = GetComponentInChildren<Camera>();

            if (childCamera != null)
            {
                playerCamera = childCamera.transform;
            }
        }
    }


    void Update()
    {
        //MOVEMENT FOR HANK

        // makes sure the Character Controller is active
        //if (!controller.enabled)
        //{
            //controller.enabled = true;
        //}

        // gets WASD movement
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // moves Hank forwards, backwards and sideways
        // moves Hank forwards, backwards and sideways
        Vector3 movement = transform.right * x + transform.forward * z;

        // stops Hank moving faster diagonally
        movement = Vector3.ClampMagnitude(movement, 1f); // weirdly kept running into this issue
        //JUMPING

        // checks if Hank is standing on something
        if (controller.isGrounded)
        {
            // keeps Hank on the ground
            if (verticalVelocity < 0f)
            {
                verticalVelocity = -1f; // 2 caused issues so changed to 1
            }

            // Space makes Hank jump
            if (Input.GetKeyDown(KeyCode.Space))
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
        else
        {
            // gravity pulls Hank down while he is in the air
            verticalVelocity += gravity * Time.deltaTime;
        }


        //APPLY MOVEMENT
        Vector3 finalMovement = movement * speed;

        // Adds KNOCKBACK Movement
        knockbackVelocity = Vector3.MoveTowards(knockbackVelocity, Vector3.zero,knockbackRecovery * Time.deltaTime);

        finalMovement += knockbackVelocity;

        // Adds jumping/falling to the movement
        finalMovement.y = verticalVelocity;

        // moves Hank
        controller.Move(finalMovement * Time.deltaTime);

        // The mouse rotates Hank left and right, and rotates the
        // child camera up and down.
        // MOUSE FOLLOWING/TRACKING


        // REMOVED MOUSE MOVEMENT, TOO ANNOYING!!!!
        // READDING MOUSE MOVEMENT CUS ITS ALSO ANNOYING NOT HAVING IT mouse movement for Hank
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);

        // checks if Hank has fallen into a pit
    if (!hasFallen && transform.position.y < fallDeathHeight)
    {
    hasFallen = true; // stops the fall death from triggering again

    if (playerHealth != null)
    {
        playerHealth.TakeDamage(999f); // instantly KILLS  Hank and shows Game Over
    }

    return; // stops player movement
    }
    }


    //SPAWN RETURN

        // ENEMY COLLISION

    
// ENEMY COLLISION
void OnControllerColliderHit(ControllerColliderHit hit) // HAD TO REWRITE WITH THE SHOOTER ENEMY NOW BEING ABLE TO BE KILLED
{
    // Looks for both types of enemy
    Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
    shootTargetsAtPlayer shooter = hit.collider.GetComponentInParent<shootTargetsAtPlayer>();
    // Checks if Hank hit either type of enemy
    if (enemy != null || shooter != null)
    {
        // Checks if Hank is falling onto the enemy
        if (verticalVelocity < 0f && hit.normal.y > 0.5f)
        {
            // Defeats the normal enemy
            if (enemy != null)
            {
                enemy.Defeat();
            }

            // Defeats the shooting enemy
            else if (shooter != null)
            {
                shooter.Defeat();
            }

            // Makes Hank bounce after defeating the enemy
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        else if (Time.time >= nextDamageTime)
        {
            // Hank takes damage
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1f);
            }

            // Gets the position of whichever enemy Hank hit
            Vector3 enemyPosition;

            if (enemy != null)
            {
                enemyPosition = enemy.transform.position;
            }
            else
            {
                enemyPosition = shooter.transform.position;
            }

                // Calculates knockback direction
                Vector3 knockbackDirection =transform.position - enemyPosition;

                knockbackDirection.y = 0f;

                knockbackDirection.Normalize();

                // Pushes Hank away from the enemy
                knockbackVelocity = knockbackDirection * knockbackForce;

                //Sets damage cooldown
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }
    // RESPAWN HANK (caused many problems)
    public void Respawn()
    {
        // checks that the spawn point exists
        if (spawnPoint == null)
        {
            Debug.LogWarning("SpawnPoint has not been assigned!");
            return;
        }

        // stops the Character Controller while moving Hank
        controller.enabled = false;

        // moves Hank back to the spawn point
        transform.position = spawnPoint.position;
        transform.rotation = spawnPoint.rotation;
        verticalVelocity = 0f;
        hasFallen = false; // so I didnt know for a LONG TIME, so I added this line so you can die frm falling again

        // turns the controller back on
        controller.enabled = true;
    }
}