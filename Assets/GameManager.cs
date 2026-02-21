using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject startBtn;
    public bird birdBek;
    public Text gameOverTxt;
    public float timerBack = 5;
    private void Start()
    {
        gameOverTxt.gameObject.SetActive(false);
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    private void Update()
    {
        if (birdBek.isDead)
        {
            gameOverTxt.gameObject.SetActive(true);
            timerBack -= Time.unscaledDeltaTime;
        }
        gameOverTxt.text = "Restarting in" + (timerBack).ToString("0");

        if (timerBack < 0)
        {
            RestartGame();
        }
    }

    public void StartGame()
    {
        startBtn.SetActive(false);
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
    }
    public void RestartGame()
    {
        EditorSceneManager.LoadScene(0);
    }
}
