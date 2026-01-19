using Dapper;
using OrcamentoApp.Models;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace OrcamentoApp.Data;

public class ProdutoVarianteRepository
{
    public IEnumerable<ProdutoVariante> ListarPorProdutoBase(int idProdutoBase)
    {
        using var conn = Db.GetConnection();
        
        
        return conn.Query<ProdutoVariante>(
            @"SELECT
                id_variante AS Id,
                id_prod_base AS IdProdutoBase,
                marca AS Marca,
                unidade AS Unidade,
                quantidade AS Quantidade,
                img AS Img
            FROM ProdutoVariante
            WHERE id_prod_base = @Id
            ORDER BY Marca, Quantidade",
            new { Id = idProdutoBase}
        );
    }

    public void Inserir(ProdutoVariante v)
    {
        using var conn = Db.GetConnection();
        

        conn.Execute(
            @"INSERT INTO ProdutoVariante (id_prod_base, marca, unidade, quantidade, img)
            VALUES (@IdProdutoBase, @Marca, @Unidade, @Quantidade, @Img)",
            v
        );
    }

    public void Atualizar(ProdutoVariante v)
    {
        using var conn = Db.GetConnection();
        

        conn.Execute(
            @"UPDATE ProdutoVariante
            SET marca=@Marca, unidade=@Unidade, quantidade=@Quantidade, img=@Img
            WHERE id_variante=@Id",
            v
        );
    }

    public void Remover(int idVariante)
    {
        using var conn = Db.GetConnection();
        

        conn.Execute(
            "DELETE FROM ProdutoVariante WHERE id_variante=@Id",
            new { Id = idVariante}
        );
    }

    // Versões transacionais (usam conn/tx externos)
    public IEnumerable<ProdutoVariante> ListarPorProdutoBase(SqliteConnection conn, SqliteTransaction? tx, int idProdutoBase)
    {
        Db.EnsureCreated(conn);

        return conn.Query<ProdutoVariante>(
            @"SELECT
                id_variante AS Id,
                id_prod_base AS IdProdutoBase,
                marca AS Marca,
                unidade AS Unidade,
                quantidade AS Quantidade,
                img AS Img
              FROM ProdutoVariante
              WHERE id_prod_base = @Id
              ORDER BY Marca, Quantidade",
            new { Id = idProdutoBase },
            transaction: tx
        );
    }

    public void Inserir(SqliteConnection conn, SqliteTransaction? tx, ProdutoVariante v)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            @"INSERT INTO ProdutoVariante (id_prod_base, marca, unidade, quantidade, img)
              VALUES (@IdProdutoBase, @Marca, @Unidade, @Quantidade, @Img)",
            v,
            transaction: tx
        );
    }

    public void Atualizar(SqliteConnection conn, SqliteTransaction? tx, ProdutoVariante v)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            @"UPDATE ProdutoVariante
              SET marca=@Marca, unidade=@Unidade, quantidade=@Quantidade, img=@Img
              WHERE id_variante=@Id",
            v,
            transaction: tx
        );
    }

    public void Remover(SqliteConnection conn, SqliteTransaction? tx, int idVariante)
    {
        Db.EnsureCreated(conn);

        conn.Execute(
            "DELETE FROM ProdutoVariante WHERE id_variante=@Id",
            new { Id = idVariante },
            transaction: tx
        );
    }
}