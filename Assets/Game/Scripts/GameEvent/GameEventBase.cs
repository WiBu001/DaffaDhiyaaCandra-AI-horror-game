using UnityEngine;
using UnityEngine.Events;
 
public class GameEventBase : MonoBehaviour
{
    [SerializeField]
    private string _id; // ID unik game event

    [SerializeField]
    private bool _isOneTime; // Status apakah event hanya bisa dipicu sekali
 
    public UnityEvent OnEventTriggered; // Event yang dipanggil saat event dipicu
    public UnityEvent OnEventFinished; // Event yang dipanggil saat event selesai
 
    public string ID => _id; // Properti untuk mengakses ID event
 
    public void Start()
    {
        GameEventManager.Instance.Register(this); // Mendaftarkan event ke GameEventManager
    }

    public virtual void Trigger()
    {
        OnEventTriggered?.Invoke(); // Memanggil event saat dipicu
    }
 
    public virtual void Finish()
    {
        OnEventFinished?.Invoke(); // Memanggil event saat selesai
 
        if (_isOneTime == true)
        {
            GameEventManager.Instance.Unregister(this); // Menghapus event dari GameEventManager setelah selesai
        }
    }
}
