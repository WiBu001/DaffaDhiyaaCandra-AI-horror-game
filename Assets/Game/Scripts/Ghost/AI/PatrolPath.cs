using UnityEngine;

public class PatrolPath : MonoBehaviour
{
    [SerializeField]
    private Transform[] _waypoints; // Daftar waypoint untuk jalur patrol

    private int _currentIndex = 0; // Indeks waypoint saat ini

    public Vector3 CurrentWaypoint => _waypoints[_currentIndex].position; // Posisi waypoint saat ini

    // Pindah ke waypoint berikutnya secara melingkar
    public void MoveToNextWaypoint()
    {
        _currentIndex = (_currentIndex + 1) % _waypoints.Length; // Pindah ke waypoint berikutnya secara melingkar
    }

    // Cek apakah waypoint tersedia
    public bool HasWaypoints()
    {
        return _waypoints != null && _waypoints.Length > 0; // Cek apakah waypoint tersedia
    }

    // Menggambar gizmo jalur patrol di Scene view
    private void OnDrawGizmos()
    {
        if (_waypoints == null || _waypoints.Length == 0)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        for (int i = 0; i < _waypoints.Length; i++)
        {
            if (_waypoints[i] == null)
            {
                continue;
            }

            Gizmos.DrawSphere(_waypoints[i].position, 0.2f); // Menggambar titik waypoint

            int nextIndex = (i + 1) % _waypoints.Length;
            if (_waypoints[nextIndex] != null)
            {
                Gizmos.DrawLine(_waypoints[i].position, _waypoints[nextIndex].position); // Menggambar garis antar waypoint
            }
        }
    }
}
