using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
   
    void Update()
    {
        
    }

    public void OnePlayer()
    {
        SceneManager.LoadScene("Game1PlayerScene");
    }

    public void TwoPlayer()
    {
        SceneManager.LoadScene("Game2PlayerScene");
    }
}
