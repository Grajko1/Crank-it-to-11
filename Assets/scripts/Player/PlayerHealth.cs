using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public Collider playerCollider;
    public int maxHealth = 1;

    [SerializeField] private GameObject player;
    [SerializeField] private GameObject knife;

    public int currentHealth;
    public bool IsDead { get; private set; }

    PlayerMovement movement;
    PlayerAttack attack;
    PlayerCombo combo;
    PlayerCam cam;

    public GameObject deathpanel;
    public HealthBar healthBar;

    void Start()
    {
        healthBar.SetMaxHealth(maxHealth);  
    }

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        attack = GetComponent<PlayerAttack>();
        combo = GetComponent<PlayerCombo>();
        cam = GetComponentInChildren<PlayerCam>();
        currentHealth = maxHealth;
        IsDead = false;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        healthBar.SetHealth(currentHealth);

        FindAnyObjectByType<AudioManager>().PlaySfx("Player Hit");

        if (currentHealth <= 0)
        {
            IsDead = true;
            Death();
        }
    }

    public void HealthBack(int health)
    {
        if(IsDead) return;

        currentHealth += health;
        FindAnyObjectByType<AudioManager>().PlaySfx("Player Regen");
        healthBar.SetHealth(currentHealth);
    }

    private void Death()
    {
        if (combo != null) combo.ResetCombo();

        FindAnyObjectByType<AudioManager>().PlaySfx("Player Death");
        
        movement.enabled = false;
        attack.enabled = false;
        cam.enabled = false;

        player.SetActive(false);
        knife.SetActive(false);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        deathpanel.SetActive(true);
    }
}
