using Dapper;
using OrcamentoApp.Models;
using System.Collections.Generic;

namespace OrcamentoApp.Data;

public class MercadoRepository
{
    public IEnumerable<Mercado> Listar()
    {
        using var conn = Db.GetConnection();
        return conn.Query<Mercado>(
            "SELECT id_mercado AS Id, nome AS Nome, endereco AS Endereco FROM Mercado ORDER BY Nome"
        );
    }

    public void Inserir(string nome, string? endereco)
    {
        using var conn = Db.GetConnection();
        conn.Execute(
            "INSERT INTO Mercado (nome, endereco) VALUES (@Nome, @Endereco)", new { Nome = nome, Endereco = endereco}
        );
    }

    public void Remover(int id)
    {
        using var conn = Db.GetConnection();
        conn.Execute("DELETE FROM Mercado WHERE id_mercado = @Id", new { Id = id});
    }

    public void Atualizar(int id, string nome, string? endereco)
    {
        using var conn = Db.GetConnection();
        conn.Execute(
            "UPDATE Mercado SET nome = @Nome, endereco = @Endereco WHERE id_mercado = @Id",
            new { Id = id, Nome = nome, Endereco = endereco}
        );
    }
}