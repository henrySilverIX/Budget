using Dapper;
using Microsoft.Data.Sqlite;
using OrcamentoApp.Models;
using System.Collections.Generic;

namespace OrcamentoApp.Data;

/// <summary>
/// Repositório para manipulação de tags. Cada tag pertence a um TipoTag (id_tipo_tag).
/// Fornece operações de listar, inserir, atualizar, remover e obter por id.
/// </summary>
public class TagRepository
{
    public IEnumerable<Tag> ListarPorTipo(int idTipoTag)
    {
        using var conn = Db.GetConnection();
        return conn.Query<Tag>(
            @"SELECT t.id_tag AS Id,
                     t.nome AS Nome,
                     t.id_tipo_tag AS IdTipoTag,
                     tt.nome AS TipoNome
              FROM Tag t
              JOIN TipoTag tt ON tt.id_tipo_tag = t.id_tipo_tag
              WHERE t.id_tipo_tag = @IdTipoTag
              ORDER BY t.nome;",
            new { IdTipoTag = idTipoTag }
        );
    }

    public void Inserir(string nome, int idTipoTag)
    {
        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();
        Db.EnsureCreated(conn);
        conn.Execute(
            "INSERT INTO Tag (nome, id_tipo_tag) VALUES (@Nome, @IdTipoTag);",
            new { Nome = nome, IdTipoTag = idTipoTag },
            transaction: tx
        );
        tx.Commit();
    }

    public void Atualizar(int id, int idTipoTag, string nome)
    {
        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();
        Db.EnsureCreated(conn);
        conn.Execute(
            "UPDATE Tag SET nome = @Nome, id_tipo_tag = @IdTipoTag WHERE id_tag = @Id;",
            new { Id = id, Nome = nome, IdTipoTag = idTipoTag },
            transaction: tx
        );
        tx.Commit();
    }

    public void Remover(int id)
    {
        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();
        Db.EnsureCreated(conn);
        conn.Execute(
            "DELETE FROM Tag WHERE id_tag = @Id;",
            new { Id = id },
            transaction: tx
        );
        tx.Commit();
    }

    /// <summary>
    /// Obtém uma tag pelo ID. Retorna null se não existir.
    /// </summary>
    public Tag? ObterPorId(int id)
    {
        using var conn = Db.GetConnection();
        return conn.QueryFirstOrDefault<Tag>(
            @"SELECT t.id_tag AS Id,
                     t.nome AS Nome,
                     t.id_tipo_tag AS IdTipoTag,
                     tt.nome AS TipoNome
              FROM Tag t
              JOIN TipoTag tt ON tt.id_tipo_tag = t.id_tipo_tag
              WHERE t.id_tag = @Id;",
            new { Id = id }
        );
    }
}