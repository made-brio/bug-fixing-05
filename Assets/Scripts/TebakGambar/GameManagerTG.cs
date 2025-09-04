using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagerTG : MonoBehaviour
{
    [Header("Pengaturan Halaman Menu")]
    public string Halaman_Menu;
    public string Halaman_Kuis_Pertama;
    public string Halaman_Hasil;


    [Header("Pengaturan Halaman Permainan")]

    public string jawaban_benar;
    public int bobot;
    public string halamanSelanjutnya;
    public int mainMenuPageIndex;
    public bool isEventFinish;

    public AudioClip suaraBenar;
    public AudioClip suaraSalah;
    public AudioSource suara;

    // Tidak perlu 'step' dan 'text_jawaban' jika tidak digunakan
    // int step;
    // string text_jawaban;

    [Header("Untuk Keperluan Debugging, Tidak Perlu Diisi !")]
    public int nilai;

    [Header("Pengaturan Halaman Hasil")]
    public GameObject[] bintang;
    public Text text_score;
    public int batas_bintang_1;
    public int batas_bintang_2;
    public int batas_bintang_3;

    public static GameManagerTG Instance;

    // Start is called before the first frame update
    void Start()
    {
        // Pastikan AudioSource sudah terpasang di GameObject yang sama, atau referensi diset di Inspector.
        if (suara == null)
        {
            suara = GetComponent<AudioSource>();
            if (suara == null)
            {
                Debug.LogError("AudioSource tidak ditemukan! Pastikan ada komponen AudioSource di GameObject ini atau assign secara manual di Inspector.");
            }
        }

        // Ambil nilai dari PlayerPrefs saat Start, ini bagus.
        //nilai = PlayerPrefs.GetInt("nilai");

        // Logika inisialisasi berdasarkan halaman aktif
        string activeSceneName = SceneManager.GetActiveScene().name;

        if (activeSceneName == Halaman_Menu)
        {
            // Reset nilai ke 0 saat masuk ke halaman menu
            PlayerPrefs.SetInt("nilai", 0);
            PlayerPrefs.SetString("halaman_kuis_Pertama", Halaman_Kuis_Pertama);
            PlayerPrefs.SetString("halaman_hasil", Halaman_Hasil);
        }
        else if (activeSceneName == PlayerPrefs.GetString("halaman_hasil"))
        {
            PemberianBintang();
        }
        // Kondisi ini seharusnya tidak perlu lagi karena reset nilai sudah di halaman menu
        // else if (activeSceneName == PlayerPrefs.GetString("halaman_kuis_Pertama")) 
        // {
        //     PlayerPrefs.SetInt("nilai", 0);
        // }
    }

    public void Jawaban_User(string jawaban)
    {
        if (jawaban == jawaban_benar)
        {
            Debug.Log("Jawaban Benar");
            JawabanBenar();
            // Hanya pindah halaman jika jawaban benar
            if (!isEventFinish)
            {
                Debug.Log("Go To Next Scene");
                if (GameObject.FindWithTag("FinalGameplay") != null)
                {
                    GameProgressManager.Instance.CompleteLevel();
                }
                StartCoroutine(NextHalaman());
                Debug.Log("Courutine is finished");
            }
            else if (isEventFinish)
            {
                Debug.Log("Go To Load New Scene");
                StartCoroutine(LoadNewSceneAndOpenMenu());
            }
            
        }
        else if (jawaban != jawaban_benar)
        {
            JawabanSalah();
        }
    }
    void PindahHalamanManual()
    {
        Debug.Log("Pindah Scene...");
        SceneManager.LoadScene(halamanSelanjutnya);
    }

    public void JawabanBenar()
    {
        if (suara != null && suaraBenar != null)
        {
            suara.clip = suaraBenar;
            suara.Play();
        }

        //nilai = PlayerPrefs.GetInt("nilai");
        nilai = nilai + bobot;
        text_score.text = nilai.ToString();  
        PlayerPrefs.SetInt("nilai", nilai);
    }

    void JawabanSalah()
    {
        if (suara != null && suaraSalah != null)
        {
            suara.clip = suaraSalah;
            suara.Play();
        }
    }

    public IEnumerator NextHalaman()
    {
        Debug.Log("Menunggu Pindah Halaman");
        Debug.Log("Time.timeScale: " + Time.timeScale);
        if(Time.timeScale == 0)
        {
            Time.timeScale = 1;
        }
        yield return new WaitForSeconds(1f);
        
        Debug.Log($"Scene yang akan dimuat (dari coroutine): {halamanSelanjutnya}");
        SceneManager.LoadScene(halamanSelanjutnya);
        Debug.Log("Pindah Halaman Selesai");
    }


    // CONSTANT (mungkin maksudnya Logic for Score/Stars)

    void PemberianBintang()
    {
        // Pastikan text_score tidak null sebelum diakses
        if (text_score != null)
        {
            text_score.text = "Nilai: " + nilai;
        }

        // Logika pemberian bintang
        // Lebih baik urutkan dari batas tertinggi atau gunakan if-else if yang lebih efisien
        if (nilai >= batas_bintang_3) // Jika nilai mencapai batas bintang 3
        {
            if (bintang.Length > 2 && bintang[0] != null && bintang[1] != null && bintang[2] != null)
            {
                bintang[0].SetActive(true);
                bintang[1].SetActive(true);
                bintang[2].SetActive(true);
            }
        }
        else if (nilai >= batas_bintang_2) // Jika nilai mencapai batas bintang 2 (tapi tidak mencapai bintang 3)
        {
            if (bintang.Length > 1 && bintang[0] != null && bintang[1] != null)
            {
                bintang[0].SetActive(true);
                bintang[1].SetActive(true);
                if (bintang.Length > 2 && bintang[2] != null) bintang[2].SetActive(false);
            }
        }
        else if (nilai >= batas_bintang_1) // Jika nilai mencapai batas bintang 1 (tapi tidak mencapai bintang 2)
        {
            if (bintang.Length > 0 && bintang[0] != null)
            {
                bintang[0].SetActive(true);
                if (bintang.Length > 1 && bintang[1] != null) bintang[1].SetActive(false);
                if (bintang.Length > 2 && bintang[2] != null) bintang[2].SetActive(false);
            }
        }
        else // Jika tidak mencapai bintang apapun (nilai di bawah batas_bintang_1)
        {
            // Pastikan semua bintang dinonaktifkan
            for (int i = 0; i < bintang.Length; i++)
            {
                if (bintang[i] != null)
                {
                    bintang[i].SetActive(false);
                }
            }
        }
    }

    public void PindahHalaman(string halamanTujuan)
    {
        Debug.Log($"[PindahHalaman] Input: '{halamanTujuan}'");

        if (!string.IsNullOrEmpty(halamanTujuan))
        {
            Debug.Log($"[PindahHalaman] Memuat scene: {halamanTujuan}");
            SceneManager.LoadScene(halamanTujuan);
        }
        else
        {
            Debug.LogWarning("[PindahHalaman] Nama halaman tujuan kosong. Tidak dapat memuat scene.");
        }
    }


    public void Open_Popup(GameObject gameObject)
    {
        if (gameObject != null)
        {
            gameObject.SetActive(true);
        }
    }

    public void Close_Popup(GameObject gameObject)
    {
        if (gameObject != null)
        {
            gameObject.SetActive(false);
        }
    }

    public void Keluar_Aplikasi()
    {
        Application.Quit();
        // Untuk editor, Application.Quit() tidak berfungsi. Tambahkan ini untuk debugging:
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // Metode ini akan dipanggil saat tombol di klik
    public IEnumerator LoadNewSceneAndOpenMenu()
    {
        yield return new WaitForSeconds(2f);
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
            // Mencoba memanggil OpenMenu() dari GameManager
                if (MainMenuManager.Instance != null)
                {
                    MainMenuManager.Instance.ChangeMenuBtn(mainMenuPageIndex);

                }
                else
                {
                    Debug.LogError("SceneLoader: GameManager.Instance tidak ditemukan. Pastikan GameManager ada di scene dan Singleton-nya berfungsi.");
                }
        }
    }

    private void OnDestroy()
    {
        Debug.LogWarning("GameManagerTG dihancurkan sebelum coroutine selesai.");
    }
}