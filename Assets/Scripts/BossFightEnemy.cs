using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossFightEnemy : MonoBehaviour
{
    public Animator enemyAnimator;
    public GameObject projectilePrefab;
    public Transform firePoint;
    public BossFightPlayer player;
    public bool isDead = false;

    public int enemyHealth = 100;
    public Image enemyHealthBar;
    public TextMeshProUGUI enemyHealthText;
    public GameObject winPanel;
    public ParticleSystem hitEffect;
    public ParticleSystem bossAttackEffect;

    public bool phaseTwo = false;
    public float attackDelay = 3f;

    void Start()
    {
        Invoke("Attack", 2f);
    }

    public void Attack()
    {
        if (isDead == false && player.isDead == false)
        {
            enemyAnimator.SetTrigger("Attack");
            Invoke("Shoot", 0.75f);
            Invoke("Attack", attackDelay);
        }
    }

    void Shoot()
    {
        if (isDead == false && player.isDead == false)
        {
            bossAttackEffect.Play();
            Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        }
    }

    public void TakeDamage()
    {
        if (isDead == false && player.isDead == false)
        {
            enemyHealth -= 20;
            hitEffect.Play();

            if (enemyHealth <= 0)
            {
                if (phaseTwo == false)
                {
                    phaseTwo = true;
                    enemyHealth = 100;
                    attackDelay = 1.5f;

                    GetComponent<SpriteRenderer>().color =
                        new Color(1f, 0.45f, 0.45f);

                    enemyAnimator.SetTrigger("Hurt");
                }
                else
                {
                    enemyHealth = 0;
                    isDead = true;
                    enemyAnimator.SetBool("Death", true);
                    Invoke("ShowWinPanel", 1f);
                }
            }
            else
            {
                enemyAnimator.SetTrigger("Hurt");
            }

            if (phaseTwo == true)
            {
                enemyHealthText.text = "Phase 2: " + enemyHealth;
            }
            else
            {
                enemyHealthText.text = "Enemy Health: " + enemyHealth;
            }

            enemyHealthBar.fillAmount = (float)enemyHealth / 100;
        }
    }

    void ShowWinPanel()
    {
        winPanel.SetActive(true);
    }
}