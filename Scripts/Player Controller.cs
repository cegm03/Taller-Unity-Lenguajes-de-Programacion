using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{

public float playerJumpForce = 20f;
public float playerSpeed = 5f;
public Sprite[] mySprites;
private int index = 0;
public bool isAttacking = false;

private Rigidbody2D myrigidbody2D;
private SpriteRenderer mySpriteRenderer;
private GameManager myGameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myrigidbody2D = GetComponent<Rigidbody2D>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(WalkRoutine());
        myGameManager = FindObjectOfType<GameManager>();
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            myrigidbody2D.linearVelocity = new Vector2(myrigidbody2D.linearVelocity.x, playerJumpForce);
        }

        myrigidbody2D.linearVelocity = new Vector2(playerSpeed, myrigidbody2D.linearVelocity.y);
    }

    IEnumerator WalkRoutine()
    {
        yield return new WaitForSeconds(0.05f);
        if(!isAttacking)
        {
            mySpriteRenderer.sprite = mySprites[index];
            index++;
            if(index >= mySprites.Length)
            {
                index = 0;
            }
        }
        StartCoroutine(WalkRoutine());
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("ItemGood"))
        {
            Destroy(collision.gameObject);
            myGameManager.AddScore();
        }
        else if(collision.CompareTag("ItemBad"))
        {
            Destroy(collision.gameObject);
            PlayerDeath();
        }
        else if(collision.CompareTag("DeathZone")){
            PlayerDeath();
        }
    }
    
    void PlayerDeath(){
        SceneManager.LoadScene("GameOver");
    }
}
