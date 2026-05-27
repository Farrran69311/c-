using DesktopPet.Core.Models;

namespace DesktopPet.Application.Contracts;

public interface IPetGameRepository
{
    Task<PetUniverseState> LoadUniverseAsync(CancellationToken cancellationToken = default);

    Task SaveUniverseAsync(PetUniverseState universe, CancellationToken cancellationToken = default);
}
