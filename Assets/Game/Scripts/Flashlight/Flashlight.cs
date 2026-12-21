using UnityEngine;
 
public class Flashlight : MonoBehaviour
{
    [SerializeField]
    private Light _light; // Referensi ke komponen cahaya senter
    [SerializeField]
    private PlayerCharacter _owner; // Referensi ke karakter pemilik senter

    [SerializeField]
    private float _initialBatteryLevel = 100; // Nilai awal baterai senter

    [SerializeField]
    private float _batteryDrainRate = 1; // Kecepatan pengurangan baterai per detik

    private float _batteryLevel; // Nilai baterai saat ini
 
    public bool HasFlashlight => _owner.Inventory.CheckItem("Flashlight_001"); // Cek apakah karakter memiliki senter
    public bool HasBattery => _batteryLevel > 0; // Cek apakah baterai masih ada
 
    private void Awake()
    {
        _batteryLevel = _initialBatteryLevel; // Mengisi baterai penuh saat pertama kali dijalankan
            HUDManager.Instance.BatteryLevelUI.UpdateBatteryUI(_batteryLevel, _initialBatteryLevel);
    }

    private void Update()
    {
        UpdateFlashlightRotation();
        UpdateBatteryLevel();
    }

    private void UpdateFlashlightRotation()
    {
        _light.transform.rotation = Camera.main.transform.rotation; // Menyamakan rotasi senter dengan kamera
    }

    public void UseFlashlight()
    {
        if (HasFlashlight == true && _light != null)
        {
            if(HasBattery == true)
            {
                _light.enabled = !_light.enabled; // Menyalakan atau mematikan senter
            }
            else
            {
                _light.enabled = false; // Mematikan senter saat baterai habis
            }
        }
    }

    private void UpdateBatteryLevel()
    {
        if (_light != null && _light.enabled == true)
        {
            if (HasBattery == true)
            {
                _batteryLevel = _batteryLevel - _batteryDrainRate * Time.deltaTime; // Mengurangi baterai saat senter menyala
            }
            else
            {
                _batteryLevel = 0;
                _light.enabled = false; // Mematikan senter saat baterai habis
            }
            HUDManager.Instance.BatteryLevelUI.UpdateBatteryUI(_batteryLevel, _initialBatteryLevel);
        }
    }

    public void RefillBatteryLevel()
    {
        _batteryLevel = _initialBatteryLevel; // Mengisi ulang baterai ke nilai awal
        HUDManager.Instance.BatteryLevelUI.UpdateBatteryUI(_batteryLevel, _initialBatteryLevel);
    }
}
