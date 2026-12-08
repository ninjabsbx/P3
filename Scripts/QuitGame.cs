using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitGame : MonoBehaviour
{
    // Return to the MenuScene
    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }

    // Quit the game
    public void Quit()
    {
        Application.Quit();

        // This allows quitting to be tested in the Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
