using UnityEngine;
using UnityEngine.Events;

public class BlessingSystem : MonoBehaviour
{
    public static BlessingSystem Instance { get; private set; }

    [Header("Blessing Settings")]
    public int startingBlessings = 0;
    public int blessingPerNormalKill = 5;
    public int blessingPerBossKill = 50;
    public int blessingPerMeleeKill = 2; // Bonus

    // Events
    public UnityEvent<int> OnBlessingsChanged; // current total
    public UnityEvent<int> OnBlessingsEarned;  // amount earned
    public UnityEvent<int> OnBlessingsSpent;   // amount spent

    private int totalBlessingsEarned;
    private int currentBlessings;
    private int totalBlessingsSpent;

    public int CurrentBlessings => currentBlessings;
    public int TotalBlessings => totalBlessingsEarned;
    public int TotalSpent => totalBlessingsSpent;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        currentBlessings = startingBlessings;
        totalBlessingsEarned = startingBlessings;
    }

    public void AddBlessings(int amount, string source = "")
    {
        if (amount <= 0) return;

        currentBlessings += amount;
        totalBlessingsEarned += amount;

        OnBlessingsChanged?.Invoke(currentBlessings);
        OnBlessingsEarned?.Invoke(amount);

        UIManager.Instance?.ShowBlessingPopup($"+{amount} Bênçãos", source);
        Debug.Log($"Ganhou {amount} bênçãos ({source}). Total: {currentBlessings}");
    }

    public bool SpendBlessings(int amount)
    {
        if (amount <= 0) return true;
        if (currentBlessings < amount) return false;

        currentBlessings -= amount;
        totalBlessingsSpent += amount;

        OnBlessingsChanged?.Invoke(currentBlessings);
        OnBlessingsSpent?.Invoke(amount);

        Debug.Log($"Gastou {amount} bênçãos. Restante: {currentBlessings}");
        return true;
    }

    public bool HasBlessings(int amount)
    {
        return currentBlessings >= amount;
    }

    // Enemy kill rewards
    public void OnEnemyKilled(EnemyType type, bool wasMelee)
    {
        int baseReward = type switch
        {
            EnemyType.Centurion => blessingPerNormalKill,
            EnemyType.Demon => blessingPerNormalKill * 2,
            EnemyType.Soldier => blessingPerNormalKill + 3,
            EnemyType.SatanicMage => blessingPerNormalKill * 3,
            EnemyType.Boss => blessingPerBossKill,
            _ => blessingPerNormalKill
        };

        int total = baseReward + (wasMelee ? blessingPerMeleeKill : 0);
        AddBlessings(total, type.ToString());
    }

    // Save/Load
    public BlessingSaveData GetSaveData()
    {
        return new BlessingSaveData
        {
            currentBlessings = currentBlessings,
            totalBlessingsEarned = totalBlessingsEarned,
            totalBlessingsSpent = totalBlessingsSpent
        };
    }

    public void LoadSaveData(BlessingSaveData data)
    {
        currentBlessings = data.currentBlessings;
        totalBlessingsEarned = data.totalBlessingsEarned;
        totalBlessingsSpent = data.totalBlessingsSpent;
        OnBlessingsChanged?.Invoke(currentBlessings);
    }
}

[System.Serializable]
public class BlessingSaveData
{
    public int currentBlessings;
    public int totalBlessingsEarned;
    public int totalBlessingsSpent;
}

public enum EnemyType
{
    Centurion,
    Demon,
    Soldier,
    SatanicMage,
    Boss
}