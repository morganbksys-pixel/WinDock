using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using WinDock.Core;

namespace WinDock;

public sealed partial class DockWindow
{
    private const string ExplorerLabel = "Explorateur Windows";
    private static readonly DockEntry FixedExplorer = new(Guid.NewGuid(), ApplicationIdentityResolver.ExplorerExecutable);
    private Button? explorerButton;
    private CheckBox? settingsExplorerToggle;
    private ImageSource? explorerIcon;
    private bool requestedExplorerIcon;
    private bool restartingExplorer;

    private Button CreateExplorerButton()
    {
        var menu = NewMenu(DockMenuPreferences.Explorer);
        menu.Placement = InwardMenuPlacement;
        var restart = AddConfigured(menu, DockMenuPreferences.Restart, async () => await RestartExplorerAsync());
        restart.IsEnabled = !restartingExplorer;
        AddConfigured(menu, DockMenuPreferences.Hide, () => SetExplorerVisible(false));
        RefreshMenuChoices(menu);
        var button = new Button { Width = 60, Height = 60, ContextMenu = menu };
        UpdateExplorerIcon(button);
        AutomationProperties.SetName(button, ExplorerLabel);
        AttachMenu(button);
        AttachLabel(button, ExplorerLabel);
        button.Click += async (_, _) => await OpenEntryAsync(FixedExplorer, button);
        if (!requestedExplorerIcon)
        {
            requestedExplorerIcon = true;
            _ = LoadExplorerIconAsync();
        }
        return button;
    }

    private async Task LoadExplorerIconAsync()
    {
        try
        {
            explorerIcon = await StaWorker.RunAsync(_ => Native.Icon(FixedExplorer.Path), lifetime.Token);
            if (!closed && explorerButton is not null) UpdateExplorerIcon(explorerButton);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) when (ex is COMException or Win32Exception or IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            // The folder glyph remains available if Windows cannot load the executable's icon.
        }
    }

    private void UpdateExplorerIcon(Button button)
    {
        button.Content = explorerIcon is { } icon
            ? new Image { Source = icon, Width = 48, Height = 48, Stretch = Stretch.Uniform }
            : new TextBlock { Text = "\uE8B7", FontFamily = new FontFamily("Segoe MDL2 Assets"), FontSize = 32 };
    }

    private void SetExplorerVisible(bool visible)
    {
        settings.ShowExplorer = visible;
        if (settingsExplorerToggle is not null) settingsExplorerToggle.IsChecked = visible;
        PersistAndRender();
    }

    private void LaunchExplorer()
    {
        try
        {
            startTarget(new ProcessStartInfo(FixedExplorer.Path, "/n") { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is Win32Exception or IOException or UnauthorizedAccessException or InvalidOperationException)
        { ShowNotice("Impossible d’ouvrir l’Explorateur Windows.\n\n" + ex.Message); }
    }

    private bool ConfirmExplorerRestart() => MessageBox.Show(settingsWindow ?? this,
        "Le bureau et la barre des tâches vont disparaître brièvement. Des fenêtres de dossiers peuvent se fermer et des copies en cours peuvent être interrompues.\n\nRedémarrer l’Explorateur Windows ?",
        "Redémarrer l’Explorateur Windows", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;

    private void UpdateExplorerRestartItems()
    {
        var buttons = items.Children.OfType<Button>().Concat(groupPanel?.Items.Children.OfType<Button>() ?? []);
        foreach (var item in buttons.SelectMany(button => button.ContextMenu?.Items.OfType<MenuItem>() ?? [])
            .Where(item => Equals(item.Tag, DockMenuPreferences.Restart)))
            item.IsEnabled = !restartingExplorer;
    }

    private async Task RestartExplorerAsync()
    {
        if (restartingExplorer || closed) return;
        restartingExplorer = true;
        UpdateExplorerRestartItems();
        interactionLocks++;
        try
        {
            if (!confirmExplorerRestart()) return;
            await Task.Run(() => explorerRestarter.RestartAsync(lifetime.Token));
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or IOException or UnauthorizedAccessException or TimeoutException or ArgumentException)
        { if (!closed) ShowNotice("Impossible de redémarrer l’Explorateur Windows.\n\n" + ex.Message); }
        finally
        {
            restartingExplorer = false;
            UpdateExplorerRestartItems();
            interactionLocks--; lastRunningCheck = lastDisplayCheck = 0;
        }
    }
}
