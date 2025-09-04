using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager Instance;
    public GameObject[] startMenuList;
    public GameObject resumeButton;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        ResumeGames(resumeButton);

    }

    public void ChangeMenuBtn(int index)
    {
        foreach (var menu in startMenuList)
        {
            menu.SetActive(false);
            Debug.Log(menu.name);
        }

        startMenuList[index].SetActive(true);
        Debug.Log(startMenuList[index].name);
    }
    public void NewGame()
    {
        PlayerPrefs.DeleteAll(); // Clear all saved progress
        GameProgressManager.Instance.currentLevel = 1;
        GameProgressManager.Instance.currentLevel = 1;
        GameProgressManager.Instance.maxUnlockedScene = 1;
        PlayerPrefs.SetInt("PlayerLevel", GameProgressManager.Instance.currentLevel);
        PlayerPrefs.SetInt("MaxScene", GameProgressManager.Instance.maxUnlockedScene);
        PlayerPrefs.Save();

        Debug.Log("New game started");
    }

    public void ResumeGames(GameObject obj)
    {
        if (GameProgressManager.Instance.maxUnlockedScene == 1)
        {
            obj.GetComponent<Button>().interactable = false;
            obj.GetComponent<Image>().color = Color.gray;
        }
        else
        {
            obj.GetComponent<Button>().interactable = true;
            obj.GetComponent<Image>().color = Color.white;
        }
    }

}
