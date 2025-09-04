using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashScreenManager : MonoBehaviour
{
    [Header("Pengaturan Splash Screen")]
    [Tooltip("Waktu dalam detik sebelum pindah ke scene berikutnya.")]
    public float delayBeforeNextScene = 3f; // Durasi splash screen
    
    [Tooltip("Nama scene yang akan dimuat setelah splash screen.")]
    public string nextSceneName = "Menu"; // Pastikan ini nama scene yang benar di Build Settings

    void Start()
    {
        Debug.Log("SplashScreenManager: Splash screen dimulai di scene: " + SceneManager.GetActiveScene().name);
        Debug.Log("SplashScreenManager: Akan pindah ke scene '" + nextSceneName + "' dalam " + delayBeforeNextScene + " detik.");
        StartCoroutine(LoadNextSceneAfterDelay());
    }

    IEnumerator LoadNextSceneAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeNextScene);
        Debug.Log("SplashScreenManager: Waktu delay habis. Mencoba memuat scene: " + nextSceneName);
        
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            // Tambahkan pengecekan apakah scene ada di Build Settings
            bool sceneExistsInBuild = false;
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
                string sceneNameInBuild = System.IO.Path.GetFileNameWithoutExtension(scenePath);
                if (sceneNameInBuild == nextSceneName)
                {
                    sceneExistsInBuild = true;
                    break;
                }
            }

            if (sceneExistsInBuild)
            {
                SceneManager.LoadScene(nextSceneName);
                Debug.Log("SplashScreenManager: Berhasil memanggil SceneManager.LoadScene(" + nextSceneName + ").");
            }
            else
            {
                Debug.LogError("SplashScreenManager: Scene '" + nextSceneName + "' TIDAK DITEMUKAN di Build Settings! Pastikan namanya benar dan sudah ditambahkan.");
            }
        }
        else
        {
            Debug.LogError("SplashScreenManager: Nama scene berikutnya kosong! Pastikan 'Next Scene Name' diatur di Inspector.");
        }
    }
}