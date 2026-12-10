using VinylStore.Domain.Entities;
using VinylStore.Domain.Interfaces;

namespace VinylStore.Application.Services;

public class DiscoService(IDiscoRepository repository)
{
    public Task<List<Disco>> ListarAsync() => repository.GetAllWithGeneroAsync();
    public Task<Disco?> BuscarAsync(int id) => repository.GetByIdAsync(id);

    public async Task CriarAsync(Disco disco)
    {
        await ValidarAsync(disco);
        await repository.AddAsync(disco);
        await repository.SaveChangesAsync();
    }

    public async Task<bool> AtualizarAsync(Disco disco)
    {
        var existente = await repository.GetByIdAsync(disco.Id);
        if (existente is null) return false;
        await ValidarAsync(disco);
        existente.Titulo = disco.Titulo.Trim();
        existente.Artista = disco.Artista.Trim();
        existente.Preco = disco.Preco;
        existente.QuantidadeEstoque = disco.QuantidadeEstoque;
        existente.GeneroMusicalId = disco.GeneroMusicalId;
        repository.Update(existente);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var disco = await repository.GetByIdAsync(id);
        if (disco is null) return false;
        repository.Remove(disco);
        await repository.SaveChangesAsync();
        return true;
    }

    private async Task ValidarAsync(Disco disco)
    {
        if (string.IsNullOrWhiteSpace(disco.Titulo))
            throw new ArgumentException("Informe o título do disco.");
        if (string.IsNullOrWhiteSpace(disco.Artista))
            throw new ArgumentException("Informe o nome do artista.");
        if (disco.Preco < 0)
            throw new ArgumentException("O preço não pode ser negativo.");
        if (disco.QuantidadeEstoque < 0)
            throw new ArgumentException("A quantidade em estoque não pode ser negativa.");
        if (disco.GeneroMusicalId <= 0 || !await repository.GeneroExistsAsync(disco.GeneroMusicalId))
            throw new ArgumentException("Selecione um gênero musical válido.");
    }
}
