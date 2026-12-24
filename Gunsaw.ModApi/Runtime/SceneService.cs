using System;
using UnityEngine.SceneManagement;

namespace Gunsaw.ModApi.Runtime;

internal sealed class SceneService : ISceneService
{
    public event Action<string> SceneLoaded;

    public string ActiveScene => SceneManager.GetActiveScene().name;

    internal void Attach()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    internal void Detach()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public bool TryLoadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            throw new ArgumentException("A scene name is required.", nameof(sceneName));
        }

        if (SceneLoader.main == null)
        {
            return false;
        }

        SceneLoader.main.LoadScene(sceneName);
        return true;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneLoaded?.Invoke(scene.name);
    }
}
