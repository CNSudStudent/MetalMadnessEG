using UnityEngine;


public class Door : MonoBehaviour
{
    public GameObject Door1;
    public GameObject Door2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

     void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Door1.transform.position = new Vector2 (0, 0);
        }
    }
}
