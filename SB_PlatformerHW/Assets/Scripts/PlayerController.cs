using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    InputAction moveInput;

    public float speed;
    public float jumpForce;

    public Rigidbody2D playerBody;
    Vector2 inputForce;

    public Transform groundChecker;
    public float checkSize;
    public LayerMask groundLayer;

    //Death Wall Text Stuff
    [SerializeField] Canvas deathWallCanvas;

    bool onGround;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        deathWallCanvas.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        inputForce = moveInput.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        //moves player left and right
        playerBody.linearVelocityX = inputForce.x * speed;

        //allows player to jump by checking button press and if onGround = true
        if(inputForce.y > 0 && onGround)
        {
            playerBody.linearVelocityY = inputForce.y * jumpForce;
            onGround = false;
        }
        else
        {
            onGround = Physics2D.OverlapCircle(groundChecker.position, checkSize, groundLayer);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Death")) //When hitting death tag, level resets
        {
            //Debug.Log("Hitting death trigger");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (other.gameObject.CompareTag("Win")) //when hitting win tag, loads win scene
        {
            //Debug.Log("You're Winner");
            SceneManager.LoadScene("WinScene");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("DeathWallTrigger"))
        {
            //set Wall of Death slide joint to active
            Debug.Log("Wall of Death is coming!");
            StartCoroutine(DeathWallText());
            gameManager.ActivateDeathWall();
        }

        if (other.gameObject.CompareTag("Portal")) //changing the scene to next level
        {
            Debug.Log("I passed to the next level");
            gameManager.LoadNextLevel(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    IEnumerator DeathWallText()
    {
        deathWallCanvas.enabled = true;
        yield return new WaitForSeconds(2f);
        deathWallCanvas.enabled = false;
    }
}
