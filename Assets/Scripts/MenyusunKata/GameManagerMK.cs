using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Pastikan ini ada untuk mengakses komponen UI seperti Text dan Button

public class GameManagerMK : MonoBehaviour
{
    // Bagian pengaturan scene mungkin tidak lagi relevan jika skrip hanya untuk 1 jenis scene
    // [Header("Pengaturan Halaman Menu")]
    // public string Halaman_Menu;
    // public string[] Halaman_Permainan;
    // public string Halaman_Hasil;

    [Header("Pengaturan Halaman Susun Kata")]
    public GameObject grupTempatJawaban;
    public GameObject grupButtonJawaban;
    public GameObject prefabsTempatJawaban;
    public GameObject prefabsButtonJawaban;
    [Tooltip("Isi dengan kata yang akan dimainkan, contoh: 'KATA'")]
    public string kata;
    public int bobot;
    public string halamanSelanjutnya; // Masih relevan untuk pindah ke scene berikutnya setelah selesai

    public AudioClip suaraBenar;
    public AudioClip suaraSalah;
    public AudioSource suara;

    private int step;
    private string text_jawaban = ""; // Inisialisasi agar tidak null

    [Header("Untuk Keperluan Debugging, Tidak Perlu Diisi !")]
    public int nilai; // Nilai akan dimulai dari 0 setiap kali scene ini dimuat

    // Pengaturan Halaman Hasil tidak relevan di sini jika tidak ada transisi langsung ke sana
    // Atau jika PemberianBintang() hanya dipanggil di scene Hasil
    [Header("Pengaturan Halaman Hasil")]
    public GameObject[] bintang;
    public Text text_score;
    public int batas_bintang_1;
    public int batas_bintang_2;
    public int batas_bintang_3;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("--- START Metode Start() Dipanggil (Versi Sederhana) ---");

        // Langsung panggil GenerateAll() karena kita tidak memeriksa jenis scene di sini.
        // Asumsi: Skrip ini hanya ada di scene yang merupakan halaman permainan susun kata.
        GenerateAll();

        // Reset nilai setiap kali scene permainan dimulai
        // Ini memastikan setiap level dimulai dengan skor 0 untuk level itu.
        nilai = 0;
        PlayerPrefs.SetInt("nilai", nilai); // Simpan nilai awal ke PlayerPrefs

