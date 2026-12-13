using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Onion : MonoBehaviour
{
    public float cryDuration = 12f;
    [SerializeField] private float vignetteIntensity = 0.449f;

    private static int cryingCount;
    private static float baseVignette;

    private Image onionCry;
    private GameObject overCry;

    private Vignette vignette;
    private EnemyHealth health;
    private bool hasCried;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        cryingCount = 0;
        SceneManager.sceneLoaded += (_, __) => cryingCount = 0;
    }

    void Start()
    {
        health = GetComponent<EnemyHealth>();

        Volume volume = FindAnyObjectByType<Volume>();
        if (volume != null && volume.profile.TryGet(out vignette) && cryingCount == 0)
            baseVignette = vignette.intensity.value;

        GameObject obj = GameObject.Find("OnionCry");
        if (obj != null)
        {
            onionCry = obj.GetComponent<Image>();

            Transform child = obj.transform.Find("Over combo cry");
            if (child != null)
                overCry = child.gameObject;
        }
        else
            Debug.LogWarning("Nema ga u sceni :(");
    }

    void Update()
    {
        if (!hasCried && health.IsDead)
            StartCry();
    }

    void OnDestroy()
    {
        if (!hasCried && health != null && health.IsDead)
            StartCry();
    }

    private void StartCry()
    {
        if (EnemyManager.Instance == null) return;

        hasCried = true;
        cryingCount++;
        FindAnyObjectByType<AudioManager>().PlaySfx("Onion Cry");
        UpdateEffects();

        EnemyManager.Instance.StartCoroutine(EndCryAfter(cryDuration));
    }

    private IEnumerator EndCryAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        cryingCount--;
        UpdateEffects();
    }

    private void UpdateEffects()
    {
        if (vignette != null)
            vignette.intensity.Override(cryingCount > 0 ? vignetteIntensity : baseVignette);

        if (onionCry != null)
        {
            Color c = onionCry.color;
            c.a = Mathf.Clamp01(cryingCount * 0.25f);
            onionCry.color = c;
        }

        if (overCry != null)
            overCry.SetActive(cryingCount > 0);
    }
}