using LootLocker.Requests;
using UnityEngine;

public static class LootLockerBootstrap
{
    public const string ApiKey = "dev_d113e97a0e8d4ec2af96592e4dcde73f";
    public const string DomainKey = "ag9pklrc";
    public const string GameVersion = "1.0.0.0";
    public const string LeaderboardKey = "chute_milionario";

    private static bool inicializado;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AoCarregar()
    {
        GarantirInicializado();
    }

    public static bool GarantirInicializado()
    {
        if (inicializado &&
            LootLocker.LootLockerConfig.current != null &&
            !string.IsNullOrEmpty(LootLocker.LootLockerConfig.current.apiKey) &&
            !string.IsNullOrEmpty(LootLocker.LootLockerConfig.current.domainKey))
        {
            return true;
        }

        bool ok = LootLockerSDKManager.Init(ApiKey, GameVersion, DomainKey);
        inicializado = ok;

        if (ok)
            Debug.Log("LootLocker inicializado (API + Domain Key).");
        else
            Debug.LogError("Falha ao inicializar LootLocker. Confira API Key e Domain Key.");

        return ok;
    }
}
