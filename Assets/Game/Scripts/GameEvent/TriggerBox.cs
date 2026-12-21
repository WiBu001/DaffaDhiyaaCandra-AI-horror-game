using UnityEngine;
using UnityEngine.Events;
 
public class TriggerBox : MonoBehaviour
{
    [SerializeField]
    private bool _autoActive; // Status apakah trigger box aktif secara otomatis saat pertama kali dijalankan

    [SerializeField]
    private string _tag; // Tag objek yang dapat memicu trigger box

    [SerializeField]
    private bool _isOneTime; // Status apakah trigger box hanya bisa dipicu sekali
 
    public UnityEvent OnTrigger; // Event yang dipanggil saat trigger box dipicu
 
    private bool _isActive; // Status apakah trigger box aktif
 
    private void Awake()
    {
        _isActive = _autoActive; // Mengatur status aktif trigger box
    }
 
    public void SetActive(bool value)
    {
        _isActive = value; // Mengaktifkan atau menonaktifkan trigger box
    }
 
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_tag) && _isActive == true) // Cek apakah objek yang masuk memiliki tag yang sesuai dan trigger box aktif
        {
            OnTrigger?.Invoke(); // Memanggil event saat trigger box dipicu
            if (_isOneTime == true)
            {
                Destroy(gameObject); // Menghancurkan trigger box setelah dipicu
            }
        }
    }
}
