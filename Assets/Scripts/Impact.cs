using UnityEngine;
using Unity.Cinemachine;

public class Impact : MonoBehaviour
{
    [SerializeField] float shakePower = 10f;
    [SerializeField] ParticleSystem collisionParticles;
    [SerializeField] AudioSource boulderSound;
    [SerializeField] float impactCooldown = 1f;

    CinemachineImpulseSource impulseSource;

    float cooldownTimer = 0f;

    void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (cooldownTimer < impactCooldown) return;
        ImpulseImpact();
        collisionFX(other);
        cooldownTimer = 0f;
    }

    private void ImpulseImpact()
    {
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        float shakeintensity = (1f / distance) * shakePower;
        shakeintensity = Mathf.Min(shakeintensity, 1f);
        // Trigger the impulse when a collision occurs
        impulseSource.GenerateImpulse(shakeintensity);
    }

    void collisionFX(Collision other)
    {
        ContactPoint contactPoint = other.contacts[0];
        collisionParticles.transform.position = contactPoint.point;
        collisionParticles.Play();
        boulderSound.Play();
    }

    // Update is called once per frame
    void Update()
    {
        cooldownTimer += Time.deltaTime;
    }
}
