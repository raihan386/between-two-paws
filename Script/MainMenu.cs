using UnityEngine;
using UnityEngine .SceneManagement;
#if UNITY_EDITOR // Kode ini hanya berjalan di Unity Editor, tidak di build game
using UnityEditor; // Library untuk fitur-fitur Unity Editor
#endif  // Akhir dari conditional compilation
using UnityEngine.UI;


public class MainMenu : MonoBehaviour
{

    public GameObject gameOverUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        
        #if UNITY_EDITOR // Jika dijalankan di Unity Editor
        EditorApplication.isPlaying = false; // Stop play mode di Editor
        #else // Jika dijalankan di build game
        Application.Quit(); // Keluar dari aplikasi game
        #endif // Akhir dari conditional compilation

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(0);
    }


    public void GameOver()
    {
        gameOverUI.SetActive(true);
    }
}
