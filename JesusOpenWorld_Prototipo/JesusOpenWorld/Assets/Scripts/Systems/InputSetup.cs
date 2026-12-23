using UnityEngine;
using UnityEngine.InputSystem;
using UnityEditor;

/// <summary>
/// Run this in the editor to set up the new Input System actions.
/// Requires the Input System package installed.
/// </summary>
public class InputSetup : MonoBehaviour
{
    [MenuItem("Tools/Jesus Open World/Setup Input System")]
    public static void SetupInputSystem()
    {
        // This creates the Input Actions asset programmatically
        // For production, you'd create an .inputactions file in the editor
        
        Debug.Log("Input System setup - Create an Input Actions asset manually with these bindings:");
        Debug.Log("---");
        Debug.Log("Action Map: Player");
        Debug.Log("  Move (Value<Vector2>): WASD / Gamepad Left Stick");
        Debug.Log("  Look (Value<Vector2>): Mouse Delta / Gamepad Right Stick");
        Debug.Log("  Jump (Button): Space / Gamepad A");
        Debug.Log("  Run (Button): Left Shift / Gamepad Left Trigger");
        Debug.Log("  Crouch (Button): Left Ctrl / Gamepad B");
        Debug.Log("  Attack (Button): Left Click / Gamepad Right Trigger");
        Debug.Log("  AltAttack (Button): Right Click / Gamepad Left Bumper");
        Debug.Log("  Telekinesis (Button): Q / Gamepad Right Bumper");
        Debug.Log("  Interact (Button): E / Gamepad Y");
        Debug.Log("  Miracle (Button): M / Gamepad DPad Up");
        Debug.Log("  Resurrect (Button): R / Gamepad DPad Down");
        Debug.Log("  Inventory (Button): Tab / Gamepad Start");
        Debug.Log("  Weapon1-5 (Button): 1-5 / Gamepad DPad Left/Right");
        Debug.Log("---");
        Debug.Log("Then assign the generated C# class to PlayerController");
    }

    [MenuItem("Tools/Jesus Open World/Create Layers")]
    public static void CreateLayers()
    {
        // Create layers programmatically
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");

        string[] requiredLayers = { "Player", "Enemy", "Movable", "Terrain" };
        
        for (int i = 8; i < 32; i++)
        {
            SerializedProperty layer = layers.GetArrayElementAtIndex(i);
            if (layer.stringValue == "")
            {
                foreach (string required in requiredLayers)
                {
                    bool exists = false;
                    for (int j = 0; j < 32; j++)
                    {
                        if (layers.GetArrayElementAtIndex(j).stringValue == required)
                        {
                            exists = true;
                            break;
                        }
                    }
                    if (!exists)
                    {
                        layer.stringValue = required;
                        Debug.Log($"Created layer: {required} at index {i}");
                        break;
                    }
                }
            }
        }
        
        tagManager.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/Jesus Open World/Create Tags")]
    public static void CreateTags()
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = tagManager.FindProperty("tags");

        string[] requiredTags = { "Player", "Enemy" };
        
        foreach (string tag in requiredTags)
        {
            bool exists = false;
            for (int i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == tag)
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                tags.InsertArrayElementAtIndex(tags.arraySize);
                tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
                Debug.Log($"Created tag: {tag}");
            }
        }
        
        tagManager.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/Jesus Open World/Full Setup")]
    public static void FullSetup()
    {
        CreateTags();
        CreateLayers();
        SetupInputSystem();
        
        Debug.Log("Full setup complete! Now:");
        Debug.Log("1. Create an Input Actions asset (right-click > Create > Input Actions)");
        Debug.Log("2. Add the bindings listed above");
        Debug.Log("3. Generate C# class from the Input Actions asset");
        Debug.Log("4. Add SceneSetup component to a GameObject in your scene");
        Debug.Log("5. Click 'Setup Scene' in the inspector");
        Debug.Log("6. Press Play!");
    }
}