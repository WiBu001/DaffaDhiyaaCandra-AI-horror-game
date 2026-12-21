using UnityEngine;

public class DropItemGameEvent : GameEventBase
{
    [SerializeField]
    private GameObject _itemObject; // Referensi ke objek item yang akan dijatuhkan

    [SerializeField]
    private Transform _dropPosition; // Posisi tempat item dijatuhkan

    // Memindahkan item ke posisi drop dan menampilkannya di scene
    public override void Trigger()
    {
        if (_itemObject != null && _dropPosition != null)
        {
            _itemObject.transform.position = _dropPosition.position; // Memindahkan item ke posisi drop
            _itemObject.SetActive(true); // Menampilkan item di scene
        }
        base.Trigger();
    }

    // Menyembunyikan item saat event selesai
    public override void Finish()
    {
        if (_itemObject != null)
        {
            _itemObject.SetActive(false); // Menyembunyikan item saat event selesai
        }
        base.Finish();
    }
}
