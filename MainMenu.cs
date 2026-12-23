using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    [Header("Buttons")]
    public Button newGameButton;
    public Button continueButton;
    public Button settingsButton;
    public Button creditsButton;
    public Button quitButton;
    public Button backButton;
    public Button creditsBackButton;

    [Header("Settings")]
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Toggle fullscreenToggle;
    public TMP_Dropdown qualityDropdown;
    public TMP_Dropdown resolutionDropdown;

    void Start()
    {
        // Setup buttons
        if (newGameButton) newGameButton.onClick.AddListener(OnNewGame);
        if (continueButton) continueButton.onClick.AddListener(OnContinue);
        if (settingsButton) settingsButton.onClick.AddListener(OnSettings);
        if (creditsButton) creditsButton.onClick.AddListener(OnCredits);
        if (quitButton) quitButton.onClick.AddListener(OnQuit);
        if (backButton) backButton.onClick.AddListener(OnBack);
        if (creditsBackButton) creditsBackButton.onClick.AddListener(OnBack);

        // Setup settings
        if (masterVolumeSlider) masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        if (musicVolumeSlider) musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        if (sfxVolumeSlider) sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
        if (fullscreenToggle) fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        if (qualityDropdown) qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        if (resolutionDropdown) resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);

        // Load saved settings
        LoadSettings();

        // Check for save file
        if (continueButton)
        {
            continueButton.interactable = SaveSystem.Instance?.HasSave() ?? false;
        }

        ShowMainMenu();
    }

    void OnNewGame()
    {
        // Delete old save
        SaveSystem.Instance?.DeleteSave();
        
        // Load game scene
        SceneManager.LoadScene("MainScene");
    }

    void OnContinue()
    {
        SceneManager.LoadScene("MainScene");
        // SaveSystem will auto-load on scene start
    }

    void OnSettings()
    {
        mainMenuPanel?.SetActive(false);
        settingsPanel?.SetActive(true);
    }

    void OnCredits()
    {
        mainMenuPanel?.SetActive(false);
        creditsPanel?.SetActive(true);
    }

    void OnBack()
    {
        mainMenuPanel?.SetActive(true);
        settingsPanel?.SetActive(false);
        creditsPanel?.SetActive(false);
    }

    void OnQuit()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    void OnMasterVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    void OnMusicVolumeChanged(float value)
    {
        // Would need audio mixer
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    void OnSfxVolumeChanged(float value)
    {
        // Would need audio mixer
        PlayerPrefs.SetFloat("SfxVolume", value);
    }

    void OnFullscreenChanged(bool value)
    {
        Screen.fullScreen = value;
        PlayerPrefs.SetInt("Fullscreen", value ? 1 : 0);
    }

    void OnQualityChanged(int index)
    {
        QualitySettings.SetQualityLevel(index);
        PlayerPrefs.SetInt("QualityLevel", index);
    }

    void OnResolutionChanged(int index)
    {
        Resolution[] resolutions = Screen.resolutions;
        if (index < resolutions.Length)
        {
            Screen.SetResolution(resolutions[index].width, resolutions[index].height, Screen.fullScreen);
            PlayerPrefs.SetInt("ResolutionIndex", index);
        }
    }

    void LoadSettings()
    {
        if (masterVolumeSlider) masterVolumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        if (musicVolumeSlider) musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
        if (sfxVolumeSlider) sfxVolumeSlider.value = PlayerPrefs.GetFloat("SfxVolume", 1f);
        if (fullscreenToggle) fullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        if (qualityDropdown) qualityDropdown.value = PlayerPrefs.GetInt("QualityLevel", QualitySettings.GetQualityLevel());

        // Populate resolutions
        if (resolutionDropdown)
        {
            Resolution[] resolutions = Screen.resolutions;
            resolutionDropdown.ClearOptions();
            var options = new System.Collections.Generic.List<TMP_Dropdown.OptionData>();
            int currentIndex = 0;
            for (int i = 0; i < resolutions.Length; i++)
            {
                options.Add(new TMP_Dropdown.OptionData($"{resolutions[i].width} x {resolutions[i].height} @ {resolutions[i].refreshRate}Hz"));
                if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
                    currentIndex = i;
            }
            resolutionDropdown.AddOptions(options);
            resolutionDropdown.value = PlayerPrefs.GetInt("ResolutionIndex", currentIndex);
        }
    }

    void ShowMainMenu()
    {
        mainMenuPanel?.SetActive(true);
        settingsPanel?.SetActive(false);
        creditsPanel?.SetActive(false);
    }
}