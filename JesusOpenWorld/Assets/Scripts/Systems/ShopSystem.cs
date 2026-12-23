using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ShopItem
{
    public string id;
    public string displayName;
    public string description;
    public ItemType type;
    public int cost;
    public GameObject prefab; // Weapon model / accessory model
    public Sprite icon;
    public WeaponData weaponData; // For weapons
    public AccessoryData accessoryData; // For accessories
}

public enum ItemType
{
    Weapon,
    Accessory,
    Consumable
}

[System.Serializable]
public class WeaponData
{
    public string weaponName;
    public WeaponClass weaponClass;
    public float damage;
    public float fireRate; // shots per second
    public int magazineSize;
    public float reloadTime;
    public float range;
    public GameObject projectilePrefab;
    public AudioClip fireSound;
    public AudioClip reloadSound;
    public Vector3 holdOffset;
    public Vector3 holdRotation;
}

public enum WeaponClass
{
    Melee,
    Pistol,
    Rifle,
    Heavy,
    Futuristic
}

[System.Serializable]
public class AccessoryData
{
    public string accessoryName;
    public AccessorySlot slot;
    public float defenseBonus;
    public float blessingMultiplier; // 1.0 = normal, 1.1 = 10% more blessings
    public bool hasSpecialEffect;
}

public enum AccessorySlot
{
    Head,
    Face,
    Body
}

public class ShopSystem : MonoBehaviour
{
    public static ShopSystem Instance { get; private set; }

    [Header("Shop Items")]
    public List<ShopItem> availableItems = new List<ShopItem>();

    [Header("References")]
    public Transform shopNPC;
    public float interactionRange = 3f;
    public LayerMask playerLayer;

