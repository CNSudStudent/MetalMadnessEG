using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public Rigidbody2D rb2D;
    public Rigidbody2D blockrb;
    //public Rigidbody2D blockrb2;
    public float move;
    public float jump;
    public bool isjumping;
    public GameObject player;
    public GameObject Level1;
    public GameObject Level2;
    public GameObject Level3;
    public GameObject Level4;
    public GameObject Level5;
    public GameObject Level6;
    public GameObject Level7;


    // --- Magnet system ---
    private bool isSticking = false;
    private Transform stickTarget;
    public float stickOffset = 0.05f;
    private float stickYPos;

    public Vector2 respawnPoint;
   // public Vector2 startingPoint;

    void Start()
    {
        Level1.SetActive(true);
        Level2.SetActive(false);
        Level3.SetActive(false);
        Level4.SetActive(false);
        Level5.SetActive(false);
        Level6.SetActive(false);
        Level7.SetActive(false);


        rb2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
          //startingPoint=respawnPoint;
    }

    void FixedUpdate()
    {
        move = Input.GetAxisRaw("Horizontal");

        if (!isSticking)
        {
            rb2D.linearVelocity = new Vector2(move * speed, rb2D.linearVelocity.y);
            if (rb2D.linearVelocity.x < 0)
            {
                Vector3 newDirection = transform.localScale;
                newDirection.x = -0.1f;
                transform.localScale = newDirection;
            }
            else
            {
                Vector3 newDirection = transform.localScale;
                newDirection.x = 0.1f;
                transform.localScale = newDirection;
            }
        }
        else
        {
            // Horizontal movement while sticking
            rb2D.linearVelocity = new Vector2(move * speed, 0);

            // Clamp Y so player stays under the magnet
            if (rb2D.position.y > stickYPos)
            {
                rb2D.position = new Vector2(rb2D.position.x, stickYPos);
            }

            
        }
    }

    void Update()
    {
        if (!isSticking)
        {
            if (Input.GetKeyDown(KeyCode.W) && !isjumping)
            {
                rb2D.AddForce(new Vector2(rb2D.linearVelocity.x, jump * 10));
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                DetachFromMagnet();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Platform") || other.gameObject.CompareTag("Fall"))
        {
            isjumping = false;
            //rb2D.AddForce(new Vector2(rb2D.linearVelocity.x, jump * 10));
        }
        if (other.gameObject.CompareTag("Exit"))
        {
            Level1.SetActive(false);
            Level2.SetActive(true);
            respawnPoint = other.transform.position;
        }

        if (other.gameObject.CompareTag("Exit2"))
        {
            Level2.SetActive(false);
            Level3.SetActive(true);
            respawnPoint = other.transform.position;
        }

        if (other.gameObject.CompareTag("Exit3"))
        {
            Level3.SetActive(false);
            Level4.SetActive(true);
            respawnPoint = other.transform.position;
        }

        if (other.gameObject.CompareTag("Exit4"))
        {
            Level4.SetActive(false);
            Level5.SetActive(true);
            respawnPoint = other.transform.position;
        }

        if (other.gameObject.CompareTag("Exit5"))
        {
            Level5.SetActive(false);
            Level6.SetActive(true);
            respawnPoint = other.transform.position;
        }

        if (other.gameObject.CompareTag("Exit6"))
        {
            Level6.SetActive(false);
            Level7.SetActive(true);
            respawnPoint = other.transform.position;
        }

        if (other.gameObject.CompareTag("Exit7"))
        {
            SceneManager.LoadScene(2);
        }

        if (other.gameObject.CompareTag("Exit9"))
        {
            SceneManager.LoadScene(0);
        }

        if (other.gameObject.CompareTag("Danger"))
        {
            player.transform.position = respawnPoint;
        }

        if (other.gameObject.CompareTag("Fall"))
        {
            Invoke("EnableRigidbody", 1f);
        }

        //if (other.gameObject.CompareTag("Fall2"))
        //{
            //Invoke("EnableRigidbody", 2f);
        //}

        // --- Magnet detection ---
        if (other.gameObject.CompareTag("Magnet"))
        {
            ContactPoint2D contact = other.contacts[0];
            if (Vector2.Dot(contact.normal, Vector2.down) > 0.5f) // hit from below
            {
                AttachToMagnet(other.transform, other.collider);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Platform") || other.gameObject.CompareTag("Fall"))
        {
            isjumping = true;
        }

        // Automatically restore gravity if leaving a magnet
        if (other.gameObject.CompareTag("Magnet"))
        {
            DetachFromMagnet();
        }
    }

    public void EnableRigidbody()
    {
        blockrb.constraints = ~RigidbodyConstraints2D.FreezeRotation;
        blockrb.constraints = ~RigidbodyConstraints2D.FreezePosition;
        //blockrb2.constraints = ~RigidbodyConstraints2D.FreezeRotation;
        //blockrb2.constraints = ~RigidbodyConstraints2D.FreezePosition;
        print("unfreeze");
    }

    // --- Magnet helpers ---
    void AttachToMagnet(Transform target, Collider2D col)
    {
        isSticking = true;
        stickTarget = target;

        float bottomY = col.bounds.min.y;
        stickYPos = bottomY - stickOffset;

        rb2D.gravityScale = 0;
        rb2D.linearVelocity = Vector2.zero;
    }

    void DetachFromMagnet()
    {
        isSticking = false;
        isjumping = true;
        stickTarget = null;
        rb2D.gravityScale = 2;
    }
}


 