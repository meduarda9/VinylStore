using VinylStore.Domain.Entities;

namespace VinylStore.Domain.Interfaces;

public interface IGeneroMusicalRepository : IRepository<GeneroMusical>
{
    Task<bool> HasDiscosAsync(int generoId, CancellationToken cancellationToken = default);
}
