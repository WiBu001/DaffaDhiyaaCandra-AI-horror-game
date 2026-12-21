using UnityEngine;
using UnityEngine.UI;
 
public class CrosshairUI : MonoBehaviour
{
    [SerializeField]
    private Color _normalColor = Color.white; // Warna crosshair normal

    [SerializeField]
    private Color _highlightColor = Color.white; // Warna crosshair saat mengarah ke objek interaktif

    [SerializeField]
    private Image _crosshairImage; // Image crosshair
 
    private void Awake()
    {
        SetHighlight(false); // Mengatur crosshair ke warna normal saat pertama kali dijalankan
    }
 
    // Mengubah warna crosshair berdasarkan status highlight
    public void SetHighlight(bool value)
    {
        if (value == true)
        {
            _crosshairImage.color = _highlightColor;
        }
        else
        {
            _crosshairImage.color = _normalColor;
        }
    }
}
