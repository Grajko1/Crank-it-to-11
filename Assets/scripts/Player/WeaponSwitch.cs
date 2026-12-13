using UnityEngine;

public class WeaponSwitch : MonoBehaviour 
{
    public GameObject knife;
    public GameObject gyros;

    public bool gyroActive;
    public bool knifeActive;
    
    void Start()
    {
        knifeActive = true;
        gyroActive = false;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            knife.SetActive(true);
            gyros.SetActive(false);
            knifeActive = true;
            gyroActive = false;
            FindAnyObjectByType<AudioManager>().PlaySfx("Weapon Switch");
        }
        else if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            knife.SetActive(false);
            gyros.SetActive(true);
            knifeActive = false;
            gyroActive = true;
            FindAnyObjectByType<AudioManager>().PlaySfx("Weapon Switch");
        }
    }
}