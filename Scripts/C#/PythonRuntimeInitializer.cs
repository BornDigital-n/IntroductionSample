using Python.Runtime;
using System;
using UnityEngine;

public static class PythonRuntimeInitializer
{
    private const string PythonFolder = "python-3.12.7-embed-amd64";
    private const string PythonDll = "python312.dll";
    private const string PythonZip = "python312.zip";
    private const string DefaultProjectPath = "Scripts";

    private const char PathSeparator = ';';

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void OnRuntimeInitialize()
    {
        Application.quitting += OnApplicationQuitting;
        Initialize(DefaultProjectPath);
    }

    private static void OnApplicationQuitting()
    {
        Application.quitting -= OnApplicationQuitting;
        Shutdown();
    }

    public static void Initialize(string appendPythonPath = "")
    {
        string streamingPath = Application.streamingAssetsPath;
        string pythonHome = CombineStreaming(streamingPath, PythonFolder);

        string appendPath = string.IsNullOrWhiteSpace(appendPythonPath)
            ? string.Empty
            : CombineStreaming(streamingPath, appendPythonPath);

        string scripts = $"{pythonHome}/Scripts";

        string pythonPath = string.Join(
            PathSeparator,
            appendPath,
            $"{pythonHome}/Lib/site-packages",
            $"{pythonHome}/{PythonZip}",
            pythonHome
        );

        string currentPath = Environment.GetEnvironmentVariable("PATH")?.TrimEnd(PathSeparator);
        string newPath = string.IsNullOrEmpty(currentPath)
            ? $"{pythonHome}{PathSeparator}{scripts}"
            : $"{pythonHome}{PathSeparator}{scripts}{PathSeparator}{currentPath}{PathSeparator}";

        SetProcessEnv("PATH", newPath);
        SetProcessEnv("DYLD_LIBRARY_PATH", $"{pythonHome}/Lib");
        SetProcessEnv("PYTHONNET_PYDLL", $"{pythonHome}/{PythonDll}");

#if UNITY_EDITOR
        SetProcessEnv("PYTHONDONTWRITEBYTECODE", "1");
#endif

        PythonEngine.PythonHome = pythonHome;
        PythonEngine.PythonPath = pythonPath;

        PythonEngine.Initialize();
    }

    public static void Shutdown()
    {
        PythonEngine.Shutdown();
    }

    private static void SetProcessEnv(string key, string value)
    {
        Environment.SetEnvironmentVariable(key, value, EnvironmentVariableTarget.Process);
    }

    private static string CombineStreaming(string streamingAssetsPath, string relative)
    {
        return $"{streamingAssetsPath}/{relative}";
    }
}
