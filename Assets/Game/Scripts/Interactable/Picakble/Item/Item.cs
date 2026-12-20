using UnityEngine;
using UnityEngine.Events;
 
public class Item : MonoBehaviour, IInteractable, IPickable
{
    [SerializeField]
    private ItemData _itemData; // Data item yang disimpan
 
    public string Name => _itemData.Name; // Nama item dari data item

    public UnityEvent OnItemPicked; // Event yang dipanggil saat item diambil
 
    [ContextMenu("Interact Item")]
    public void Interact(PlayerCharacter character)
    {
        Pickup(character); // Memanggil fungsi pickup saat berinteraksi
    }
 
    public virtual void Pickup(PlayerCharacter character)
    {
        ItemData newData = new ItemData(_itemData.ID, _itemData.Name); // Membuat data item baru
        character.Inventory.AddItems(newData); // Menambahkan item ke inventory karakter
        OnItemPicked?.Invoke(); // Memanggil event saat item diambil
        Destroy(gameObject); // Menghancurkan objek item dari scene
        
    }
}
