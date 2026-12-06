using TMPro;
using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    public TMP_Text endGameText;
    private string YouWonMessage = "You Won";
    private string YouLoseMessage = "You Lose";
    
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
        if (endGameText == null)
        {
            return;
        }

        endGameText.text = YouWonMessage;
        endGameText.gameObject.SetActive(true);
    }
    
    public void ShowYouLose()
    {
        if (endGameText == null)
        {
            return;
        }

        endGameText.text = YouLoseMessage;
        endGameText.gameObject.SetActive(true);
    }
}
