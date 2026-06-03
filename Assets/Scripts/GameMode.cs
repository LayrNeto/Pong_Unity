using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMode : MonoBehaviour
{
    public GameObject opponent;

    void Start()
    {
        PCMovement aiMovement = opponent.GetComponent<PCMovement>();
        PlayerMovement player2Movement = opponent.GetComponent<PlayerMovement>();

        if (MenuManager.Solo)
        {
            if (aiMovement) aiMovement.enabled = true;
            if (player2Movement) player2Movement.enabled = false;
        }
        else
        {
            if (aiMovement) aiMovement.enabled = false;
            if (player2Movement) player2Movement.enabled = true;
            
        }
    }
    public void PlayAgain()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene");
    }
}
