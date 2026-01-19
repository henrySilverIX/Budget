using System.Collections.ObjectModel;
using OrcamentoApp.Data;
using OrcamentoApp.Models;
using OrcamentoApp.Commands;

namespace OrcamentoApp.ViewModels;

public class CategoriaGastoViewModel : ViewModelBase
{
    private readonly CategoriaGastoRepository _repo = new();

    public ObservableCollection<CategoriaGasto> Categorias { get; } = new();

    private CategoriaGasto? _categoriaSelecionada;
    public CategoriaGasto? CategoriaSelecionada
    {
        get => _categoriaSelecionada;
        set => SetProperty(ref _categoriaSelecionada, value);
    }

    public RelayCommand RemoverCommand {get;}

    private string _novoNome = string.Empty;
    public string NovoNome
    {
        get => _novoNome;
        set => SetProperty(ref _novoNome, value);
    }

    public RelayCommand AdicionarCommand { get; }

    public CategoriaGastoViewModel()
    {
        AdicionarCommand = new RelayCommand(Adicionar);
        RemoverCommand = new RelayCommand(Remover);
        CarregarCategorias();
    }

    private void CarregarCategorias()
    {
        Categorias.Clear();
        foreach (var c in _repo.Listar())
            Categorias.Add(c);
    }

    private void Adicionar()
    {
        if (string.IsNullOrWhiteSpace(NovoNome))
            return;

        _repo.Inserir(NovoNome);
        NovoNome = string.Empty;
        CarregarCategorias();
    }

    private void Remover()
    {
        if (CategoriaSelecionada == null)
            return;
        
        
        _repo.Remover(CategoriaSelecionada.Id);
        CarregarCategorias();
    }
}
