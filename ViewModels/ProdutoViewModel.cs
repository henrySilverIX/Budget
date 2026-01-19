using System.Collections.ObjectModel;
using OrcamentoApp.Commands;
using OrcamentoApp.Data;
using OrcamentoApp.Models;

namespace OrcamentoApp.ViewModels;

public class ProdutoViewModel : ViewModelBase
{
    private readonly ProdutoBaseRepository _baseRepo = new();
    private readonly ProdutoVarianteRepository _varRepo = new();

    public ObservableCollection<ProdutoBase> ProdutosBase { get; } = new();
    public ObservableCollection<ProdutoVariante> Variantes { get; } = new();

    private ProdutoBase? _produtoBaseSelecionado;
    public ProdutoBase? ProdutoBaseSelecionado
    {
        get => _produtoBaseSelecionado;
        set
        {
            if (SetProperty(ref _produtoBaseSelecionado, value))
            CarregarVariantes();
            AtualizarBotoes();
        }
    }

    //Cadastro de Produto Base
    private string _novoProdutoBaseNome = string.Empty;
    public string NovoProdutoBaseNome
    {
        get => _novoProdutoBaseNome;
        set 
        {
            if(SetProperty(ref _novoProdutoBaseNome, value))
            AtualizarBotoes();
        }
    }

    //Cadastro de Variante
    private string _marca = string.Empty;
    public string Marca
    {
        get => _marca;
        set 
        { 
            if (SetProperty(ref _marca, value))
                AtualizarBotoes();
        }
    }

    private string _unidade = string.Empty;
    public string Unidade
    {
        get => _unidade;
        set 
        {
            if (SetProperty(ref _unidade, value))
                AtualizarBotoes();
        }
    }

    private double _quantidade;
    public double Quantidade
    {
        get => _quantidade;
        set
        {
            if (SetProperty(ref _quantidade, value))
                AtualizarBotoes();
        }
    }

    private byte[]? _imagemSelecionada;
    public byte[]? ImagemSelecionada
    {
        get => _imagemSelecionada;
        set
        {
            if(SetProperty(ref _imagemSelecionada, value))
                AtualizarBotoes();
        }
    }


    private ProdutoVariante? _varianteSelecionada;
    public ProdutoVariante? VarianteSelecionada
    {
        get => _varianteSelecionada;
        set 
        {
            if (SetProperty(ref _varianteSelecionada, value))
            {
                if (value != null)
                {
                    Marca = value.Marca ?? string.Empty;
                    Unidade = value.Unidade ?? string.Empty;
                    Quantidade = value.Quantidade ?? 0;
                }
            }

            AtualizarBotoes();
        }
    }

    public RelayCommand AdicionarProdutoBaseCommand { get; }
    public RelayCommand RemoverProdutoBaseCommand { get; }
    public RelayCommand AdicionarVarianteCommand { get; }
    public RelayCommand RemoverVarianteCommand { get; }
    public RelayCommand AtualizarVarianteCommand { get; }

    public ProdutoViewModel()
    {
        //Comandos para o produto base
        AdicionarProdutoBaseCommand = new RelayCommand(AdicionarProdutoBase, () => !string.IsNullOrWhiteSpace(NovoProdutoBaseNome));
        RemoverProdutoBaseCommand = new RelayCommand(RemoverProdutoBase, () => ProdutoBaseSelecionado != null);

        //Comandos para os produtos variantes
        AdicionarVarianteCommand = new RelayCommand(AdicionarVariante, PodeAdicionarVariante);
        RemoverVarianteCommand = new RelayCommand(RemoverVariante, () => VarianteSelecionada != null);
        AtualizarVarianteCommand = new RelayCommand(AtualizarVariante, PodeAtualizarVariante);

        CarregarProdutosBase();
    }

    private bool PodeAdicionarVariante()
    {
        return ProdutoBaseSelecionado != null
            && Quantidade > 0
            && (!string.IsNullOrWhiteSpace(Marca) || !string.IsNullOrWhiteSpace(Unidade));
    }

