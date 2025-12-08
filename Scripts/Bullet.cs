using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Bullet : MonoBehaviour
{
    private float speed = 10f;
    private float direction = 1f;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private GameManager gameManager;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }
        gameManager = FindObjectOfType<GameManager>();
    }

    public void Initialize(float dir, float spd, Sprite sprite = null)
    {
        direction = dir;
        speed = spd;

        if (sprite != null)
        {
            if (spriteRenderer == null)
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
        }

        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(speed * direction, 0f);
        }
        else
        {
            // If no Rigidbody2D, move manually
            StopAllCoroutines();
            StartCoroutine(MoveWithoutRigidbody());
        }

        // Note: intentionally not auto-destroying the GameObject here.
    }

    System.Collections.IEnumerator MoveWithoutRigidbody()
    {
        while (true)
        {
            transform.position += new Vector3(speed * direction * Time.deltaTime, 0f, 0f);
            yield return null;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Bullet: hit " + other.gameObject.name + " tag=" + other.gameObject.tag);
        if (other.CompareTag("ItemBad"))
        {
            if (gameManager != null)
            {
                gameManager.AddScore();
            }
            else
            {
                Debug.LogWarning("Bullet: no GameManager found to add score");
            }
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
