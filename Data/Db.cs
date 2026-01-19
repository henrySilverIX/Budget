using System;
using Microsoft.Data.Sqlite;
using System.IO;

namespace OrcamentoApp.Data;

public static class Db
{
    private static readonly string DbPath =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "OrcamentoApp",
            "orcamento.db"
        );



    private static readonly string ConnectionString = $"Data Source={DbPath}";

    public static SqliteConnection GetConnection()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);

        var conn = new SqliteConnection(ConnectionString);
        conn.Open();

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
        }

        EnsureCreated(conn);
        return conn;
    }
    

    public static void EnsureCreated(SqliteConnection conn)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            PRAGMA foreign_keys = ON;

            -- 1) Categoria para orçamento
            CREATE TABLE IF NOT EXISTS CategoriaGasto (
            id_categoria INTEGER PRIMARY KEY AUTOINCREMENT,
            nome TEXT NOT NULL UNIQUE
            );

            -- 2) Tipos de tag e tags
            CREATE TABLE IF NOT EXISTS TipoTag (
            id_tipo_tag INTEGER PRIMARY KEY AUTOINCREMENT,
            nome TEXT NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS Tag (
            id_tag INTEGER PRIMARY KEY AUTOINCREMENT,
            nome TEXT NOT NULL,
            id_tipo_tag INTEGER NOT NULL,
            UNIQUE(nome, id_tipo_tag),
            FOREIGN KEY (id_tipo_tag) REFERENCES TipoTag(id_tipo_tag)
            );

            -- 3) Conta
            CREATE TABLE IF NOT EXISTS Conta (
            id_conta INTEGER PRIMARY KEY AUTOINCREMENT,
            nome TEXT NOT NULL UNIQUE
            );

            -- 4) Lançamento
            CREATE TABLE IF NOT EXISTS Lancamento (
            id_lancamento INTEGER PRIMARY KEY AUTOINCREMENT,
            data TEXT NOT NULL,
            tipo INTEGER NOT NULL CHECK (tipo IN (0,1)),
            valor_total REAL NOT NULL,
            descricao TEXT,
            id_categoria INTEGER NOT NULL,
            id_conta INTEGER,
            id_tag INTEGER,
            FOREIGN KEY (id_categoria) REFERENCES CategoriaGasto(id_categoria),
            FOREIGN KEY (id_conta) REFERENCES Conta(id_conta),
            FOREIGN KEY (id_tag) REFERENCES Tag(id_tag)
            );

            -- 5) Mercado e Produtos
            CREATE TABLE IF NOT EXISTS Mercado (
            id_mercado INTEGER PRIMARY KEY AUTOINCREMENT,
            nome TEXT NOT NULL,
            endereco TEXT
            );

            CREATE TABLE IF NOT EXISTS ProdutoBase (
            id_prod_base INTEGER PRIMARY KEY AUTOINCREMENT,
            nome TEXT NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS ProdutoVariante (
            id_variante INTEGER PRIMARY KEY AUTOINCREMENT,
            id_prod_base INTEGER NOT NULL,
            marca TEXT,
            unidade TEXT,
            quantidade REAL,
            img BLOB,
            UNIQUE(id_prod_base, marca, unidade, quantidade),
            FOREIGN KEY (id_prod_base) REFERENCES ProdutoBase(id_prod_base)
            );

            -- 6) Compra de Mercado
            CREATE TABLE IF NOT EXISTS CompraMercado (
            id_compra INTEGER PRIMARY KEY AUTOINCREMENT,
            id_lancamento INTEGER NOT NULL UNIQUE,
            id_mercado INTEGER NOT NULL,
            FOREIGN KEY (id_lancamento) REFERENCES Lancamento(id_lancamento) ON DELETE CASCADE,
            FOREIGN KEY (id_mercado) REFERENCES Mercado(id_mercado)
            );

            CREATE TABLE IF NOT EXISTS CompraItem (
            id_item INTEGER PRIMARY KEY AUTOINCREMENT,
            id_compra INTEGER NOT NULL,
            id_variante INTEGER NOT NULL,
            preco_unit REAL NOT NULL,
            quantidade INTEGER NOT NULL,
            total REAL NOT NULL,
            FOREIGN KEY (id_compra) REFERENCES CompraMercado(id_compra) ON DELETE CASCADE,
            FOREIGN KEY (id_variante) REFERENCES ProdutoVariante(id_variante)
            );

            -- 7) Orçamento por categoria (por mês)
            CREATE TABLE IF NOT EXISTS Orcamento (
            id_orcamento INTEGER PRIMARY KEY AUTOINCREMENT,
            ano INTEGER NOT NULL,
            mes INTEGER NOT NULL CHECK (mes BETWEEN 1 AND 12),
            id_categoria INTEGER NOT NULL,
            limite REAL NOT NULL,
            UNIQUE(ano, mes, id_categoria),
            FOREIGN KEY (id_categoria) REFERENCES CategoriaGasto(id_categoria)
            );
        ";
        cmd.ExecuteNonQuery();
    }
}