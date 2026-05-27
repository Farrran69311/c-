using System.Text.Json;
using DesktopPet.Application.Contracts;
using DesktopPet.Core.Models;

namespace DesktopPet.Infrastructure.Persistence;

public sealed class JsonPetGameRepository : IPetGameRepository
{
    private readonly JsonSerializerOptions _serializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public JsonPetGameRepository(string? rootPath = null)
    {
        var storageRoot = rootPath ?? PetStoragePaths.GetDefaultRoot();
        _filePath = Path.Combine(storageRoot, "game-save.json");
    }

    public async Task<PetUniverseState> LoadUniverseAsync(CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_filePath)!;
        Directory.CreateDirectory(directory);

        if (!File.Exists(_filePath))
        {
            var universe = PetUniverseState.CreateDefault();
            await SaveUniverseAsync(universe, cancellationToken);
            return universe;
        }

        await using var stream = File.OpenRead(_filePath);
        var universeState = await JsonSerializer.DeserializeAsync<PetUniverseState>(stream, _serializerOptions, cancellationToken);
        return universeState ?? PetUniverseState.CreateDefault();
    }

    public async Task SaveUniverseAsync(PetUniverseState universe, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_filePath)!;
        Directory.CreateDirectory(directory);

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, universe, _serializerOptions, cancellationToken);
    }
}
