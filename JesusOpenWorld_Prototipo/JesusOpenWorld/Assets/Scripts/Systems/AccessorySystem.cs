using UnityEngine;
using System.Collections.Generic;

public class AccessorySystem : MonoBehaviour
{
    public static AccessorySystem Instance { get; private set; }

    [Header("Accessory Slots")]
    public Transform headSlot;
    public Transform faceSlot;
    public Transform bodySlot;

    [Header("Current Equipped")]
    public AccessoryData equippedHead;
    public AccessoryData equippedFace;
    public AccessoryData equippedBody;

    private Dictionary<string, GameObject> accessoryModels = new Dictionary<string, GameObject>();
    private PlayerTunic tunic;
    private PlayerHealth health;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        tunic = FindObjectOfType<PlayerTunic>();
        health = FindObjectOfType<PlayerHealth>();
    }

    public void EquipAccessory(string id, AccessoryData data)
    {
        // Remove current in slot
        UnequipSlot(data.slot);

        // Create model
        GameObject model = null;
        if (data.slot == AccessorySlot.Head && headSlot)
        {
            model = CreateAccessoryModel(id, headSlot, GetHeadOffset(data));
            equippedHead = data;
        }
        else if (data.slot == AccessorySlot.Face && faceSlot)
        {
            model = CreateAccessoryModel(id, faceSlot, GetFaceOffset(data));
            equippedFace = data;
        }
        else if (data.slot == AccessorySlot.Body && bodySlot)
        {
            model = CreateAccessoryModel(id, bodySlot, GetBodyOffset(data));
            equippedBody = data;
        }

        if (model != null)
        {
            accessoryModels[id] = model;
        }

        // Apply stats
        ApplyAccessoryStats(data, true);
    }

    void UnequipSlot(AccessorySlot slot)
    {
        AccessoryData current = null;
        Transform slotTransform = null;

        switch (slot)
        {
            case AccessorySlot.Head:
                current = equippedHead;
                slotTransform = headSlot;
                equippedHead = null;
                break;
            case AccessorySlot.Face:
                current = equippedFace;
                slotTransform = faceSlot;
                equippedFace = null;
                break;
            case AccessorySlot.Body:
                current = equippedBody;
                slotTransform = bodySlot;
                equippedBody = null;
                break;
        }

        if (current != null)
        {
            ApplyAccessoryStats(current, false);
            
            if (accessoryModels.TryGetValue(current.accessoryName, out GameObject model))
            {
                Destroy(model);
                accessoryModels.Remove(current.accessoryName);
            }
        }
    }

    GameObject CreateAccessoryModel(string id, Transform parent, Vector3 offset)
    {
        GameObject model = new GameObject($"Accessory_{id}");
        model.transform.SetParent(parent);
        model.transform.localPosition = offset;
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = Vector3.one;

        // Create visual based on ID (placeholder geometry)
        CreatePlaceholderVisual(model, id);

        return model;
    }

    void CreatePlaceholderVisual(GameObject parent, string id)
    {
        GameObject visual = null;
        Material mat = new Material(Shader.Find("Standard"));

        switch (id)
        {
            case "crown_thorns":
                visual = GameObject.CreatePrimitive(PrimitiveType.Torus);
                visual.transform.localScale = new Vector3(0.3f, 0.1f, 0.3f);
                mat.color = new Color(0.4f, 0.2f, 0.1f); // Brown thorns
                break;
            case "crown_thorns_gold":
                visual = GameObject.CreatePrimitive(PrimitiveType.Torus);
                visual.transform.localScale = new Vector3(0.35f, 0.12f, 0.35f);
                mat.color = Color.yellow;
                break;
            case "angelic_halo":
                visual = GameObject.CreatePrimitive(PrimitiveType.Torus);
                visual.transform.localScale = new Vector3(0.4f, 0.05f, 0.4f);
                mat.color = new Color(1f, 1f, 0.7f, 0.8f);
                mat.SetFloat("_Mode", 3); // Transparent
                break;
            case "divine_gold_crown":
                visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.transform.localScale = new Vector3(0.3f, 0.15f, 0.3f);
                mat.color = Color.yellow;
                // Add spikes
                for (int i = 0; i < 8; i++)
                {
                    GameObject spike = GameObject.CreatePrimitive(PrimitiveType.Cone);
                    spike.transform.SetParent(visual.transform);
                    spike.transform.localPosition = new Vector3(Mathf.Cos(i * 45f * Mathf.Deg2Rad) * 0.2f, 0.15f, Mathf.Sin(i * 45f * Mathf.Deg2Rad) * 0.2f);
                    spike.transform.localRotation = Quaternion.Euler(0, i * 45f, 0);
                    spike.transform.localScale = new Vector3(0.05f, 0.2f, 0.05f);
                    spike.GetComponent<Renderer>().material.color = Color.yellow;
                }
                break;
            case "rayban":
                visual = new GameObject("RayBan_Frame");
                // Left lens
                GameObject leftLens = GameObject.CreatePrimitive(PrimitiveType.Cube);
                leftLens.transform.SetParent(visual.transform);
                leftLens.transform.localScale = new Vector3(0.12f, 0.06f, 0.01f);
                leftLens.transform.localPosition = new Vector3(-0.07f, 0, 0);
                // Right lens
                GameObject rightLens = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rightLens.transform.SetParent(visual.transform);
                rightLens.transform.localScale = new Vector3(0.12f, 0.06f, 0.01f);
                rightLens.transform.localPosition = new Vector3(0.07f, 0, 0);
                // Bridge
                GameObject bridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bridge.transform.SetParent(visual.transform);
                bridge.transform.localScale = new Vector3(0.02f, 0.01f, 0.01f);
                bridge.transform.localPosition = Vector3.zero;
                mat.color = Color.black;
                break;
        }

        if (visual != null)
        {
            visual.transform.SetParent(parent.transform);
            visual.transform.localPosition = Vector3.zero;
            var renderer = visual.GetComponent<Renderer>();
            if (renderer) renderer.material = mat;
            Destroy(visual.GetComponent<Collider>()); // Remove collider from accessory visual
        }
    }

    Vector3 GetHeadOffset(AccessoryData data)
    {
        return new Vector3(0, 1.1f, 0); // Above head
    }

    Vector3 GetFaceOffset(AccessoryData data)
    {
        return new Vector3(0, 0.9f, 0.6f); // On face
    }

    Vector3 GetBodyOffset(AccessoryData data)
    {
        return new Vector3(0, 0.5f, 0.4f); // On chest
    }

    void ApplyAccessoryStats(AccessoryData data, bool apply)
    {
        if (data == null) return;

        float multiplier = apply ? 1f : -1f;

        // Defense bonus
        if (health != null && data.defenseBonus > 0)
        {
            // Health doesn't have defense modifier directly, but we can track it
            // This would integrate with PlayerTunic's defense calculation
        }

        // Blessing multiplier
        if (BlessingSystem.Instance != null && data.blessingMultiplier != 1f)
        {
            // Would need to modify BlessingSystem to support multipliers
        }

        // Special effects
        if (data.hasSpecialEffect)
        {
            ApplySpecialEffect(data, apply);
        }
    }

    void ApplySpecialEffect(AccessoryData data, bool apply)
    {
        var player = FindObjectOfType<PlayerController>();
        var miracles = FindObjectOfType<PlayerMiracles>();

        switch (data.accessoryName)
        {
            case "Coroa de Espinhos":
                // Thorns effect - handled in EnemyHealth when they attack player
                break;
            case "Coroa de Espinhos Dourada":
                // Blessing multiplier handled in BlessingSystem
                break;
            case "Auréola Angelical":
                if (miracles)
                {
                    // Energy regen multiplier handled in PlayerMiracles
                }
                break;
            case "Coroa de Ouro Divina":
                // Fear effect on enemies - handled in EnemyAI
                break;
        }
    }

    public void OnTunicLevelChanged(int level)
    {
        // Divine Crown fear effect activates at tunic level 5+
        if (equippedBody?.accessoryName == "Coroa de Ouro Divina" || equippedHead?.accessoryName == "Coroa de Ouro Divina")
        {
            // Fear radius increases with tunic level
        }
    }

    public float GetTotalDefenseBonus()
    {
        float total = 0;
        if (equippedHead != null) total += equippedHead.defenseBonus;
        if (equippedFace != null) total += equippedFace.defenseBonus;
        if (equippedBody != null) total += equippedBody.defenseBonus;
        return total;
    }

    public float GetBlessingMultiplier()
    {
        float mult = 1f;
        if (equippedHead != null) mult *= equippedHead.blessingMultiplier;
        if (equippedFace != null) mult *= equippedFace.blessingMultiplier;
        if (equippedBody != null) mult *= equippedBody.blessingMultiplier;
        return mult;
    }

    // Save/Load
    public AccessorySaveData GetSaveData()
    {
        return new AccessorySaveData
        {
            equippedHeadId = equippedHead?.accessoryName ?? "",
            equippedFaceId = equippedFace?.accessoryName ?? "",
            equippedBodyId = equippedBody?.accessoryName ?? ""
        };
    }

    public void LoadSaveData(AccessorySaveData data)
    {
        // Re-equip from shop system on load
    }
}

[System.Serializable]
public class AccessorySaveData
{
    public string equippedHeadId;
    public string equippedFaceId;
    public string equippedBodyId;
}