using UnityEngine;

public class GhostHitDetector : MonoBehaviour
{
    [SerializeField]
    private string _playerTag = "Player"; // Tag player yang akan dideteksi

    // Mendeteksi tabrakan antara ghost dan player, lalu memanggil fungsi Die pada player
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_playerTag) == true) // Cek apakah objek yang bertabrakan adalah player
        {
            PlayerCharacter player = other.GetComponent<PlayerCharacter>(); // Mengambil komponen PlayerCharacter dari objek yang bertabrakan
            if (player != null)
            {
                player.Die(); // Memanggil fungsi Die pada PlayerCharacter
            }
        }
    }
}
