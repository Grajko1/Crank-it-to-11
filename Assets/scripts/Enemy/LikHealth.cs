using System.Collections;
using UnityEngine;

public class LikHealth : MonoBehaviour
{
    public int maxHealth = 20;
    public int currentHealth;

    public ParticleSystem deathParticle;

    public bool IsDead;
    private void Awake()
    {
        currentHealth = maxHealth;
        IsDead = false;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            IsDead = true;
            Death();
        }
    }

    private void Death()
    {
        if(IsDead)
        {
            deathParticle.Play();
            FindAnyObjectByType<AudioManager>().PlaySfx("Lik Death");
            Destroy(this.gameObject);
        }
    }
}
