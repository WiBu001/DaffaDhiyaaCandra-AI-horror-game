using UnityEngine;
using UnityEngine.Events;
 
public class PlayerCharacter : MonoBehaviour
{
    [SerializeField]
    private PlayerCharacterMovement _movement; // Referensi ke komponen pergerakan karakter

    [SerializeField]
    private PlayerCharacterStamina _stamina; // Referensi ke komponen stamina karakter
    [SerializeField]
    private InventoryManager _inventory; // Referensi ke komponen inventory karakter

    [SerializeField]
    private InteractDetector _interactDetector; // Referensi ke komponen pendeteksi interaksi

    [SerializeField]
    private CameraManager _camera; // Referensi ke komponen kamera

    [SerializeField]
    private InputManager _input; // Referensi ke komponen input

    [SerializeField]
    private Flashlight _flashlight; // Referensi ke komponen senter
 
    public PlayerCharacterMovement Movement => _movement;
    public PlayerCharacterStamina Stamina => _stamina;
    public InventoryManager Inventory => _inventory;
    public InteractDetector InteractDetector => _interactDetector;
    public CameraManager Camera => _camera;
    public InputManager Input => _input;
    public Flashlight Flashlight => _flashlight;
    public bool IsHiding { get; private set; } // Status apakah karakter sedang bersembunyi

    public UnityEvent OnDeath; // Event yang dipanggil saat karakter mati

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked; // Mengunci kursor ke tengah layar
        Cursor.visible = false; // Menyembunyikan kursor
    }

    public void SetIsHiding(bool isHiding)
    {
        IsHiding = isHiding; // Mengatur status bersembunyi karakter
    }

    public void Die()
    {
        OnDeath?.Invoke(); // Memanggil event saat karakter mati
    }
}
