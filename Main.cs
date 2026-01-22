using ManagedCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using Wox.Plugin;

namespace PowerToysRunGlazeWM
{
    /// <summary>
    /// Main class of this plugin that implement all used interfaces.
    /// </summary>
    public class Main : IPlugin, IContextMenu, IDisposable
    {
        /// <summary>
        /// ID of the plugin.
        /// </summary>
        public static string PluginID => "EE7132DAF0554B468A90A979DF30FB9D";

        /// <summary>
        /// Name of the plugin.
        /// </summary>
        public string Name => "GlazeWM";

        /// <summary>
        /// Description of the plugin.
        /// </summary>
        public string Description => "Access GlazeWM";

        private PluginInitContext Context { get; set; }

        private string IconPath { get; set; }

        private bool Disposed { get; set; }

        [DllImport("user32.dll")]
        static extern bool SetForegroundWindow(IntPtr hWnd);



        /// <summary>
        /// Return a filtered list, based on the given query.
        /// </summary>
        /// <param name="query">The query to filter the list.</param>
        /// <returns>A filtered list, can be empty when nothing was found.</returns>
        public List<Result> Query(Query query)
        {
            // var search = query.Search;

            // var results = new List<Result>
            // {
            //     new Result
            //     {
            //         QueryTextDisplay = search,
            //         IcoPath = IconPath,
            //         Title = "Title: " + search,
            //         SubTitle = "SubTitle",
            //         ToolTipData = new ToolTipData("Title", "Text"),
            //         Action = _ =>
            //         {
            //             Clipboard.SetDataObject(search);
            //             return true;
            //         },
            //         ContextData = search,
            //     }
            // };

            var queryService = new QueryService();
            var windows = queryService.Query();
            var search = query.Search?.Trim() ?? string.Empty;

            var results = new List<Result>();
            if (search != string.Empty)
            {
                windows = [.. windows.Where(window => window.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                              window.Workspace.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(window =>
                        string.Equals(window.Title, search, StringComparison.OrdinalIgnoreCase)) // Exact match for title first
                    .ThenByDescending(window =>
                        window.Title.StartsWith(search, StringComparison.OrdinalIgnoreCase)) // Then StartsWith Second
                    .ThenBy(window =>
                        window.Title.IndexOf(search,
                            StringComparison
                                .OrdinalIgnoreCase))];
                ;
            }
            foreach (var window in windows)
            {
                results.Add(new Result
                {
                    QueryTextDisplay = window.Title,
                    IcoPath = IconPath,
                    Title = window.Title,
                    SubTitle = $"Workspace: {window.Workspace}",
                    ToolTipData = new ToolTipData(window.Title, $"Window Handle: {window.Handle}"),
                    Action = _ =>
                    {
                        Clipboard.SetDataObject(window.Title);
                        SetForegroundWindow(new IntPtr(window.Handle));
                        return true;
                    },
                    ContextData = window,
                });
            }

            return results;
        }

        /// <summary>
        /// Initialize the plugin with the given <see cref="PluginInitContext"/>.
        /// </summary>
        /// <param name="context">The <see cref="PluginInitContext"/> for this plugin.</param>
        public void Init(PluginInitContext context)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
            Context.API.ThemeChanged += OnThemeChanged;
            UpdateIconPath(Context.API.GetCurrentTheme());
        }

        /// <summary>
        /// Return a list context menu entries for a given <see cref="Result"/> (shown at the right side of the result).
        /// </summary>
        /// <param name="selectedResult">The <see cref="Result"/> for the list with context menu entries.</param>
        /// <returns>A list context menu entries.</returns>
        public List<ContextMenuResult> LoadContextMenus(Result selectedResult)
        {
            if (selectedResult.ContextData is string search)
            {
                return
                [
                    new ContextMenuResult
                    {
                        PluginName = Name,
                        Title = "Copy to clipboard (Ctrl+C)",
                        FontFamily = "Segoe MDL2 Assets",
                        Glyph = "\xE8C8", // Copy
                        AcceleratorKey = Key.C,
                        AcceleratorModifiers = ModifierKeys.Control,
                        Action = _ =>
                        {
                            Clipboard.SetDataObject(search);
                            return true;
                        },
                    }
                ];
            }

            return [];
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Wrapper method for <see cref="Dispose()"/> that dispose additional objects and events form the plugin itself.
        /// </summary>
        /// <param name="disposing">Indicate that the plugin is disposed.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (Disposed || !disposing)
            {
                return;
            }

            if (Context?.API != null)
            {
                Context.API.ThemeChanged -= OnThemeChanged;
            }

            Disposed = true;
        }

        private void UpdateIconPath(Theme theme) => IconPath = theme == Theme.Light || theme == Theme.HighContrastWhite ? "Images/powertoysrunglazewm.light.png" : "Images/powertoysrunglazewm.dark.png";

        private void OnThemeChanged(Theme currentTheme, Theme newTheme) => UpdateIconPath(newTheme);
    }
}
