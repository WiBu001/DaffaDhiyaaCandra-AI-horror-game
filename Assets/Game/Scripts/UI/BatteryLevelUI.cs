using UnityEngine;
using UnityEngine.UI;
 
public class BatteryLevelUI : MonoBehaviour
{
    [SerializeField]
    private GameObject _uiObject;

    [SerializeField]
    private Color _highColor = Color.white; // Warna indikator baterai saat penuh

    [SerializeField]
    private Color _mediumColor = Color.white; // Warna indikator baterai saat setengah

    [SerializeField]
    private Color _lowColor = Color.white; // Warna indikator baterai saat hampir habis

    [SerializeField]
    private Image _batteryFill; // Image fill untuk menampilkan level baterai
 
    // Mengaktifkan atau menonaktifkan tampilan UI baterai
    public void SetVisibility(bool value)
    {
        _uiObject?.SetActive(value);
    }
 
    // Memperbarui tampilan UI baterai berdasarkan nilai dan nilai maksimal baterai
    public void UpdateBatteryUI(float value, float maxValue)
    {
        float fillAmount = value / maxValue;
        _batteryFill.fillAmount = fillAmount;
        Color color = _highColor;
        if (fillAmount < 0.25f)
        {
            color = _lowColor;
        }
        else if (fillAmount > 0.25f && fillAmount < 0.5f)
        {
            color = _mediumColor;
        }
        _batteryFill.color = color;
    }
}
