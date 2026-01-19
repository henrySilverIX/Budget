using Dapper;
using OrcamentoApp.Models;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace OrcamentoApp.Data;

public class ProdutoBaseRepository
{
    public IEnumerable<ProdutoBase> Listar()
    {
        using var conn = Db.GetConnection();
        

        return conn.Query<ProdutoBase>(
            "SELECT id_prod_base AS Id, nome AS Nome FROM ProdutoBase ORDER BY Nome"
        );
    }

    public void Inserir(string nome)
    {
        using var conn = Db.GetConnection();
        

        conn.Execute(
            "INSERT INTO ProdutoBase (nome) VALUES (@Nome)",
            new { Nome = nome}    
        );
    }

    public void Atualizar(int id, string nome)
    {
        using var conn = Db.GetConnection();
        

        conn.Execute(
            "UPDATE ProdutoBase SET nome=@Nome WHERE id_prod_base=@Id",
            new { Id = id, Nome = nome}
        );
    }

    public void Remover(int id)
    {
        using var conn = Db.GetConnection();
        

        conn.Execute(
            "DELETE FROM ProdutoBase WHERE id_prod_base=@Id",
            new { Id = id}
        );
    }

    // Versões transacionais (usam conn/tx externos)
    public IEnumerable<ProdutoBase> Listar(SqliteConnection conn, SqliteTransaction? tx)
    {
        Db.EnsureCreated(conn);

        return conn.Query<ProdutoBase>(
            "SELECT id_prod_base AS Id, nome AS Nome FROM ProdutoBase ORDER BY Nome",
            transaction: tx
        );
    }

    public void Inserir(SqliteConnection conn, SqliteTransaction? tx, string nome)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            "INSERT INTO ProdutoBase (nome) VALUES (@Nome)",
            new { Nome = nome },
            transaction: tx
        );
    }

    public void Atualizar(SqliteConnection conn, SqliteTransaction? tx, int id, string nome)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            "UPDATE ProdutoBase SET nome=@Nome WHERE id_prod_base=@Id",
            new { Id = id, Nome = nome },
            transaction: tx
        );
    }

    public void Remover(SqliteConnection conn, SqliteTransaction? tx, int id)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            "DELETE FROM ProdutoBase WHERE id_prod_base=@Id",
            new { Id = id },
            transaction: tx
        );
    }
}