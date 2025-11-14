using System.Collections;
using UnityEngine;

public class Brick : MonoBehaviour
{
    public int hitPoints = 1;
    public AudioClip hitSound;
    public float pitchVariation = 0.1f;
    private bool isBeingDestroyed = false;


    private Animator animator;


    private void Awake()
    {
        animator = GetComponent<Animator>();
        GameManager.Instance?.RegisterBrick(this);
    }

    private void OnDestroy()
    {
        GameManager.Instance?.UnregisterBrick(this);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isBeingDestroyed) return; 

        if (collision.gameObject.CompareTag("Ball"))
        {
            PlayHitSound();
            hitPoints--;

            if (hitPoints <= 0)
            {
                isBeingDestroyed = true; 
                OnHit();
            }
        }
    }


    public virtual void OnHit()
    {
        GameManager.Instance.AddScoreWithCombo(20);  // base 20 points + combo

        // Disable collider to prevent further collisions
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        if (animator != null)
        {
            animator.SetTrigger("Destroy");
            StartCoroutine(DestroyAfterAnimation());
        }
        else
        {
            Destroy(gameObject);
        }
    }


    private IEnumerator DestroyAfterAnimation()
    {
        // Adjust this time to match your animation length
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }

    protected void PlaySoundClip(AudioClip clip, float volume = 0.4f, float pitchVar = 0.1f)
    {
        if (clip == null) return;
        if (GameManager.Instance != null && GameManager.Instance.isMuted) return;

        GameObject tempGO = new GameObject("TempSound");
        tempGO.transform.position = transform.position;

        AudioSource aSource = tempGO.AddComponent<AudioSource>();
        aSource.clip = clip;
        aSource.volume = volume;
        aSource.pitch = 1f + Random.Range(-pitchVar, pitchVar);
        aSource.Play();

        Destroy(tempGO, clip.length / aSource.pitch);
    }

    private void PlayHitSound()
    {
        PlaySoundClip(hitSound, 0.4f, pitchVariation);
    }
}
