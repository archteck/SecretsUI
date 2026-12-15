using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using SecretsUI.ViewModels;

namespace SecretsUI.Views;

public partial class MainWindow : Window
{
    private bool _initialized;
    private bool _closeConfirmed;

    public MainWindow()
    {
        InitializeComponent();
    }

    private MainWindowViewModel? ViewModel => DataContext as MainWindowViewModel;

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        if (_initialized || ViewModel is not { } vm)
        {
            return;
        }

        _initialized = true;
        vm.AskUnsaved = AskUnsavedAsync;
        vm.Confirm = ConfirmAsync;
        await vm.InitializeAsync();
    }

    protected override async void OnClosing(WindowClosingEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnClosing(e);
        if (_closeConfirmed || ViewModel is not { IsDirty: true } vm)
        {
            return;
        }

        e.Cancel = true;
        if (await vm.ConfirmLeaveAsync())
        {
            _closeConfirmed = true;
            Close();
        }
    }

    private async Task<UnsavedChoice> AskUnsavedAsync(string message)
    {
        var choice = await ChoiceDialog.AskAsync(this, "Unsaved changes", message, ["Save", "Don't save", "Cancel"]);
        return choice switch
        {
            0 => UnsavedChoice.Save,
            1 => UnsavedChoice.Discard,
            _ => UnsavedChoice.Cancel,
        };
    }

    private async Task<bool> ConfirmAsync(string title, string message, string confirm) =>
        await ChoiceDialog.AskAsync(this, title, message, [confirm, "Cancel"], defaultIndex: 1, accentIndex: 0) == 0;

    private async void BrowseRoot_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is not { } vm)
        {
            return;
        }

        var options = new FolderPickerOpenOptions { Title = "Pick the folder that holds your repositories", AllowMultiple = false };
        if (!string.IsNullOrWhiteSpace(vm.ProjectRoot) && Directory.Exists(vm.ProjectRoot))
        {
            options.SuggestedStartLocation = await StorageProvider.TryGetFolderFromPathAsync(vm.ProjectRoot);
        }

        var folders = await StorageProvider.OpenFolderPickerAsync(options);
        if (folders.Count > 0 && folders[0].TryGetLocalPath() is { } path)
        {
            vm.ProjectRoot = path;
            await vm.ScanCommand.ExecuteAsync(null);
        }
    }

    private async void OpenFolder_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is not { } vm)
        {
            return;
        }

        // The store's folder when it exists, else the folder that holds every store.
        var folder = vm.StorePath is { } path ? Path.GetDirectoryName(path) : null;
        if (folder is null || !Directory.Exists(folder))
        {
            folder = vm.SecretsRoot;
        }

        if (!Directory.Exists(folder))
        {
            vm.StatusMessage = $"{folder} doesn't exist yet: save a secret first.";
            return;
        }

        if (!await Launcher.LaunchDirectoryInfoAsync(new DirectoryInfo(folder)))
        {
            vm.StatusMessage = $"Couldn't open {folder}.";
        }
    }

    private async void CopyValue_OnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { DataContext: SecretEntryViewModel entry } && ViewModel is { } vm)
        {
            await CopyAsync(entry.Value);
            vm.StatusMessage = $"Copied the value of {entry.Key}.";
        }
    }

    private async void CopyJson_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { } vm)
        {
            await CopyAsync(vm.ExportJson());
            vm.StatusMessage = "Copied the secrets as JSON.";
        }
    }

    private async void CopyEnv_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { } vm)
        {
            await CopyAsync(vm.ExportEnvironment());
            vm.StatusMessage = "Copied the secrets as environment variables.";
        }
    }

    private async Task CopyAsync(string text)
    {
        if (Clipboard is { } clipboard)
        {
            await clipboard.SetTextAsync(text);
        }
    }

    private void Exit_OnClick(object? sender, RoutedEventArgs e) => Close();
}
