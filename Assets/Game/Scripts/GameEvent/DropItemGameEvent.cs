using UnityEngine;

public class DropItemGameEvent : GameEventBase
{
    [SerializeField]
    private GameObject _itemObject; // Referensi ke objek item yang akan dijatuhkan

    [SerializeField]
    private Transform _dropPosition; // Posisi tempat item dijatuhkan

    public override void Trigger()
    {
        Debug.Log($"DropItemGameEvent Trigger called. ItemObject: {_itemObject}, DropPosition: {_dropPosition}");
        if (_itemObject != null && _dropPosition != null)
        {
            _itemObject.transform.position = _dropPosition.position; // Memindahkan item ke posisi drop
            _itemObject.SetActive(true); // Menampilkan item di scene
        }
        base.Trigger();
    }

    public override void Finish()
    {
        if (_itemObject != null)
        {
            _itemObject.SetActive(false); // Menyembunyikan item saat event selesai
        }
        base.Finish();
    }
}
