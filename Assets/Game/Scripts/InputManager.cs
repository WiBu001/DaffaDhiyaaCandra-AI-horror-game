using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static GameInputAction;

public class InputManager : MonoBehaviour, IPlayerActions{
    private GameInputAction _inputAction;
    public UnityEvent<Vector2> OnMoveInput;

    public UnityEvent<bool> OnSprintInput;

    private void Awake(){
        _inputAction = new GameInputAction(); // Membuat object GameInputAction
        _inputAction.Enable(); // Mengaktifkan input action
        _inputAction.Player.Enable(); // Mengaktifkan action map player
        _inputAction.Player.SetCallbacks(this); // Memberi tahu class ini mendapat input dari action map player
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnMove(InputAction.CallbackContext context){
        OnMoveInput?.Invoke(context.ReadValue<Vector2>());
        Debug.Log(context.ReadValue<Vector2>());
    }

    public void OnInteract(InputAction.CallbackContext context){
        if(context.performed){
            Debug.Log("Interact");
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnSprintInput?.Invoke(true);
        }
        if (context.canceled)
        {
            OnSprintInput?.Invoke(false);
        }
    }
}
