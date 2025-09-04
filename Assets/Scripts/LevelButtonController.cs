using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelButtonController : MonoBehaviour
{
    public int requiredLevel; // Set this in Inspector

    public Button levelButton;

    void Start()
    {
        levelButton = GetComponent<Button>();

        if (levelButton == null)
        {
            Debug.LogError("Button component not found on " + gameObject.name);
            return;
        }

        if (GameProgressManager.Instance.currentLevel < requiredLevel)
        {
            levelButton.interactable = false;
            GetComponent<Image>().color = Color.gray; 
        }
        
    }

    public void OnButtonClicked()
    {
        Debug.Log("Button Clicked");
        GameProgressManager.Instance.currentLevel = this.requiredLevel;
    }
}
