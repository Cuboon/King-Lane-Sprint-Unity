using UnityEngine;

public class Apple : Pickup
{
    [SerializeField] float adjustSpeedAmount = 3f;

    ChunkGeneration levelGen;

    public void init(ChunkGeneration levelGen)
    {
        this.levelGen = levelGen;
    }

    protected override void OnPickup()
    {
        levelGen.changeMoveSpeed(adjustSpeedAmount);
        // Here you could add code to increase the player's health
    }
}
