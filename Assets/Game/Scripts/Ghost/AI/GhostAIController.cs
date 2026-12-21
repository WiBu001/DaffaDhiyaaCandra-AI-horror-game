using System.Collections;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
 
public class GhostAIController : MonoBehaviour
{
    [SerializeField]
    private BehaviorGraphAgent _behaviorGraphAgent; // Referensi ke komponen behavior graph hantu

    [SerializeField]
    private NavMeshAgent _navMeshAgent; // Referensi ke komponen NavMesh hantu

    [SerializeField]
    private PlayerCharacter _target; // Referensi ke karakter target hantu

    [SerializeField]
    private SightPerception _sightPerception; // Referensi ke komponen penglihatan hantu

    [SerializeField]
    private PatrolPath _patrolPath; // Referensi ke komponen jalur patrol hantu
 
    public BehaviorGraphAgent BehaviorGraphAgent => _behaviorGraphAgent; // Properti untuk mengakses behavior graph hantu
    public NavMeshAgent NavMeshAgent => _navMeshAgent; // Properti untuk mengakses NavMesh hantu
    public PlayerCharacter Target => _target; // Properti untuk mengakses target hantu
    public SightPerception SightPerception => _sightPerception; // Properti untuk mengakses penglihatan hantu
    public PatrolPath PatrolPath => _patrolPath; // Properti untuk mengakses jalur patrol hantu

    public UnityEvent OnDespawn; // Event yang dipanggil saat hantu di-despawn

    public void Despawn()
    {
        StartCoroutine(DespawnAfterEndOfFrame()); // Memulai coroutine despawn hantu
    }

    private IEnumerator DespawnAfterEndOfFrame()
    {
        if (_behaviorGraphAgent != null)
        {
            _behaviorGraphAgent.SetVariableValue("CanSeeTarget", false); // Mereset variabel CanSeeTarget pada behavior graph
            _behaviorGraphAgent.enabled = false; // Menonaktifkan behavior graph hantu
        }
 
        if (_navMeshAgent != null && _navMeshAgent.isOnNavMesh == true)
        {
            _navMeshAgent.ResetPath(); // Mereset jalur NavMesh hantu
            _navMeshAgent.enabled = false; // Menonaktifkan NavMesh hantu
        }
 
        OnDespawn?.Invoke(); // Memanggil event saat hantu di-despawn
        yield return new WaitForEndOfFrame(); // Menunggu hingga akhir frame
        gameObject.SetActive(false); // Menonaktifkan objek hantu
    }
}