    // State
    private List<string> purchasedItems = new List<string>();
    private PlayerCombat playerCombat;
    private AccessorySystem accessorySystem;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        SetupDefaultShop();
    }

    void Start()
    {
        playerCombat = FindObjectOfType<PlayerCombat>();
        accessorySystem = AccessorySystem.Instance;
    }

    void Update()
    {
        // Check if player near shop
        if (shopNPC != null && playerCombat != null)
        {
            float dist = Vector3.Distance(playerCombat.transform.position, shopNPC.position);
            if (dist <= interactionRange)
            {
                UIManager.Instance?.ShowShopPrompt(true);
                
                if (Input.GetKeyDown(KeyCode.E))
                {
                    UIManager.Instance?.OpenShop(this);
                }
            }
            else
            {
                UIManager.Instance?.ShowShopPrompt(false);
            }
        }
    }

    void SetupDefaultShop()
    {
        availableItems = new List<ShopItem>
        {
            // WEAPONS
            new ShopItem
            {
                id = "katana",
                displayName = "Katana",
                description = "Espada japonesa afiada. Dano alto, curta distância.",
                type = ItemType.Weapon,
                cost = 100,
                weaponData = new WeaponData
                {
                    weaponName = "Katana",
                    weaponClass = WeaponClass.Melee,
                    damage = 80f,
                    fireRate = 1.5f,
                    magazineSize = 1,
                    reloadTime = 0f,
                    range = 3f,
                    holdOffset = new Vector3(0, 0, 0.5f),
                    holdRotation = new Vector3(0, 90, 0)
                }
            },
            new ShopItem
            {
                id = "ak47",
                displayName = "AK-47",
                description = "Fuzil de assalto clássico. Confiável e forte.",
                type = ItemType.Weapon,
                cost = 200,
                weaponData = new WeaponData
                {
                    weaponName = "AK-47",
                    weaponClass = WeaponClass.Rifle,
                    damage = 35f,
                    fireRate = 10f,
                    magazineSize = 30,
                    reloadTime = 2.5f,
                    range = 100f,
                    holdOffset = new Vector3(0.1f, -0.1f, 0.3f),
                    holdRotation = new Vector3(0, 0, 0)
                }
            },
            new ShopItem
            {
                id = "scar",
                displayName = "SCAR-L",
                description = "Fuzil moderno. Preciso e versátil.",
                type = ItemType.Weapon,
                cost = 300,
                weaponData = new WeaponData
                {
                    weaponName = "SCAR-L",
                    weaponClass = WeaponClass.Rifle,
                    damage = 30f,
                    fireRate = 12f,
                    magazineSize = 30,
                    reloadTime = 2f,
                    range = 120f,
                    holdOffset = new Vector3(0.1f, -0.1f, 0.3f),
                    holdRotation = new Vector3(0, 0, 0)
                }
            },
            new ShopItem
            {
                id = "bazooka",
                displayName = "Bazuca RPG-7",
                description = "Lança-foguetes. Dano em área massivo.",
                type = ItemType.Weapon,
                cost = 500,
                weaponData = new WeaponData
                {
                    weaponName = "Bazuca",
                    weaponClass = WeaponClass.Heavy,
                    damage = 200f,
                    fireRate = 0.5f,
                    magazineSize = 1,
                    reloadTime = 4f,
                    range = 200f,
                    holdOffset = new Vector3(0.3f, -0.2f, 0.5f),
                    holdRotation = new Vector3(0, 0, 0)
                }
            },
            new ShopItem
            {
                id = "plasma_rifle",
                displayName = "Fuzil de Plasma",
                description = "Arma futurista. Perfura inimigos, energia infinita.",
                type = ItemType.Weapon,
                cost = 800,
                weaponData = new WeaponData
                {
                    weaponName = "Plasma Rifle",
                    weaponClass = WeaponClass.Futuristic,
                    damage = 50f,
                    fireRate = 15f,
                    magazineSize = 100,
                    reloadTime = 1f,
                    range = 150f,
                    holdOffset = new Vector3(0.1f, -0.1f, 0.3f),
                    holdRotation = new Vector3(0, 0, 0)
                }
            },

            // ACCESSORIES
            new ShopItem
            {
                id = "crown_thorns",
                displayName = "Coroa de Espinhos",
                description = "Símbolo do sofrimento. +10% defesa, inimigos causam 5% mais dano a si mesmos ao atacar.",
                type = ItemType.Accessory,
                cost = 150,
                accessoryData = new AccessoryData
                {
                    accessoryName = "Coroa de Espinhos",
                    slot = AccessorySlot.Head,
                    defenseBonus = 0.10f,
                    blessingMultiplier = 1f,
                    hasSpecialEffect = true
                }
            },
            new ShopItem
            {
                id = "crown_thorns_gold",
                displayName = "Coroa de Espinhos Dourada",
                description = "Versão abençoada. +20% defesa, +10% bênçãos ganhas.",
                type = ItemType.Accessory,
                cost = 300,
                accessoryData = new AccessoryData
                {
                    accessoryName = "Coroa de Espinhos Dourada",
                    slot = AccessorySlot.Head,
                    defenseBonus = 0.20f,
                    blessingMultiplier = 1.10f,
                    hasSpecialEffect = true
                }
            },
            new ShopItem
            {
                id = "angelic_halo",
                displayName = "Auréola Angelical",
                description = "Brilho divino. +15% defesa, regenera energia 2x mais rápido.",
                type = ItemType.Accessory,
                cost = 500,
                accessoryData = new AccessoryData
                {
                    accessoryName = "Auréola Angelical",
                    slot = AccessorySlot.Head,
                    defenseBonus = 0.15f,
                    blessingMultiplier = 1f,
                    hasSpecialEffect = true
                }
            },
            new ShopItem
            {
                id = "divine_gold_crown",
                displayName = "Coroa de Ouro Divina",
                description = "Autoridade suprema. +30% defesa, inimigos fogem ao ver você (nível 5+ túnica).",
                type = ItemType.Accessory,
                cost = 1000,
                accessoryData = new AccessoryData
                {
                    accessoryName = "Coroa de Ouro Divina",
                    slot = AccessorySlot.Head,
                    defenseBonus = 0.30f,
                    blessingMultiplier = 1.25f,
                    hasSpecialEffect = true
                }
            },
            new ShopItem
            {
                id = "rayban",
                displayName = "Óculos Ray-Ban",
                description = "Estilo divino. +5% agilidade, fica mais estiloso.",
                type = ItemType.Accessory,
                cost = 200,
                accessoryData = new AccessoryData
                {
                    accessoryName = "Ray-Ban",
                    slot = AccessorySlot.Face,
                    defenseBonus = 0f,
                    blessingMultiplier = 1f,
                    hasSpecialEffect = false
                }
            }
        };
    }

    public bool TryPurchase(string itemId, out ShopItem purchasedItem)
    {
        purchasedItem = null;
        var item = availableItems.Find(i => i.id == itemId);
        if (item == null) return false;

        var blessings = BlessingSystem.Instance;
        if (!blessings.SpendBlessings(item.cost)) return false;

        purchasedItems.Add(itemId);
        purchasedItem = item;
        ApplyItem(item);
        
        UIManager.Instance?.ShowNotification($"Comprado: {item.displayName}!", 2f);
        return true;
    }

    void ApplyItem(ShopItem item)
    {
        switch (item.type)
        {
            case ItemType.Weapon:
                if (playerCombat && item.weaponData != null)
                {
                    var weapon = CreateWeapon(item);
                    playerCombat.AddWeapon(weapon);
                }
                break;
            case ItemType.Accessory:
                if (accessorySystem && item.accessoryData != null)
                {
                    accessorySystem.EquipAccessory(item.id, item.accessoryData);
                }
                break;
        }
    }

    Weapon CreateWeapon(ShopItem item)
    {
        var weapon = new Weapon
        {
            weaponName = item.weaponData.weaponName,
            weaponClass = item.weaponData.weaponClass,
            damage = item.weaponData.damage,
            fireRate = item.weaponData.fireRate,
            magazineSize = item.weaponData.magazineSize,
            currentAmmo = item.weaponData.magazineSize,
            reloadTime = item.weaponData.reloadTime,
            range = item.weaponData.range,
            fireSound = item.weaponData.fireSound,
            reloadSound = item.weaponData.reloadSound,
            holdOffset = item.weaponData.holdOffset,
            holdRotation = item.weaponData.holdRotation,
            projectilePrefab = item.weaponData.projectilePrefab,
            weaponModel = item.prefab
        };
        return weapon;
    }

    public bool IsPurchased(string itemId) => purchasedItems.Contains(itemId);
    public List<ShopItem> GetAvailableItems() => availableItems;
    public List<string> GetPurchasedItems() => purchasedItems;

    // Save/Load
    public ShopSaveData GetSaveData()
    {
        return new ShopSaveData { purchasedItems = new List<string>(purchasedItems) };
    }

    public void LoadSaveData(ShopSaveData data)
    {
        purchasedItems = data.purchasedItems ?? new List<string>();
        foreach (var id in purchasedItems)
        {
            var item = availableItems.Find(i => i.id == id);
            if (item != null) ApplyItem(item);
        }
    }
}

