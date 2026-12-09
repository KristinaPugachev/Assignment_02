using TMPro;
using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    public TMP_Text endGameText;
    private string YouWonMessage = "You Won";
    private string YouLoseMessage = "You Lose";
    private bool gameOver;
    
    private void Awake()
    {
        if (endGameText == null)
        {
            Debug.Log(gameObject.name + ": endGameText is not assigned.");
            return;
        }

        endGameText.gameObject.SetActive(false);
    }
    
    public void ShowYouWon()
    {
        ShowEndMessage(YouWonMessage);
    }
    
    public void ShowYouLose()
    {
        ShowEndMessage(YouLoseMessage);
    }
    
    private void ShowEndMessage(string message)
    {
        if (endGameText == null || gameOver)
        {
            return;
        }
        gameOver = true;
        endGameText.text = message;
        endGameText.gameObject.SetActive(true);
    }
}
