namespace VinylStore.Domain.Entities;

public class GeneroMusical
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public ICollection<Disco> Discos { get; set; } = new List<Disco>();
}
