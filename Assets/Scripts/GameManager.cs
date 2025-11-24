using System;
using TMPro;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public int health = 100;
    public bool isGameOver = false;
    public GameObject player;
    public static GameManager Instance;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI hpText;

    private void Awake()
    {
        // Enforce Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Keep alive across scenes
    }

    private void Start()
    {
        UpdateScore();
        UpdateHP();
        InitialSetup();
    }

    private void InitialSetup()
    {
        player = GameObject.FindWithTag("Player");
        GameObject hp = GameObject.FindGameObjectWithTag("hpText");
        GameObject score = GameObject.FindGameObjectWithTag("scoreText");
        scoreText = score.GetComponent<TextMeshProUGUI>();
        hpText = hp.GetComponent<TextMeshProUGUI>();

    }


    // Update is called once per frame
    void Update()
    {
        if (isGameOver)
        {
            EndGame();
        }

        if(player == null)
        {
            player = GameObject.FindWithTag("Player");
        }
        if(scoreText == null)
        {
            GameObject score = GameObject.FindGameObjectWithTag("scoreText");
            scoreText = score.GetComponent<TextMeshProUGUI>();
            UpdateScore();
        }
        if(hpText == null)
        {
            GameObject hp = GameObject.FindGameObjectWithTag("hpText");
            hpText = hp.GetComponent<TextMeshProUGUI>();
            UpdateHP();
        }
        if(health <= 0)
        {
            isGameOver = true;
        }

    }

    void EndGame()
    {
        isGameOver = false;
        score = 0;
        health = 100;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IncreaseScore(int value)
    {
        score += value;
        UpdateScore();
        UpdateHP();
    }
    private void UpdateScore()
    {
        scoreText.text = score.ToString();
    }

    private void UpdateHP()
    {
        hpText.text = health.ToString();
    }

    public void ReduceHP(int value)
    {
        health -= value;
        UpdateHP();
        if (health <= 0)
        {
            isGameOver = true;
        }
    }
    //private void OnLevelWasLoaded(int level = 0)
    //{
    //    isGameOver = false;
    //    score = 0;
    //    player = GameObject.FindWithTag("Player");
    //}
}

