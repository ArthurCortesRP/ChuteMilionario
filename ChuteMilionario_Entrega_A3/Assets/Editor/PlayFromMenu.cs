using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class PlayFromMenu
{
    private const string CenaMenuPath = "Assets/Scenes/MenuInicial.unity";

    static PlayFromMenu()
    {
        EditorApplication.delayCall += ConfigurarCenaInicial;
    }

    private static void ConfigurarCenaInicial()
    {
        SceneAsset cena = AssetDatabase.LoadAssetAtPath<SceneAsset>(CenaMenuPath);
        if (cena != null)
            EditorSceneManager.playModeStartScene = cena;

        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        Scene ativa = SceneManager.GetActiveScene();
        if (!string.IsNullOrEmpty(ativa.path))
            return;

        // Untitled no editor: abre o menu automaticamente.
        EditorSceneManager.OpenScene(CenaMenuPath);
    }

    [MenuItem("ChuteMilionario/Abrir Menu e Play _F5")]
    public static void AbrirMenuEPlay()
    {
        if (EditorApplication.isPlaying)
        {
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () =>
            {
                EditorSceneManager.OpenScene(CenaMenuPath);
                EditorApplication.isPlaying = true;
            };
            return;
        }

        EditorSceneManager.OpenScene(CenaMenuPath);
        EditorApplication.isPlaying = true;
    }
}
