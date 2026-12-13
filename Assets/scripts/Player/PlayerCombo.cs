using System;
using UnityEngine;

public class PlayerCombo : MonoBehaviour
{
    public const int MaxCombo = 11;

    [SerializeField] private float damageBonusPerStack = 0.10f;
    [SerializeField] private float speedBonusPerStack = 0.03f;

    [Header("Decay")]
    [SerializeField] private float decayDelay = 5f;
    [SerializeField] private float decayInterval = 1f; 

    public int Combo { get; private set; }
    public float DamageMultiplier => 1f + Combo * damageBonusPerStack;
    public float SpeedMultiplier => 1f + Combo * speedBonusPerStack;
    public float TimeUntilDecay => Combo > 0 ? Mathf.Max(0f, nextDecayTime - Time.time) : 0f;

    public event Action<int> ComboChanged;

    private float nextDecayTime;

    private void Update()
    {
        if (Combo == 0 || Time.time < nextDecayTime) return;

        Combo--;
        nextDecayTime = Time.time + decayInterval;
        ComboChanged?.Invoke(Combo);
    }

    public void AddKill()
    {
        nextDecayTime = Time.time + decayDelay;

        if (Combo >= MaxCombo) return;
        Combo++;
        ComboChanged?.Invoke(Combo);
    }

    public void ResetCombo()
    {
        if (Combo == 0) return;
        Combo = 0;
        FindAnyObjectByType<AudioManager>().PlaySfx("Combo Down");
        ComboChanged?.Invoke(Combo);
    }
}