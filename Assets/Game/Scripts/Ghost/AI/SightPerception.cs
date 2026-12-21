using UnityEngine;
 
public class SightPerception : MonoBehaviour
{
    [SerializeField]
    private Transform _eyePosition; // Posisi mata hantu untuk menghitung penglihatan

    [SerializeField]
    private Transform _target; // Referensi ke transform target

    [SerializeField]
    private float _viewDistance = 10f; // Jarak maksimal penglihatan hantu

    [SerializeField]
    private float _viewAngle = 70f; // Sudut pandang hantu dalam derajat

    [SerializeField]
    private LayerMask _targetLayer; // Layer target yang dapat terdeteksi
 
    public bool CanSeePlayer { get; private set; } // Status apakah hantu dapat melihat target
    public Vector3 LastSeenPosition { get; private set; } // Posisi terakhir target yang terlihat
 
    private void Update()
    {
        CanSeePlayer = CheckSight(); // Memperbarui status penglihatan setiap frame
    }
 
    public bool CheckSight()
    {
        if (_target == null) // Cek apakah target ada
        {
            return false;
        }
        float distance = Vector3.Distance(_eyePosition.position, _target.position); // Menghitung jarak ke target
        if (distance > _viewDistance) // Cek apakah target dalam jarak pandang
        {
            return false;
        }
 
        Vector3 dirToTarget = _target.position - _eyePosition.position;
        float angle = Vector3.Angle(_eyePosition.forward, dirToTarget); // Menghitung sudut ke target
        if (angle > _viewAngle * 0.5f) // Cek apakah target dalam sudut pandang
        {
            return false;
        }

        bool isSeeTarget = Physics.Raycast(_eyePosition.position, dirToTarget.normalized, out RaycastHit hit, _viewDistance, _targetLayer); // Menembak raycast ke arah target

        if (isSeeTarget == true)
        {
            if (hit.transform == _target) // Cek apakah raycast mengenai target
            {
                LastSeenPosition = _target.position; // Menyimpan posisi terakhir target yang terlihat
                return true;
            }
        }
        return false;
    }

    private void OnDrawGizmos()
    {
        if (_eyePosition == null)
        {
            return;
        }
 
        Gizmos.color = Color.red;
        bool isSeeTarget = CheckSight();
        if (isSeeTarget == true)
        {
            Gizmos.color = Color.green; // Mengubah warna gizmo menjadi hijau saat target terlihat
        }

        Gizmos.DrawWireSphere(_eyePosition.position, _viewDistance); // Menggambar lingkaran jarak pandang
 
        Vector3 left = Quaternion.Euler(0, -_viewAngle / 2, 0) * _eyePosition.forward;
        Vector3 right = Quaternion.Euler(0, _viewAngle / 2, 0) * _eyePosition.forward;

        Gizmos.DrawRay(_eyePosition.position, left * _viewDistance); // Menggambar batas kiri sudut pandang
        Gizmos.DrawRay(_eyePosition.position, right * _viewDistance); // Menggambar batas kanan sudut pandang
    }
}
