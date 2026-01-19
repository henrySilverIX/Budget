using Dapper;
using Microsoft.Data.Sqlite;

namespace OrcamentoApp.Data;

public class CompraMercadoRepository
{
    public long Inserir(SqliteConnection conn, SqliteTransaction tx, long idLancamento, int idMercado)
    {
        var sql = @"
        INSERT INTO CompraMercado (id_lancamento, id_mercado)
        VALUES (@IdLancamento, @IdMercado);
        SELECT last_insert_rowid();
        ";

        return conn.ExecuteScalar<long>(sql, new
        {
            IdLancamento = idLancamento,
            IdMercado = idMercado
        }, tx);
    }
}