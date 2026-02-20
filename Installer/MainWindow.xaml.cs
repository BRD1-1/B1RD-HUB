using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace BakkesModInstaller;

public partial class MainWindow : Window
{
    private static readonly HttpClient HttpClient = new();
    private static readonly string FixedDownloadUrl = "https://github.com/BRD1-1/Bakkes-Mod/archive/refs/tags/isanefsea0321n.zip";
    private static readonly string AppDataInstallPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "BakkesMod");

    public MainWindow()
    {
        InitializeComponent();

        DownloadUrlTextBox.Text = FixedDownloadUrl;
        InstallPathTextBox.Text = AppDataInstallPath;
        RunAfterInstallCheckBox.IsChecked = true;
        ExecutableToRunTextBox.Text = "Bakkesmod.exe";
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Install path is fixed to %AppData%\\BakkesMod for this build."
        };

        dialog.ShowDialog();
    }

    private async void InstallButton_Click(object sender, RoutedEventArgs e)
    {
        var installPath = AppDataInstallPath;
        var downloadUrl = FixedDownloadUrl;

        if (!Uri.TryCreate(downloadUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            System.Windows.MessageBox.Show("Configured download URL is invalid.", "Invalid URL", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        InstallButton.IsEnabled = false;
        InstallProgressBar.Value = 0;

        var tempZipPath = Path.Combine(Path.GetTempPath(), $"bakkesmod_{Guid.NewGuid():N}.zip");
        var tempExtractPath = Path.Combine(Path.GetTempPath(), $"bakkesmod_extract_{Guid.NewGuid():N}");

        try
        {
            Directory.CreateDirectory(installPath);

            StatusTextBlock.Text = "Downloading package...";
            await DownloadFileAsync(uri, tempZipPath);

            InstallProgressBar.Value = 45;
            StatusTextBlock.Text = "Extracting package...";
            Directory.CreateDirectory(tempExtractPath);
            ZipFile.ExtractToDirectory(tempZipPath, tempExtractPath, true);

            InstallProgressBar.Value = 65;
            StatusTextBlock.Text = "Copying files to AppData...";

            var allFiles = Directory.GetFiles(tempExtractPath, "*", SearchOption.AllDirectories);
            if (allFiles.Length == 0)
            {
                throw new InvalidOperationException("Downloaded ZIP is empty.");
            }

            for (var i = 0; i < allFiles.Length; i++)
            {
                var sourceFile = allFiles[i];
                var relative = Path.GetRelativePath(tempExtractPath, sourceFile);
                var destinationFile = Path.Combine(installPath, relative);

                var destinationDir = Path.GetDirectoryName(destinationFile);
                if (!string.IsNullOrWhiteSpace(destinationDir))
                {
                    Directory.CreateDirectory(destinationDir);
                }

                File.Copy(sourceFile, destinationFile, true);

                InstallProgressBar.Value = 65 + (((i + 1) / (double)allFiles.Length) * 35);
                StatusTextBlock.Text = $"Installing {relative}...";
                await Task.Delay(25);
            }

            StatusTextBlock.Text = "Installation complete.";

            var executablePath = Path.Combine(installPath, "Bakkesmod.exe");
            if (!File.Exists(executablePath))
            {
                var matches = Directory.GetFiles(installPath, "Bakkesmod.exe", SearchOption.AllDirectories);
                if (matches.Length > 0)
                {
                    executablePath = matches[0];
                }
            }

            if (File.Exists(executablePath))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = executablePath,
                    WorkingDirectory = Path.GetDirectoryName(executablePath) ?? installPath,
                    UseShellExecute = true
                });
            }
            else
            {
                System.Windows.MessageBox.Show(
                    $"Installed, but executable was not found:\n{executablePath}",
                    "Install Complete",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }

            System.Windows.MessageBox.Show("BakkesMod installed successfully.", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            StatusTextBlock.Text = "Installation failed.";
            System.Windows.MessageBox.Show($"An error occurred while installing:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            try
            {
                if (File.Exists(tempZipPath))
                {
                    File.Delete(tempZipPath);
                }

                if (Directory.Exists(tempExtractPath))
                {
                    Directory.Delete(tempExtractPath, true);
                }
            }
            catch
            {
                // best-effort cleanup
            }

            InstallButton.IsEnabled = true;
        }
    }

    private static async Task DownloadFileAsync(Uri uri, string destinationPath)
    {
        using var response = await HttpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();

        await using var sourceStream = await response.Content.ReadAsStreamAsync();
        await using var destinationStream = File.Create(destinationPath);
        await sourceStream.CopyToAsync(destinationStream);
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
