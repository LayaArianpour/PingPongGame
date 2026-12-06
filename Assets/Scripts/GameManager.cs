using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public int maxGameScore=5;

    public GameObject ball;
    public GameObject player1;
    public GameObject player1Goal;

    public GameObject player2;
    public GameObject player2Goal;

    public TMP_Text player1ScoreText;
    public TMP_Text player2ScoreText;

    public int player1ScoreCount;
    public int player2ScoreCount;

    public bool AiGame;


    public void Player1Score()
    {
        player1ScoreCount++;
        player1ScoreText.text=player1ScoreCount.ToString();
        CheckVictory();
        ResetPosition();
    }

    public void Player2Score()
    {
        player2ScoreCount++;
        player2ScoreText.text=player2ScoreCount.ToString();
        CheckVictory();
        ResetPosition();
    }

    private void ResetPosition()
    {
        // ball.GetComponent<Ball>().Reset();
        // player1.GetComponent<Players>().Reset();
        // player2.GetComponent<Players>().Reset();

        if (AiGame)
        {
            ball.GetComponent<Ball>().Reset();
            player1.GetComponent<Players>().Reset();
        }
        else
        {
            ball.GetComponent<Ball>().Reset();
            player1.GetComponent<Players>().Reset();
            player2.GetComponent<Players>().Reset();
        }

    }

    public void CheckVictory()
    {
        if (player1ScoreCount == maxGameScore)
        {
            SceneManager.LoadScene("Win1Scene");
        }
        if (player2ScoreCount == maxGameScore)
        {
            SceneManager.LoadScene("Win2Scene");
        }
    }
}
