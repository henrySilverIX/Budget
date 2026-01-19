namespace OrcamentoApp.Models;

public class Tag
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    public int IdTipoTag { get; set; }
    public string TipoNome { get; set; } = string.Empty;
}

