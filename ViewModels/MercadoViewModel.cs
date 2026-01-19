using System.Collections.ObjectModel;
using OrcamentoApp.Commands;
using OrcamentoApp.Data;
using OrcamentoApp.Models;

namespace OrcamentoApp.ViewModels;

public class MercadoViewModel : ViewModelBase
{
    private readonly MercadoRepository _repo = new();

    public ObservableCollection<Mercado> Mercados { get; } = new();

    private Mercado? _mercadoSelecionado;
    public Mercado? MercadoSelecionado
    {
        get => _mercadoSelecionado;
        set 
        { 
            if (SetProperty(ref _mercadoSelecionado, value))
            {
                //quando muda a seleção, preenche os campos
                if (value != null)
                {
                    NovoNome = value.Nome;
                    NovoEndereco = value.Endereco ?? string.Empty;
                }
            }
        }
    }

    private string _novoNome = string.Empty;
    public string NovoNome
    {
        get => _novoNome;
        set => SetProperty(ref _novoNome, value);
    }

    private string _novoEndereco = string.Empty;
    public string NovoEndereco
    {
        get => _novoEndereco;
        set => SetProperty(ref _novoEndereco, value);
    }

    public RelayCommand AdicionarCommand { get; }
    public RelayCommand RemoverCommand { get; }

    public RelayCommand SalvarCommand { get; }

    public MercadoViewModel()
    {
        AdicionarCommand = new RelayCommand(Adicionar);
        RemoverCommand = new RelayCommand(Remover);
        SalvarCommand = new RelayCommand(Salvar);
        Carregar();
    }

    private void Carregar()
    {
        Mercados.Clear();
        foreach (var m in _repo.Listar())
            Mercados.Add(m);
    }

    private void Adicionar()
    {
        if (string.IsNullOrWhiteSpace(NovoNome))
            return;

        _repo.Inserir(NovoNome, string.IsNullOrWhiteSpace(NovoEndereco) ? null : NovoEndereco);
        NovoNome = string.Empty;
        NovoEndereco = string.Empty;
        Carregar();
    }

    private void Remover()
    {
        if (MercadoSelecionado == null)
            return;

        _repo.Remover(MercadoSelecionado.Id);
        Carregar();
    }

    private void Salvar()
    {
        if (MercadoSelecionado == null)
        {
            return;
        }
        if (string.IsNullOrWhiteSpace(NovoNome))
        {
            return;
        }

        _repo.Atualizar(
            MercadoSelecionado.Id,
            NovoNome,
            string.IsNullOrWhiteSpace(NovoEndereco) ? null : NovoEndereco
        );
        Carregar();
    }
}