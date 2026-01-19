using System;
using System.Collections.ObjectModel;
using System.Linq;
using OrcamentoApp.Commands;
using OrcamentoApp.Data;
using OrcamentoApp.Models;

namespace OrcamentoApp.ViewModels;

public class OrcamentoViewModel : ViewModelBase
{
    private readonly OrcamentoRepository _orcRepo = new();
    private readonly CategoriaGastoRepository _catRepo = new();

    public ObservableCollection<CategoriaGasto> Categorias { get; } = new();
    public ObservableCollection<OrcamentoMensal> OrcamentosDoMes { get; } = new();

    public ObservableCollection<int> Anos { get; } = new();
    public ObservableCollection<int> Meses { get; } = new();    
    private int _ano = DateTime.Today.Year;
    public int Ano
    {
        get => _ano;
        set
        {
            if (SetProperty(ref _ano, value)) Carregar();
            
        }
    }

    private int _mes = DateTime.Today.Month;
    public int Mes
    {
        get => _mes;
        set
        {
            if (SetProperty(ref _mes, value)) Carregar();
        }
    }

    private CategoriaGasto? _categoriaSelecionada;
    public CategoriaGasto? CategoriaSelecionada
    {
        get => _categoriaSelecionada;
        set {
            if (SetProperty(ref _categoriaSelecionada, value))
                AtualizarBotoes();
        }
    }

    private decimal _limite;
    public decimal Limite
    {
        get => _limite;
        set
        {
            if (SetProperty(ref _limite, value))
            AtualizarBotoes();
        }
    }

    private OrcamentoMensal? _orcamentoSelecionado;
    public OrcamentoMensal? OrcamentoSelecionado
    {
        get => _orcamentoSelecionado;
        set
        {
            if (SetProperty(ref _orcamentoSelecionado, value))
            {
                if (value != null)
                {
                    CategoriaSelecionada = Categorias.FirstOrDefault(c => c.Id == value.IdCategoria);
                    Limite = value.Limite;
                }

                AtualizarBotoes();
            }
        }

    }

    public RelayCommand SalvarOrcamentoCommand { get; }
    public RelayCommand RemoverOrcamentoCommand { get; }

    public OrcamentoViewModel()
    {
        for (int a = DateTime.Today.Year - 3; a <= DateTime.Today.Year + 2; a++)
            Anos.Add(a);
        
        for (int m = 1; m <= 12; m++)
            Meses.Add(m);
        
        SalvarOrcamentoCommand = new RelayCommand(SalvarOrcamento, PodeSalvar);
        RemoverOrcamentoCommand = new RelayCommand(RemoverOrcamento, () => OrcamentoSelecionado != null);

        CarregarCategorias();
        Carregar();
    }

    private void CarregarCategorias()
    {
        Categorias.Clear();
        foreach (var c in _catRepo.Listar())
            Categorias.Add(c);
    }

    private void Carregar()
    {
        OrcamentosDoMes.Clear();
        foreach (var o in _orcRepo.ListarPorMes(Ano, Mes))
            OrcamentosDoMes.Add(o);

        AtualizarBotoes();
    }

    private bool PodeSalvar()
    {
        return Ano >= 2000
            && Mes >= 1 && Mes <= 12
            && CategoriaSelecionada != null
            && Limite > 0;
    }

    private void SalvarOrcamento()
    {
        if (!PodeSalvar()) return;

        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();

        try
        {
            _orcRepo.SalvarOuAtualizar(conn, tx, Ano, Mes, CategoriaSelecionada!.Id, Limite);
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }

        OrcamentoSelecionado = null;
        CategoriaSelecionada = null;
        Limite = 0;
        Carregar();
    }

    private void RemoverOrcamento()
    {
        if (OrcamentoSelecionado == null) return;

        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();

        try
        {
            _orcRepo.Remover(conn, tx, OrcamentoSelecionado.Id);
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }

        OrcamentoSelecionado = null;
        Carregar();
    }

    private void AtualizarBotoes()
    {
        SalvarOrcamentoCommand.RaiseCanExecuteChanged();
        RemoverOrcamentoCommand.RaiseCanExecuteChanged();
    }
}