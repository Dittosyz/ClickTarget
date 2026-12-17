using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject targetPerfab;
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public GameObject gameOverText;
    public GameObject restartButton;
    
    int score = 0;
    float timeRemaining = 30f;

    bool gameOver = false;

    void Start()
    {
        UpdateScore();
        UpdateTimer();
        SpawnTarget();
    }

    void Update()
    {
        if (gameOver == true)
        {
            return;
        }

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            gameOver = true;

            gameOverText.SetActive(true);
            restartButton.SetActive(true);

            GameObject target = GameObject.FindGameObjectWithTag("Target");

            if(target != null)
            {
                Destroy(target);
            }
        }

        UpdateTimer();
    }

    public void AddScore()
    {
        if (gameOver == true)
        {
            return;
        }

        score = score + 1;
        UpdateScore();
        SpawnTarget();
    }

    void UpdateTimer()
    {
        timerText.text = "time: " + Mathf.CeilToInt(timeRemaining);
    }

    void UpdateScore()
    {
        scoreText.text = "score: " + score;
    }

    public void SpawnTarget()
    {
        float x = Random.Range(-7f, 7f);
        float y = Random.Range(-3f, 3f);

        Vector3  vitri = new Vector3(x, y, 0);

        Instantiate(targetPerfab, vitri, Quaternion.identity);
    }

    public void RestartGame()
    {
        score = 0;
        timeRemaining = 30f;
        gameOver = false;

        UpdateScore();
        UpdateTimer();

        gameOverText.SetActive(false);
        restartButton.SetActive(false);

        SpawnTarget();
    }

}
