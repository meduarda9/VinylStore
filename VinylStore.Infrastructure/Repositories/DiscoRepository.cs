using Microsoft.EntityFrameworkCore;
using VinylStore.Domain.Entities;
using VinylStore.Domain.Interfaces;
using VinylStore.Infrastructure.Data;

namespace VinylStore.Infrastructure.Repositories;

public class DiscoRepository(VinylStoreDbContext context)
    : Repository<Disco>(context), IDiscoRepository
{
    public Task<List<Disco>> GetAllWithGeneroAsync(CancellationToken cancellationToken = default) =>
        Context.Discos.AsNoTracking().Include(d => d.GeneroMusical)
            .OrderBy(d => d.Titulo).ToListAsync(cancellationToken);

    public Task<bool> GeneroExistsAsync(int generoId, CancellationToken cancellationToken = default) =>
        Context.GenerosMusicais.AnyAsync(g => g.Id == generoId, cancellationToken);
}
