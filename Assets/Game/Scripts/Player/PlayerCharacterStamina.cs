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
    private float _currentStamina; // Nilai stamina saat ini

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _currentStamina = _maxStamina; // Mengisi stamina penuh saat pertama kali dijalankan
    }

    public void CalculateStamina()
    {
        if (_characterMovement.IsSprint) // Cek apakah karakter sedang sprint
        {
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
            _currentStamina = _currentStamina + _staminaRegenValue * Time.deltaTime; // Mengisi stamina saat tidak sprint
        }
        _currentStamina = Mathf.Clamp(_currentStamina, 0, _maxStamina); // Membatasi stamina antara 0 dan maxStamina
    }

    // Update is called once per frame
    void Update()
    {
        CalculateStamina();
    }
}
