using UnityEngine;

public class GameOverGameEvent : GameEventBase
{
    [SerializeField]
    private GameObject _gameOverScreen; // Referensi ke UI game over screen

    public override void Trigger()
    {
        if (_gameOverScreen != null)
        {
            _gameOverScreen.SetActive(true); // Menampilkan UI game over
        }

        Time.timeScale = 0; // Menghentikan waktu game
        Cursor.lockState = CursorLockMode.None; // Melepas kunci kursor
        Cursor.visible = true; // Menampilkan kursor
        base.Trigger();
    }

    public override void Finish()
    {
        Time.timeScale = 1; // Melanjutkan waktu game
        Cursor.lockState = CursorLockMode.Locked; // Mengunci kursor kembali
        Cursor.visible = false; // Menyembunyikan kursor
        base.Finish();
    }
}
