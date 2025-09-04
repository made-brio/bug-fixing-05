using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems; // Penting untuk IDropHandler

public class DropManager : MonoBehaviour, IDropHandler
{
    public GameManagerTG gameManager;

    public void OnDrop(PointerEventData eventData)
    {
        // Pastikan objek yang di-drag ada
        if (eventData.pointerDrag != null)
        {
            GameObject draggedObject = eventData.pointerDrag;
            DragManager dragManager = draggedObject.GetComponent<DragManager>();

            // Pastikan objek yang di-drag memiliki komponen DragManager
            if (dragManager != null)
            {
                // --- Perubahan Penting di sini ---
                // Set 'parentAfterDrag' di DragManager ke parent yang baru (yaitu DropManager ini)
                // Ini memberi tahu DragManager bahwa drop berhasil di sini.
                dragManager.parentAfterDrag = this.transform;

                // Atur posisi objek yang di-drag ke posisi DropManager secara lokal
                // Menggunakan anchoredPosition untuk UI element agar penempatan lebih akurat
                dragManager.GetComponent<RectTransform>().anchoredPosition = 
                    this.GetComponent<RectTransform>().anchoredPosition;

                // Panggil Jawaban_User di GameManager
                gameManager.Jawaban_User(dragManager.name);
            }
            else
            {
                Debug.LogWarning("Objek yang di-drag tidak memiliki komponen DragManager.");
            }
        }
    }
}