using System.Collections.Generic;
using UnityEngine;
 
public class InventoryManager : MonoBehaviour
{
    private List<ItemData> _item = new List<ItemData>(); // Daftar item yang dimiliki karakter
    public List<ItemData> Items => _item; // Properti untuk mengakses daftar item
 
    public void AddItems(ItemData item)
    {
        Items.Add(item); // Menambahkan item ke daftar inventory
    }
 
    public bool CheckItem(string id)
    {
        bool isExsists = Items.Exists(itemData => string.Equals(itemData.ID, id)); // Mengecek apakah item dengan ID tertentu ada di inventory
        return isExsists;
    }
 
    public void RemoveItem(ItemData item)
    {
        Items.Remove(item); // Menghapus item dari daftar inventory
    }
}
