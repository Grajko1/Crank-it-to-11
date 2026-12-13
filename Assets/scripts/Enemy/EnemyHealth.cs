using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 1;
    public int currentHealth;
    public float deathSecunds = 0.3f;
    
    public ParticleSystem deathParticle;
    public string enemyType;

    public bool IsDead;
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void Awake()
    {
        currentHealth = maxHealth;
        IsDead = false;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        anim.Play("Hit");
        FindAnyObjectByType<AudioManager>().PlaySfx("Enemy Hit");
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            IsDead = true;
            EnemyManager.Instance.RegisterKill(enemyType);
            StartCoroutine(Death());
        }
    }

    private IEnumerator Death()
    {
        if(IsDead)
        {
            deathParticle.Play();
            FindAnyObjectByType<AudioManager>().PlaySfx("Enemy Death");
            yield return new WaitForSeconds(deathSecunds);
            Destroy(this.gameObject);
        }
    }
}
