using UnityEngine;

public class FireGyros : MonoBehaviour 
{
    public GameObject explosion;
    public float speed = 10f;
    public float lifetime = 3f;

    private int damage;
    private string[] ingredients;
    private PlayerCombo combo;
    private bool hasHit;

    void Awake()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * speed, ForceMode.Impulse);
        Destroy(gameObject, lifetime);
    }

    public void Init(int damage, string[] ingredients, PlayerCombo combo)
    {
        this.damage = damage;
        this.ingredients = ingredients;
        this.combo = combo;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit || !other.CompareTag("Enemy")) return;
        hasHit = true;

        Instantiate(explosion, other.transform.position, Quaternion.identity);

        LikHealth target = other.GetComponentInParent<LikHealth>();
        LikAI lik = other.GetComponentInParent<LikAI>();

        if (target != null && lik != null && !target.IsDead
            && lik.ArraysMatch(lik.result, ingredients))
        {
            target.TakeDamage(damage);
            if (target.IsDead && combo != null) combo.AddKill();
        }

        Destroy(gameObject);
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.GetComponentInParent<PlayerHealth>() == null)
        {
            Instantiate(explosion, collision.transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}