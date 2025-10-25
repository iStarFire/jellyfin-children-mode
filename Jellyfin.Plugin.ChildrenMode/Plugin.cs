using System;
using System.Collections.Generic;
using System.Globalization;
using Jellyfin.Plugin.ChildrenMode.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;
using Microsoft.AspNetCore.Http;

namespace Jellyfin.Plugin.ChildrenMode;

/// <summary>
/// The main plugin for Children Mode.
/// </summary>
public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    /// <summary>
    /// Gets the provider name.
    /// </summary>
    public const string PluginName = "Children Mode";

    /// <summary>
    /// Gets the provider id.
    /// </summary>
    public const string ProviderId = "ChildrenModeID";

    private readonly IServerApplicationHost _appHost;

    /// <summary>
    /// Initializes a new instance of the <see cref="Plugin"/> class.
    /// </summary>
    /// <param name="appHost">Instance of the <see cref="IServerApplicationHost"/> interface.</param>
    /// <param name="applicationPaths">Instance of the <see cref="IApplicationPaths"/> interface.</param>
    /// <param name="xmlSerializer">Instance of the <see cref="IXmlSerializer"/> interface.</param>
    public Plugin(
        IServerApplicationHost appHost,
        IApplicationPaths applicationPaths,
        IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        _appHost = appHost;
        Instance = this;
    }

    /// <inheritdoc />
    public override string Name => PluginName;

    /// <inheritdoc />
    public override Guid Id => Guid.Parse("12345678-1234-1234-1234-123456789012");

    /// <summary>
    /// Gets the current plugin instance.
    /// </summary>
    public static Plugin? Instance { get; private set; }

    /// <inheritdoc />
    public IEnumerable<PluginPageInfo> GetPages()
    {
        return new[]
        {
            new PluginPageInfo
            {
                Name = Name,
                EmbeddedResourcePath = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0}.Configuration.ConfigurationPage.html",
                    GetType().Namespace),
            },
            new PluginPageInfo
            {
                Name = "Unlock",
                EmbeddedResourcePath = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0}.Web.unlock.html",
                    GetType().Namespace),
            },
        };
    }

    /// <summary>
    /// Gets the local API base URL.
    /// </summary>
    /// <returns>The local API base URL.</returns>
    public string GetLocalApiBaseUrl()
    {
        return _appHost.GetLocalApiUrl("127.0.0.1", "http");
    }

    /// <summary>
    /// Gets the API base URL from the request.
    /// </summary>
    /// <param name="request">The HTTP request.</param>
    /// <returns>The API base URL.</returns>
    public string GetApiBaseUrl(HttpRequest request)
    {
        int? requestPort = request.Host.Port;
        if (requestPort == null
            || (requestPort == 80 && string.Equals(request.Scheme, "http", StringComparison.OrdinalIgnoreCase))
            || (requestPort == 443 && string.Equals(request.Scheme, "https", StringComparison.OrdinalIgnoreCase)))
        {
            requestPort = -1;
        }

        return _appHost.GetLocalApiUrl(request.Host.Host, request.Scheme, requestPort);
    }
}
