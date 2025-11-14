using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallController : MonoBehaviour
{
    private GameManager gameManager;

    public float launchSpeed = 10f;
    public float verticalOffsetAbovePaddle = 0.33f;
    public float fallThresholdY = -12f;

    public AudioSource audioSource;
    public AudioClip paddleHitClip;
    public AudioClip ballFallClip;
    [Range(0f, 1f)]
    public float sfxVolume = 0.7f;

    private Rigidbody2D rb;
    private bool isLaunched = false;
    private GameObject paddle;

    private bool ignorePaddlePosition = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    void Start()
    {
        gameManager = GameManager.Instance;
        if (gameManager == null)
            Debug.LogError("GameManager not found!");

        paddle = GameObject.FindGameObjectWithTag("Paddle");
        if (paddle == null)
        {
            Debug.LogError("Paddle not found! Make sure it has the 'Paddle' tag.");
            return;
        }

        SetRandomBrightColor();

        if (!ignorePaddlePosition)
        {
            ResetBall();
        }
    }

    void Update()
    {
        // Immediately stop playing audio if muted
        if (gameManager != null && gameManager.isMuted)
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }

        if (!isLaunched && !ignorePaddlePosition)
        {
            transform.position = new Vector2(
                paddle.transform.position.x,
                paddle.transform.position.y + verticalOffsetAbovePaddle
            );
        }

        if (!isLaunched && Input.GetKeyDown(KeyCode.Space))
        {
            LaunchBall();
        }

        if (isLaunched && transform.position.y < fallThresholdY)
        {
            GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");

            if (balls.Length > 1)
            {
                // More than one ball: play sound detached then destroy
                PlayOneShotSoundDetached(ballFallClip, sfxVolume);
                Destroy(gameObject);
            }
            else
            {
                PlayOneShotSoundDetached(ballFallClip, sfxVolume);

                if (gameManager != null && !gameManager.isGameOver)
                {
                    gameManager.LoseLife();

                    if (!gameManager.isGameOver)
                    {
                        ResetBall();
                    }
                    else
                    {
                        Destroy(gameObject); // Game over: no reset
                    }
                }
            }
        }

        if (isLaunched)
        {
            Vector2 velocity = rb.linearVelocity;
            float speed = velocity.magnitude;

            Vector2 corrected = EnforceMinVertical(velocity.normalized) * speed;

            if (Vector2.Angle(velocity, corrected) > 1f)
            {
                rb.linearVelocity = corrected;
            }
        }
    }

    void LaunchBall()
    {
        rb.linearVelocity = Vector2.up * launchSpeed;
        isLaunched = true;
    }

    void ResetBall()
    {
        isLaunched = false;
        ignorePaddlePosition = false;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        transform.position = new Vector2(
            paddle.transform.position.x,
            paddle.transform.position.y + verticalOffsetAbovePaddle
        );
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            Vector3 paddlePos = collision.transform.position;
            Vector3 ballPos = transform.position;

            float difference = ballPos.x - paddlePos.x;
            float maxOffset = 1.5f;
            float normalizedOffset = Mathf.Clamp(difference / maxOffset, -1f, 1f);

            Vector2 newDir = new Vector2(normalizedOffset, 1f).normalized;
            rb.linearVelocity = EnforceMinVertical(newDir) * launchSpeed;

            // Play paddle hit sound with small pitch variation if not muted
            if (paddleHitClip != null && audioSource != null && gameManager != null && !gameManager.isMuted)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(paddleHitClip, sfxVolume);
            }
        }
    }

    Vector2 EnforceMinVertical(Vector2 direction)
    {
        const float minVertical = 0.3f;
        if (Mathf.Abs(direction.y) < minVertical)
        {
            direction.y = Mathf.Sign(direction.y == 0f ? 1f : direction.y) * minVertical;
            direction = direction.normalized;
        }
        return direction;
    }

    public void InitializeFromBrick(Vector2 velocity)
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        ignorePaddlePosition = true;
        isLaunched = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.linearVelocity = velocity;
    }

    void SetRandomBrightColor()
    {
        Color brightColor = Color.HSVToRGB(Random.value, 1f, 1f);
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = brightColor;
        }
    }

    // Helper method to play sound on a detached temp GameObject so it won't be cut off when this ball is destroyed
    void PlayOneShotSoundDetached(AudioClip clip, float volume = 1f)
    {
        if (clip == null || (gameManager != null && gameManager.isMuted)) return;

        GameObject tempGO = new GameObject("TempAudio");
        AudioSource aSource = tempGO.AddComponent<AudioSource>();
        aSource.clip = clip;
        aSource.volume = volume;
        aSource.Play();
        Destroy(tempGO, clip.length);
    }
}
