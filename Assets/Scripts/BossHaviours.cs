using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHaviours : MonoBehaviour
{
    public GameObject bullet;
    public Transform fireTran;
    private float timer = 0;
    public float timeShoot = 2;
    public Transform SpawnTran;
    private Rigidbody2D rd;

    [Header("Boss Bullet Range")]
    public float minRangeX = -8f;
    public float maxRangeX = 8f;

    [Header("Boss Hp")]
    public float BossMaxHp = 100;
    public float BossCurrentHp;
    public Slider BossHpSlider;
    public TMP_Text BossHpText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();
        BossCurrentHp = BossMaxHp;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.score >= 100)
        {
            BossHpSlider.gameObject.SetActive(true);
            transform.position = Vector2.Lerp(transform.position, new Vector2(SpawnTran.position.x, SpawnTran.position.y), 0.01f);
            timer += Time.deltaTime;
            
            if (timer >= 1)
            {
                Vector3 spawnPos = new Vector3(Random.Range(minRangeX, maxRangeX), transform.position.y, transform.position.z);
                Instantiate(bullet, spawnPos, Quaternion.identity);
                timer = 0;
            }
        }
        UpdateHpUI();


    }

    void UpdateHpUI()
    {
        BossHpText.text = BossCurrentHp + " / " + BossMaxHp;
        BossHpSlider.maxValue = BossMaxHp;
        BossHpSlider.value = BossCurrentHp;

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            BossCurrentHp -= 10;
            if (BossCurrentHp <= 0)
            {
                Destroy(gameObject);
                GameManager.instance.WinGame();
                BossHpSlider.gameObject.SetActive(false);
            }
            Destroy(collision.gameObject);
        }
        UpdateHpUI();
    }
}
