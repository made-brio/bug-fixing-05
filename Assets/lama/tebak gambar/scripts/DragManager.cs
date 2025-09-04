using UnityEngine;
using UnityEngine.EventSystems; // Penting untuk Drag & Drop

public class DragManager : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    // Ini akan menyimpan Transform dari parent object tempat item berada setelah drag selesai
    [HideInInspector] public Transform parentAfterDrag;

    // Ini akan menyimpan posisi lokal RectTransform awal item sebelum drag dimulai
    private Vector2 initialLocalPosition; 
    
    // Ini akan menyimpan Transform parent awal item sebelum drag dimulai
    private Transform initialParent; 

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        // Mencari Canvas di parent terdekat
        canvas = GetComponentInParent<Canvas>(); 
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvas == null)
        {
            Debug.LogError("DragManager: Canvas tidak ditemukan di parent! Pastikan objek ini berada di dalam sebuah Canvas.");
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Tidak ada logika khusus untuk OnPointerDown saat ini, hanya untuk memenuhi interface
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Simpan posisi lokal awal RectTransform
        initialLocalPosition = rectTransform.anchoredPosition; 
        // Simpan parent awal
        initialParent = transform.parent; 

        // parentAfterDrag akan diubah oleh DropManager jika drop valid.
        // Jika tidak, akan tetap initialParent dan objek akan kembali.
        parentAfterDrag = transform.parent; 

        // Set parent sementara ke Canvas agar objek bisa di-drag di atas elemen UI lain
        transform.SetParent(canvas.transform); 
        
        // Menonaktifkan Raycast Blocking agar bisa drop di bawahnya
        canvasGroup.alpha = .6f; // Sedikit transparan saat di-drag
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Mengikuti posisi mouse saat di-drag, disesuaikan dengan skala Canvas
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Kembalikan ke keadaan normal setelah di-drag
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        // --- Perubahan Utama di sini ---
        // Atur parent kembali ke 'parentAfterDrag'.
        // parentAfterDrag diatur oleh DropManager jika drop valid.
        // Jika tidak, parentAfterDrag akan tetap initialParent.
        transform.SetParent(parentAfterDrag);

        // Jika parent objek saat ini (setelah SetParent) sama dengan parent awal (tidak ada DropManager yang menerima drop)
        if (transform.parent == initialParent)
        {
            // Maka kembalikan objek ke posisi lokal awalnya (posisi di dalam parent awal)
            rectTransform.anchoredPosition = initialLocalPosition;
        }
        // Jika parent sudah berubah (karena DropManager menerima drop),
        // maka posisi akan diatur oleh DropManager itu sendiri.
    }
}