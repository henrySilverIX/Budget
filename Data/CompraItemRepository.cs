using Dapper;
using Microsoft.Data.Sqlite;

namespace OrcamentoApp.Data;

public class CompraItemRepository
{
    public void Inserir(SqliteConnection conn, SqliteTransaction tx, long idCompra, int idVariante, decimal precoUnit, int quantidade, decimal total)
    {
        var sql = @"INSERT INTO CompraItem (id_compra, id_variante, preco_unit,quantidade, total) VALUES (@IdCompra, @IdVariante, @PrecoUnit, @Quantidade, @Total);";

        conn.Execute(sql, new
        {
            IdCompra = idCompra,
            IdVariante = idVariante,
            PrecoUnit = precoUnit,
            Quantidade = quantidade,
            Total = total
        }, tx);
    }
}