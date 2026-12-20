using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static GameInputAction;

public class InputManager : MonoBehaviour, IPlayerActions{
    private GameInputAction _inputAction;
    public UnityEvent<Vector2> OnMoveInput; // Event untuk meneruskan input gerakan

    public UnityEvent<bool> OnSprintInput; // Event untuk meneruskan input sprint

    public UnityEvent OnInteractInput;

    public UnityEvent OnFlashlightInput;

    private void Awake(){
        _inputAction = new GameInputAction(); // Membuat object GameInputAction
        _inputAction.Enable(); // Mengaktifkan input action
        _inputAction.Player.Enable(); // Mengaktifkan action map player
        _inputAction.Player.SetCallbacks(this); // Memberi tahu class ini mendapat input dari action map player
    }

    public void OnMove(InputAction.CallbackContext context){
        OnMoveInput?.Invoke(context.ReadValue<Vector2>()); // Memanggil OnMoveInput ke arah inputan
        Debug.Log(context.ReadValue<Vector2>());
    }

    public void OnInteract(InputAction.CallbackContext context){
        if(context.performed){ // Cek apakah tombol interaksi ditekan
            Debug.Log("Interact");
            OnInteractInput?.Invoke();
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed) // Cek apakah tombol sprint ditekan
        {
            OnSprintInput?.Invoke(true);
        }
        if (context.canceled) // Cek apakah tombol sprint dilepas
        {
            OnSprintInput?.Invoke(false);
        }
    }

    public void OnFlashlight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnFlashlightInput?.Invoke();
        }
    }
}
