using System.Collections.Generic;
using UnityEngine;
 
public class GameEventManager : MonoBehaviour
{
    private Dictionary<string, GameEventBase> _gameEvents = new Dictionary<string, GameEventBase>(); // Daftar game event yang terdaftar

    private static GameEventManager _instance;
    public static GameEventManager Instance => _instance; // Properti singleton untuk mengakses GameEventManager

    private void Awake()
    {
        if (_instance != null) // Cek apakah sudah ada instance GameEventManager
        {
            Destroy(gameObject); // Menghancurkan duplikat GameEventManager
            return;
        }
 
        _instance = this; // Mengatur instance GameEventManager
    }
 
    public void Register(GameEventBase gameEvent)
    {
        if (_gameEvents.ContainsKey(gameEvent.ID) == false) // Cek apakah event belum terdaftar
        {
            _gameEvents.Add(gameEvent.ID, gameEvent); // Mendaftarkan event ke daftar
        }
    }
 
    public void Unregister(GameEventBase gameEvent)
    {
        if (_gameEvents.ContainsKey(gameEvent.ID) == true) // Cek apakah event sudah terdaftar
        {
            _gameEvents.Remove(gameEvent.ID); // Menghapus event dari daftar
        }
    }
 
    public void TriggerEvent(string id)
    {
        bool isGameEventFound = _gameEvents.TryGetValue(id, out GameEventBase gameEvent); // Mencari event berdasarkan ID
        if (isGameEventFound == true)
        {
            gameEvent.Trigger(); // Memicu event yang ditemukan
        }
    }
 
    public void FinishEvent(string id)
    {
        bool isGameEventFound = _gameEvents.TryGetValue(id, out GameEventBase gameEvent); // Mencari event berdasarkan ID
        if (isGameEventFound == true)
        {
            gameEvent.Finish(); // Menyelesaikan event yang ditemukan
        }
    }
}
