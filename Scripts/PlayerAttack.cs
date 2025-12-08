using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public KeyCode attackKey = KeyCode.E;
    public Sprite[] attackSprites;
    public float attackFrameDelay = 0.05f;
    public AudioClip attackSound;
    public float attackSoundVolume = 1f;

    public GameObject bulletPrefab;
    public Transform attackSpawnPoint;
    public float bulletSpeed = 10f;
    public Sprite bulletSprite;

    private SpriteRenderer spriteRenderer;
    private PlayerController playerController;
    private AudioSource audioSource;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerController = GetComponent<PlayerController>();
        if(playerController == null)
        {
            Debug.LogWarning("PlayerAttack: No PlayerController found on the same GameObject. isAttacking coordination will be skipped.");
        }
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(attackKey) && (playerController == null || !playerController.isAttacking))
        {
            StartCoroutine(AttackRoutine());
        }
    }

    IEnumerator AttackRoutine()
    {
        if (attackSprites == null || attackSprites.Length == 0)
            yield break;

        if (playerController != null)
            playerController.isAttacking = true;

        if (audioSource != null && attackSound != null)
        {
            audioSource.PlayOneShot(attackSound, attackSoundVolume);
        }

        for (int i = 0; i < attackSprites.Length; i++)
        {
            if (spriteRenderer != null)
                spriteRenderer.sprite = attackSprites[i];

            if (i == 0 && attackSpawnPoint != null && bulletPrefab != null)
            {
                GameObject proj = Instantiate(bulletPrefab, attackSpawnPoint.position, Quaternion.identity);
                SpriteRenderer projSr = proj.GetComponent<SpriteRenderer>();
                if (projSr != null && bulletSprite != null)
                    projSr.sprite = bulletSprite;

                float dir = transform.localScale.x >= 0 ? 1f : -1f;

                // Use a Bullet component to ensure movement; add one if missing
                Bullet bulletComp = proj.GetComponent<Bullet>();
                if (bulletComp == null)
                {
                    bulletComp = proj.AddComponent<Bullet>();
                }
                bulletComp.Initialize(dir, bulletSpeed, bulletSprite);
            }

            yield return new WaitForSeconds(attackFrameDelay);
        }

        if (playerController != null)
            playerController.isAttacking = false;
    }
}
