#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// =====================================================================================
//  FindMissingScripts.cs  -  EDITOR TOOL (must live inside a folder named "Editor")
// =====================================================================================
//  Finds GameObjects that still hold a component whose script no longer exists. These are
//  what produce "The referenced script on this Behaviour is missing!" in builds.
//
//  Menu:  Tools > Find Missing Scripts
//     - In Open Scenes : logs every object with a missing script (click a log line to select it)
//     - In All Prefabs : same, for every prefab under Assets/
//     - Remove In Open Scenes : deletes the broken components (undoable with Ctrl+Z)
// =====================================================================================
public static class FindMissingScripts
{
    [MenuItem("Tools/Find Missing Scripts/In Open Scenes")]
    static void InOpenScenes()
    {
        int total = 0;
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            foreach (GameObject root in scene.GetRootGameObjects())
                total += Scan(root, "scene " + scene.name);
        }
        Debug.Log($"[FindMissingScripts] Open scenes: {total} missing script(s) found.");
    }

    [MenuItem("Tools/Find Missing Scripts/In All Prefabs")]
    static void InAllPrefabs()
    {
        int total = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null) total += Scan(prefab, path);
        }
        Debug.Log($"[FindMissingScripts] Prefabs: {total} missing script(s) found.");
    }

    [MenuItem("Tools/Find Missing Scripts/Remove In Open Scenes")]
    static void RemoveInOpenScenes()
    {
        int removed = 0;
        for (int i = 0; i < SceneManager.sceneCount; i++)
            foreach (GameObject root in SceneManager.GetSceneAt(i).GetRootGameObjects())
                removed += RemoveRecursive(root);

        Debug.Log($"[FindMissingScripts] Removed {removed} missing script component(s). Save the scene to keep the change.");
    }

    static int Scan(GameObject go, string where)
    {
        int count = 0;
        int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
        if (missing > 0)
        {
            count += missing;
            Debug.LogWarning($"[FindMissingScripts] {missing} missing on '{PathOf(go)}' in {where}", go);
        }
        foreach (Transform child in go.transform) count += Scan(child.gameObject, where);
        return count;
    }

    static int RemoveRecursive(GameObject go)
    {
        int removed = 0;
        if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go) > 0)
        {
            Undo.RegisterCompleteObjectUndo(go, "Remove missing scripts");
            removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
        }
        foreach (Transform child in go.transform) removed += RemoveRecursive(child.gameObject);
        return removed;
    }

    static string PathOf(GameObject go)
    {
        string path = go.name;
        for (Transform t = go.transform.parent; t != null; t = t.parent) path = t.name + "/" + path;
        return path;
    }
}
#endif