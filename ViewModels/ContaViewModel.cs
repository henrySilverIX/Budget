using System.Collections.ObjectModel;
using OrcamentoApp.Commands;
using OrcamentoApp.Data;
using OrcamentoApp.Models;

namespace OrcamentoApp.ViewModels;

public class ContaViewModel : ViewModelBase
{
    private readonly ContaRepository _repo = new();

    // Propriedades para ligação com a UI
    public ObservableCollection<Conta> Contas { get; } = new();

    private Conta? _contaSelecionada;
    public Conta? ContaSelecionada
    {
        get => _contaSelecionada;
        set
        {
            if (SetProperty(ref _contaSelecionada, value))
            {
                // preenche campo de texto ao selecionar
                if (value != null)
                    Nome = value.Nome;
                AtualizarBotoes();
            }
        }
    }

    private string _nome = string.Empty;
    public string Nome
    {
        get => _nome;
        set
        {
            if (SetProperty(ref _nome, value))
                AtualizarBotoes();
        }
    }

    // Comandos
    public RelayCommand AdicionarCommand { get; }
    public RelayCommand RemoverCommand { get; }
    public RelayCommand AtualizarCommand { get; }

    public ContaViewModel()
    {
        AdicionarCommand = new RelayCommand(Adicionar, PodeAdicionar);
        RemoverCommand = new RelayCommand(Remover, () => ContaSelecionada != null);
        AtualizarCommand = new RelayCommand(Atualizar, PodeAtualizar);

        Carregar();
    }

    private void Carregar()
    {
        Contas.Clear();
        foreach (var c in _repo.Listar())
            Contas.Add(c);
    }

    private bool PodeAdicionar() =>
        !string.IsNullOrWhiteSpace(Nome);

    private bool PodeAtualizar() =>
        ContaSelecionada != null && !string.IsNullOrWhiteSpace(Nome);

    private void Adicionar()
    {
        if (!PodeAdicionar()) return;
        _repo.Inserir(Nome);
        Nome = string.Empty;
        Carregar();
    }

    private void Atualizar()
    {
        if (!PodeAtualizar() || ContaSelecionada == null) return;
        _repo.Atualizar(ContaSelecionada.Id, Nome);
        ContaSelecionada = null;
        Nome = string.Empty;
        Carregar();
    }

    private void Remover()
    {
        if (ContaSelecionada == null) return;
        _repo.Remover(ContaSelecionada.Id);
        ContaSelecionada = null;
        Nome = string.Empty;
        Carregar();
    }

    private void AtualizarBotoes()
    {
        AdicionarCommand.RaiseCanExecuteChanged();
        AtualizarCommand.RaiseCanExecuteChanged();
        RemoverCommand.RaiseCanExecuteChanged();
    }
}
