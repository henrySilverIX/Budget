using Dapper;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace OrcamentoApp.Data;

public class LancamentoRepository
{
    /// <summary>
    /// Lista todos os lançamentos de um mês/ano específico. Apenas despesas (tipo=0) ou receitas (tipo=1) conforme gravado.
    /// </summary>
    /// <param name="conn">Conexão SQLite existente</param>
    /// <param name="tx">Transação atual (opcional)</param>
    /// <param name="ano">Ano desejado</param>
    /// <param name="mes">Mês desejado</param>
    /// <returns>Enumerable de lançamentos</returns>
    public IEnumerable<Lancamento> ListarPorMes(SqliteConnection conn, SqliteTransaction? tx, int ano, int mes)
    {
        // Garante que o schema existe
        Db.EnsureCreated(conn);

        return conn.Query<Lancamento>(
            @"SELECT id_lancamento AS Id,
                     data AS Data,
                     tipo AS Tipo,
                     valor_total AS ValorTotal,
                     descricao AS Descricao,
                     id_categoria AS IdCategoria,
                     id_conta AS IdConta,
                     id_tag AS IdTag
              FROM Lancamento
              WHERE strftime('%Y', data) = @Ano
                AND strftime('%m', data) = printf('%02d', @Mes)
              ORDER BY data ASC;",
            new { Ano = ano.ToString(), Mes = mes },
            transaction: tx);
    }

    /// <summary>
    /// Lista lançamentos para um mês/ano usando uma nova conexão (sem transação).
    /// </summary>
    public IEnumerable<Lancamento> ListarPorMes(int ano, int mes)
    {
        using var conn = Db.GetConnection();
        return ListarPorMes(conn, null, ano, mes);
    }

    /// <summary>
    /// Remove um lançamento pelo id. Se houver dependências em outras tabelas (como CompraMercado),
    /// elas devem ser configuradas com ON DELETE CASCADE para que sejam removidas automaticamente.
    /// </summary>
    public void Remover(SqliteConnection conn, SqliteTransaction? tx, int id)
    {
        Db.EnsureCreated(conn);
        conn.Execute(
            "DELETE FROM Lancamento WHERE id_lancamento = @Id;",
            new { Id = id },
            transaction: tx);
    }

    /// <summary>
    /// Remove um lançamento utilizando uma nova conexão.
    /// </summary>
    public void Remover(int id)
    {
        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();
        Remover(conn, tx, id);
        tx.Commit();
    }

    // Classe de modelo para mapear os retornos de ListarPorMes
    public class Lancamento
    {
        public int Id { get; set; }
        public string Data { get; set; } = string.Empty;
        public int Tipo { get; set; }
        public decimal ValorTotal { get; set; }
        public string? Descricao { get; set; }
        public int IdCategoria { get; set; }
        public int? IdConta { get; set; }
        public int? IdTag { get; set; }
    }
    public long Inserir(
        SqliteConnection conn,
        SqliteTransaction tx,
        string data,
        int tipo,
        decimal valorTotal,
        string? descricao,
        int idCategoria,
        int? idConta = null,
        int? idTag = null)
    {
        var sql = @"INSERT INTO Lancamento(data, tipo, valor_total, descricao, id_categoria, id_conta, id_tag)
        VALUES (@Data, @Tipo, @ValorTotal, @Descricao, @IdCategoria, @IdConta, @IdTag);
        SELECT last_insert_rowid();
        ";

        return conn.ExecuteScalar<long>(sql, new
        {
            Data = data,
            Tipo = tipo,
            ValorTotal = valorTotal,
            Descricao = descricao,
            IdCategoria = idCategoria,
            IdConta = idConta,
            IdTag = idTag
        }, tx);
    }
}