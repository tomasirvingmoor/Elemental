#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Combatant))]
public class CombatantEditor : Editor
{
    public override void OnInspectorGUI()
    {
        Combatant combatant = (Combatant)target;

        // Draw the default inspector
        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Combatant Info", EditorStyles.boldLabel);

        if (combatant.stats != null)
        {
            EditorGUILayout.LabelField("Stats Overview:");
            EditorGUILayout.FloatField("Max HP", combatant.MaxHP);
            EditorGUILayout.FloatField("Current HP", combatant.CurrentHP);
            EditorGUILayout.FloatField("ATK", combatant.stats.GetStat(StatType.ATK));
            EditorGUILayout.FloatField("DEF", combatant.stats.GetStat(StatType.DEF));
            EditorGUILayout.FloatField("EM", combatant.stats.GetStat(StatType.EM));
        }

        if (combatant.auraController != null)
        {
            EditorGUILayout.LabelField("Aura Info:");
            EditorGUILayout.EnumPopup("Current Aura", combatant.auraController.GetAuraType());
        }

        if (GUI.changed)
        {
            EditorUtility.SetDirty(target);
        }
    }
}
#endif