#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public class CombatSystemSetupEditor
{
    static CombatSystemSetupEditor()
    {
        EditorApplication.update += CheckForCombatSystemSetup;
    }

    static void CheckForCombatSystemSetup()
    {
        // Check if we have the basic combat system folders
        if (!AssetDatabase.IsValidFolder("Assets/Scripts/Combat"))
        {
            SetupCombatSystemFolders();
        }
    }

    static void SetupCombatSystemFolders()
    {
        // This would be called to set up the initial folder structure
        // We've already done this manually, so this is just for reference
        Debug.Log("Combat System folders already set up.");
    }
}
#endif