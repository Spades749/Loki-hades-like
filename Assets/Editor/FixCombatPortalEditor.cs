using UnityEngine;
using UnityEditor;
using Loki.Hub.Interactables;
using Loki.Core.SceneManagement;

/// <summary>
/// Script Editor temporaire pour corriger la valeur du CombatPortal
/// </summary>
public class FixCombatPortalEditor : EditorWindow
{
    [MenuItem("Tools/Fix CombatPortal Scene Reference")]
    public static void FixAllCombatPortals()
    {
        // Trouve tous les CombatPortal dans la scène active
        CombatPortal[] portals = FindObjectsOfType<CombatPortal>();

        if (portals.Length == 0)
        {
            Debug.LogWarning("Aucun CombatPortal trouve dans la scene");
            return;
        }

        foreach (var portal in portals)
        {
            // Force la valeur via SerializedObject
            SerializedObject so = new SerializedObject(portal);
            SerializedProperty combatSceneProp = so.FindProperty("combatScene");

            if (combatSceneProp != null)
            {
                // Force l'index 3 (CombatArena_Skined)
                combatSceneProp.enumValueIndex = 3;
                so.ApplyModifiedProperties();

                Debug.Log($"CombatPortal fixe: {portal.name} -> CombatArena_Skined (index {combatSceneProp.enumValueIndex})");
            }
        }

        // Marque la scène comme modifiée
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );

        Debug.Log($"Correction terminee: {portals.Length} portail(s) mis a jour");
    }
}