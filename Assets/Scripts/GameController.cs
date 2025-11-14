using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private int coins = 0;
    private int score = 0;
    [SerializeField] TextMeshProUGUI coinText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] GameObject gameOverPanel;

    public void UpdateScore(Vector3 pos)
    {
        if (score < pos.y)score = (int)pos.y;
    }

    public void AddCoin(int count)
    {
        if (count > 0)
        {
            coins += count; 
        }
    }

    public void enableGameOverPanel()
    {
        gameOverPanel.SetActive(true);
    }

    public void restart()
    {
        SceneManager.LoadScene(0);
    }
    public void Quit()
    {
        Application.Quit();
    }

    private void LateUpdate()
    {
        coinText.SetText(coins.ToString());
        scoreText.SetText("Score:" + score.ToString());
    }
}
