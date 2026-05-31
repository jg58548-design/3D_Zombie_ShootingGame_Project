using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject descriptionPanel;
    public AudioSource btnSound;
    public GameObject descriptionButton;

    public void OnClickStartGame()
    {
        if (btnSound != null) btnSound.Play();
        SceneManager.LoadScene("SampleScene");
    }

    public void OnClickOpenDescription()
    {
        if (btnSound != null) btnSound.Play();

        descriptionPanel.SetActive(true);   
        descriptionButton.SetActive(false); 
    }

    public void OnClickCloseDescription()
    {
        if (btnSound != null) btnSound.Play();

        descriptionPanel.SetActive(false);  
        descriptionButton.SetActive(true);  
    }
}