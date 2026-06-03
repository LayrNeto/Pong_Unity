using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance {get; private set;}
    public GameObject gameoverScreen;

    public Text gameoverText;
    public Text textA;
    public Text textB;
    public int scoreA;
    public int scoreB;
    public int maxScore;

    private void Awake() 
    { 
        if(Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
    }

    public void AddScoreA()
    {
        scoreA++;
        textA.text = scoreA.ToString();
        if (scoreA >= maxScore)
        {
            WonGame("PLAYER 1");
        }
    }

    public void AddScoreB()
    {
        scoreB++;
        textB.text = scoreB.ToString();
        if (scoreB >= maxScore)
        {
            if (MenuManager.Solo) WonGame("PC");
            else WonGame("PLAYER 2");
        }
    }

    private void WonGame(string winner)
    {
        gameoverText.text = $"{winner} WON!";
        gameoverScreen.SetActive(true);
        Time.timeScale = 0f;
    }
}
