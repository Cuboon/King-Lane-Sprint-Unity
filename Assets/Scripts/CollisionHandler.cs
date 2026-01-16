using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float resetDelay = 1f;
    [SerializeField] float adjustSpeedAmount = -2f;

    const string hitTrigger = "Hit";
    float cooldownTimer = 0f;

    ChunkGeneration levelGen;

    void Start()
    {
        levelGen = FindFirstObjectByType<ChunkGeneration>();
    }

    void Update()
    {
        cooldownTimer += Time.deltaTime;
    }

    void OnCollisionEnter(Collision other)
    {
        if (cooldownTimer < resetDelay) return;

        levelGen.changeMoveSpeed(adjustSpeedAmount);
        animator.SetTrigger(hitTrigger);
        cooldownTimer = 0f;
    }
}
