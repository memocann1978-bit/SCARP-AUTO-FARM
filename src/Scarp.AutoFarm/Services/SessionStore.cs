using System.IO;
using System.Text.Json;
using Scarp.AutoFarm.Models;

namespace Scarp.AutoFarm.Services;

public sealed class SessionStore
{
    private readonly string _filePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SCARP", "AutoFarm", "sessions.json");

    public async Task<List<FarmSession>> LoadAsync()
    {
        if (!File.Exists(_filePath)) return [];
        try
        {
            await using var stream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<List<FarmSession>>(stream) ?? [];
        }
        catch (JsonException) { return []; }
        catch (IOException) { return []; }
    }

    public async Task SaveAsync(IEnumerable<FarmSession> sessions)
    {
        var directory = Path.GetDirectoryName(_filePath)!;
        Directory.CreateDirectory(directory);
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, sessions,
            new JsonSerializerOptions { WriteIndented = true });
    }
}
