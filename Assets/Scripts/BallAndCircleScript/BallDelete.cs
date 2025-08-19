using UnityEngine;

public class BallDelete : MonoBehaviour
{
    [Header("Particle Settings")]
    [SerializeField] private ParticleSystem destroyParticlesPrefab;

    private PlayerProgress playerProgress;
    private BallSpawner ballSpawner;

    private void Start()
    {
        playerProgress = FindObjectOfType<PlayerProgress>();
        ballSpawner = FindObjectOfType<BallSpawner>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            BouncingBall ball = collision.GetComponent<BouncingBall>();
            SoundManager.Instance.PlayBallDestroySound();
            float ballValue = ball != null ? ball.GetBallValue() : playerProgress.CurrentBallProfit;

            SpawnParticles(collision.transform.position, ball.GetColor());
            Destroy(collision.gameObject);

            if (ballSpawner != null)
            {
                ballSpawner.currentBalls += 1;
                ballSpawner.UpdateBallsCounter();
                ballSpawner.RemoveBall(collision.gameObject);
            }

            if (playerProgress != null)
            {
                playerProgress.AddReward(ballValue, 10);
            }
        }
    }

    private void SpawnParticles(Vector3 position, Color particleColor)
    {
        if (destroyParticlesPrefab == null) return;

        ParticleSystem particles = Instantiate(destroyParticlesPrefab, position, Quaternion.identity);
        ParticleSystem.MainModule main = particles.main;
        main.startColor = particleColor;
        particles.Play();
        Destroy(particles.gameObject, main.duration);
    }
}