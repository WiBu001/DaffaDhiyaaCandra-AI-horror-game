using UnityEngine;

// Menghentikan pergerakan ghost saat flashlight player diarahkan ke ghost
public class FlashlightRepel : MonoBehaviour
{
    [SerializeField]
    private GhostAIController _aiController; // Referensi ke komponen AI hantu

    [SerializeField]
    private PlayerCharacter _player; // Referensi ke karakter player

    [SerializeField]
    private float _repelAngle = 30f; // Sudut maksimal flashlight ke ghost untuk efek repel

    [SerializeField]
    private LayerMask _blockingLayer; // Layer yang menghalangi cahaya flashlight

    private bool _isRepelled; // Status apakah ghost sedang dihentikan

    // Mengecek dan menerapkan efek repel setiap frame
    private void Update()
    {
        if (_player == null || _aiController == null)
        {
            return;
        }

        bool shouldRepel = CheckFlashlightRepel(); // Mengecek apakah flashlight mengarah ke ghost

        if (shouldRepel == true && _isRepelled == false)
        {
            _isRepelled = true;
            _aiController.NavMeshAgent.isStopped = true; // Menghentikan pergerakan ghost
        }
        else if (shouldRepel == false && _isRepelled == true)
        {
            _isRepelled = false;
            _aiController.NavMeshAgent.isStopped = false; // Melanjutkan pergerakan ghost
        }
    }

    // Mengecek apakah flashlight aktif dan diarahkan ke ghost
    private bool CheckFlashlightRepel()
    {
        if (_player.Flashlight.HasFlashlight == false) // Cek apakah player memiliki flashlight
        {
            return false;
        }

        Light flashlight = Camera.main.GetComponentInChildren<Light>();
        if (flashlight == null || flashlight.enabled == false) // Cek apakah flashlight menyala
        {
            return false;
        }

        Vector3 dirToGhost = transform.position - Camera.main.transform.position;
        float angle = Vector3.Angle(Camera.main.transform.forward, dirToGhost); // Menghitung sudut antara arah kamera dan ghost

        if (angle > _repelAngle) // Cek apakah ghost dalam sudut flashlight
        {
            return false;
        }

        bool isBlocked = Physics.Raycast(Camera.main.transform.position, dirToGhost.normalized, dirToGhost.magnitude, _blockingLayer); // Cek apakah ada penghalang antara flashlight dan ghost
        if (isBlocked == true)
        {
            return false;
        }

        return true;
    }
}