[System.Serializable]
public class ShopSaveData
{
    public List<string> purchasedItems = new List<string>();
}

public class Weapon
{
    public string weaponName;
    public WeaponClass weaponClass;
    public float damage;
    public float fireRate;
    public int magazineSize;
    public int currentAmmo;
    public float reloadTime;
    public float range;
    public AudioClip fireSound;
    public AudioClip reloadSound;
    public Vector3 holdOffset;
    public Vector3 holdRotation;
    public GameObject projectilePrefab;
    public GameObject weaponModel;

    private float lastFireTime;
    private bool isReloading;
    private float reloadEndTime;

    public bool CanFire()
    {
        if (isReloading) return false;
        if (currentAmmo <= 0) return false;
        return Time.time >= lastFireTime + 1f / fireRate;
    }

    public void Fire(Vector3 position, Vector3 direction)
    {
        if (!CanFire()) return;

        lastFireTime = Time.time;
        currentAmmo--;

        if (fireSound)
            AudioSource.PlayClipAtPoint(fireSound, position);

        if (projectilePrefab)
        {
            GameObject proj = Instantiate(projectilePrefab, position, Quaternion.LookRotation(direction));
            var projectile = proj.GetComponent<Projectile>();
            if (projectile)
                projectile.Initialize(damage, range, direction);
        }

        if (currentAmmo <= 0 && magazineSize > 0)
        {
            StartReload();
        }
    }

    public bool NeedsReload() => currentAmmo < magazineSize && magazineSize > 0 && !isReloading;

    public void Reload()
    {
        if (isReloading || currentAmmo >= magazineSize) return;
        StartReload();
    }

    void StartReload()
    {
        isReloading = true;
        reloadEndTime = Time.time + reloadTime;

        if (reloadSound)
            AudioSource.PlayClipAtPoint(reloadSound, Vector3.zero); // Will be overridden by player

        // Async reload completion handled in update loop if needed
    }

    public void UpdateReload()
    {
        if (isReloading && Time.time >= reloadEndTime)
        {
            currentAmmo = magazineSize;
            isReloading = false;
        }
    }

    public int GetCurrentAmmo() => currentAmmo;
    public int GetMaxAmmo() => magazineSize;
    public bool IsReloading() => isReloading;
}