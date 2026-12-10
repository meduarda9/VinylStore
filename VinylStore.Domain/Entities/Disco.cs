namespace VinylStore.Domain.Entities;

public class Disco
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Artista { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
    public int GeneroMusicalId { get; set; }

    public GeneroMusical? GeneroMusical { get; set; }
}
