using System;
using System.Collections.Generic;
using Jellyfin.Plugin.ChildrenMode.Configuration;

namespace Jellyfin.Plugin.ChildrenMode.Services;

/// <summary>
/// Playback monitoring service.
/// </summary>
public class PlaybackMonitor
{
    private readonly Dictionary<string, UserPlaybackState> _playbackStates;

    /// <summary>
    /// Occurs when playback state changes.
    /// </summary>
    public event EventHandler<PlaybackStateChangedEventArgs>? PlaybackStateChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref=\"PlaybackMonitor\"/> class.
    /// </summary>
    public PlaybackMonitor()
    {
        _playbackStates = new Dictionary<string, UserPlaybackState>();
    }

    /// <summary>
    /// Gets the user's current playback state.
    /// </summary>
    /// <param name=\"userId\">The user ID.</param>
    /// <returns>The playback state or null if not found.</returns>
    public UserPlaybackState? GetUserPlaybackState(string userId)
    {
        return _playbackStates.TryGetValue(userId, out var state) ? state : null;
    }

    /// <summary>
    /// Gets the user's watched duration in seconds.
    /// </summary>
    /// <param name=\"userId\">The user ID.</param>
    /// <returns>The watched duration in seconds.</returns>
    public long GetUserWatchedSeconds(string userId)
    {
        var state = GetUserPlaybackState(userId);
        if (state == null || !state.IsPlaying)
        {
            return 0;
        }

        // Calculate elapsed time from playback start to now
        var elapsed = (long)(DateTime.UtcNow - state.PlayStartTime).TotalSeconds;
        return state.WatchedSeconds + elapsed;
    }

    /// <summary>
    /// Pauses the user's playback.
    /// </summary>
    /// <param name=\"userId\">The user ID.</param>
    public void PauseUserPlayback(string userId)
    {
        if (_playbackStates.TryGetValue(userId, out var state))
        {
            state.IsPlaying = false;
            state.IsPaused = true;
            // Update watched duration
            state.WatchedSeconds += (long)(DateTime.UtcNow - state.PlayStartTime).TotalSeconds;
        }
    }

    /// <summary>
    /// Resumes the user's playback.
    /// </summary>
    /// <param name=\"userId\">The user ID.</param>
    public void ResumeUserPlayback(string userId)
    {
        if (_playbackStates.TryGetValue(userId, out var state))
        {
            state.IsPlaying = true;
            state.IsPaused = false;
            state.PlayStartTime = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Stops the user's playback.
    /// </summary>
    /// <param name=\"userId\">The user ID.</param>
    public void StopUserPlayback(string userId)
    {
        if (_playbackStates.TryGetValue(userId, out var state))
        {
            state.IsPlaying = false;
            state.IsPaused = false;
            _playbackStates.Remove(userId);
        }
    }

    /// <summary>
    /// Resets the user's watched duration.
    /// </summary>
    /// <param name=\"userId\">The user ID.</param>
    public void ResetUserWatchedTime(string userId)
    {
        if (_playbackStates.TryGetValue(userId, out var state))
        {
            state.WatchedSeconds = 0;
            state.PlayStartTime = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Records the start of playback.
    /// </summary>
    /// <param name=\"userId\">The user ID.</param>
    /// <param name=\"itemId\">The item ID.</param>
    public void RecordPlaybackStart(string userId, string itemId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return;
        }

        var state = new UserPlaybackState
        {
            UserId = userId,
            ItemId = itemId,
            PlayStartTime = DateTime.UtcNow,
            IsPlaying = true,
            IsPaused = false,
        };

        _playbackStates[userId] = state;
        PlaybackStateChanged?.Invoke(this, new PlaybackStateChangedEventArgs { State = state, EventType = PlaybackEventType.Started });
    }

    /// <summary>
    /// Records playback progress.
    /// </summary>
    /// <param name=\"userId\">The user ID.</param>
    public void RecordPlaybackProgress(string userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return;
        }

        if (_playbackStates.TryGetValue(userId, out var state))
        {
            state.IsPlaying = true;
            state.IsPaused = false;
        }
    }

    /// <summary>
    /// Records the stop of playback.
    /// </summary>
    /// <param name=\"userId\">The user ID.</param>
    public void RecordPlaybackStopped(string userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return;
        }

        if (_playbackStates.TryGetValue(userId, out var state))
        {
            state.IsPlaying = false;
            state.IsPaused = false;
            PlaybackStateChanged?.Invoke(this, new PlaybackStateChangedEventArgs { State = state, EventType = PlaybackEventType.Stopped });
            _playbackStates.Remove(userId);
        }
    }

    /// <summary>
    /// Disposes the playback monitor.
    /// </summary>
    public void Dispose()
    {
        _playbackStates.Clear();
    }
}

/// <summary>
/// Playback state changed event arguments.
/// </summary>
public class PlaybackStateChangedEventArgs : EventArgs
{
    /// <summary>
    /// Gets or sets the playback state.
    /// </summary>
    public UserPlaybackState? State { get; set; }

    /// <summary>
    /// Gets or sets the event type.
    /// </summary>
    public PlaybackEventType EventType { get; set; }
}

/// <summary>
/// Playback event type.
/// </summary>
public enum PlaybackEventType
{
    /// <summary>
    /// Playback started.
    /// </summary>
    Started,

    /// <summary>
    /// Playback progress.
    /// </summary>
    Progress,

    /// <summary>
    /// Playback stopped.
    /// </summary>
    Stopped,

    /// <summary>
    /// Playback paused.
    /// </summary>
    Paused,

    /// <summary>
    /// Playback resumed.
    /// </summary>
    Resumed,
}
