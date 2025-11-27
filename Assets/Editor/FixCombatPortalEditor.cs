using UnityEngine;
using UnityEditor;
using Loki.Hub.Interactables;
using Loki.Core.SceneManagement;

public class FixCombatPortalEditor : EditorWindow
{
    [MenuItem("Tools/Fix CombatPortal Scene Reference")]
    public static void FixAllCombatPortals()
    {
        CombatPortal[] portals = FindObjectsByType<CombatPortal>(FindObjectsSortMode.InstanceID);

        if (portals.Length == 0)
        {
            Debug.LogWarning("Aucun CombatPortal trouve dans la scene");
            return;
        }

        foreach (var portal in portals)
        {
            SerializedObject so = new SerializedObject(portal);
            SerializedProperty combatSceneProp = so.FindProperty("combatScene");

            if (combatSceneProp != null)
            {
                combatSceneProp.enumValueIndex = 3;
                so.ApplyModifiedProperties();

                Debug.Log($"CombatPortal fixe: {portal.name} -> CombatArena_Skined (index {combatSceneProp.enumValueIndex})");
            }
        }
        
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );

        Debug.Log($"Correction terminee: {portals.Length} portail(s) mis a jour");
    }
}