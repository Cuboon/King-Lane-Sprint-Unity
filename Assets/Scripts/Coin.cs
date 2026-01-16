using UnityEngine;

public class Coin : Pickup
{
    [SerializeField] int scoreValue = 100;

    ScoreSystem scoreSystem;

    public void init(ScoreSystem scoreSystem)
    {
        this.scoreSystem = scoreSystem;
    }
    protected override void OnPickup()
    {
        scoreSystem.AddScore(scoreValue);
        // Here you could add code to increase the player's score
    }
}
