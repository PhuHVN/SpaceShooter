using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 15f;
    public float lifeTime = 5f;
    public float index ;
    private Transform bulletRo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (index == 0)
        {
            rb.linearVelocity = Vector3.up * speed;
        }
        else if (index == 1) {
            rb.linearVelocity = Vector3.down * speed;
           
        }

        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstracle"))
        {
            
            Destroy(collision.gameObject);
            Destroy(gameObject);
            audioManager.instance.PlayHit();

        }
    }
    private void Update()
    {
       if(transform.position.y >= 6 || transform.position.y <= -6)
        {
            Destroy(gameObject);
        }
    }
}
