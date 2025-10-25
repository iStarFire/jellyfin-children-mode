using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Timers;
using Jellyfin.Plugin.ChildrenMode.Configuration;

namespace Jellyfin.Plugin.ChildrenMode.Services;

/// <summary>
/// Timer management service for user watch time.
/// </summary>
public class TimerManager : IDisposable
{
    private readonly Dictionary<string, Timer> _userTimers;
    private readonly PlaybackMonitor _playbackMonitor;
    private readonly PluginConfiguration _configuration;

    /// <summary>
    /// Occurs when time limit is reached.
    /// </summary>
    public event EventHandler<TimeLimitReachedEventArgs>? TimeLimitReached;

    /// <summary>
    /// Initializes a new instance of the <see cref="TimerManager"/> class.
    /// </summary>
    /// <param name="playbackMonitor">The playback monitor.</param>
    /// <param name="configuration">The plugin configuration.</param>
    public TimerManager(PlaybackMonitor playbackMonitor, PluginConfiguration configuration)
    {
        _playbackMonitor = playbackMonitor;
        _configuration = configuration;
        _userTimers = new Dictionary<string, Timer>();
    }

    /// <summary>
    /// Starts the watch time timer for a user.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    public void StartTimer(string userId)
    {
        if (!_configuration.UserConfigs.TryGetValue(userId, out var userConfig))
        {
            return;
        }

        if (!userConfig.IsEnabled)
        {
            return;
        }

        // Stop existing timer if any
        if (_userTimers.TryGetValue(userId, out var existingTimer))
        {
            existingTimer.Stop();
            existingTimer.Dispose();
            _userTimers.Remove(userId);
        }

        // Create new timer, check every second
        var timer = new Timer(1000); // 1 second
        timer.Elapsed += (sender, e) => CheckPlaybackTime(userId);
        timer.AutoReset = true;
        timer.Start();

        _userTimers[userId] = timer;
    }

    /// <summary>
    /// Stops the timer for a user.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    public void StopTimer(string userId)
    {
        if (_userTimers.TryGetValue(userId, out var timer))
        {
            timer.Stop();
            timer.Dispose();
            _userTimers.Remove(userId);
        }
    }

    /// <summary>
    /// Checks if the user's playback time exceeds the limit.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    private void CheckPlaybackTime(string userId)
    {
        if (!_configuration.UserConfigs.TryGetValue(userId, out var userConfig))
        {
            StopTimer(userId);
            return;
        }

        var playbackState = _playbackMonitor.GetUserPlaybackState(userId);
        if (playbackState == null || !playbackState.IsPlaying)
        {
            return;
        }

        // Get watched duration in seconds
        var watchedSeconds = _playbackMonitor.GetUserWatchedSeconds(userId);
        var timeLimitSeconds = userConfig.TimeLimit * 60;

        // Check if time limit exceeded
        if (watchedSeconds >= timeLimitSeconds)
        {
            // Trigger time limit reached event
            TimeLimitReached?.Invoke(this, new TimeLimitReachedEventArgs
            {
                UserId = userId,
                WatchedSeconds = watchedSeconds,
                TimeLimitSeconds = timeLimitSeconds,
            });

            // Stop playback
            StopPlayback(userId);
            StopTimer(userId);
        }
    }

    /// <summary>
    /// Stops the user's playback.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    private void StopPlayback(string userId)
    {
        try
        {
            // Pause user playback
            _playbackMonitor.PauseUserPlayback(userId);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(string.Format("Error stopping playback for user {0}: {1}", userId, ex.Message));
        }
    }

    /// <summary>
    /// Resets the user's watched duration and restarts the timer.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    public void ResetAndRestart(string userId)
    {
        _playbackMonitor.ResetUserWatchedTime(userId);
        StopTimer(userId);
        StartTimer(userId);
    }

    /// <summary>
    /// Gets the remaining watch time for a user in seconds.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <returns>The remaining time in seconds.</returns>
    public long GetRemainingTime(string userId)
    {
        if (!_configuration.UserConfigs.TryGetValue(userId, out var userConfig))
        {
            return 0;
        }

        var watchedSeconds = _playbackMonitor.GetUserWatchedSeconds(userId);
        var timeLimitSeconds = userConfig.TimeLimit * 60;
        var remaining = timeLimitSeconds - watchedSeconds;

        return remaining > 0 ? remaining : 0;
    }

    /// <summary>
    /// Disposes the timer manager.
    /// </summary>
    public void Dispose()
    {
        foreach (var timer in _userTimers.Values)
        {
            timer?.Stop();
            timer?.Dispose();
        }

        _userTimers.Clear();
    }
}

/// <summary>
/// Time limit reached event arguments.
/// </summary>
public class TimeLimitReachedEventArgs : EventArgs
{
    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the watched duration in seconds.
    /// </summary>
    public long WatchedSeconds { get; set; }

    /// <summary>
    /// Gets or sets the time limit in seconds.
    /// </summary>
    public long TimeLimitSeconds { get; set; }
}
