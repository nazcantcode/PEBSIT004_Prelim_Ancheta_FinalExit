
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject howToPlayPanel;
    public GameObject playerProfilePanel;

    [Header("Player Statistics")]
    public TMP_Text playerStatsText;

    void Start()
    {
        howToPlayPanel.SetActive(false);

        bool hasProfile =
            PlayerProfileManager.Instance != null &&
            !string.IsNullOrEmpty(
                PlayerProfileManager.Instance.PlayerName
            );

        mainMenuPanel.SetActive(hasProfile);
        playerProfilePanel.SetActive(!hasProfile);

        RefreshPlayerStats();
    }

    public void ShowMainMenu()
    {
        playerProfilePanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        mainMenuPanel.SetActive(true);

        RefreshPlayerStats();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void OpenHowToPlay()
    {
        mainMenuPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);
        mainMenuPanel.SetActive(true);

        RefreshPlayerStats();
    }

    public void ExitGame()
    {
        Debug.Log("Exit Game");
        Application.Quit();
    }

    // ==========================================
    // PLAYER STATISTICS
    // ==========================================

    public void RefreshPlayerStats()
    {
        if (PlayerProfileManager.Instance == null ||
            playerStatsText == null)
        {
            return;
        }

        PlayerProfileManager profile =
            PlayerProfileManager.Instance;

        playerStatsText.text =
            "Player: " + profile.PlayerName +
            "\nBest Score: " + profile.BestScore +
            "\nHighest Room: " + profile.HighestRoom + "/5";
    }

    // ==========================================
    // RESET PLAYER PROFILE
    // ==========================================

    public void ResetPlayerProfile()
    {
        if (PlayerProfileManager.Instance == null)
        {
            Debug.LogError("Player Profile Manager not found.");
            return;
        }

        PlayerProfileManager.Instance.ResetProfile();

        mainMenuPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        playerProfilePanel.SetActive(true);

        PlayerProfileUI profileUI =
            playerProfilePanel.GetComponent<PlayerProfileUI>();

        if (profileUI != null)
        {
            profileUI.ClearProfileForm();
        }

        RefreshPlayerStats();

        Debug.Log("Player profile has been reset.");
    }
}
