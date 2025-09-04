using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagerPuzzle : MonoBehaviour
{

    float posisiX, posisiY;
    string namaPiece;
    public Text scoreText, timeText;
    int score;
    float waktu;
    public GameObject gambarGreat;

    [Header("Scene Mover")]
    public string halamanSelanjutnya;
    public int mainMenuPageIndex;
    public bool isEventFinish;

    void Start()
    {

    }

    void Update()
    {
        waktu += Time.deltaTime;
        //timeText.text = Mathf.FloorToInt(waktu / 60).ToString("") + " : " + Mathf.FloorToInt(waktu % 60).ToString("");
    }

    public void GetPosisiX(float x)
    {
        posisiX = x;
    }

    public void GetPosisiY(float y)
    {
        posisiY = y;
    }

    public void Drag1(string piece)
    {
        namaPiece = piece;
        GameObject p = GameObject.Find(piece);
        p.transform.position = Input.mousePosition;
    }

    public void EndDrag1(string tujuan)
    {
        GameObject p = GameObject.Find(namaPiece);
        GameObject tempatTujuan = GameObject.Find(tujuan);
        float jarak = Vector2.Distance(p.transform.position, tempatTujuan.transform.position);
        if (jarak <= 50)
        {
            p.transform.position = tempatTujuan.transform.position;
            score = score + 10;
            scoreText.text = "" + score;
            if (score == 90)
            {
                if (GameObject.FindWithTag("FinalGameplay") != null)
                {
                    GameProgressManager.Instance.CompleteLevel();
                }
                gambarGreat.SetActive(true);
                StartCoroutine(LoadNewSceneAndOpenMenu());
            }
        }
        else
        {
            p.transform.localPosition = new Vector2(posisiX, posisiY);
        }
    }
   
    public IEnumerator LoadNewSceneAndOpenMenu()
    {
        yield return new WaitForSeconds(2);
        SceneManager.sceneLoaded -= OnSceneLoaded;
        // Menambahkan listener untuk event sceneLoaded. Metode OnSceneLoaded akan dipanggil setelah scene baru dimuat.
        SceneManager.sceneLoaded += OnSceneLoaded;
        // Memuat scene baru
        SceneManager.LoadScene(halamanSelanjutnya);
    }
    
    // Metode ini akan dipanggil otomatis oleh Unity setelah scene baru selesai dimuat
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Scene '{scene.name}' selesai dimuat.");

        // Hapus listener setelah dipanggil untuk menghindari pemanggilan yang tidak perlu di masa depan
        SceneManager.sceneLoaded -= OnSceneLoaded;

        // Memeriksa apakah scene yang baru dimuat adalah scene yang ingin kita tangani
        if (scene.name == halamanSelanjutnya)
        {
            Debug.Log(halamanSelanjutnya);
            // Mencoba memanggil OpenMenu() dari GameManager
            if (MainMenuManager.Instance != null)
            {
                Debug.Log("MainMenuManager.Instance ditemukan.");
                MainMenuManager.Instance.ChangeMenuBtn(mainMenuPageIndex);
            }
            else
            {
                Debug.LogError("MainMenuManager.Instance == null. Tidak ditemukan di scene.");
            }
        }
    }
}