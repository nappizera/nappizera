using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD References")]
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    public Slider energySlider;
    public TextMeshProUGUI energyText;
    public TextMeshProUGUI blessingsText;
    public TextMeshProUGUI tunicLevelText;
    public TextMeshProUGUI tunicNameText;
    public Image tunicIcon;
    public GameObject miracleIndicator;
    public TextMeshProUGUI miracleCooldownText;

    [Header("Weapon HUD")]
    public TextMeshProUGUI weaponNameText;
    public TextMeshProUGUI ammoText;
    public Image weaponIcon;

    [Header("Notifications")]
    public GameObject notificationPrefab;
    public Transform notificationContainer;
    public float notificationDuration = 3f;

    [Header("Blessing Popups")]
    public GameObject blessingPopupPrefab;
    public Transform blessingPopupContainer;

    [Header("Shop UI")]
    public GameObject shopPanel;
    public Transform shopItemContainer;
    public GameObject shopItemPrefab;
    public TextMeshProUGUI shopBlessingsText;
    public Button closeShopButton;

    [Header("Death Screen")]
    public GameObject deathScreen;
    public TextMeshProUGUI deathText;
    public Button resurrectButton;
    public Button loadSaveButton;
    public Button quitButton;

    [Header("Shop Prompt")]
    public GameObject shopPrompt;
    public TextMeshProUGUI shopPromptText;

    [Header("Crosshair")]
    public Image crosshair;
    public Sprite crosshairDefault;
    public Sprite crosshairTarget;

    // State
    private List<GameObject> activeNotifications = new List<GameObject>();
    private List<GameObject> activeBlessingPopups = new List<GameObject>();
    private ShopSystem currentShop;
    private Coroutine miracleCooldownRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Hide death screen initially
        if (deathScreen) deathScreen.SetActive(false);
        if (shopPanel) shopPanel.SetActive(false);
        if (shopPrompt) shopPrompt.SetActive(false);
    }

    void Start()
    {
        // Subscribe to events
        if (BlessingSystem.Instance != null)
        {
            BlessingSystem.Instance.OnBlessingsChanged += UpdateBlessingsUI;
            UpdateBlessingsUI(BlessingSystem.Instance.CurrentBlessings);
        }

        if (closeShopButton) closeShopButton.onClick.AddListener(CloseShop);
        if (resurrectButton) resurrectButton.onClick.AddListener(OnResurrectClicked);
        if (loadSaveButton) loadSaveButton.onClick.AddListener(OnLoadSaveClicked);
        if (quitButton) quitButton.onClick.AddListener(OnQuitClicked);
    }

    #region Health/Energy/Blessings

    public void UpdateHealthUI(float current, float max)
    {
        if (healthSlider) healthSlider.value = current / max;
        if (healthText) healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }

    public void UpdateEnergyUI(float current, float max)
    {
        if (energySlider) energySlider.value = current / max;
        if (energyText) energyText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }

    public void UpdateBlessingsUI(int amount)
    {
        if (blessingsText) blessingsText.text = $"Bênçãos: {amount}";
    }

    public void UpdateTunicUI(int level, string name)
    {
        if (tunicLevelText) tunicLevelText.text = $"Nv. {level}";
        if (tunicNameText) tunicNameText.text = name;
    }

    public void UpdateWeaponUI(string name, int currentAmmo, int maxAmmo, bool isReloading)
    {
        if (weaponNameText) weaponNameText.text = name;
        if (ammoText) 
        {
            if (maxAmmo > 0)
                ammoText.text = isReloading ? "RECARREGANDO..." : $"{currentAmmo} / {maxAmmo}";
            else
                ammoText.text = "∞";
        }
    }

    public void SetMiracleActive(bool active, float cooldownRemaining = 0)
    {
        if (miracleIndicator) miracleIndicator.SetActive(active);
        
        if (active)
        {
            if (miracleCooldownRoutine != null) StopCoroutine(miracleCooldownRoutine);
            miracleCooldownRoutine = StartCoroutine(MiracleCountdown(cooldownRemaining));
        }
        else
        {
            if (miracleCooldownText) miracleCooldownText.text = "";
        }
    }

    IEnumerator MiracleCountdown(float duration)
    {
        float time = duration;
        while (time > 0)
        {
            if (miracleCooldownText) miracleCooldownText.text = $"{time:F1}s";
            time -= Time.deltaTime;
            yield return null;
        }
        if (miracleCooldownText) miracleCooldownText.text = "PRONTO";
    }

    #endregion

    #region Notifications

    public void ShowNotification(string message, float duration = -1)
    {
        if (notificationPrefab == null || notificationContainer == null) return;

        GameObject notif = Instantiate(notificationPrefab, notificationContainer);
        var text = notif.GetComponentInChildren<TextMeshProUGUI>();
        if (text) text.text = message;

        activeNotifications.Add(notif);

        float dur = duration > 0 ? duration : notificationDuration;
        StartCoroutine(HideNotificationAfter(notif, dur));
    }

    IEnumerator HideNotificationAfter(GameObject notif, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (notif != null)
        {
            // Fade out
            var canvasGroup = notif.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = notif.AddComponent<CanvasGroup>();
            
            float t = 0;
            while (t < 0.5f)
            {
                canvasGroup.alpha = 1 - t / 0.5f;
                t += Time.deltaTime;
                yield return null;
            }
            
            activeNotifications.Remove(notif);
            Destroy(notif);
        }
    }

    public void ShowBlessingPopup(string amount, string source)
    {
        if (blessingPopupPrefab == null || blessingPopupContainer == null) return;

        GameObject popup = Instantiate(blessingPopupPrefab, blessingPopupContainer);
        var text = popup.GetComponentInChildren<TextMeshProUGUI>();
        if (text) text.text = $"{amount} ({source})";

        activeBlessingPopups.Add(popup);
        StartCoroutine(AnimateBlessingPopup(popup));
    }

    IEnumerator AnimateBlessingPopup(GameObject popup)
    {
        RectTransform rt = popup.GetComponent<RectTransform>();
        Vector2 startPos = rt.anchoredPosition;
        
        float t = 0;
        while (t < 1.5f)
        {
            rt.anchoredPosition = startPos + Vector2.up * (t * 100f);
            float alpha = 1f - t / 1.5f;
            var cg = popup.GetComponent<CanvasGroup>();
            if (cg == null) cg = popup.AddComponent<CanvasGroup>();
            cg.alpha = alpha;
            t += Time.deltaTime;
            yield return null;
        }
        
        activeBlessingPopups.Remove(popup);
        Destroy(popup);
    }

    #endregion

    #region Shop

    public void ShowShopPrompt(bool show)
    {
        if (shopPrompt) shopPrompt.SetActive(show);
    }

    public void OpenShop(ShopSystem shop)
    {
        currentShop = shop;
        if (shopPanel) shopPanel.SetActive(true);
        PopulateShop();
        UpdateShopBlessings();
        Time.timeScale = 0f; // Pause game
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void PopulateShop()
    {
        if (shopItemContainer == null || shopItemPrefab == null || currentShop == null) return;

        // Clear existing
        foreach (Transform child in shopItemContainer)
            Destroy(child.gameObject);

        var items = currentShop.GetAvailableItems();
        foreach (var item in items)
        {
            GameObject uiItem = Instantiate(shopItemPrefab, shopItemContainer);
            
            var nameText = uiItem.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            var costText = uiItem.transform.Find("CostText")?.GetComponent<TextMeshProUGUI>();
            var descText = uiItem.transform.Find("DescText")?.GetComponent<TextMeshProUGUI>();
            var buyButton = uiItem.transform.Find("BuyButton")?.GetComponent<Button>();
            var ownedBadge = uiItem.transform.Find("OwnedBadge")?.gameObject;

            if (nameText) nameText.text = item.displayName;
            if (costText) costText.text = $"{item.cost} Bênçãos";
            if (descText) descText.text = item.description;
            if (ownedBadge) ownedBadge.SetActive(currentShop.IsPurchased(item.id));

            if (buyButton)
            {
                buyButton.interactable = !currentShop.IsPurchased(item.id) && BlessingSystem.Instance.CurrentBlessings >= item.cost;
                buyButton.onClick.AddListener(() => OnBuyItem(item.id));
            }
        }
    }

    void OnBuyItem(string itemId)
    {
        if (currentShop.TryPurchase(itemId, out var purchased))
        {
            UpdateShopBlessings();
            PopulateShop(); // Refresh
            ShowNotification($"Comprado: {purchased.displayName}!", 2f);
        }
    }

    void UpdateShopBlessings()
    {
        if (shopBlessingsText && BlessingSystem.Instance != null)
            shopBlessingsText.text = $"Bênçãos: {BlessingSystem.Instance.CurrentBlessings}";
    }

    public void CloseShop()
    {
        if (shopPanel) shopPanel.SetActive(false);
        currentShop = null;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    #endregion

    #region Death Screen

    public void ShowDeathScreen()
    {
        if (deathScreen) deathScreen.SetActive(true);
        if (deathText) deathText.text = "VOCÊ MORREU";
        
        var miracles = FindObjectOfType<PlayerMiracles>();
        var blessings = BlessingSystem.Instance;
        
        bool canResurrectFree = miracles && miracles.IsMiracleActive;
        bool canResurrectPaid = blessings && blessings.CurrentBlessings >= 20;

        if (resurrectButton)
        {
            resurrectButton.interactable = canResurrectFree || canResurrectPaid;
            resurrectButton.GetComponentInChildren<TextMeshProUGUI>().text = 
                canResurrectFree ? "RESSUSCITAR (Milagre)" : 
                canResurrectPaid ? "RESSUSCITAR (20 Bênçãos)" : "RESSUSCITAR (Indisponível)";
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void HideDeathScreen()
    {
        if (deathScreen) deathScreen.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnResurrectClicked()
    {
        var miracles = FindObjectOfType<PlayerMiracles>();
        if (miracles)
        {
            miracles.TryResurrect();
        }
    }

    void OnLoadSaveClicked()
    {
        SaveSystem.Instance?.LoadGame();
        HideDeathScreen();
    }

    void OnQuitClicked()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    #endregion

    #region Crosshair

    public void SetCrosshairTargeting(bool isTargeting)
    {
        if (crosshair)
        {
            crosshair.sprite = isTargeting ? crosshairTarget : crosshairDefault;
            crosshair.color = isTargeting ? Color.red : Color.white;
        }
    }

    #endregion
}