using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Scarp.AutoFarm.Services;

public sealed class UpdateService
{
    private const string LatestReleaseUrl = "https://api.github.com/repos/memocann1978-bit/SCARP-AUTO-FARM/releases/latest";
    private const string PackageName = "SCARP-AutoFarm-win-x64.zip";
    private static readonly HttpClient Client = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("SCARP-AUTO-FARM-Updater/1.0");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    public async Task<ReleaseInfo?> CheckAsync(CancellationToken cancellationToken = default)
    {
        using var response = await Client.GetAsync(LatestReleaseUrl, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonSerializer.DeserializeAsync<ReleaseInfo>(stream, cancellationToken: cancellationToken);
    }

    public async Task InstallAsync(ReleaseInfo release, string currentVersion, int processId, CancellationToken cancellationToken = default)
    {
        var asset = release.Assets.FirstOrDefault(x => string.Equals(x.Name, PackageName, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("Sürüm paketinde Windows x64 kurulum dosyası bulunamadı.");

        var root = Path.Combine(Path.GetTempPath(), "SCARP-AutoFarm-Update");
        Directory.CreateDirectory(root);
        var zipPath = Path.Combine(root, PackageName);
        using (var response = await Client.GetAsync(asset.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken))
        {
            response.EnsureSuccessStatusCode();
            await using var source = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var target = File.Create(zipPath);
            await source.CopyToAsync(target, cancellationToken);
        }

        if (!string.IsNullOrWhiteSpace(asset.Digest) && asset.Digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
        {
            var expected = asset.Digest["sha256:".Length..];
            await using var file = File.OpenRead(zipPath);
            var actual = Convert.ToHexString(await SHA256.HashDataAsync(file, cancellationToken)).ToLowerInvariant();
            if (!CryptographicOperations.FixedTimeEquals(
                System.Text.Encoding.ASCII.GetBytes(actual),
                System.Text.Encoding.ASCII.GetBytes(expected.ToLowerInvariant())))
                throw new InvalidDataException("İndirilen güncellemenin SHA-256 doğrulaması başarısız.");
        }

        var installDirectory = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
        var executable = Environment.ProcessPath ?? Path.Combine(installDirectory, "SCARP.AutoFarm.exe");
        var scriptPath = Path.Combine(root, "apply-update.ps1");
        var script = """
param([int]$ProcessId, [string]$ZipPath, [string]$InstallDirectory, [string]$Executable, [string]$WorkDirectory)
$ErrorActionPreference = 'Stop'
try {
    while (Get-Process -Id $ProcessId -ErrorAction SilentlyContinue) { Start-Sleep -Milliseconds 500 }
    $stage = Join-Path $WorkDirectory 'staged'
    if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
    New-Item -ItemType Directory -Path $stage | Out-Null
    Expand-Archive -LiteralPath $ZipPath -DestinationPath $stage -Force
    $files = Get-ChildItem -LiteralPath $stage -Force
    if (-not ($files | Where-Object { $_.Name -eq 'SCARP.AutoFarm.exe' })) {
        $nested = Get-ChildItem -LiteralPath $stage -Filter 'SCARP.AutoFarm.exe' -Recurse | Select-Object -First 1
        if (-not $nested) { throw 'Güncelleme paketinde uygulama bulunamadı.' }
        $stage = $nested.Directory.FullName
    }
    New-Item -ItemType Directory -Path $InstallDirectory -Force | Out-Null
    & robocopy $stage $InstallDirectory /E /R:3 /W:1 /NFL /NDL /NJH /NJS | Out-Null
    if ($LASTEXITCODE -ge 8) { throw 'Uygulama dosyaları kopyalanamadı.' }
    Start-Process -FilePath $Executable
    Remove-Item $WorkDirectory -Recurse -Force -ErrorAction SilentlyContinue
} catch {
    Add-Content -Path (Join-Path $WorkDirectory 'update-error.log') -Value $_.ToString()
}
""";
        await File.WriteAllTextAsync(scriptPath, script, cancellationToken);
        var start = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"{scriptPath}\" {processId} \"{zipPath}\" \"{installDirectory}\" \"{executable}\" \"{root}\"",
            UseShellExecute = false,
            CreateNoWindow = true
        };
        var updaterProcess = Process.Start(start);
        if (updaterProcess is null)
            throw new InvalidOperationException("Güncelleme işlemi başlatılamadı.");
    }

    public sealed class ReleaseInfo
    {
        [JsonPropertyName("tag_name")] public string TagName { get; set; } = "";
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("body")] public string Body { get; set; } = "";
        [JsonPropertyName("html_url")] public string HtmlUrl { get; set; } = "";
        [JsonPropertyName("assets")] public List<ReleaseAsset> Assets { get; set; } = [];
    }

    public sealed class ReleaseAsset
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("browser_download_url")] public string DownloadUrl { get; set; } = "";
        [JsonPropertyName("digest")] public string? Digest { get; set; }
    }
}
