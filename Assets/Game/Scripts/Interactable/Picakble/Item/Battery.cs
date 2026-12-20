using UnityEngine;
 
public class Battery : Item
{
    public override void Pickup(PlayerCharacter character)
    {
        base.Pickup(character); // Memanggil fungsi pickup dari kelas induk
        character.Flashlight.RefillBatteryLevel(); // Mengisi ulang baterai senter karakter
    }
}