        Debug.Log("--- Selesai Metode Start() (Versi Sederhana) ---");
    }

    void GenerateAll()
    {
        Debug.Log("--- Metode GenerateAll() Dipanggil ---");
        Debug.Log("Kata yang akan digunakan: '" + kata + "' (Panjang: " + kata.Length + ")");

        if (string.IsNullOrEmpty(kata))
        {
            Debug.LogError("ERROR: Variabel 'kata' kosong! Tidak bisa membuat UI permainan. Pastikan 'kata' diisi di Inspector.");
            return;
        }

        if (grupTempatJawaban == null) { Debug.LogError("ERROR: 'grupTempatJawaban' belum di-assign di Inspector!"); return; }
        if (grupButtonJawaban == null) { Debug.LogError("ERROR: 'grupButtonJawaban' belum di-assign di Inspector!"); return; }
        if (prefabsTempatJawaban == null) { Debug.LogError("ERROR: 'prefabsTempatJawaban' belum di-assign di Inspector!"); return; }
        if (prefabsButtonJawaban == null) { Debug.LogError("ERROR: 'prefabsButtonJawaban' belum di-assign di Inspector!"); return; }

        step = 0;
        text_jawaban = "";

        // Bersihkan grup sebelum generate ulang (jika dipanggil lebih dari sekali, misal dari Restart)
        foreach (Transform child in grupTempatJawaban.transform) { Destroy(child.gameObject); }
        foreach (Transform child in grupButtonJawaban.transform) { Destroy(child.gameObject); }
        Debug.Log("Bersihkan child lama dari grupTempatJawaban dan grupButtonJawaban.");


        for (int i = 0; i < kata.Length; i++)
        {
            GenerateTempatJawaban(i);
            GenerateButtonJawaban(i);
        }
        RandomPosisiDariButtonJawaban();
        Debug.Log("GenerateAll() selesai membuat dan mengatur posisi elemen.");
    }

    public void Restart()
    {
        Debug.Log("Restart() dipanggil. Memuat ulang scene: " + SceneManager.GetActiveScene().name);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void GenerateTempatJawaban(int i)
    {
        var tempatJawaban = Instantiate(prefabsTempatJawaban, grupTempatJawaban.transform);
        tempatJawaban.name = "TempatJawaban_" + kata.Substring(i, 1).ToUpper() + "_" + i;
        Text childText = tempatJawaban.transform.GetChild(0).GetComponent<Text>();
        if (childText == null)
        {
            Debug.LogError($"ERROR: Prefab 'prefabsTempatJawaban' tidak memiliki komponen Text di child pertamanya. Tidak bisa menampilkan teks.");
        }
        childText.text = "";
    }

    void GenerateButtonJawaban(int i)
    {
        var buttonJawaban = Instantiate(prefabsButtonJawaban, grupButtonJawaban.transform);
        buttonJawaban.name = "ButtonJawaban_" + kata.Substring(i, 1).ToUpper() + "_" + i;

        Text childText = buttonJawaban.transform.GetChild(0).GetComponent<Text>();
        if (childText == null)
        {
            Debug.LogError($"ERROR: Prefab 'prefabsButtonJawaban' tidak memiliki komponen Text di child pertamanya. Tidak bisa menampilkan teks tombol.");
            return;
        }
        childText.text = kata.Substring(i, 1).ToUpper();

        Button btnComponent = buttonJawaban.GetComponent<Button>();
        if (btnComponent == null)
        {
            Debug.LogError($"ERROR: Prefab 'prefabsButtonJawaban' tidak memiliki komponen Button. Tidak bisa menambahkan listener.");
            return;
        }
        btnComponent.onClick.AddListener(delegate { ButtonJawabanOnClick(buttonJawaban); });
    }

    void ButtonJawabanOnClick(GameObject btn)
    {
        Debug.Log($"Button '{btn.name}' diklik.");
        string text = btn.transform.GetChild(0).GetComponent<Text>().text;
        Debug.Log($"Teks dari tombol yang diklik: '{text}'");

        btn.SetActive(false);
        Debug.Log($"Tombol '{btn.name}' dinonaktifkan.");

        SimpanJawabanUserKeGrupJawaban(text);
        CekJawabanUser();
    }

    void SimpanJawabanUserKeGrupJawaban(string text)
    {
        Debug.Log($"Menyimpan jawaban user '{text}' ke grup jawaban. Step saat ini: {step}");
        if (step >= grupTempatJawaban.transform.childCount)
        {
            Debug.LogError($"ERROR: Index 'step' ({step}) melebihi jumlah 'grupTempatJawaban' child ({grupTempatJawaban.transform.childCount}). Ini menunjukkan masalah logika.");
            return;
        }

        GameObject child = grupTempatJawaban.transform.GetChild(step).gameObject;
        Text child_text = child.transform.GetChild(0).GetComponent<Text>();
        child_text.text = text;
        text_jawaban = text_jawaban + child_text.text;
        step++;
        Debug.Log($"Jawaban terkumpul: '{text_jawaban}'. Step selanjutnya: {step}");
    }

    void CekJawabanUser()
    {
        Debug.Log($"CekJawabanUser() dipanggil. Step: {step}, Panjang Kata: {kata.Length}");
        if (step == kata.Length)
        {
            Debug.Log("Semua slot jawaban telah terisi. Memeriksa jawaban...");
            Debug.Log($"Jawaban User: '{text_jawaban}' vs Jawaban Benar: '{kata.ToUpper()}'");

            if (text_jawaban == kata.ToUpper())
            {
                Debug.Log("Jawaban Benar!");
                if (suara != null && suaraBenar != null)
                {
                    suara.clip = suaraBenar;
                    suara.Play();

                }
                else { Debug.LogWarning("Suara Benar atau AudioSource belum di-assign."); }
                TambahNilai();
                if (GameObject.FindWithTag("FinalGameplay") != null)
                {
                    GameProgressManager.Instance.CompleteLevel();
                }
                
                StartCoroutine(nextHalaman());
            }
            else
            {
                Debug.Log("Jawaban Salah!");
                if (suara != null && suaraSalah != null)
                {
                    suara.clip = suaraSalah;
                    suara.Play();
                }
                else { Debug.LogWarning("Suara Salah atau AudioSource belum di-assign."); }
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            
        }
    }

    void TambahNilai()
    {
        nilai = nilai + bobot;
        text_score.text = nilai.ToString();
        PlayerPrefs.SetInt("nilai", nilai); // Simpan nilai yang terakumulasi
        Debug.Log($"Nilai ditambahkan. Nilai sekarang: {nilai}. Disimpan ke PlayerPrefs.");
    }

    IEnumerator nextHalaman()
    {
        Debug.Log("Menunggu 1 detik sebelum pindah halaman...");
        yield return new WaitForSeconds(1f);
        Debug.Log($"Pindah halaman ke: '{halamanSelanjutnya}'");
        PindahHalaman(halamanSelanjutnya);
    }

    void RandomPosisiDariButtonJawaban()
    {
        Debug.Log("Mengacak posisi tombol jawaban.");
        List<int> ints = new List<int>();
        List<int> values = new List<int>();

        for (int i = 0; i < kata.Length; ++i)
        {
            ints.Add(i);
        }

        for (int i = 0; i < kata.Length; ++i)
        {
            int index = Random.Range(0, ints.Count);
            values.Add(ints[index]);
            ints.RemoveAt(index);
        }

        for (int i = 0; i < kata.Length; ++i)
        {
            Transform child = grupButtonJawaban.transform.GetChild(values[i]);
            child.SetSiblingIndex(i);
            Debug.Log($"Button '{child.name}' diatur ke sibling index: {i}");
        }
        Debug.Log("Pengacakan posisi tombol jawaban selesai.");
    }

    public void PindahHalaman(string halamanTujuan)
    {
        Debug.Log($"PindahHalaman() dipanggil. Menuju scene: '{halamanTujuan}'");
        if (string.IsNullOrEmpty(halamanTujuan))
        {
            Debug.LogError("ERROR: 'halamanTujuan' kosong! Tidak bisa pindah halaman.");
            return;
        }
        SceneManager.LoadScene(halamanTujuan);
    }

    public void Open_Popup(GameObject gameObject)
    {
        Debug.Log($"Open_Popup() dipanggil untuk: {gameObject?.name}");
        if (gameObject != null) { gameObject.SetActive(true); }
        else { Debug.LogWarning("GameObject untuk Open_Popup() adalah null."); }
    }

    public void Close_Popup(GameObject gameObject)
    {
        Debug.Log($"Close_Popup() dipanggil untuk: {gameObject?.name}");
        if (gameObject != null) { gameObject.SetActive(false); }
        else { Debug.LogWarning("GameObject untuk Close_Popup() adalah null."); }
    }

    public void Keluar_Aplikasi()
    {
        Debug.Log("Keluar_Aplikasi() dipanggil.");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; 
#else
        Application.Quit();
#endif
    }

    // Metode PemberianBintang() dipindahkan atau dihapus jika tidak ada scene hasil terpisah yang menanganinya
    // Jika scene ini akan menampilkan hasil juga, maka Anda perlu memanggil PemberianBintang() setelah permainan selesai
    // Misalnya, di dalam `nextHalaman()` sebelum pindah scene atau jika halamanSelanjutnya adalah scene ini sendiri.
    // Ini membutuhkan penyesuaian yang lebih spesifik tergantung kebutuhanmu.
    // Saat ini, jika metode ini masih ada, dia tidak akan terpanggil secara otomatis di Start().
    // Untuk menggunakannya, kamu harus memanggilnya dari tempat lain (misalnya setelah CekJawabanUser jika itu scene hasil)
    void PemberianBintang()
    {
        Debug.Log("PemberianBintang() dipanggil. Nilai saat ini: " + nilai);
        // ... (Logika pemberian bintang sama seperti sebelumnya, pastikan bintang dan text_score di-assign)
        // ... Pastikan juga batas_bintang_1, 2, 3 di-assign.

        // Ini hanya contoh, pastikan array bintang sudah di-assign
        if (bintang == null || bintang.Length < 3)
        {
            Debug.LogError("ERROR: Array 'bintang' belum di-assign atau ukurannya kurang dari 3 di Inspector.");
            return;
        }

        for (int i = 0; i < bintang.Length; i++)
        {
            if (bintang[i] != null) bintang[i].SetActive(false);
        }

        if (nilai <= batas_bintang_1)
        {
            if (bintang[0] != null) bintang[0].SetActive(true);
        }
        else if (nilai <= batas_bintang_2)
        {
            if (bintang[0] != null) bintang[0].SetActive(true);
            if (bintang[1] != null) bintang[1].SetActive(true);
        }
        else
        {
            if (bintang[0] != null) bintang[0].SetActive(true);
            if (bintang[1] != null) bintang[1].SetActive(true);
            if (bintang[2] != null) bintang[2].SetActive(true);
        }

        if (text_score != null)
        {
            text_score.text = "Nilai: " + nilai;
        }
        else
        {
            Debug.LogError("ERROR: Komponen 'text_score' belum di-assign di Inspector.");
        }
    }

}