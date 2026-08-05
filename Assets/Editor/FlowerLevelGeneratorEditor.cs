#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(FlowerLevelGenerator))]
public class FlowerLevelGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        FlowerLevelGenerator generator = (FlowerLevelGenerator)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Generate And Save Level Data"))
        {
            LevelData levelData = generator.GenerateLevel();

            string folderPath = "Assets/Levels";

            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                AssetDatabase.CreateFolder("Assets", "Levels");
            }

            string assetPath = $"{folderPath}/Level_{levelData.levelNumber}.asset";

            AssetDatabase.CreateAsset(levelData, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = levelData;

            Debug.Log($"Level saved: {assetPath}");
        }
    }
}
#endif