using VinylStore.Domain.Entities;
using VinylStore.Domain.Interfaces;

namespace VinylStore.Application.Services;

public class GeneroMusicalService(IGeneroMusicalRepository repository)
{
    public Task<List<GeneroMusical>> ListarAsync() => repository.GetAllAsync();
    public Task<GeneroMusical?> BuscarAsync(int id) => repository.GetByIdAsync(id);

    public async Task CriarAsync(GeneroMusical genero)
    {
        Validar(genero);
        genero.DataCadastro = DateTime.UtcNow;
        await repository.AddAsync(genero);
        await repository.SaveChangesAsync();
    }

    public async Task<bool> AtualizarAsync(GeneroMusical genero)
    {
        var existente = await repository.GetByIdAsync(genero.Id);
        if (existente is null) return false;
        Validar(genero);
        existente.Nome = genero.Nome.Trim();
        existente.Descricao = genero.Descricao.Trim();
        repository.Update(existente);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id)
    {
        var genero = await repository.GetByIdAsync(id);
        if (genero is null) return (false, "Gênero musical não encontrado.");
        if (await repository.HasDiscosAsync(id))
            return (false, "Não é possível excluir este gênero porque existem discos vinculados a ele.");
        repository.Remove(genero);
        await repository.SaveChangesAsync();
        return (true, null);
    }

    private static void Validar(GeneroMusical genero)
    {
        if (string.IsNullOrWhiteSpace(genero.Nome))
            throw new ArgumentException("Informe o nome do gênero musical.");
        if (genero.Nome.Trim().Length > 80)
            throw new ArgumentException("O nome deve ter no máximo 80 caracteres.");
        if (genero.Descricao?.Length > 250)
            throw new ArgumentException("A descrição deve ter no máximo 250 caracteres.");
        genero.Nome = genero.Nome.Trim();
        genero.Descricao = (genero.Descricao ?? "").Trim();
    }
}
