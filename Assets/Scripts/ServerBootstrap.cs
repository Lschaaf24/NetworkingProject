using System;
using Mirror;
using UnityEngine;

// =====================================================================================
//  ServerBootstrap.cs  -  STARTS THE ROOM SERVER AUTOMATICALLY WHEN RUN HEADLESS
// =====================================================================================
//  Put this on the same object as your NetworkManager.
//
//  "Headless" here means EITHER:
//     - a Dedicated Server build (Build Profiles -> Linux Server, defines UNITY_SERVER), OR
//     - any build you start with the -batchmode command-line flag (what our service does).
//  In the editor and in normal player runs it does nothing, so it is safe to leave in the scene.
//
//  It ALWAYS logs one line from Awake, so the server log tells you immediately whether this
//  script is running and how the build was compiled.
// =====================================================================================
[DefaultExecutionOrder(-100)]   // run before other scripts' Awake so the UI is disabled first
public class ServerBootstrap : MonoBehaviour
{
    [Tooltip("Drag the Canvas / menu objects here. They are disabled when running as a server.")]
    [SerializeField] GameObject[] disableOnServer;

    [Tooltip("Server tick cap. 30 matches Mirror's default send rate and keeps CPU low.")]
    [SerializeField] int serverFrameRate = 30;

#if UNITY_SERVER
    const bool CompiledAsServer = true;
#else
    const bool CompiledAsServer = false;
#endif

    static bool RunAsServer => CompiledAsServer || (Application.isBatchMode && !Application.isEditor);

    void Awake()
    {
        Debug.Log($"[ServerBootstrap] Awake. compiledAsServer={CompiledAsServer} batchMode={Application.isBatchMode} " +
                  $"runAsServer={RunAsServer}");
        if (!RunAsServer) return;

        foreach (var go in disableOnServer)
            if (go != null) go.SetActive(false);

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = serverFrameRate;
    }

    void Start()
    {
        if (!RunAsServer) return;

        if (NetworkManager.singleton == null)
        {
            Debug.LogError("[ServerBootstrap] No NetworkManager found in the scene, so the server cannot start. " +
                           "Is the scene with the NetworkManager first in the build's scene list?");
            return;
        }

        ApplyCommandLinePort();

        // Mirror's NetworkManager may also auto-start a headless server (Headless Start Mode).
        if (NetworkServer.active)
        {
            Debug.Log("[ServerBootstrap] Server was already started by the NetworkManager.");
            return;
        }

        Debug.Log("[ServerBootstrap] Starting dedicated server...");
        NetworkManager.singleton.StartServer();
    }

    // Lets you run:  ./ServerBuild.x86_64 -port 7778   (handy for running several servers on one VM)
    static void ApplyCommandLinePort()
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] != "-port" || !ushort.TryParse(args[i + 1], out ushort port)) continue;

            if (Transport.active is PortTransport portTransport)
            {
                portTransport.Port = port;
                Debug.Log($"[ServerBootstrap] Using port {port} from the command line.");
            }
        }
    }
}