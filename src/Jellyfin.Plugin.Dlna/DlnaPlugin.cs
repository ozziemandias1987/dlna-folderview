using System;
using System.Collections.Generic;
using Jellyfin.Plugin.Dlna.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.Dlna;

/// <summary>
/// DLNA plugin for Jellyfin.
/// </summary>
public class DlnaPlugin : BasePlugin<DlnaPluginConfiguration>, IHasWebPages
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DlnaPlugin"/> class.
    /// </summary>
    /// <param name="applicationPaths">Instance of the <see cref="IApplicationPaths"/> interface.</param>
    /// <param name="xmlSerializer">Instance of the <see cref="IXmlSerializer"/> interface.</param>
    public DlnaPlugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }

    /// <summary>
    /// Gets the <see cref="DlnaPlugin"/> instance.
    /// </summary>
    public static DlnaPlugin Instance { get; private set; } = null!;

    /// <inheritdoc />
    public override Guid Id => new("72aab0ae-7dbf-444b-8af0-822a0e074e52");

    /// <inheritdoc />
    public override string Name => "DLNA FolderView";

    /// <inheritdoc />
    public override string Description => "FolderView 0.3.0 beta.2 - indexed video folders and filenames (based on DLNA v14).";

    /// <inheritdoc />
    public IEnumerable<PluginPageInfo> GetPages()
    {
        return
        [
            new PluginPageInfo
            {
                Name = "dlna",
                EmbeddedResourcePath = GetType().Namespace + ".Configuration.config.html",
                EnableInMainMenu = true
            },
            new PluginPageInfo
            {
                Name = "dlnajs",
                EmbeddedResourcePath = GetType().Namespace + ".Configuration.config.js"
            },
        ];
    }
}
