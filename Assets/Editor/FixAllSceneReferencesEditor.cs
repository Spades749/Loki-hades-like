using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Loki.Core.SceneManagement;

/// <summary>
/// Script Editor pour corriger toutes les references SceneName dans le projet
/// </summary>
public class FixAllSceneReferencesEditor : EditorWindow
{
    [MenuItem("Tools/Fix All Scene References")]
    public static void FixAllScenes()
    {
        int totalFixed = 0;

        // 1. Fixe les CombatPortals
        totalFixed += FixCombatPortals();

        // 2. Fixe les GameOverManagers
        totalFixed += FixGameOverManagers();

        // 3. Marque la scene comme modifiee
        if (totalFixed > 0)
        {
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("<color=green>Correction terminee: " + totalFixed + " reference(s) mise(s) a jour</color>");
        }
        else
        {
            Debug.Log("Aucune correction necessaire");
        }
    }

    private static int FixCombatPortals()
    {
        int fixedCount = 0;

        Object[] portals = FindObjectsOfType(typeof(Loki.Hub.Interactables.CombatPortal));

        foreach (Object obj in portals)
        {
            SerializedObject so = new SerializedObject(obj);
            SerializedProperty combatSceneProp = so.FindProperty("combatScene");

            if (combatSceneProp != null)
            {
                int currentIndex = combatSceneProp.enumValueIndex;
                
                // Force CombatArena_Skined (index 3)
                if (currentIndex != 3)
                {
                    combatSceneProp.enumValueIndex = 3;
                    so.ApplyModifiedProperties();
                    Debug.Log("CombatPortal fixe: " + obj.name + " (index " + currentIndex + " -> 3)");
                    fixedCount++;
                }
            }
        }

        return fixedCount;
    }

    private static int FixGameOverManagers()
    {
        int fixedCount = 0;

        Object[] managers = FindObjectsOfType(typeof(Loki.Core.GameManagement.GameOverManager));

        foreach (Object obj in managers)
        {
            SerializedObject so = new SerializedObject(obj);
            SerializedProperty hubSceneProp = so.FindProperty("hubScene");

            if (hubSceneProp != null)
            {
                int currentIndex = hubSceneProp.enumValueIndex;
                
                // Force Hub_Midgard_Skined (index 2)
                if (currentIndex != 2)
                {
                    hubSceneProp.enumValueIndex = 2;
                    so.ApplyModifiedProperties();
                    Debug.Log("GameOverManager fixe: " + obj.name + " (index " + currentIndex + " -> 2)");
                    fixedCount++;
                }
            }
        }

        return fixedCount;
    }

    [MenuItem("Tools/Debug Scene References")]
    public static void DebugSceneReferences()
    {
        Debug.Log("=== DEBUG SCENE REFERENCES ===");

        // Debug CombatPortals
        Object[] portals = FindObjectsOfType(typeof(Loki.Hub.Interactables.CombatPortal));
        Debug.Log("CombatPortals trouves: " + portals.Length);
        foreach (Object obj in portals)
        {
            SerializedObject so = new SerializedObject(obj);
            SerializedProperty prop = so.FindProperty("combatScene");
            if (prop != null)
            {
                SceneName sceneValue = (SceneName)prop.enumValueIndex;
                Debug.Log("  " + obj.name + ": combatScene = index " + prop.enumValueIndex + " (" + sceneValue + ")");
            }
        }

        // Debug GameOverManagers
        Object[] managers = FindObjectsOfType(typeof(Loki.Core.GameManagement.GameOverManager));
        Debug.Log("GameOverManagers trouves: " + managers.Length);
        foreach (Object obj in managers)
        {
            SerializedObject so = new SerializedObject(obj);
            SerializedProperty prop = so.FindProperty("hubScene");
            if (prop != null)
            {
                SceneName sceneValue = (SceneName)prop.enumValueIndex;
                Debug.Log("  " + obj.name + ": hubScene = index " + prop.enumValueIndex + " (" + sceneValue + ")");
            }
        }

        Debug.Log("=== FIN DEBUG ===");
    }
}