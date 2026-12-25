using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DuelCombat : MonoBehaviour
{
    public Animator playerAnimator;
    public Animator enemyAnimator;
    public TextMeshProUGUI enemyHealthText;

    public int enemyHealth = 100;
    public Image enemyHealthBar;
    public Image playerHealthBar;
    public int playerHealth = 100;

    void Start()
    {
        playerHealthBar.fillAmount = (float)playerHealth / 100;
        enemyHealthBar.fillAmount = (float)enemyHealth / 100;
    }
    public GameObject winPanel;
    public ParticleSystem hitEffect1;
    public ParticleSystem hitEffect2;

    public void Attack1()
    {
        if (enemyHealth > 0)
        {
            playerAnimator.SetTrigger("Attack1");
            hitEffect1.Play();
            enemyHealth -= 10;
            UpdateEnemyHealth();
        }
    }

    public void Attack2()
    {
        if (enemyHealth > 0)
        {
            playerAnimator.SetTrigger("Attack2");
            hitEffect2.Play();
            enemyHealth -= 20;
            UpdateEnemyHealth();
        }
    }

    void UpdateEnemyHealth()
    {
        if (enemyHealth <= 0)
        {
            enemyHealth = 0;
            enemyAnimator.SetBool("Death", true);
            Invoke("ShowWinPanel", 0.8f);
        }
        else
        {
            enemyAnimator.SetTrigger("Hurt");
        }

        enemyHealthText.text = "Enemy Health: " + enemyHealth;
        enemyHealthBar.fillAmount = (float)enemyHealth / 100;
    }

    void ShowWinPanel()
    {
        winPanel.SetActive(true);
    }
}
