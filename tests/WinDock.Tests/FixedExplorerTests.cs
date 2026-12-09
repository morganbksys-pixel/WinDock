using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using WinDock;
using WinDock.Core;

internal static partial class Program
{
    private static void RunFixedExplorerSettingsTest(string temporary)
    {
        Run("Fixed Explorer visibility round-trips and legacy files keep their favorites", () =>
        {
            var path = Path.Combine(temporary, "legacy-explorer.json");
            var store = new SettingsStore(path);
            var favorite = new DockEntry(Guid.NewGuid(), ApplicationIdentityResolver.ExplorerExecutable);
            File.WriteAllText(path, System.Text.Json.JsonSerializer.Serialize(new { Entries = new[] { favorite } }));
            var settings = store.Load(out var warning);
            Check(warning is null && !settings.ShowExplorer && settings.Entries.SequenceEqual([favorite]));
            settings.ShowExplorer = true;
            store.Save(settings);
            Check(store.Load(out _).ShowExplorer);
        });
        Run("Fixed Explorer replaces the default shortcut and its window stays out of the temporary section", () =>
        {
            var store = new SettingsStore(Path.Combine(temporary, "fixed-explorer-defaults.json"));
            var path = ApplicationIdentityResolver.ExplorerExecutable;
            var service = new DefaultDockService(store, new FakeDefaultDockEnvironment(new(path, null, null, null, null, null)));
            var settings = store.Load(out _, out var status);
            var initialization = DefaultDockInitializer.InitializeAsync(settings, status, service, default);
            PumpUntil(() => initialization.IsCompleted);
            initialization.GetAwaiter().GetResult();
            Check(settings.ShowExplorer && settings.ShowRecycleBin && settings.Entries.Count == 0);
            Check(store.Load(out _).ShowExplorer);
            ApplicationWindow[] windows = [new(1, 10, path, "Explorer.App", "Documents")];
            Check(OpenApplications.Unpinned(windows, []).Count == 1);
            Check(OpenApplications.Unpinned(windows, [], showFixedExplorer: true).Count == 0);
        });
    }

