using UnityEngine;
using UnityEngine.UI;

public class EnemyManager : MonoBehaviour
{
    public float health;
    public float maxHealth;
    public Slider healthSlider;
    public bool amIDead;
    public Animator enemyAnimator;
    private void Start()
    {
        maxHealth = health;
        healthSlider.value = health;
        healthSlider.maxValue = maxHealth;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Bullet"))
        {
            Debug.Log("Çarpışma oldu.");
            health -= 20;
            healthSlider.value = health;
            amIDead = DeadControl();
            enemyAnimator.SetBool("amIDead", amIDead);
            Destroy(collision.gameObject);
        }
    }
    public void Dead()
    {
        Destroy(gameObject);
    }
    public bool DeadControl()
    {
        if(health <= 0)
        {            
            return true;
        } else
        {
            return false;
        }
    }
}
