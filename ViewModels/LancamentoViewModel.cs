using System;
using System.Collections.ObjectModel;
using System.Linq;
using OrcamentoApp.Commands;
using OrcamentoApp.Data;
using OrcamentoApp.Models;

namespace OrcamentoApp.ViewModels;

/// <summary>
/// ViewModel responsável por listar e gerenciar os lançamentos financeiros registrados
/// no banco de dados. Esta tela permite filtrar lançamentos por ano e mês, visualizar
/// informações básicas (data, categoria, conta, tag, descrição e valor) e remover
/// lançamentos selecionados. A edição completa de itens de compras deve ser feita
/// na tela de Compra de Mercado; aqui nos limitamos a ajustes simples ou remoção.
/// </summary>
public class LancamentoViewModel : ViewModelBase
{
    private readonly LancamentoRepository _repo = new();
    private readonly CategoriaGastoRepository _catRepo = new();
    private readonly ContaRepository _contaRepo = new();
    private readonly TagRepository _tagRepo = new();

    /// <summary>
    /// Coleção de lançamentos formatados para exibição em tela.
    /// </summary>
    public ObservableCollection<LancamentoDisplay> Lancamentos { get; } = new();

    /// <summary>
    /// Lista de anos disponíveis para filtro (5 anos para trás e 2 para frente).
    /// </summary>
    public ObservableCollection<int> Anos { get; } = new();

    /// <summary>
    /// Lista dos meses do ano para o filtro.
    /// </summary>
    public ObservableCollection<int> Meses { get; } = new();

    private int _ano;
    public int Ano
    {
        get => _ano;
        set
        {
            if (SetProperty(ref _ano, value))
                Carregar();
        }
    }

    private int _mes;
    public int Mes
    {
        get => _mes;
        set
        {
            if (SetProperty(ref _mes, value))
                Carregar();
        }
    }

    private LancamentoDisplay? _lancamentoSelecionado;
    public LancamentoDisplay? LancamentoSelecionado
    {
        get => _lancamentoSelecionado;
        set
        {
            if (SetProperty(ref _lancamentoSelecionado, value))
                AtualizarBotoes();
        }
    }

    // Comandos para remover ou atualizar lançamentos
    public RelayCommand RemoverLancamentoCommand { get; }
    public RelayCommand AtualizarLancamentoCommand { get; }

    public LancamentoViewModel()
    {
        // Preencher anos (últimos 3 anos até 2 anos à frente)
        int anoAtual = DateTime.Today.Year;
        for (int a = anoAtual - 3; a <= anoAtual + 2; a++)
            Anos.Add(a);
        // Meses de 1 a 12
        for (int m = 1; m <= 12; m++)
            Meses.Add(m);

        _ano = DateTime.Today.Year;
        _mes = DateTime.Today.Month;

        RemoverLancamentoCommand = new RelayCommand(RemoverLancamento, () => LancamentoSelecionado != null);
        AtualizarLancamentoCommand = new RelayCommand(AtualizarLancamento, () => LancamentoSelecionado != null);

        Carregar();
    }

    /// <summary>
    /// Carrega os lançamentos do período selecionado (Ano/Mês) e preenche a lista de exibição.
    /// </summary>
    private void Carregar()
    {
        Lancamentos.Clear();

        // Recupera todos os lançamentos no período. Caso seu LancamentoRepository não tenha
        // um método específico para listar por ano/mês, adapte aqui chamando Listar() e
        // filtrando manualmente.
        foreach (var l in _repo.ListarPorMes(Ano, Mes))
        {
            // Monta o display combinando as FK com nomes legíveis
            var cat = _catRepo.ObterPorId(l.IdCategoria);
            var conta = l.IdConta.HasValue ? _contaRepo.ObterPorId(l.IdConta.Value) : null;
            var tag = l.IdTag.HasValue ? _tagRepo.ObterPorId(l.IdTag.Value) : null;

            Lancamentos.Add(new LancamentoDisplay
            {
                Id = l.Id,
                Data = DateTime.Parse(l.Data),
                Tipo = l.Tipo,
                ValorTotal = l.ValorTotal,
                Descricao = l.Descricao ?? string.Empty,
                CategoriaNome = cat?.Nome ?? string.Empty,
                ContaNome = conta?.Nome,
                TagNome = tag?.Nome
            });
        }

        AtualizarBotoes();
    }

    /// <summary>
    /// Remove o lançamento selecionado. Se o lançamento estiver associado a uma compra de mercado,
    /// a exclusão em cascata irá remover a compra e os itens devido à FK ON DELETE CASCADE.
    /// </summary>
    private void RemoverLancamento()
    {
        if (LancamentoSelecionado == null) return;

        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();
        try
        {
            _repo.Remover(conn, tx, LancamentoSelecionado.Id);
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
        LancamentoSelecionado = null;
        Carregar();
    }

    /// <summary>
    /// Abre a lógica de edição do lançamento. Nesta aplicação, editar o lançamento
    /// permite alterar descrição, conta ou tag, mas não os itens de uma compra.
    /// Ajuste conforme necessário; aqui mostramos apenas uma mensagem de placeholder.
    /// </summary>
    private void AtualizarLancamento()
    {
        // Dependendo do escopo, você pode abrir uma nova janela de edição ou
        // mostrar um diálogo. Este método é um placeholder.
        // Por simplicidade, a edição não está implementada aqui.
        if (LancamentoSelecionado == null) return;
        // TODO: Implementar lógica de atualização de lançamento se necessário.
    }

    private void AtualizarBotoes()
    {
        RemoverLancamentoCommand.RaiseCanExecuteChanged();
        AtualizarLancamentoCommand.RaiseCanExecuteChanged();
    }

    /// <summary>
    /// Modelo auxiliar para exibir lançamentos de forma legível na UI.
    /// </summary>
    public class LancamentoDisplay
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public int Tipo { get; set; }
        public decimal ValorTotal { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string CategoriaNome { get; set; } = string.Empty;
        public string? ContaNome { get; set; }
        public string? TagNome { get; set; }

        /// <summary>
        /// Indica se o lançamento é uma despesa (0) ou receita (1).
        /// </summary>
        public string TipoDescricao => Tipo == 0 ? "Despesa" : "Receita";
    }
}