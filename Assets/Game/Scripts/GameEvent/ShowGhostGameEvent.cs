using UnityEngine;
 
public class ShowGhostGameEvent : GameEventBase
{
    [SerializeField]
    private GameObject _ghostObject; // Referensi ke objek hantu yang akan ditampilkan

    [SerializeField]
    private bool _isDestroyAfterFinished; // Status apakah objek hantu dihancurkan setelah event selesai
 
    public override void Trigger()
    {
        if (_ghostObject != null)
        {
            _ghostObject.SetActive(true); // Menampilkan objek hantu
        }
        base.Trigger();
    }
 
    public override void Finish()
    {
        if (_ghostObject != null && _isDestroyAfterFinished == true)
        {
            Destroy(_ghostObject); // Menghancurkan objek hantu setelah event selesai
        }
        base.Finish();
    }
}
