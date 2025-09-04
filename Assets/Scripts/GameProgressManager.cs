using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance;

    public int maxUnlockedScene = 1;
    public int currentLevel = 1;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Load saved progress
            currentLevel = PlayerPrefs.GetInt("PlayerLevel", 1);
            maxUnlockedScene = PlayerPrefs.GetInt("MaxScene", 1);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CompleteLevel()
    {
        // Only update if current level is equal than saved progress
        if (currentLevel >= maxUnlockedScene)
        {           
            maxUnlockedScene++;
            currentLevel = maxUnlockedScene;

            PlayerPrefs.SetInt("PlayerLevel", currentLevel);
            PlayerPrefs.SetInt("MaxScene", maxUnlockedScene);

            Debug.Log("Progress updated! Now at level " + currentLevel);
        }
        else
        {
            Debug.Log("Replaying level. No progress update.");
        }
    }

    public bool IsSceneUnlocked(int sceneIndex)
    {
        return sceneIndex <= maxUnlockedScene;
    }

    public void UpdateLevelButtons()
    {
        LevelButtonController[]  allButtons = FindObjectsOfType<LevelButtonController>();

        Debug.Log("Found " + allButtons.Length + " LevelButtonController(s) in scene.");

        foreach (LevelButtonController btn in allButtons)
        {
            if (btn == null)
            {
                Debug.LogWarning("Null button detected.");
                continue;
            }

            Debug.Log($"Button found: {btn.gameObject.name} | RequiredLevel: {btn.requiredLevel}");

            if (btn.levelButton == null)
            {
                Debug.LogWarning($"Missing Button component on: {btn.gameObject.name}");
                continue;
            }

            if (maxUnlockedScene >= btn.requiredLevel)
            {
                Debug.Log($"Button component on: {btn.gameObject.name}");
                btn.levelButton.interactable = true;
                btn.GetComponent<Image>().color = Color.white;
            }
            else
            {
                btn.levelButton.interactable = false;
                btn.GetComponent<Image>().color = Color.gray;
            }
        }
    }

}
