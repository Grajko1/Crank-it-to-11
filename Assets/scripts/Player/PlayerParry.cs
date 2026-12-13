using System.Collections;
using UnityEngine;

public class PlayerParry : MonoBehaviour
{
    public float parryWindow = 0.25f;
    public float whiffRecovery = 0.5f;
    public float parryAngle = 120f;

    [SerializeField] private string parryStateName = "PlayerParry";
    [SerializeField] private string idleStateName = "Idle";
    [SerializeField] private float blendTime = 0.05f;

    public bool IsParrying { get; private set; }
    public bool IsBusy { get; private set; }

    private Animator anim;
    private PlayerHealth health;
    private PlayerAttack attack;
    private Coroutine parryRoutine;
    private int parryHash, idleHash;
    public int parryCount;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        health = GetComponent<PlayerHealth>();
        attack = GetComponent<PlayerAttack>();
        parryHash = Animator.StringToHash(parryStateName);
        idleHash = Animator.StringToHash(idleStateName);
    }

    private void OnDisable()
    {
        IsParrying = false;
        IsBusy = false;
        parryRoutine = null;
    }

    private void Update()
    {
        if (health.IsDead || IsBusy) return;

        if (Input.GetMouseButtonDown(1))
            parryRoutine = StartCoroutine(ParryRoutine());
    }

    public bool TryParry(Transform attacker)
    {
        if (!IsParrying) return false;

        Vector3 toAttacker = attacker.position - transform.position;
        toAttacker.y = 0f;
        if (Vector3.Angle(transform.forward, toAttacker) > parryAngle * 0.5f)
            return false;

        if (parryRoutine != null) StopCoroutine(parryRoutine);
        parryRoutine = null;
        IsParrying = false;
        IsBusy = false;

        FindAnyObjectByType<AudioManager>().PlaySfx("Player Parry");
        anim.CrossFadeInFixedTime(idleHash, blendTime, 0, 0f);
        return true;
    }

    private IEnumerator ParryRoutine()
    {
        IsBusy = true;
        IsParrying = true;

        if (attack != null && attack.IsSwinging) attack.CancelAttack();

        anim.CrossFadeInFixedTime(parryHash, blendTime, 0, 0f);

        yield return new WaitForSeconds(parryWindow);
        IsParrying = false;

        yield return new WaitForSeconds(whiffRecovery);

        anim.CrossFadeInFixedTime(idleHash, blendTime, 0, 0f);
        IsBusy = false;
        parryRoutine = null;
    }
}