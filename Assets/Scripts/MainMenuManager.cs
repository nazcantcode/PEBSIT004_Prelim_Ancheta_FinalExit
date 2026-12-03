
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject howToPlayPanel;
    public GameObject playerProfilePanel;

    [Header("Player Statistics")]
    public TMP_Text playerStatsText;
    public GameObject CreditsPanel { get; private set; }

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
        CreateCredits();
    }

    // Week 17 release requirement: accessible credits using the existing UI style.
    void CreateCredits()
    {
        var template = mainMenuPanel.transform.Find("HowToPlayButton").GetComponent<Button>();
        var credits = Instantiate(template, mainMenuPanel.transform);
        credits.name = "CreditsButton";
        credits.GetComponent<RectTransform>().anchoredPosition = new Vector2(700, -350);
        credits.GetComponentInChildren<TMP_Text>().text = "Credits";
        credits.onClick = new Button.ButtonClickedEvent();
        credits.onClick.AddListener(OpenCredits);

        CreditsPanel = new GameObject("CreditsPanel", typeof(RectTransform), typeof(Image));
        var rect = CreditsPanel.GetComponent<RectTransform>();
        rect.SetParent(mainMenuPanel.transform.parent, false);
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        CreditsPanel.GetComponent<Image>().color = new Color(0.025f, 0.035f, 0.06f, 0.98f);
        var label = new GameObject("CreditsText", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        label.rectTransform.SetParent(rect, false);
        label.rectTransform.anchorMin = new Vector2(0.1f, 0.25f);
        label.rectTransform.anchorMax = new Vector2(0.9f, 0.9f);
        label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
        label.font = playerStatsText.font; label.fontSize = 36;
        label.alignment = TextAlignmentOptions.Center;
        label.text = "FINAL EXIT - CREDITS\n\nDevelopment: Naz Aaron B. Ancheta\nMedieval pixel art asset FREE - Blackspire\nFree 2D Mega Pack - Brackeys\n2D Dungeon Pixel Art Tileset - Zhivko Minchev\nGameplay background source: unverified\nUnity template resources and TextMesh Pro\nLiberation Sans - Red Hat (SIL OFL 1.1)\n\nAI assistance: code review, optimization and verification\nVersion " + Application.version;
        var back = Instantiate(template, rect);
        back.name = "CreditsBackButton";
        back.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -350);
        back.GetComponentInChildren<TMP_Text>().text = "Back";
        back.onClick = new Button.ButtonClickedEvent();
        back.onClick.AddListener(CloseCredits);
        CreditsPanel.SetActive(false);
    }

    public void OpenCredits() { mainMenuPanel.SetActive(false); CreditsPanel.SetActive(true); }
    public void CloseCredits() { CreditsPanel.SetActive(false); ShowMainMenu(); }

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
