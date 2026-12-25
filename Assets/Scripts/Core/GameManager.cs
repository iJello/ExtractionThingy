using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    [SerializeField] private GameObject endGamePanel;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private Button continueButton;

    private bool gameEnded = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (endGamePanel != null)
        {
            endGamePanel.SetActive(false);
        }

        if (continueButton != null)
        {
            continueButton.onClick.AddListener(GoToMainBase);
        }
    }

    public void Win()
    {
        ShowEndPanel("You Win!");
    }

    public void Lose()
    {
        ShowEndPanel("You Lost!");
        Application.Quit();

    }

    private void ShowEndPanel(string text)
    {
        if (gameEnded)
        {
            return;
        }
        gameEnded = true;

        if (resultText != null)
        {
            resultText.text = text;
        }

        if (endGamePanel != null)
        {
            endGamePanel.SetActive(true);
        }
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            CameraMovement cam = player.GetComponentInChildren<CameraMovement>();
            if (cam != null)
            {
                cam.enabled = false;
            }
        }
        
        Time.timeScale = 0f;
    }

    public void GoToMainBase()
    {
        Time.timeScale = 1f;

        if (endGamePanel != null)
        {
            endGamePanel.SetActive(false);
        }

        gameEnded = false;

        SceneManager.LoadScene("MainBase");
    }
}