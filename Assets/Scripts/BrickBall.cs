using UnityEngine;

public class BrickBall : Brick
{
    public GameObject ballPrefab;
    public float launchSpeed = 8f;

    [Header("Ball Spawn Brick SFX")]
    public AudioClip spawnSound;
    [Range(0f, 1f)] public float spawnSoundVolume = 0.4f;
    [Range(0f, 1f)] public float spawnPitchVariation = 0.1f;

    public override void OnHit()
    {
        PlaySoundClip(spawnSound, spawnSoundVolume, spawnPitchVariation);

        base.OnHit(); // destroys the brick

        if (ballPrefab == null)
        {
            Debug.LogWarning("BrickBall: Ball prefab not assigned.");
            return;
        }

        GameObject newBall = Instantiate(ballPrefab, transform.position, Quaternion.identity);

        Vector2 direction = new Vector2(Random.Range(-0.5f, 0.5f), 1f).normalized;
        Vector2 velocity = direction * launchSpeed;

        BallController bc = newBall.GetComponent<BallController>();
        if (bc != null)
        {
            bc.InitializeFromBrick(velocity);
        }
    }
}
