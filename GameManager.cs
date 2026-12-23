using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public bool isPaused = false;
    public bool isGameOver = false;

    [Header("References")]
    public SceneSetup sceneSetup;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Ensure required systems exist
        EnsureSystems();
    }

    void EnsureSystems()
    {
        // BlessingSystem
        if (BlessingSystem.Instance == null)
        {
            GameObject go = new GameObject("BlessingSystem");
            go.AddComponent<BlessingSystem>();
            DontDestroyOnLoad(go);
        }

        // ShopSystem
        if (ShopSystem.Instance == null)
        {
            GameObject go = new GameObject("ShopSystem");
            go.AddComponent<ShopSystem>();
            DontDestroyOnLoad(go);
        }

        // AccessorySystem
        if (AccessorySystem.Instance == null)
        {
            GameObject go = new GameObject("AccessorySystem");
            go.AddComponent<AccessorySystem>();
            DontDestroyOnLoad(go);
        }

        // SaveSystem
        if (SaveSystem.Instance == null)
        {
            GameObject go = new GameObject("SaveSystem");
            go.AddComponent<SaveSystem>();
            DontDestroyOnLoad(go);
        }

        // UIManager
        if (UIManager.Instance == null)
        {
            GameObject go = new GameObject("UIManager");
            go.AddComponent<UIManager>();
            DontDestroyOnLoad(go);
        }
    }

    void Update()
    {
        // Pause menu
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        // Quick save/load
        if (Input.GetKeyDown(KeyCode.F5))
        {
            SaveSystem.Instance?.SaveGame();
        }
        if (Input.GetKeyDown(KeyCode.F9))
        {
            SaveSystem.Instance?.LoadGame();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        
        if (isPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UIManager.Instance?.ShowNotification("JOGO PAUSADO", 1f);
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        isGameOver = false;
        Time.timeScale = 1f;
        
        // Reset all systems
        BlessingSystem.Instance = null;
        ShopSystem.Instance = null;
        AccessorySystem.Instance = null;
        SaveSystem.Instance = null;
        UIManager.Instance = null;
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    // Called when player dies
    public void OnPlayerDeath()
    {
        // Handled by PlayerHealth -> UIManager death screen
    }

    // Called when player resurrects
    public void OnPlayerResurrect()
    {
        UIManager.Instance?.HideDeathScreen();
    }
}