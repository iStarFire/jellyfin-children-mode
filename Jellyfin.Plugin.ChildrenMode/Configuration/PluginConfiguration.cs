using System;
using System.Collections.Generic;
using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.ChildrenMode.Configuration;

/// <summary>
/// Plugin configuration data model.
/// </summary>
public class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>
    /// Gets or sets the user configurations dictionary.
    /// Key is the user ID, value is the user's time limit configuration.
    /// </summary>
    public Dictionary<string, UserTimeConfig> UserConfigs { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref=\"PluginConfiguration\"/> class.
    /// </summary>
    public PluginConfiguration()
    {
        UserConfigs = new Dictionary<string, UserTimeConfig>();
    }
}

/// <summary>
/// User time limit configuration.
/// </summary>
public class UserTimeConfig
{
    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user name.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the watch time limit in minutes.
    /// </summary>
    public int TimeLimit { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the time limit is enabled.
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// Gets or sets the creation time.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the last modification time.
    /// </summary>
    public DateTime LastModified { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref=\"UserTimeConfig\"/> class.
    /// </summary>
    public UserTimeConfig()
    {
        IsEnabled = true;
        TimeLimit = 60; // Default 60 minutes
        CreatedAt = DateTime.UtcNow;
        LastModified = DateTime.UtcNow;
    }
}

/// <summary>
/// User playback state.
/// </summary>
public class UserPlaybackState
{
    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the current playback item ID.
    /// </summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the playback start time.
    /// </summary>
    public DateTime PlayStartTime { get; set; }

    /// <summary>
    /// Gets or sets the watched duration in seconds.
    /// </summary>
    public long WatchedSeconds { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether playback is active.
    /// </summary>
    public bool IsPlaying { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether playback is paused.
    /// </summary>
    public bool IsPaused { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref=\"UserPlaybackState\"/> class.
    /// </summary>
    public UserPlaybackState()
    {
        PlayStartTime = DateTime.UtcNow;
        WatchedSeconds = 0;
        IsPlaying = false;
        IsPaused = false;
    }
}
