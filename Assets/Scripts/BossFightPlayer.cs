using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class BossFightPlayer : MonoBehaviour
{
    public Animator playerAnimator;
    public BossFightEnemy enemy;

    public bool canJump = true;
    public bool canAttack = true;
    public bool isDead = false;

    public int playerHealth = 100;
    public Image playerHealthBar;
    public TextMeshProUGUI playerHealthText;
    public GameObject losePanel;

    void Update()
    {
        if (isDead == false && enemy.isDead == false && canAttack)
        {
            if (Keyboard.current.aKey.isPressed)
            {
                transform.Translate(Vector3.left * 5 * Time.deltaTime);
                GetComponent<SpriteRenderer>().flipX = true;
                playerAnimator.SetBool("Run", true);
            }
            else if (Keyboard.current.dKey.isPressed)
            {
                transform.Translate(Vector3.right * 5 * Time.deltaTime);
                GetComponent<SpriteRenderer>().flipX = false;
                playerAnimator.SetBool("Run", true);
            }
            else
            {
                playerAnimator.SetBool("Run", false);
            }

            if (Keyboard.current.wKey.wasPressedThisFrame && canJump)
            {
                canJump = false;
                playerAnimator.SetTrigger("Jump");
                GetComponent<Rigidbody2D>().AddForce(Vector2.up * 7, ForceMode2D.Impulse);
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame && canJump)
            {
                canAttack = false;
                playerAnimator.SetBool("Run", false);
                playerAnimator.SetTrigger("Attack1");

                Invoke("HitBoss", 0.5f);
                Invoke("ResetAttack", 1f);
            }
        }
    }

    void HitBoss()
    {
        float distanceX = enemy.transform.position.x - transform.position.x;
        float distanceY = enemy.transform.position.y - transform.position.y;

        if (distanceX >= -2.5f && distanceX <= 7.5f &&
            distanceY >= -1.5f && distanceY <= 1.5f &&
            isDead == false && enemy.isDead == false)
        {
            enemy.TakeDamage();
        }
    }

    void ResetAttack()
    {
        canAttack = true;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            canJump = true;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("BossProjectile") &&
            isDead == false && enemy.isDead == false)
        {
            Destroy(collision.gameObject);
            playerHealth -= 10;

            if (playerHealth <= 0)
            {
                playerHealth = 0;
                isDead = true;
                playerAnimator.SetBool("Death", true);
                Invoke("ShowLosePanel", 1f);
            }
            else
            {
                playerAnimator.SetTrigger("Hurt");
            }

            playerHealthText.text = "Health: " + playerHealth;
            playerHealthBar.fillAmount = (float)playerHealth / 100;
        }
    }

    void ShowLosePanel()
    {
        losePanel.SetActive(true);
    }
}