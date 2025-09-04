using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Navigasi : MonoBehaviour
{
    public static Navigasi instance;

    public void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            instance = this;
        }
    }

    public void PindahScene(string namaScene)
    {
        SceneManager.LoadScene(namaScene);
    }

    public void ButtonExit()
    {
        Application.Quit();
    }

    public void ShowPopUp(GameObject popUpMenu)
    {
        popUpMenu.SetActive(true);
        //call function
        PauseGameBtn(true);
    }

    public void HidePopUp(GameObject popUpMenu)
    {
        popUpMenu.SetActive(false);
        //call function
        PauseGameBtn(false);
    }

    public void PauseGameBtn(bool isPaused)
    {
        if (isPaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }
}
