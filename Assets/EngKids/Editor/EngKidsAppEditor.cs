using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[CustomEditor(typeof(EngKidsApp))]
public sealed class EngKidsAppEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (EditorApplication.isPlaying) return;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Scene Preview", EditorStyles.boldLabel);
        var screens = ((EngKidsApp)target).Screens;
        foreach (var screen in screens)
        {
            if (!screen) continue;
            if (!GUILayout.Button((screen.gameObject.activeSelf ? "Viewing  " : "Preview  ") + screen.name)) continue;

            Undo.SetCurrentGroupName("Preview EngKids Screen");
            foreach (var item in screens)
            {
                if (!item) continue;
                Undo.RecordObject(item.gameObject, "Preview EngKids Screen");
                item.gameObject.SetActive(item == screen);
            }
            EditorSceneManager.MarkSceneDirty(screen.gameObject.scene);
            EditorGUIUtility.PingObject(screen.gameObject);
            SceneView.RepaintAll();
        }
    }
}
