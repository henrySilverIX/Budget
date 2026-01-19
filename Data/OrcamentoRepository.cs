using Dapper;
using Microsoft.Data.Sqlite;
using OrcamentoApp.Models;
using System.Collections.Generic;

namespace OrcamentoApp.Data;

public class OrcamentoRepository
{
    public IEnumerable<OrcamentoMensal> ListarPorMes(SqliteConnection conn, SqliteTransaction? tx, int ano, int mes)
    {
        Db.EnsureCreated(conn);

        return conn.Query<OrcamentoMensal>(
            @"SELECT
                o.id_orcamento AS Id,
                o.ano AS Ano,
                o.mes AS Mes,
                o.id_categoria AS IdCategoria,
                c.nome AS CategoriaNome,
                o.limite AS Limite
            FROM Orcamento o
            JOIN CategoriaGasto c ON c.id_categoria = o.id_categoria
            WHERE o.ano = @Ano AND o.mes = @Mes
            ORDER BY c.nome;",
        new { Ano = ano, Mes = mes},
        transaction: tx
        );
    }

    public IEnumerable<OrcamentoMensal> ListarPorMes(int ano, int mes)
    {
        using var conn = Db.GetConnection();
        Db.EnsureCreated(conn);
        return ListarPorMes(conn, null, ano, mes);
    }

    public void SalvarOuAtualizar(SqliteConnection conn, SqliteTransaction? tx, int ano, int mes, int idCategoria, decimal limite)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            @"INSERT INTO Orcamento (ano, mes, id_categoria, limite)
            VALUES (@Ano, @Mes, @IdCategoria, @Limite)
            ON CONFLICT (ano, mes, id_categoria)
            DO UPDATE SET limite = excluded.limite;",
            new { Ano = ano, Mes = mes, IdCategoria = idCategoria, Limite = limite},
            transaction: tx
        );
    }

    public void Remover(SqliteConnection conn, SqliteTransaction? tx, int idOrcamento)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            "DELETE FROM Orcamento WHERE id_orcamento = @Id",
            new { Id = idOrcamento },
            transaction: tx
        );
    }
}