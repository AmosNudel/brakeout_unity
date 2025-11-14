using UnityEngine;

public class BrickGrow : Brick
{
    public float growAmount = 0.25f;
    public float duration = 10f;

    [Header("Grow Brick SFX")]
    public AudioClip growSound;
    [Range(0f, 1f)] public float growSoundVolume = 0.4f;
    [Range(0f, 1f)] public float growPitchVariation = 0.1f;

    public override void OnHit()
    {
        PlaySoundClip(growSound, growSoundVolume, growPitchVariation);

        base.OnHit();  // destroys the brick

        GameObject paddle = GameObject.FindGameObjectWithTag("Paddle");
        if (paddle != null)
        {
            PaddleGrow grow = paddle.GetComponent<PaddleGrow>();
            if (grow != null)
            {
                grow.ApplyGrow(growAmount, duration);
            }
        }
    }
}
