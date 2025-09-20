using System.Collections;
using TMPro;
using UnityEditor.U2D.Aseprite;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;

    public float speed = 5f;
    public Parallax parallax;
    [Header("Shooting")]
    public GameObject bullet;
    public GameObject bulletTran;
    [Header("Movement Limits")]
    public float minX = -7f;
    public float maxX = 7f;
    
    
     private Animator animator;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
            audioManager.instance.PlayFire();
        }

        
    }

    void Shoot()
    {
        Instantiate(bullet, bulletTran.transform.position, bulletTran.transform.rotation);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstracle"))
        {
            var shield = GameManager.instance.shield;
            if (shield.activeSelf)
            {
                shield.SetActive(false);
                Destroy(collision.gameObject);
                return;
            }
            GameManager.instance.hitDame();
            StartCoroutine(hitDameAnim());
            audioManager.instance.PlayHit();
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("shieldBuff"))
        {
            Debug.Log("Shield Activated");
            Destroy(collision.gameObject);
            StartCoroutine(GameManager.instance.ActiveShield());

        }
        else if (collision.gameObject.CompareTag("SpeedBuff"))
        {
            StartCoroutine(parallax.SpeedUp());
            GameManager.instance.AddScore(50);
            Destroy(collision.gameObject);

        }
        else if (collision.gameObject.CompareTag("Gas"))
        {
            GameManager.instance.FillGas(30);
            Destroy(collision.gameObject);
        }
    }

    public IEnumerator hitDameAnim()
    {
        
        animator.SetBool("isHit", true);
        yield return new WaitForSeconds(3);
        animator.SetBool("isHit", false);
    }
    
}
