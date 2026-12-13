using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public int sceneIndex = 1;
    public float timeToLoad = 1f;
    public Animator transition;

    public void LoadLevel ()
    {
        StartCoroutine(Load(sceneIndex));
        
    }

    IEnumerator Load(int index)
    {
        if(transition != null)
            transition.SetTrigger("Start");

        yield return new WaitForSeconds(timeToLoad);

        SceneManager.LoadScene(index);
    }
    public void QuitGame()
    {
        Debug.Log("QUIT GAME!");
        Application.Quit();
    }
}
