using System.IO;
using System.Text.Json;
using Scarp.AutoFarm.Models;

namespace Scarp.AutoFarm.Services;

public sealed class InventoryStore
{
    private readonly string _filePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SCARP", "AutoFarm", "inventory.json");

    public async Task<List<InventoryItem>> LoadAsync()
    {
        if (!File.Exists(_filePath)) return [];
        try
        {
            await using var stream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<List<InventoryItem>>(stream) ?? [];
        }
        catch (JsonException) { return []; }
        catch (IOException) { return []; }
    }

    public async Task SaveAsync(IEnumerable<InventoryItem> items)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, items, new JsonSerializerOptions { WriteIndented = true });
    }
}
