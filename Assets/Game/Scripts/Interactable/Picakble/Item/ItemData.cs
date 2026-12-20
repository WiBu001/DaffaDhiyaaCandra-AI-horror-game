[System.Serializable]
public class ItemData
{
    public string ID; // ID unik item
    public string Name; // Nama item
 
    public ItemData(string id, string name)
    {
        ID = id;
        Name = name; // Mengatur ID dan nama item
    }
}
