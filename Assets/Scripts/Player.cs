using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    [Header("Settings")]
    public float jumpForce;

    [Header("References")]
    public Rigidbody2D playerRigidbody;
    public Animator playerAnimator; // Animation State 0 - Running, 1 - Jumping, 2 - Landing
    public BoxCollider2D playerCollider;

    private bool isGrounded = true;

    private bool isInvincible = false;

    private void Start()
    {
        if (playerRigidbody == null)
            playerRigidbody = GetComponent<Rigidbody2D>();        
        if (playerAnimator == null)
            playerAnimator = GetComponent<Animator>();
        if (playerCollider == null)
            playerCollider = GetComponent<BoxCollider2D>();
    } 

    private void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0) || Input.touchCount > 0) && isGrounded)
        {
            playerRigidbody.AddForceY(jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
            playerAnimator.SetInteger("State", 1);
        }        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Platform")
        {
            if (!isGrounded) // To avoid the first collision that happens when we start the game.
                playerAnimator.SetInteger("State", 2);

            isGrounded = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.gameObject.tag == "Enemy")
        {
            if (!isInvincible)
                Hit();
                
            Destroy(other.gameObject);
        }   
        else if (other.gameObject.tag == "Food")
        {
            Destroy(other.gameObject);
            Heal();
        } 
        else if (other.gameObject.tag == "Golden")
        {
            Destroy(other.gameObject);
            StartInvincible();
        }
    }

    private void Hit()
    {
        GameManager.Instance.lives -= 1;
        if (GameManager.Instance.lives == 0)
            KillPlayer();
    }

    private void Heal()
    {
        GameManager.Instance.lives = Mathf.Min(GameManager.Instance.lives + 1, 3);
    }

    private void StartInvincible()
    {
        isInvincible = true;
        Invoke("StopInvincible", 5.0f);
    }

    private void StopInvincible()
    {
        isInvincible = false;
    }

    public void KillPlayer()
    {
        playerCollider.enabled = false;
        playerAnimator.enabled = false;
        playerRigidbody.gravityScale *= 1.5f;
        playerRigidbody.AddForceY(jumpForce, ForceMode2D.Impulse);
    }
}
