using UnityEngine;
 
public class DisplayCursor : MonoBehaviour
{
    // Menampilkan kursor dan melepas kunci kursor dari tengah layar
    public void ShowCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
