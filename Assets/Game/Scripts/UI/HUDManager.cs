using UnityEngine;
 
public class HUDManager : MonoBehaviour
{
    [SerializeField]
    private StaminaUI _staminaUI; // Referensi ke komponen UI stamina

    [SerializeField]
    private BatteryLevelUI _batteryLevelUI; // Referensi ke komponen UI baterai

    [SerializeField]
    private InteractionInfoUI _interactionInfoUI; // Referensi ke komponen UI informasi interaksi

    [SerializeField]
    private CrosshairUI _crosshairUI; // Referensi ke komponen UI crosshair

    private static HUDManager _instance;
 
    public static HUDManager Instance => _instance; // Properti singleton untuk mengakses HUDManager
 
    public StaminaUI StaminaUI => _staminaUI;
    public BatteryLevelUI BatteryLevelUI => _batteryLevelUI;
    public InteractionInfoUI InteractionInfoUI => _interactionInfoUI;
    public CrosshairUI CrosshairUI => _crosshairUI;
 
    private void Awake()
    {
        if (_instance != null) // Cek apakah sudah ada instance HUDManager
        {
            Destroy(gameObject); // Menghancurkan duplikat HUDManager
            return;
        }
        _instance = this; // Mengatur instance HUDManager
    }
}
