using Dapper;
using Microsoft.Data.Sqlite;
using OrcamentoApp.Models;
using System.Collections.Generic;

namespace OrcamentoApp.Data;

public class TipoTagRepository
{
    public IEnumerable<TipoTag> Listar()
    {
        using var conn = Db.GetConnection();
        Db.EnsureCreated(conn);

        return conn.Query<TipoTag>(
            "SELECT id_tipo_tag AS Id, nome AS Nome FROM TipoTag ORDER BY nome;");
    }

    public void Inserir(string nome)
    {
        using var conn = Db.GetConnection();
        Db.EnsureCreated(conn);

        conn.Execute(
            "INSERT INTO TipoTag (nome) VALUES (@Nome);",
            new { Nome = nome });
    }

    // NOVO: Atualizar nome do tipo de tag
    public void Atualizar(SqliteConnection conn, SqliteTransaction? tx, int id, string nome)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            "UPDATE TipoTag SET nome = @Nome WHERE id_tipo_tag = @Id;",
            new { Id = id, Nome = nome },
            transaction: tx);
    }

    // NOVO: Versão de Atualizar sem transação explícita
    public void Atualizar(int id, string nome)
    {
        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();
        Atualizar(conn, tx, id, nome);
        tx.Commit();
    }

    public void Remover(int id)
    {
        using var conn = Db.GetConnection();
        Db.EnsureCreated(conn);

        conn.Execute(
            "DELETE FROM TipoTag WHERE id_tipo_tag = @Id;",
            new { Id = id });
    }
}
