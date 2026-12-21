using UnityEngine;
using UnityEngine.UI;
 
public class StaminaUI : MonoBehaviour
{
    [SerializeField]
    private GameObject _uiObject;

    [SerializeField]
    private Image _staminaFill; // Image fill untuk menampilkan level stamina
 
    // Mengaktifkan atau menonaktifkan tampilan UI stamina
    public void SetVisible(bool value)
    {
        _uiObject?.SetActive(value);
    }
 
    // Memperbarui tampilan UI stamina berdasarkan nilai dan nilai maksimal stamina
    public void SetStaminaFill(float value, float maxValue)
    {
        if (_staminaFill != null)
        {
            _staminaFill.fillAmount = value / maxValue;
        }
    }
}
