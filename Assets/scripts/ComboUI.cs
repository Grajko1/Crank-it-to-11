using TMPro;
using UnityEngine;

public class ComboUI : MonoBehaviour
{
    [SerializeField] private PlayerCombo combo;
    [SerializeField] private TMP_Text comboText;

    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip comboUpClip;

    private int lastCombo;

    private void OnEnable()
    {
        combo.ComboChanged += OnComboChanged;
        OnComboChanged(combo.Combo);
    }

    private void OnDisable()
    {
        combo.ComboChanged -= OnComboChanged;
    }

    private void OnComboChanged(int newCombo)
    {
        comboText.text = newCombo > 0 ? "x" + newCombo : "";
    
        if (newCombo > lastCombo)
        {
            source.pitch = 1f + newCombo * 0.05f;
            source.PlayOneShot(comboUpClip);
        }
        lastCombo = newCombo;
    
    }
}