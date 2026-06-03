using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static bool Solo { get; private set; }

    public void PlaySolo()
    {
        Solo = true;
        SceneManager.LoadScene("GameScene");
    }

    public void PlayPvP()
    {
        Solo = false;
        SceneManager.LoadScene("GameScene");
    }

    public void Quit()
    {
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
