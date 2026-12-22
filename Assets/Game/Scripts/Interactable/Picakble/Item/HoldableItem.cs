using System.Collections;
using UnityEngine;

// Item yang membutuhkan waktu tahan tombol interaksi sebelum dapat diambil
public class HoldableItem : Item
{
    [SerializeField]
    private float _holdDuration = 6f; // Durasi tahan tombol untuk mengambil item

    private Coroutine _holdCoroutine; // Coroutine proses tahan tombol

    // Memulai proses tahan tombol saat berinteraksi
    public override void Interact(PlayerCharacter character)
    {
        if (_holdCoroutine == null)
        {
            _holdCoroutine = StartCoroutine(HoldToPickup(character)); // Memulai coroutine tahan tombol
        }
    }

    // Menunggu durasi tahan tombol sebelum mengambil item
    private IEnumerator HoldToPickup(PlayerCharacter character)
    {
        yield return new WaitForSeconds(_holdDuration); // Menunggu durasi tahan tombol
        Pickup(character); // Mengambil item setelah durasi tahan tombol selesai
        _holdCoroutine = null;
    }

    // Mengambil item tanpa menghancurkan objek di scene
    public override void Pickup(PlayerCharacter character)
    {
        ItemData newData = new ItemData(_itemData.ID, _itemData.Name); // Membuat data item baru
        character.Inventory.AddItems(newData); // Menambahkan item ke inventory karakter
        OnItemPicked?.Invoke(); // Memanggil event saat item diambil
    }

    private void OnDisable()
    {
        if (_holdCoroutine != null)
        {
            StopCoroutine(_holdCoroutine); // Menghentikan coroutine saat objek dinonaktifkan
            _holdCoroutine = null;
        }
    }
}
