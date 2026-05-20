using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI; // WAJIB untuk Image

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI textInformasi;

    public Image batteryImage;     // object UI Image di scene
    public Sprite batteryLow;      // gambar low (Assets)
    public Sprite batteryFull;     // gambar full (Assets)

    void Start()
    {
        // kondisi awal (baterai low)
        if (batteryLow != null)
        {
            batteryImage.sprite = batteryLow;
        }
    }

    public void KlikRecharge()
    {
        textInformasi.text = "Oksigen Penuh";

        if (batteryFull != null)
        {
            batteryImage.sprite = batteryFull;
        }

        Debug.Log("Recharge berhasil!");
    }
}

