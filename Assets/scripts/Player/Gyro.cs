using System.Collections;
using UnityEngine;

public class Gyro : MonoBehaviour
{
    public int damage = 20;
    public float attackCooldown = 2f;

    [SerializeField] private string attackStateName = "Gyro";
    public GameObject gyroText;

    public GameObject gyroObj;
    public Transform shootPoint;
    public bool canAttack;

    Animator playerAnim;
    PlayerHealth health;
    PlayerCombo combo;
    GyroIngridient gyro;
    Coroutine attackRoutine;
    WeaponSwitch weaponSwitch;

    private int attackHash;

    private void Awake()
    {
        combo = GetComponent<PlayerCombo>();
        playerAnim = GetComponent<Animator>();
        health = GetComponent<PlayerHealth>();
        weaponSwitch = GetComponent<WeaponSwitch>();
        gyro = GetComponent<GyroIngridient>();

        attackHash = Animator.StringToHash(attackStateName);
        canAttack = true;
    }

    private void Update()
    {
        if (health.IsDead)
        {
            if (attackRoutine != null) CancelAttack();
            return;
        }
        if (weaponSwitch.gyroActive && Input.GetMouseButtonDown(0) && canAttack && gyro.currentIngridientAmount != 3)
        {
            StartCoroutine(setText());
        }

        if (weaponSwitch.gyroActive && Input.GetMouseButtonDown(0) && canAttack && gyro.currentIngridientAmount == 3)
        {
            attackRoutine = StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        canAttack = false;
        playerAnim.Play(attackHash);

        FindAnyObjectByType<AudioManager>().PlaySfx("Gyro Attack");

        GameObject obj = Instantiate(gyroObj, shootPoint.position, shootPoint.rotation);
        int finalDamage = Mathf.RoundToInt(damage * combo.DamageMultiplier);
        obj.GetComponent<FireGyros>().Init(finalDamage, (string[])gyro.gyroIngridients.Clone(), combo);
        gyro.Clear();

        yield return new WaitForSeconds(attackCooldown / combo.SpeedMultiplier);
        canAttack = true;
        attackRoutine = null;
    }

    public void CancelAttack()
    {
        if (attackRoutine != null) StopCoroutine(attackRoutine);
        attackRoutine = null;
        canAttack = true;
    }

    private IEnumerator setText()
    {
        gyroText.SetActive(true);
        yield return new WaitForSeconds(3f);
        gyroText.SetActive(false);
    }
}