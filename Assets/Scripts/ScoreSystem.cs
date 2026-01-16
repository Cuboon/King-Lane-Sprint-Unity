using UnityEngine;
using TMPro;

public class ScoreSystem : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] TMP_Text scoreText;

    private int score = 0;

    public void AddScore(int points)
    {
        if (gameManager.GameOver)
        {
            return;
        }
        score += points;
        scoreText.text = score.ToString();
    }
}
