namespace OrcamentoApp.Models;

public class OrcamentoMensal
{
    public int Id { get; set; }
    public int Ano { get; set; }
    public int Mes { get; set; }
    public int IdCategoria { get; set; }
    public string CategoriaNome { get; set; } = string.Empty; // pra mostrar na tela
    public decimal Limite { get; set; }
}