using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{

    [SerializeField]
    private CharacterController _characterController; // Referensi ke komponen CharacterController

    [SerializeField] 
    private float _gravityScale = 1; // Skala gravitasi yang diterapkan pada karakter

    [SerializeField]
    private float _walkSpeed = 1; // Kecepatan berjalan karakter

    [SerializeField]
    private float _sprintSpeed = 2; // Kecepatan berlari karakter

    [SerializeField]
    private float _acceleration = 0.5f; // Nilai akselerasi karakter

    private Vector3 __movementDirection; // Arah pergerakan karakter

    private float _currentSpeed = 1f; // Kecepatan karakter saat ini
    private Vector3 _velocityXZ; // Kecepatan karakter pada sumbu X dan Z
    private float _velocityY; // Kecepatan karakter pada sumbu Y
    private bool _isGrounded; // Cek apakah karakter berada di tanah

    private bool _isSprint;
    public bool IsSprint => _isSprint; // Properti untuk mengecek apakah karakter sedang sprint

     public bool Enabled { get; private set; } = true; // Status apakah pergerakan karakter aktif

    public void SetMovementDirection(Vector2 inputDirection){
        __movementDirection = new Vector3(inputDirection.x, 0, inputDirection.y); // Mengubah input 2D menjadi arah 3D
    }

    private void CalculateVelocityXZ(){
        Transform cameraTransform = Camera.main.transform;
        Vector3 xDirection = __movementDirection.x * cameraTransform.right; // Arah kanan kamera
        Vector3 zDirection = __movementDirection.z * cameraTransform.forward; // Arah depan kamera
        Vector3 direction = xDirection + zDirection;

        direction.y = 0;    

        if(__movementDirection.magnitude >= 0.01){
            _velocityXZ = direction.normalized * _currentSpeed * Time.deltaTime; // Menghitung kecepatan XZ
        }else{
            _velocityXZ = Vector3.zero;
        }
    }

    private void CalculateVelocityY(){
        _velocityY = _velocityY + Physics.gravity.y * _gravityScale * Time.deltaTime; // Menghitung kecepatan Y berdasarkan gravitasi
    }

    public void Move(){
        if(Enabled == true) // Cek apakah pergerakan karakter aktif
        {
            CalculateVelocityXZ();
            CalculateVelocityY();
            Vector3 velocity = new Vector3(_velocityXZ.x, _velocityY, _velocityXZ.z);
            _characterController.Move(velocity); // Menggerakkan karakter sesuai kecepatan
        }
    }

    private void CheckIsGrounded(){
        LayerMask groundLayer = LayerMask.GetMask("Ground");
        _isGrounded = Physics.CheckSphere(transform.position, 0.5f, groundLayer); // Mengecek apakah karakter menyentuh tanah
    }
    
    private void ResetVelocityY(){
        if(_isGrounded == true && _velocityY < 0){
            _velocityY = -2; // Mereset kecepatan Y saat karakter menyentuh tanah
        }
    }

    public void SetSprint(bool isSprint) 
    { 
        _isSprint = isSprint; // Mengatur status sprint karakter
        if (isSprint == true)
        {
            HUDManager.Instance.StaminaUI.SetVisible(true);
        }
    } 

    private void CalculateAcceleration()
    {
        if(__movementDirection.magnitude > 0.01)
        {
            if (_isSprint)
            {
                _currentSpeed = _currentSpeed + _acceleration * Time.deltaTime; // Menambah kecepatan saat sprint
            }
            else
            {
                _currentSpeed = _currentSpeed - _acceleration * Time.deltaTime; // Mengurangi kecepatan saat tidak sprint
            }
            _currentSpeed = Mathf.Clamp(_currentSpeed, _walkSpeed, _sprintSpeed); // Membatasi kecepatan antara walkSpeed dan sprintSpeed
        }
        else
        {
            _currentSpeed = 0; // Menghentikan karakter saat tidak ada input
        }
    }

    //Update is called once per frame
    private void Update()
    {
        CheckIsGrounded();
        CalculateAcceleration();
        ResetVelocityY();
        Move();
    }

    public void SetEnabled(bool isEnabled)
    {
        Enabled = isEnabled; // Mengaktifkan atau menonaktifkan pergerakan karakter
    }
}