    private bool PodeSalvarVariante()
    {
        return VarianteSelecionada != null
            && ProdutoBaseSelecionado != null
            && Quantidade > 0;
    }

    private bool PodeAtualizarVariante()
    {
        if (VarianteSelecionada == null)
            return false;

        if (Quantidade <= 0)
            return false;

        bool mudouTexto =
            (Marca ?? "") != (VarianteSelecionada.Marca ?? "") ||
            (Unidade ?? "") != (VarianteSelecionada.Unidade ?? "") ||
            Quantidade != (VarianteSelecionada.Quantidade ?? 0);

        bool mudouImagem = ImagemSelecionada != null;

        return mudouTexto || mudouImagem;
    }


    private void CarregarProdutosBase()
    {
        ProdutosBase.Clear();
        foreach (var p in _baseRepo.Listar())
            ProdutosBase.Add(p);
    }

    private void CarregarVariantes()
    {
        Variantes.Clear();

        if (ProdutoBaseSelecionado == null)
            return;

        foreach (var v in _varRepo.ListarPorProdutoBase(ProdutoBaseSelecionado.Id))
            Variantes.Add(v);
    }

    private void AtualizarBotoes()
    {
        AdicionarVarianteCommand.RaiseCanExecuteChanged();
        AtualizarVarianteCommand.RaiseCanExecuteChanged();
        RemoverVarianteCommand.RaiseCanExecuteChanged();

        AdicionarProdutoBaseCommand.RaiseCanExecuteChanged();
        RemoverProdutoBaseCommand.RaiseCanExecuteChanged();
    }
    private void AdicionarProdutoBase()
    {
        if (string.IsNullOrWhiteSpace(NovoProdutoBaseNome))
            return;

        _baseRepo.Inserir(NovoProdutoBaseNome);
        NovoProdutoBaseNome = string.Empty;

        CarregarProdutosBase();
    }

    private void RemoverProdutoBase()
    {
        if (ProdutoBaseSelecionado == null)
            return;

        _baseRepo.Remover(ProdutoBaseSelecionado.Id);
        ProdutoBaseSelecionado = null;

        CarregarProdutosBase();
        Variantes.Clear();
    }

    private void AdicionarVariante()
    {
        if (ProdutoBaseSelecionado == null)
            return;

        // marca/unidade podem ser vazios, mas "Quantidade" é melhor ser > 0
        if (Quantidade <= 0)
            return;

        var v = new ProdutoVariante
        {
            IdProdutoBase = ProdutoBaseSelecionado.Id,
            Marca = string.IsNullOrWhiteSpace(Marca) ? null : Marca,
            Unidade = string.IsNullOrWhiteSpace(Unidade) ? null : Unidade,
            Quantidade = Quantidade,
            Img = ImagemSelecionada
        };

        _varRepo.Inserir(v);

        // limpa campos
        Marca = string.Empty;
        Unidade = string.Empty;
        Quantidade = 0;
        ImagemSelecionada = null;

        CarregarVariantes();
    }

    private void RemoverVariante()
    {
        if (VarianteSelecionada == null)
            return;

        _varRepo.Remover(VarianteSelecionada.Id);
        CarregarVariantes();
    }

    private void AtualizarVariante()
    {
        if (ProdutoBaseSelecionado == null)
            return;
        
        if (VarianteSelecionada == null)
            return;
        
        if (Quantidade <= 0)
            return;
        
        var atualizado = new ProdutoVariante
        {
            Id = VarianteSelecionada.Id,
            IdProdutoBase = ProdutoBaseSelecionado.Id,
            Marca = string.IsNullOrWhiteSpace(Marca) ? null : Marca,
            Unidade = string.IsNullOrWhiteSpace(Unidade) ? null : Unidade,
            Quantidade = Quantidade,
            Img = ImagemSelecionada ?? VarianteSelecionada.Img
        };

        _varRepo.Atualizar(atualizado);
        ImagemSelecionada = null;
        CarregarVariantes();
    }
}