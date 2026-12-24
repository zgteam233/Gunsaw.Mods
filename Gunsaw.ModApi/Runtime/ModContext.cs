using System;
using BepInEx.Logging;

namespace Gunsaw.ModApi.Runtime;

internal sealed class ModContext : IModContext
{
    private readonly ManualLogSource _logger;

    internal ModContext(string modId, ManualLogSource logger)
    {
        if (string.IsNullOrWhiteSpace(modId))
        {
            throw new ArgumentException("A mod ID is required.", nameof(modId));
        }

        ModId = modId;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public string ModId { get; }

    public void LogInfo(string message)
    {
        _logger.LogInfo(Prefix(message));
    }

    public void LogWarning(string message)
    {
        _logger.LogWarning(Prefix(message));
    }

    public void LogError(string message)
    {
        _logger.LogError(Prefix(message));
    }

    private string Prefix(string message)
    {
        if (message == null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        return "[" + ModId + "] " + message;
    }
}
