using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 

public class GameOverManager : MonoBehaviour
{
    [Header("UI 연결")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI killResultText; 

    [Header("HUD (게임 중 화면)")]
    public TextMeshProUGUI hudAliveText;   
    public TextMeshProUGUI hudKillText;    

    private int killCount = 0; 
    private int aliveCount = 0; 

    void Start()
    {
        UpdateUI(); 
    }

    public void RegisterZombie()
    {
        aliveCount++; 
        UpdateUI();
    }

    public void OnZombieDead()
    {
        aliveCount--; 
        killCount++;  

        UpdateUI();
    }

    void UpdateUI()
    {
        if (hudAliveText != null)
            hudAliveText.text = "살아있는 좀비 수 : " + aliveCount;

        if (hudKillText != null)
            hudKillText.text = "죽인 좀비 수 : " + killCount;
    }

    public void OnPlayerDead()
    {
        gameOverPanel.SetActive(true);

        if (killResultText != null)
        {
            killResultText.text = "Total Kills: " + killCount;
        }

        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void OnClickRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }

    public void OnClickMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}