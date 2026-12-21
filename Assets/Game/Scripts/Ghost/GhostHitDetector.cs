using UnityEngine;

public class GhostHitDetector : MonoBehaviour
{
    [SerializeField]
    private string _playerTag = "Player"; // Tag player yang akan dideteksi

    [SerializeField]
    private string _gameOverEventID; // ID game event yang akan dipicu saat game over

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_playerTag) == true) // Cek apakah objek yang bertabrakan adalah player
        {
            GameEventManager.Instance.TriggerEvent(_gameOverEventID); // Memicu game over event
        }
    }
}
