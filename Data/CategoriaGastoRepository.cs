using Dapper;
using OrcamentoApp.Models;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace OrcamentoApp.Data;

public class CategoriaGastoRepository
{
    public IEnumerable<CategoriaGasto> Listar()
    {
        using var conn = Db.GetConnection();
        return conn.Query<CategoriaGasto>(
            "SELECT id_categoria AS Id, nome AS Nome FROM CategoriaGasto ORDER BY Nome"
        );
    }
    public void Inserir(string nome)
    {
        using var conn = Db.GetConnection();
        conn.Execute(
            "INSERT INTO CategoriaGasto (nome) VALUES (@Nome)",
            new { Nome = nome}
        );
    }

    public void Remover(int id)
    {
        using var conn = Db.GetConnection();
        conn.Execute(
            "DELETE FROM CategoriaGasto WHERE id_categoria = @Id", 
            new {Id = id}
        );
    }

    /// <summary>
    /// Obtém uma categoria de gasto pelo identificador. Retorna null se não existir.
    /// </summary>
    public CategoriaGasto? ObterPorId(int id)
    {
        using var conn = Db.GetConnection();
        return conn.QueryFirstOrDefault<CategoriaGasto>(
            "SELECT id_categoria AS Id, nome AS Nome FROM CategoriaGasto WHERE id_categoria = @Id;",
            new { Id = id }
        );
    }

    public int GetOrCreateId(SqliteConnection conn, SqliteTransaction tx, string nome)
    {
        var id = conn.ExecuteScalar<int?>(
            "SELECT id_categoria FROM CategoriaGasto WHERE nome = @Nome", new { Nome = nome}, tx
        );

        if (id != null) return id.Value;
        
        conn.Execute(
            "INSERT INTO CategoriaGasto (nome) VALUES (@Nome)", new { Nome = nome}
        );

        return conn.ExecuteScalar<int>(
            "SELECT id_categoria FROM CategoriaGasto WHERE nome = @Nome", new { Nome = nome}, tx
        );
    }
}