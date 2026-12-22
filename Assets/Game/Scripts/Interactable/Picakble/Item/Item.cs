using UnityEngine;
using UnityEngine.Events;
 
public class Item : MonoBehaviour, IInteractable, IPickable
{
    [SerializeField]
    protected ItemData _itemData; // Data item yang disimpan
 
    public string Name => _itemData.Name; // Nama item dari data item

    public UnityEvent OnItemPicked; // Event yang dipanggil saat item diambil
 
    [ContextMenu("Interact Item")]
    // Memanggil fungsi pickup saat berinteraksi dengan item
    public virtual void Interact(PlayerCharacter character)
    {
        Pickup(character); // Memanggil fungsi pickup saat berinteraksi
    }
 
    // Mengambil item, menambahkannya ke inventory, dan menghancurkan objek dari scene
    public virtual void Pickup(PlayerCharacter character)
    {
        ItemData newData = new ItemData(_itemData.ID, _itemData.Name); // Membuat data item baru
        character.Inventory.AddItems(newData); // Menambahkan item ke inventory karakter
        OnItemPicked?.Invoke(); // Memanggil event saat item diambil
        Destroy(gameObject); // Menghancurkan objek item dari scene
    }
}
