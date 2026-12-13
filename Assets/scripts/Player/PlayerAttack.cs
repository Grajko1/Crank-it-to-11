using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int damage = 1;
    public float attackCooldown = 2f;
    public float hitWindowStart = 0.1f;
    public float hitWindowDuration = 0.3f;
    public int regenHealth = 3;

    [SerializeField] private string attackStateName = "PlayerHit";
    [SerializeField] private string idleStateName = "Idle";
    [SerializeField] private float cancelBlendTime = 0.05f;

    public Collider knifeCollider;

    public bool canAttack;
    public bool didItHit;
    public bool IsSwinging { get; private set; }

    Animator playerAnim;
    PlayerHealth health;
    PlayerParry parry;
    PlayerCombo combo;
    Coroutine attackRoutine;
    WeaponSwitch weaponSwitch;
    private int attackHash;
    private int idleHash;

    private void Awake()
    {
        parry = GetComponent<PlayerParry>();
        combo = GetComponent<PlayerCombo>();
        playerAnim = GetComponent<Animator>();
        health = GetComponent<PlayerHealth>();
        weaponSwitch = GetComponent<WeaponSwitch>();

        attackHash = Animator.StringToHash(attackStateName);
        idleHash = Animator.StringToHash(idleStateName);

        canAttack = true;
        didItHit = false;

        knifeCollider.enabled = false;
    }

    private void Update()
    {
        if (health.IsDead)
        {
            if (attackRoutine != null) CancelAttack();
            return;
        }

        if (parry != null && parry.IsBusy) return;

        if(weaponSwitch.knifeActive == true)
            if (Input.GetMouseButtonDown(0) && canAttack)
                attackRoutine = StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        canAttack = false;
        didItHit = false;
        IsSwinging = true;

        PlayState(attackHash, 0f);

        FindAnyObjectByType<AudioManager>().PlaySfx("Knife Attack");

        yield return new WaitForSeconds(hitWindowStart);
        knifeCollider.enabled = true;

        yield return new WaitForSeconds(hitWindowDuration);
        knifeCollider.enabled = false;
        IsSwinging = false;

        float remaining = attackCooldown - hitWindowStart - hitWindowDuration;
        if (remaining > 0f) yield return new WaitForSeconds(remaining);

        canAttack = true;
        attackRoutine = null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (attackRoutine == null || !knifeCollider.enabled) return;
        if (other.isTrigger) return;

        EnemyHealth target = other.GetComponentInParent<EnemyHealth>();
        EnemyAI enemyAI = other.GetComponentInParent<EnemyAI>();

        if (target == null || target.IsDead) return;

        bool staggered = enemyAI != null && enemyAI.IsStaggered;
        float multiplier = (combo != null ? combo.DamageMultiplier : 1f) * (staggered ? 2f : 1f);
        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(damage * multiplier));

        didItHit = true;
        target.TakeDamage(finalDamage);

        if (target.IsDead && combo != null)
        {
            health.HealthBack(regenHealth);
            combo.AddKill();
        }

        CancelAttack();
    }

    public void CancelAttack()
    {
        if (attackRoutine != null) StopCoroutine(attackRoutine);
        attackRoutine = null;

        knifeCollider.enabled = false;
        IsSwinging = false;
        canAttack = true;

        PlayState(idleHash, cancelBlendTime);
    }

    private void PlayState(int stateHash, float blendTime)
    {
        if (blendTime <= 0f)
            playerAnim.Play(stateHash, 0, 0f);
        else
            playerAnim.CrossFadeInFixedTime(stateHash, blendTime, 0, 0f);
    }
}