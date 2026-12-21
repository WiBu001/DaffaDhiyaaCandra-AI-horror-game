using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
 
public class Door : MonoBehaviour, IInteractable
{
    [SerializeField]
    private string _name; // Nama pintu
    public string Name => _name;

    [SerializeField]
    protected Transform _doorTransform; // Transform objek pintu yang akan dianimasikan

    [SerializeField]
    protected float _duration = 1f; // Durasi animasi pintu
 
    [SerializeField]
    protected bool _isLocked; // Status apakah pintu terkunci

    [SerializeField]
    protected string _keyID; // ID kunci yang dibutuhkan untuk membuka pintu

    protected bool _isAnimating; // Status apakah pintu sedang dianimasikan
    protected bool _isOpen; // Status apakah pintu sedang terbuka
    protected Coroutine _animatingDoorCoroutine; // Coroutine animasi pintu
    public bool IsAnimating => _isAnimating; // Properti untuk mengecek status animasi pintu

    public UnityEvent OnDoorOpen; // Event yang dipanggil saat pintu terbuka
    public UnityEvent OnDoorClose; // Event yang dipanggil saat pintu tertutup
    public UnityEvent OnOpenLockedDoor;

    [ContextMenu("Interact Door")]
    public void Interact(PlayerCharacter character)
    {
        if(_isLocked == true) // Cek apakah pintu terkunci
        {
            bool hasKey = character.Inventory.CheckItem(_keyID); // Cek apakah karakter memiliki kunci
            if(hasKey == true){
                _isLocked = false;
                Open();
            }
            else
            {
                OnOpenLockedDoor?.Invoke();
            }
        }
        else
        {    
            if(_isOpen == true) // Cek apakah pintu sedang terbuka
            {
                Close();
            }
            else
            {
                Open();
            }
        }
    }

    public virtual void Open()
    {
        _isOpen = true;
        OnDoorOpen?.Invoke(); // Memanggil event saat pintu terbuka
    }

    public virtual void Close()
    {
        _isOpen = false;
        OnDoorClose?.Invoke(); // Memanggil event saat pintu tertutup
    }
}
