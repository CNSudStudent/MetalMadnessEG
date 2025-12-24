using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class PlayerMoveBoss : MonoBehaviour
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


    // --- Magnet system ---
    private bool isSticking = false;
    private Transform stickTarget;
    public float stickOffset = 0.05f;
    private float stickYPos;

    public Transform respawnPoint;
    public Transform startingPoint;

    void Start()
    {
        Level1.SetActive(true);


        rb2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        respawnPoint = startingPoint;
    }

    void FixedUpdate()
    {
        move = Input.GetAxisRaw("Horizontal");

        if (!isSticking)
        {
            rb2D.linearVelocity = new Vector2(move * speed, rb2D.linearVelocity.y);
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
        if (other.gameObject.CompareTag("Exit8"))
        {
            SceneManager.LoadScene(3);
        }


        if (other.gameObject.CompareTag("Danger"))
        {
            player.transform.position = respawnPoint.position;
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
