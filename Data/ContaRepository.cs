using Dapper;
using OrcamentoApp.Models;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace OrcamentoApp.Data;

public class ContaRepository
{
    public IEnumerable<Conta> Listar(SqliteConnection conn, SqliteTransaction? tx)
    {
        Db.EnsureCreated(conn);

        return conn.Query<Conta>(
            "SELECT id_conta AS Id, nome AS Nome FROM Conta ORDER BY Nome;",
            transaction: tx
        );
    }

    public IEnumerable<Conta> Listar()
    {
        using var conn = Db.GetConnection();
        return Listar(conn, null);
    }

    public void Inserir(SqliteConnection conn, SqliteTransaction? tx, string nome)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            "INSERT INTO Conta (nome) VALUES (@Nome);",
            new { Nome = nome },
            transaction: tx
        );
    }

    public void Inserir(string nome)
    {
        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();
        Inserir(conn, tx, nome);
        tx.Commit();
    }

    public void Remover(SqliteConnection conn, SqliteTransaction? tx, int id)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            "DELETE FROM Conta WHERE id_conta = @Id;",
            new { Id = id },
            transaction: tx
        );
    }

    public void Remover(int id)
    {
        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();
        Remover(conn, tx, id);
        tx.Commit();
    }

    public void Atualizar(SqliteConnection conn, SqliteTransaction? tx, int id, string nome)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            "UPDATE Conta SET nome = @Nome WHERE id_conta = @Id;",
            new { Id = id, Nome = nome },
            transaction: tx
        );
    }

    public void Atualizar(int id, string nome)
    {
        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();
        Atualizar(conn, tx, id, nome);
        tx.Commit();
    }

    /// <summary>
    /// Recupera uma conta pelo seu ID. Retorna null se não existir.
    /// </summary>
    public Conta? ObterPorId(int id)
    {
        using var conn = Db.GetConnection();
        return conn.QueryFirstOrDefault<Conta>(
            "SELECT id_conta AS Id, nome AS Nome FROM Conta WHERE id_conta = @Id;",
            new { Id = id }
        );
    }

}