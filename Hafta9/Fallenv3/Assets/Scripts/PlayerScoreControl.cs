using System;
using TMPro;
using UnityEngine;

public class PlayerScoreControl : MonoBehaviour
{
    public static PlayerScoreControl Instance { get; private set; }
    int actualScore;
    public TMP_Text scoreText;
    public float time;
    public TMP_Text timeText;
    public GameObject panel;
    bool isGameOver;
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
        // DontDestroyOnLoad(gameObject);
        Time.timeScale = 1.0f;

    }

    private void Start()
    {
        panel.SetActive(false);
        actualScore = PlayerPrefs.GetInt("skor");
        scoreText.text = $"Skor: {actualScore}";
    }
    private void Update()
    {
        if (isGameOver) return;
        time -= Time.deltaTime;
        timeText.text = $"Zaman: {Convert.ToInt32(time)}";
        if(time <= 0 || actualScore < 0)
        {
            isGameOver = true;
            panel.SetActive(true);
            Time.timeScale = 0f;
        }
        if(Input.GetKeyDown(KeyCode.V))
        {
            PlayerPrefs.DeleteAll();
            actualScore = 0;
            scoreText.text = $"Skor: {actualScore}";
        }
    }
    public void AddScore(int score)
    {
        actualScore += score;
        PlayerPrefs.SetInt("skor", actualScore);
        scoreText.text = $"Skor: {actualScore}";
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        /*if(collision.gameObject.CompareTag("Circle"))
        {
            actualScore += CircleScoreControl.circleScoreValue;
            PlayerPrefs.SetInt("skor", actualScore);
            scoreText.text = $"Skor: {actualScore}";
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Square"))
        {
            actualScore += SquareScoreControl.squareScoreValue;
            PlayerPrefs.SetInt("skor", actualScore);
            scoreText.text = $"Skor: {actualScore}";
            Destroy(collision.gameObject);

        }
        if (collision.gameObject.CompareTag("Triangle"))
        {
            actualScore += TriangleScoreControl.trianglecoreValue;
            PlayerPrefs.SetInt("skor", actualScore);
            scoreText.text = $"Skor: {actualScore}";
            Destroy(collision.gameObject);

        }*/
        if(collision.gameObject.TryGetComponent(out ShapeScoreControl shape))
        {
            AddScore(shape.scoreValue);
            Destroy(collision.gameObject);
        }
    }
}
