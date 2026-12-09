using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

// =====================================================================================
//  BuildDiagnostics.cs  -  TEMPORARY: EXPLAINS WHY A BUILD DOES NOTHING
// =====================================================================================
//  Drop this anywhere in Assets (NOT in an Editor folder). It does NOT need to be attached
//  to any object: [RuntimeInitializeOnLoadMethod] makes Unity call these methods
//  automatically, even if every script inside the scene is broken or missing.
//
//  It answers, in the log:
//    1. Is our game code running at all?
//    2. Which scenes were actually included in the build?
//    3. Which scene loaded, and does each root object have missing (broken) components?
//    4. Does the Mirror NetworkManager exist yet?
//  Delete this file when everything works.
// =====================================================================================
public static class BuildDiagnostics
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void BeforeSceneLoad()
    {
        Debug.Log($"[Boot] Game code is running. batchMode={Application.isBatchMode} " +
                  $"scenesInBuild={SceneManager.sceneCountInBuildSettings}");

        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            Debug.Log($"[Boot]   build scene {i}: {SceneUtility.GetScenePathByBuildIndex(i)}");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AfterSceneLoad()
    {
        Scene scene = SceneManager.GetActiveScene();
        GameObject[] roots = scene.GetRootGameObjects();
        Debug.Log($"[Boot] Active scene: '{scene.name}' with {roots.Length} root object(s)");

        foreach (GameObject go in roots)
        {
            Component[] comps = go.GetComponents<Component>();   // a missing script shows up as null
            int missing = 0;
            foreach (Component c in comps) if (c == null) missing++;
            Debug.Log($"[Boot]   root '{go.name}': {comps.Length} component(s), {missing} missing");
        }

        Debug.Log($"[Boot] NetworkManager.singleton = {(NetworkManager.singleton != null ? "found" : "NULL")}");
    }
}