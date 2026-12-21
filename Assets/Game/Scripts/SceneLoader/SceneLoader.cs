using UnityEngine;
using UnityEngine.SceneManagement;
 
public class SceneLoader : MonoBehaviour
{
    // Memuat scene berdasarkan nama yang diberikan
    public void LoadScene(string scene)
    {
        SceneManager.LoadScene(scene);
    }
 
    // Menutup aplikasi
    public void Exit()
    {
        Application.Quit();
    }
}
