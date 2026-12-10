using VinylStore.Domain.Entities;

namespace VinylStore.Domain.Interfaces;

public interface IDiscoRepository : IRepository<Disco>
{
    Task<List<Disco>> GetAllWithGeneroAsync(CancellationToken cancellationToken = default);
    Task<bool> GeneroExistsAsync(int generoId, CancellationToken cancellationToken = default);
}
