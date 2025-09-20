using System.Collections;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private Animator _animator;

    [Header("Score")]
    public int score;
    public TMP_Text scoreText;
    public int scoreRate = 10;
    private float timer;

    [Header("GameState")]
    public GameObject windowStateLoss;
    public GameObject windowStateWin;


    [Header("Gas Bar")]
    public Slider gasSlider;
    public float gas = 100f;
    public float gasDepletionRate = 5f; // Gas depletion rate per second
    public float gasCurrent;
    public TMP_Text gasText;

    [Header("Life System")]
    public int life = 3;
    public TMP_Text lifeText;

    [Header("Collect Item")]
    public GameObject shield;


    public GameObject player;
    public GameObject obstancleO;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
        UpdateScoreUI();
        gasCurrent = gas;
        UpdateGasUI();
        UpdateLifeUI();
        
    }


    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            AddScore(scoreRate);
            timer = 0f;
        }
        DepleteGas();
        BossState();
    }

    void UpdateScoreUI()
    {
        scoreText.text = score.ToString();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    void UpdateGasUI()
    {
        gasText.text = Mathf.RoundToInt(gasCurrent).ToString() + "/ " + gas;
        gasSlider.maxValue = gas;
        gasSlider.value = gasCurrent;
    }

    void DepleteGas()
    {
        gasCurrent -= gasDepletionRate * Time.deltaTime;
        if (gasCurrent <= 0)
        {
            gasCurrent = 0;
            
            GameOver();
            

        }
        UpdateGasUI();
    }
    public void FillGas(float amount)
    {
        gasCurrent += amount;
        if (gasCurrent > gas)
        {
            gasCurrent = gas;
        }
        UpdateGasUI();
    }

    void UpdateLifeUI()
    {
        lifeText.text = "x " + life.ToString();
    }

    public void hitDame()
    {
        
        life--;
        UpdateLifeUI();
        if (life <= 0)
        {
            GameOver();
        }
    }

    
    public IEnumerator ActiveShield()
    {
        shield.SetActive(true);
        yield return new WaitForSeconds(5);
        shield.SetActive(false);
    }

    public void GameOver()
    {
        
        windowStateLoss.SetActive(true);  
        audioManager.instance.PlayLoss();
        Time.timeScale = 0;
    }

    public void RetryGame()
    {
        SceneManager.LoadScene("BaseGame");
        Time.timeScale = 1;
    }

    void BossState()
    {
        if (score >= 100)
        {
            obstancleO.SetActive(false);
        }

    }
    public void WinGame()
    {
        windowStateWin.SetActive(true);
        audioManager.instance.PlayWin();
        Time.timeScale = 0;
    }
}
