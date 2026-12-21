using UnityEngine;

public class GameOverGameEvent : GameEventBase
{
    [SerializeField]
    private GameObject _gameOverScreen; // Referensi ke UI game over screen

    // Menampilkan UI game over dan menghentikan waktu game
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

    // Menyembunyikan UI game over dan melanjutkan waktu game
    public override void Finish()
    {
        Time.timeScale = 1; // Melanjutkan waktu game
        Cursor.lockState = CursorLockMode.Locked; // Mengunci kursor kembali
        Cursor.visible = false; // Menyembunyikan kursor
        base.Finish();
    }
}
