using System.Collections;
using UnityEngine;

public class PlayerCharacterStamina : MonoBehaviour
{

    [SerializeField]
    private PlayerCharacterMovement _characterMovement; // Referensi ke komponen pergerakan karakter

    [SerializeField]
    private float _maxStamina = 100; // Nilai maksimal stamina

    [SerializeField]
    private float _sprintStaminaCost = 20; // Stamina yang dikurangi per detik saat sprint

    [SerializeField]
    private float _staminaRegenValue = 20; // Stamina yang ditambah per detik saat tidak sprint

    [SerializeField]
    private AudioSource _breathingAudio;

    private float _currentStamina; // Nilai stamina saat ini

    private Coroutine _stopRegenStaminaCoroutine;
    private bool _isWaitingRegenStamina;

    // Mengisi stamina penuh saat pertama kali dijalankan
    private void Awake()
    {
        _currentStamina = _maxStamina; // Mengisi stamina penuh saat pertama kali dijalankan
    }

    // Memperbarui UI stamina setelah semua Awake selesai
    private void Start()
    {
        HUDManager.Instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);
    }

    // Menghitung stamina berdasarkan status sprint karakter
    public void CalculateStamina()
    {
        if (_characterMovement.IsSprint) // Cek apakah karakter sedang sprint
        {
            if (_stopRegenStaminaCoroutine != null)
            {
                StopCoroutine(_stopRegenStaminaCoroutine);
                _stopRegenStaminaCoroutine = null;
            }

            _isWaitingRegenStamina = false;

            if(_currentStamina > 0) // Cek apakah stamina masih ada
            {
                _currentStamina = _currentStamina - _sprintStaminaCost * Time.deltaTime; // Mengurangi stamina saat sprint
            }
            else
            {
                _characterMovement.SetSprint(false); // Menghentikan sprint saat stamina habis
            }
        }
        else
        {
            if (_currentStamina < _maxStamina)
            {
                _currentStamina = _currentStamina + _staminaRegenValue * Time.deltaTime; // Mengisi stamina saat tidak sprint
            }
            else if (_isWaitingRegenStamina == false)
            {
                _stopRegenStaminaCoroutine = StartCoroutine(StopRegenStaminaWait());
                _isWaitingRegenStamina = true;
            }
        }
        _currentStamina = Mathf.Clamp(_currentStamina, 0, _maxStamina); // Membatasi stamina antara 0 dan maxStamina
        HUDManager.Instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);
        _breathingAudio.volume = 1 - (_currentStamina / _maxStamina);
    }

    // Update is called once per frame
    void Update()
    {
        CalculateStamina();
    }

    // Menunggu sebelum menyembunyikan UI stamina setelah stamina penuh
    private IEnumerator StopRegenStaminaWait()
    {
        yield return new WaitForSeconds(1f);
        HUDManager.Instance.StaminaUI.SetVisible(false);
    }
}
