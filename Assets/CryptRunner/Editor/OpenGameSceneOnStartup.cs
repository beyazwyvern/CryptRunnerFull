using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// ============================================================================
// OpenGameSceneOnStartup (editor only, not part of the game)
// When the project is opened for the first time, Unity shows an empty "Untitled"
// scene. This script opens the CryptRunner scene instead, so the game is visible
// straight away. If a saved scene is already open, it does nothing.
// ============================================================================
[InitializeOnLoad]
public static class OpenGameSceneOnStartup
{
    const string ScenePath = "Assets/CryptRunner/Scenes/CryptRunner.unity";
    const string AlreadyCheckedKey = "CryptRunner.SceneChecked";

    static int triesLeft = 50;     // how often we wait for the scene file to finish importing

    // [InitializeOnLoad] runs this constructor when the editor loads the scripts.
    static OpenGameSceneOnStartup()
    {
        // Wait until the editor has finished loading, then check the scene
        EditorApplication.delayCall += OpenSceneIfUntitled;
    }

    static void OpenSceneIfUntitled()
    {
        // Only once per editor session (scripts reload often while you work)
        if (SessionState.GetBool(AlreadyCheckedKey, false))
            return;

        // Never change scenes while playing
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        // The scene file is not imported yet? Try again a little later.
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
        {
            triesLeft--;
            if (triesLeft > 0)
                EditorApplication.delayCall += OpenSceneIfUntitled;
            return;
        }

        SessionState.SetBool(AlreadyCheckedKey, true);

        // Only replace the "Untitled" scene (it has no file path). A saved scene stays open.
        Scene current = SceneManager.GetActiveScene();
        if (!string.IsNullOrEmpty(current.path))
            return;

        EditorSceneManager.OpenScene(ScenePath);
    }
}
