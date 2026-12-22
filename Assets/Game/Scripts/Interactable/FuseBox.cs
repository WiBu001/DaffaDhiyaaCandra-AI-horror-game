using UnityEngine;
using UnityEngine.Events;

// Kotak fuse yang membutuhkan sejumlah item sebelum dapat diinteraksi untuk mengambil kunci
public class FuseBox : MonoBehaviour, IInteractable
{
    [SerializeField]
    private string _name; // Nama fuse box

    [SerializeField]
    private string[] _requiredItemIDs; // ID item yang dibutuhkan untuk mengaktifkan fuse box

    [SerializeField]
    private ItemData _rewardItem; // Item yang diberikan setelah fuse box aktif

    [SerializeField]
    private PlayerCharacter _player; // Referensi ke karakter player

    public UnityEvent OnActivated; // Event yang dipanggil saat fuse box aktif

    public string Name => _name;

    // Mengecek apakah semua item yang dibutuhkan sudah ada di inventory
    private bool HasAllRequiredItems()
    {
        foreach (string id in _requiredItemIDs)
        {
            if (_player.Inventory.CheckItem(id) == false) // Cek apakah item ada di inventory
            {
                return false;
            }
        }
        return true;
    }

    // Berinteraksi dengan fuse box, memberikan reward jika semua item terpenuhi
    public void Interact(PlayerCharacter character)
    {
        if (HasAllRequiredItems() == false) // Cek apakah semua item terpenuhi
        {
            return;
        }

        ItemData newData = new ItemData(_rewardItem.ID, _rewardItem.Name); // Membuat data item reward baru
        character.Inventory.AddItems(newData); // Menambahkan item reward ke inventory
        OnActivated?.Invoke(); // Memanggil event saat fuse box aktif
    }
}
