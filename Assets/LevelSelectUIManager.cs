using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelSelectUIManager : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(DelayedUpdate());
    }

    IEnumerator DelayedUpdate()
    {
        yield return new WaitForEndOfFrame(); // ensures UI is ready
        if (GameProgressManager.Instance != null)
        {
            Debug.Log("Delayed button update after UI is loaded");
            GameProgressManager.Instance.UpdateLevelButtons();
        }
    }

}