using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Voodoo.Tiny.Sauce.Internal.Editor
{
    public class SceneChecker
    {
        [MenuItem("TinySauce/SceneChecker")]
        public static void CheckScenes()
        {
            if (CheckAllScenes(out var errors)) Debug.Log("Scene setup is good");
            else EditorUtility.DisplayDialog("Setup Errors", string.Join("\n\n", errors), "Ok");
        }

        public static bool CheckAllScenes(out List<string> errors)
        {
            errors = new List<string>();
            int tinyCount = 0;
            int sceneIndex = 0;
            // SDK eski sabit GA klasörünü arıyordu. Bileşen üzerinden kontrol ederek
            // taşınmış SDK klasörlerini destekle ve kullanıcının açık sahnesini kapatma.
            foreach (var entry in EditorBuildSettings.scenes)
            {
                if (!entry.enabled) continue;
                var scene = EditorSceneManager.OpenPreviewScene(entry.path);
                try
                {
                    foreach (var root in scene.GetRootGameObjects())
                    foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                    {
                        if (component == null) continue;
                        if (component.GetType().FullName == "Voodoo.Tiny.Sauce.Internal.TinySauceBehaviour")
                        {
                            tinyCount++;
                            if (sceneIndex != 0 || component.transform.parent != null || !component.gameObject.activeInHierarchy)
                                errors.Add("TinySauce must be active at the root of the first build scene: " + entry.path);
                        }
                        if (component is GameAnalyticsSDK.GameAnalytics)
                            errors.Add("Remove the standalone GameAnalytics object; TinySauce creates it: " + entry.path);
                    }
                }
                finally { EditorSceneManager.ClosePreviewScene(scene); }
                sceneIndex++;
            }
            if (tinyCount != 1) errors.Add("Exactly one TinySauce instance is required. Found: " + tinyCount);
            return errors.Count == 0;
        }
    }
}
