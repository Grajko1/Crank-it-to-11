using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public Slider musicSlider, sfxSlider, sensX, sensY;
    public PlayerCam cam;

    public void SfxVolume()
    {
        FindAnyObjectByType<AudioManager>().SfxVolume(sfxSlider.value);
    }

    public void MusicVolume()
    {
        FindAnyObjectByType<AudioManager>().MusicVolume(musicSlider.value);
    }

    public void SenX()
    {
        cam.sensX = sensX.value;
    }
    public void SenY()
    {
        cam.sensY = sensY.value;
    }
}
