using System.Collections;
using UnityEngine;
 
public class GhostSpawner : MonoBehaviour
{
    [SerializeField]
    private GhostAIController _aiController; // Referensi ke komponen AI hantu

    [SerializeField]
    private float _minSpawnDelay = 5f; // Waktu tunggu minimum sebelum hantu muncul

    [SerializeField]
    private float _maxSpawnDelay = 8f; // Waktu tunggu maksimum sebelum hantu muncul

    [SerializeField]
    private float _minSpawnDistance = 3f; // Jarak minimum kemunculan hantu dari target

    [SerializeField]
    private float _maxSpawnDistance = 5f; // Jarak maksimum kemunculan hantu dari target
 
    private Coroutine _spawnCoroutine; // Coroutine proses spawn hantu
 
    public void RestartSpawn()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine); // Menghentikan coroutine spawn yang sedang berjalan
        }
        _spawnCoroutine = StartCoroutine(StartSpawn()); // Memulai coroutine spawn baru
    }
 
    public IEnumerator StartSpawn()
    {
        float spawnDelay = Random.Range(_minSpawnDelay, _maxSpawnDelay); // Mengambil waktu tunggu secara acak
 
        yield return new WaitForSeconds(spawnDelay); // Menunggu sebelum spawn
        if (_aiController.Target == null || _aiController.Target.IsHiding == true) // Cek apakah target ada dan tidak bersembunyi
        {
            RestartSpawn(); // Mengulang spawn jika target tidak valid
            yield break;
        }

        SpawnGhost(); // Memunculkan hantu
    }
 
    public void SpawnGhost()
    {
        float spawnDistance = Random.Range(_minSpawnDistance, _maxSpawnDistance); // Mengambil jarak spawn secara acak
        Vector3 spawnPos = _aiController.Target.transform.position - _aiController.Target.transform.forward * spawnDistance; // Menghitung posisi spawn di belakang target
        spawnPos.y = _aiController.Target.transform.position.y; // Menyamakan ketinggian spawn dengan posisi target
 
        _aiController.NavMeshAgent.enabled = true; // Mengaktifkan NavMesh hantu
        _aiController.NavMeshAgent.Warp(spawnPos); // Memindahkan hantu ke posisi spawn
        _aiController.transform.LookAt(_aiController.Target.transform); // Mengarahkan hantu ke target
 
        _aiController.gameObject.SetActive(true); // Mengaktifkan objek hantu
 
        _aiController.BehaviorGraphAgent.SetVariableValue("LastSeenPosition", _aiController.Target.transform.position); // Mengatur posisi terakhir target pada behavior graph
        _aiController.BehaviorGraphAgent.enabled = true; // Mengaktifkan behavior graph hantu
    }
}
