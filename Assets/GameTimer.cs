using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using static System.Net.Mime.MediaTypeNames;

public class GameTimer : MonoBehaviour
{
    public float currentTime = 0f;
    public bool isTiming = true;

    public int scor = 0;
    public TMP_Text textScor;

    public TMP_Text timerText;
    public GameObject gameOverPanel;
    public TMP_Text winnerText;

    void Update()
    {
        if (isTiming)
        {
            currentTime += Time.deltaTime;
            DisplayTime(currentTime);
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void AdaugaPunct()
    {
        scor = scor + 1; 

        if (textScor != null)
        {
            textScor.text = "Scor: " + scor.ToString();
        }
    }

    public void ResetScore()
    {
        scor = 0;

        if(textScor != null)
        {
            textScor.text = "Scor: " + scor.ToString();
        }
    }

    public void FinishRace()
    {
        isTiming = false;
        float minutes = Mathf.FloorToInt(currentTime / 60);
        float seconds = Mathf.FloorToInt(currentTime % 60);
        string timpFinal = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (winnerText != null) winnerText.text = "GAME OVER\nTimp: " + timpFinal + "\nScor Final: " + scor;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}