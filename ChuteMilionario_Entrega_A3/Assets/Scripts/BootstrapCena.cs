using UnityEngine;
using UnityEngine.SceneManagement;

public static class BootstrapCena
{
    private const string CenaMenu = "MenuInicial";
    private const string CenaJogo = "chutemilionario4";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void GarantirCenaCorreta()
    {
        Scene cena = SceneManager.GetActiveScene();
        string nome = cena.name;

        if (nome == CenaMenu || nome == CenaJogo)
            return;

        // Play em Untitled/Recovery/cena vazia: manda para o menu.
        Debug.Log("BootstrapCena: cena '" + nome + "' inválida. Carregando " + CenaMenu + ".");
        SceneManager.LoadScene(CenaMenu);
    }
}
