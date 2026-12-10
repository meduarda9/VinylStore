using Microsoft.EntityFrameworkCore;
using VinylStore.Domain.Entities;
using VinylStore.Domain.Interfaces;
using VinylStore.Infrastructure.Data;

namespace VinylStore.Infrastructure.Repositories;

public class GeneroMusicalRepository(VinylStoreDbContext context)
    : Repository<GeneroMusical>(context), IGeneroMusicalRepository
{
    public Task<bool> HasDiscosAsync(int generoId, CancellationToken cancellationToken = default) =>
        Context.Discos.AnyAsync(d => d.GeneroMusicalId == generoId, cancellationToken);
}