    private static void RunFixedExplorerWindowTest(string temporary, string? previews = null)
    {
        Run("Fixed Explorer launches, lists windows, confirms restart and persists visibility", () =>
        {
            var settings = new DockSettings { AutoHide = false, ShowExplorer = true, Corner = DockCorner.TopLeft };
            var store = new SettingsStore(Path.Combine(temporary, "fixed-explorer.json"));
            var windows = new FakeApplicationWindows();
            var restarter = new FakeExplorerRestarter();
            var launches = new List<ProcessStartInfo>();
            var accept = false;
            var confirmations = 0;
            var dock = new DockWindow(settings, store, new FakeRecycleBin(), windows,
                explorerRestarter: restarter, confirmExplorerRestart: () => { confirmations++; return accept; },
                startTarget: launches.Add);
            try
            {
                dock.Show();
                ((DispatcherTimer)typeof(DockWindow).GetField("timer", PrivateInstance)!.GetValue(dock)!).Stop();
                var panel = (InsertionPanel)((Viewbox)((Border)dock.Content).Child).Child;
                Button? FindExplorer() => panel.Children.OfType<Button>()
                    .SingleOrDefault(b => AutomationProperties.GetName(b) == "Explorateur Windows");
                var button = FindExplorer()!;
                Check(button.Focusable && button.Tag is null && panel.Children.Count == 2);
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                windows.Lists[^1].SetResult([]);
                PumpUntil(() => launches.Count == 1);
                var path = ApplicationIdentityResolver.ExplorerExecutable;
                Check(launches[0].FileName == path && launches[0].Arguments == "/n");

                var first = new ApplicationWindow(1, 10, path, null, "Documents");
                var second = new ApplicationWindow(2, 10, path, null, "Téléchargements");
                var activeMenu = typeof(DockWindow).GetField("activeMenu", PrivateInstance)!;
                ContextMenu OpenList(Action<TaskCompletionSource<IReadOnlyList<ApplicationWindow>>> complete)
                {
                    button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    complete(windows.Lists[^1]);
                    PumpUntil(() => activeMenu.GetValue(dock) is ContextMenu);
                    return (ContextMenu)activeMenu.GetValue(dock)!;
                }
                MenuItem FindAction(ContextMenu menu, string title) =>
                    menu.Items.OfType<MenuItem>().Single(i => Equals(i.Header, title));
                var menu = OpenList(request => request.SetResult([first]));
                Check(menu.Items.OfType<MenuItem>().Count() == 2 && windows.Activated.Count == 0);
                menu.Items.OfType<MenuItem>().First().RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                PumpUntil(() => windows.Activated.SequenceEqual([first]) && !menu.IsOpen);
                menu = OpenList(request => request.SetResult([first, second]));
                Check(menu.Items.OfType<MenuItem>().Select(i => i.Header is TextBlock title ? title.Text : i.Header)
                    .SequenceEqual(new[] { "Documents", "Téléchargements", "Nouvelle fenêtre" }));
                if (previews is not null)
                {
                    PumpUntil(() => PresentationSource.FromVisual(menu) is HwndSource);
                    SavePreview(menu, Path.Combine(previews, "fixed-explorer-windows.png"));
                    SavePreview((FrameworkElement)dock.Content, Path.Combine(previews, "fixed-explorer-dock.png"));
                }
                FindAction(menu, "Nouvelle fenêtre").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                PumpUntil(() => launches.Count == 2 && !menu.IsOpen);
                menu = OpenList(request => request.SetException(new IOException("Erreur simulée")));
                Check(!FindAction(menu, "Recherche des fenêtres indisponible").IsEnabled && FindAction(menu, "Nouvelle fenêtre").IsEnabled);
                menu.IsOpen = false;
                PumpUntil(() => activeMenu.GetValue(dock) is null);

                var context = button.ContextMenu;
                Check(MenuHeaders(context).SequenceEqual(new[] { "Redémarrer l’Explorateur Windows…", "Masquer du dock" }));
                if (previews is not null)
                {
                    context.PlacementTarget = button;
                    context.IsOpen = true;
                    PumpUntil(() => PresentationSource.FromVisual(context) is HwndSource);
                    SavePreview(context, Path.Combine(previews, "fixed-explorer-context.png"));
                    context.IsOpen = false;
                }
                var restart = FindAction(context, "Redémarrer l’Explorateur Windows…");
                restart.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                Check(confirmations == 1 && restarter.Calls == 0);
                accept = true;
                restart.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                PumpUntil(() => restarter.Calls == 1);
                Check(!restart.IsEnabled);
                restart.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                Check(confirmations == 2);
                restarter.Completion.SetResult();
                PumpUntil(() => restart.IsEnabled);

                FindAction(context, "Masquer du dock").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                Check(FindExplorer() is null && !store.Load(out _).ShowExplorer);
                dock.SettingsButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var dialog = Application.Current.Windows.OfType<Window>().Single(w => w.Content is DockSettingsView);
                var view = (DockSettingsView)dialog.Content;
                view.SelectPage("Apparence");
                var toggle = view.SettingsControls.OfType<CheckBox>().Single(c => Equals(c.Content, "Afficher l’Explorateur Windows"));
                Check(toggle.IsChecked == false);
                toggle.IsChecked = true;
                toggle.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Check(FindExplorer() is not null && store.Load(out _).ShowExplorer);
                if (previews is not null) SavePreview(dialog, Path.Combine(previews, "fixed-explorer-settings.png"));
                var recycle = view.SettingsControls.OfType<CheckBox>().Single(c => Equals(c.Content, "Afficher la corbeille"));
                recycle.IsChecked = true;
                recycle.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Check(panel.Children[0] == FindExplorer() && panel.Children[2] == dock.SettingsButton);
                view.SelectPage("Emplacement");
                view.UpdateLayout();
                var corner = VisualChildren(view).OfType<RadioButton>().Single(b => AutomationProperties.GetName(b) == "Coin");
                corner.IsChecked = true;
                var reverse = VisualChildren(view).OfType<CheckBox>()
                    .Single(c => AutomationProperties.GetName(c) == "Inverser l’ordre des icônes");
                reverse.IsChecked = true;
                Check(panel.Children[1] == FindExplorer() && panel.Children[2] == dock.SettingsButton);
                dialog.Close();
            }
            finally { restarter.Completion.TrySetResult(); dock.Close(); }
        });
    }
}
