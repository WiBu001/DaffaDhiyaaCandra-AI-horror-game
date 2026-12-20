public interface IInteractable
{
    public string Name { get; } // Nama objek yang dapat diinteraksi
    public void Interact(PlayerCharacter character); // Fungsi yang dipanggil saat karakter berinteraksi
}
