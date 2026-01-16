using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } // Singleton instance

    [SerializeField] PlayerControl playerControl;
    [SerializeField] TMP_Text timeText;
    [SerializeField] GameObject gameOverText;
    [SerializeField] float startingTime = 10f;

    float timeRemaining;
    bool gameOver = false;

    public bool GameOver => gameOver;

    private void OnDestroy()
    {
        Debug.Log("GameManager destroyed.");
    }

    void Start()
    {
        timeRemaining = startingTime;
    }

    void Update()
    {
        CountDown();
    }

    public void AddTime(float addAmount)
    {
        timeRemaining += addAmount;
    }

    public bool ReturnGameOver()
    {
        return gameOver;
    }

    void CountDown()
    {
        if (gameOver) return;
        timeRemaining -= Time.deltaTime;
        timeText.text = timeRemaining.ToString("F1");

        if (timeRemaining <= 0f)
        {
            PlayerGameOver();
        }
    }

    void PlayerGameOver()
    {
        gameOver = true;
        playerControl.enabled = false;
        gameOverText.SetActive(true);
        Time.timeScale = 0.1f; // Pause the game
    }
}
