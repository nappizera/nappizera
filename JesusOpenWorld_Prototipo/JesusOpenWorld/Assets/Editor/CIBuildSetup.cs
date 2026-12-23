using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

/// <summary>
/// Script para rodar em batch mode no CI/CD (GitHub Actions).
/// Cria a cena completa via SceneSetup e faz o build Windows 64-bit.
/// </summary>
public class CIBuildSetup
{
    // Nome da cena que será criada/salva
    const string ScenePath = "Assets/Scenes/MainScene.unity";
    const string BuildPath = "Builds/JesusOpenWorld_Windows64/JesusOpenWorld.exe";

    /// <summary>
    /// Entry point chamado via linha de comando: 
    /// unity -batchmode -executeMethod CIBuildSetup.RunCIBuild -quit
    /// </summary>
    public static void RunCIBuild()
    {
        Debug.Log("=== INICIANDO CI BUILD ===");
        
        try
        {
            // 1. Criar pasta Scenes se não existe
            CreateScenesFolder();
            
            // 2. Criar nova cena vazia
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            
            // 3. Adicionar SceneSetup a um GameObject e executar
            var setupObj = new GameObject("SceneSetupRunner");
            var setup = setupObj.AddComponent<SceneSetup>();
            
            // Configurar tudo como true (padrão)
            setup.createTerrain = true;
            setup.createPlayer = true;
            setup.createEnemies = true;
            setup.createShop = true;
            setup.createChests = true;
            setup.createLighting = true;
            setup.bakeNavMesh = true;
            
            // Executar setup da cena
            Debug.Log("Executando SceneSetup...");
            setup.SetupScene();
            
            // 4. Salvar a cena
            Debug.Log($"Salvando cena em: {ScenePath}");
            EditorSceneManager.SaveScene(scene, ScenePath, true);
            
            // 5. Adicionar cena ao Build Settings
            AddSceneToBuildSettings(ScenePath);
            
            // 6. Aguardar um frame pra garantir que tudo processou
            EditorApplication.Update();
            
            // 7. Fazer o build
            Debug.Log("Iniciando build Windows 64-bit...");
            BuildWindows64();
            
            Debug.Log("=== CI BUILD CONCLUÍDO COM SUCESSO ===");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"ERRO NO CI BUILD: {e.Message}\n{e.StackTrace}");
            throw; // Falha o build no GitHub Actions
        }
    }

    static void CreateScenesFolder()
    {
        string folder = "Assets/Scenes";
        if (!AssetDatabase.IsValidFolder(folder))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
            AssetDatabase.Refresh();
        }
    }

    static void AddSceneToBuildSettings(string scenePath)
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        
        // Remove duplicatas se já existir
        scenes.RemoveAll(s => s.path == scenePath);
        
        // Adiciona no início (index 0)
        scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
        
        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log($"Cena adicionada ao Build Settings: {scenePath}");
    }

    static void BuildWindows64()
    {
        // Usa a mesma lógica do BuildScript.cs
        string[] scenePaths = GetScenePaths();
        
        if (scenePaths.Length == 0)
        {
            throw new System.Exception("Nenhuma cena encontrada para build!");
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenePaths,
            locationPathName = BuildPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"Build successful! Size: {summary.totalSize / (1024f * 1024f):F1} MB");
            Debug.Log($"Output: {System.IO.Path.GetFullPath(BuildPath)}");
        }
        else
        {
            throw new System.Exception($"Build failed: {summary.result} - {summary.totalErrors} errors");
        }
    }

    static string[] GetScenePaths()
    {
        // Pega cenas do Build Settings (que acabamos de configurar)
        var scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();
        
        // Fallback: procurar na pasta Scenes
        if (scenes.Length == 0)
        {
            string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" });
            scenes = new string[guids.Length];
            for (int i = 0; i < guids.Length; i++)
            {
                scenes[i] = AssetDatabase.GUIDToAssetPath(guids[i]);
            }
        }
        
        return scenes;
    }
}