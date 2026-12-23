using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    private string savePath;

    [System.Serializable]
    public class GameSaveData
    {
        public BlessingSystem.BlessingSaveData blessings;
        public ShopSystem.ShopSaveData shop;
        public AccessorySystem.AccessorySaveData accessories;
        public PlayerSaveData player;
        public WorldSaveData world;
        public string saveDate;
        public int saveVersion = 1;
    }

    [System.Serializable]
    public class PlayerSaveData
    {
        public float health;
        public float energy;
        public int tunicLevel;
        public Vector3 position;
        public Quaternion rotation;
        public List<string> unlockedAbilities;
    }

    [System.Serializable]
    public class WorldSaveData
    {
        public List<EnemySaveData> enemies = new List<EnemySaveData>();
        public List<ChestSaveData> chests = new List<ChestSaveData>();
    }

    [System.Serializable]
    public class EnemySaveData
    {
        public string enemyId;
        public Vector3 position;
        public bool isDead;
        public float health;
    }

    [System.Serializable]
    public class ChestSaveData
    {
        public string chestId;
        public bool isOpened;
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(Application.persistentDataPath, "jesus_openworld_save.json");
    }

    public void SaveGame()
    {
        var data = new GameSaveData
        {
            blessings = BlessingSystem.Instance?.GetSaveData(),
            shop = ShopSystem.Instance?.GetSaveData(),
            accessories = AccessorySystem.Instance?.GetSaveData(),
            player = GetPlayerData(),
            world = GetWorldData(),
            saveDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
        
        Debug.Log($"Jogo salvo em: {savePath}");
        UIManager.Instance?.ShowNotification("Jogo salvo!", 1f);
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("Nenhum save encontrado");
            UIManager.Instance?.ShowNotification("Nenhum save encontrado", 2f);
            return;
        }

        string json = File.ReadAllText(savePath);
        GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

        BlessingSystem.Instance?.LoadSaveData(data.blessings);
        ShopSystem.Instance?.LoadSaveData(data.shop);
        AccessorySystem.Instance?.LoadSaveData(data.accessories);
        LoadPlayerData(data.player);
        LoadWorldData(data.world);

        Debug.Log($"Jogo carregado de: {savePath} (salvo em {data.saveDate})");
        UIManager.Instance?.ShowNotification("Jogo carregado!", 1f);
    }

    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            UIManager.Instance?.ShowNotification("Save deletado", 1f);
        }
    }

    public bool HasSave() => File.Exists(savePath);

    PlayerSaveData GetPlayerData()
    {
        var player = FindObjectOfType<PlayerController>();
        var health = FindObjectOfType<PlayerHealth>();
        var miracles = FindObjectOfType<PlayerMiracles>();
        var tunic = FindObjectOfType<PlayerTunic>();

        return new PlayerSaveData
        {
            health = health ? health.CurrentHealth : 100f,
            energy = miracles ? miracles.CurrentEnergy : 100f,
            tunicLevel = tunic ? tunic.CurrentLevel : 1,
            position = player ? player.transform.position : Vector3.zero,
            rotation = player ? player.transform.rotation : Quaternion.identity,
            unlockedAbilities = new List<string>() // TODO: track abilities
        };
    }

    void LoadPlayerData(PlayerSaveData data)
    {
        var player = FindObjectOfType<PlayerController>();
        var health = FindObjectOfType<PlayerHealth>();
        var miracles = FindObjectOfType<PlayerMiracles>();
        var tunic = FindObjectOfType<PlayerTunic>();

        if (player)
        {
            player.transform.position = data.position;
            player.transform.rotation = data.rotation;
        }
        if (health) health.SetHealth(data.health);
        if (miracles) miracles.RestoreEnergy(data.energy);
        if (tunic) tunic.SetLevel(data.tunicLevel);
    }

    WorldSaveData GetWorldData()
    {
        var data = new WorldSaveData();
        
        // Save enemy states
        var enemies = FindObjectsOfType<EnemyHealth>();
        foreach (var enemy in enemies)
        {
            data.enemies.Add(new EnemySaveData
            {
                enemyId = enemy.name,
                position = enemy.transform.position,
                isDead = enemy.IsDead,
                health = enemy.CurrentHealth
            });
        }

        // Save chest states
        var chests = FindObjectsOfType<Chest>();
        foreach (var chest in chests)
        {
            data.chests.Add(new ChestSaveData
            {
                chestId = chest.name,
                isOpened = chest.IsOpened
            });
        }

        return data;
    }

    void LoadWorldData(WorldSaveData data)
    {
        // Load enemy states
        var enemies = FindObjectsOfType<EnemyHealth>();
        foreach (var enemy in enemies)
        {
            var saveData = data.enemies.Find(e => e.enemyId == enemy.name);
            if (saveData != null)
            {
                enemy.transform.position = saveData.position;
                if (saveData.isDead)
                {
                    enemy.DieInstant();
                }
                else
                {
                    enemy.SetHealth(saveData.health);
                }
            }
        }

        // Load chest states
        var chests = FindObjectsOfType<Chest>();
        foreach (var chest in chests)
        {
            var saveData = data.chests.Find(c => c.chestId == chest.name);
            if (saveData != null && saveData.isOpened)
            {
                chest.ForceOpen();
            }
        }
    }

    // Auto-save
    float autoSaveTimer;
    public float autoSaveInterval = 60f;

    void Update()
    {
        autoSaveTimer += Time.deltaTime;
        if (autoSaveTimer >= autoSaveInterval)
        {
            autoSaveTimer = 0;
            SaveGame();
        }

        // Quick save/load keys
        if (Input.GetKeyDown(KeyCode.F5)) SaveGame();
        if (Input.GetKeyDown(KeyCode.F9)) LoadGame();
    }
}