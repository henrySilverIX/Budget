using System;
using System.Collections.ObjectModel;
using System.Linq;
using OrcamentoApp.Commands;
using OrcamentoApp.Data;
using OrcamentoApp.Models;


namespace OrcamentoApp.ViewModels;

public class CompraMercadoViewModel : ViewModelBase
{
    // Repos
    private readonly MercadoRepository _mercadoRepo = new();
    private readonly ProdutoBaseRepository _baseRepo = new();
    private readonly ProdutoVarianteRepository _varRepo = new();
    private readonly LancamentoRepository _lancRepo = new();
    private readonly CompraMercadoRepository _compraRepo = new();
    private readonly CompraItemRepository _itemRepo = new();
    private readonly CategoriaGastoRepository _catRepo = new();
    private readonly ContaRepository _contaRepo = new();
    private readonly TipoTagRepository _tipoTagRepo = new();
    private readonly TagRepository _tagRepo = new();
    
    //Cabeçalho
    public ObservableCollection<Mercado> Mercados { get;} = new();
    public ObservableCollection<ProdutoBase> ProdutosBase { get; } = new();
    public ObservableCollection<ProdutoVariante> VariantesFiltradas { get; } = new();
    public ObservableCollection<Conta> Contas { get; } = new();

    // listas pra ComboBox
    public ObservableCollection<TipoTag> TiposTag { get; } = new();
    public ObservableCollection<Tag> Tags { get; } = new();



    private Mercado? _mercadoSelecionado;
    public Mercado? MercadoSelecionado
    {
        get => _mercadoSelecionado;
        set
        {
            if (SetProperty(ref _mercadoSelecionado, value))
                AtualizarBotoes();
        }
    }

    private ProdutoBase? _produtoBaseSelecionado;
    public ProdutoBase? ProdutoBaseSelecionado
    {
        get => _produtoBaseSelecionado;
        set
        {
            if (SetProperty(ref _produtoBaseSelecionado, value))
            {
                CarregarVariantesFiltradas();
                VarianteSelecionada = null;
                AtualizarBotoes();
            }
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
                AtualizarBotoes();
            }
        }
    }

    private Conta? _contaSelecionada;
    public Conta? ContaSelecionada
    {
        get => _contaSelecionada;
        set
        {
            if (SetProperty(ref _contaSelecionada, value))
            AtualizarBotoes();
        }
    }

    // Item atual
    private decimal _precoUnitAtual;
    public decimal PrecoUnitAtual
    {
        get => _precoUnitAtual;
        set
        {
            if (SetProperty(ref _precoUnitAtual, value))
                AtualizarBotoes();
        }
    }

    private int _quantidadeAtual = 1;
    public int QuantidadeAtual
    {
        get => _quantidadeAtual;
        set
        {
            if (SetProperty(ref _quantidadeAtual, value))
                AtualizarBotoes();
        }
    }

    // Itens (rascunho)
    public ObservableCollection<CompraItemDraft> Itens { get; } = new();

    public decimal TotalCompra => Itens.Sum(i => i.Total);

    // Comandos
    public RelayCommand AdicionarItemCommand { get; }
    public RelayCommand RemoverItemCommand { get; }
    public RelayCommand SalvarCompraCommand { get; }
    public RelayCommand AtualizarItemCommand { get; }

    private CompraItemDraft? _itemSelecionado;
    public CompraItemDraft? ItemSelecionado
    {
        get => _itemSelecionado;
        set
        {
            if (SetProperty(ref _itemSelecionado, value))
            {
                if (value != null)
                {
                    // achar ProdutoBase dessa Variante
                    var baseDoItem = ProdutosBase.FirstOrDefault(b => b.Id == value.Variante.IdProdutoBase);
                    ProdutoBaseSelecionado = baseDoItem;

                    // ProdutoBaseSelecionado recarrega VariantesFiltradas
                    VarianteSelecionada = VariantesFiltradas.FirstOrDefault(v => v.Id == value.Variante.Id);

                    PrecoUnitAtual = value.PrecoUnit;
                    QuantidadeAtual = value.Quantidade;
                }
                AtualizarBotoes();
            }
        }
    }

    //Construtor
    public CompraMercadoViewModel()
    {
        AdicionarItemCommand = new RelayCommand(AdicionarItem, PodeAdicionarItem);
        RemoverItemCommand = new RelayCommand(RemoverItem, () => ItemSelecionado != null);
        SalvarCompraCommand = new RelayCommand(SalvarCompra, PodeSalvarCompra);
        AtualizarItemCommand = new RelayCommand(AtualizarItem, PodeAtualizarItem);

        CarregarMercados();
        CarregarProdutosBase();
        CarregarContas();
        CarregarTiposTag();
        CarregarTags();
    }

    private void CarregarMercados()
    {
        Mercados.Clear();
        foreach (var m in _mercadoRepo.Listar())
            Mercados.Add(m);
    }

    private void CarregarProdutosBase()
    {
        ProdutosBase.Clear();
        foreach (var p in _baseRepo.Listar())
            ProdutosBase.Add(p);
    }

    private void CarregarVariantesFiltradas()
    {
        VariantesFiltradas.Clear();
        if (ProdutoBaseSelecionado == null) return;

        foreach (var v in _varRepo.ListarPorProdutoBase(ProdutoBaseSelecionado.Id))
            VariantesFiltradas.Add(v);
    }

    public void CarregarContas()
    {
        Contas.Clear();
        foreach (var c in _contaRepo.Listar())
            Contas.Add(c);
    }

    private bool PodeAdicionarItem()
    {
        return MercadoSelecionado != null
            && ProdutoBaseSelecionado != null
            && VarianteSelecionada != null
            && PrecoUnitAtual > 0
            && QuantidadeAtual > 0;
    }

    private bool PodeSalvarCompra()
    {
        return MercadoSelecionado != null && Itens.Count > 0;
    }

    private void AdicionarItem()
    {
        if (!PodeAdicionarItem()) return;

        var existente = Itens.FirstOrDefault(i => i.IdVariante == VarianteSelecionada!.Id);

        if (existente == null)
        {
            Itens.Add(new CompraItemDraft(VarianteSelecionada!, PrecoUnitAtual, QuantidadeAtual));
        }
        else
        {
            var totalAntigo = existente.Total;
            var totalNovo = totalAntigo + (PrecoUnitAtual * QuantidadeAtual);

            var qtdNova = existente.Quantidade + QuantidadeAtual;
            var precoMedio = Math.Round(totalNovo / qtdNova, 2); // opção B

            existente.Quantidade = qtdNova;
            existente.PrecoUnit = precoMedio;
        }

        PrecoUnitAtual = 0;
        QuantidadeAtual = 1;

        OnPropertyChanged(nameof(TotalCompra));
        AtualizarBotoes();
    }

    private void RemoverItem()
    {
        if (ItemSelecionado == null) return;
        Itens.Remove(ItemSelecionado);
        ItemSelecionado = null;

        OnPropertyChanged(nameof(TotalCompra));
        AtualizarBotoes();
    }
    // selecionados
    private TipoTag? _tipoTagSelecionado;
    public TipoTag? TipoTagSelecionado
    {
        get => _tipoTagSelecionado;
        set
        {
            if (SetProperty(ref _tipoTagSelecionado, value))
            {
                CarregarTags();
                TagSelecionada = null;
                AtualizarBotoes();
            }
        }
    }

    private Tag? _tagSelecionada;
    public Tag? TagSelecionada
    {
        get => _tagSelecionada;
        set
        {
            if (SetProperty(ref _tagSelecionada, value))
                AtualizarBotoes();
        }
    }

    // Data da compra selecionada (nula permite deixar o campo vazio)
    private DateTimeOffset? _dataCompra = DateTimeOffset.Now.Date;
    public DateTimeOffset? DataCompra
    {
        get => _dataCompra;
        set
        {
            if (SetProperty(ref _dataCompra, value))
                AtualizarBotoes();
        }
    }

    private void SalvarCompra()
    {
        if (!PodeSalvarCompra()) return;
        if (MercadoSelecionado == null) return;

        using var conn = Db.GetConnection();
        using var tx = conn.BeginTransaction();

        try
        {
            // Categoria "Mercado" (garante que existe)
            int idCategoriaMercado = _catRepo.GetOrCreateId(conn, tx, "Mercado");

            // Cria Lançamento (tipo 0 = despesa)
            string data = (DataCompra ?? DateTimeOffset.Now.Date).ToString("yyyy-MM-dd");

            string? descricao = $"Compra no mercado: {MercadoSelecionado.Nome}";
            int? idConta = ContaSelecionada?.Id;
            int? idTag = TagSelecionada?.Id;

            long idLancamento = _lancRepo.Inserir(
                conn, tx,
                data: data,
                tipo: 0,
                valorTotal: TotalCompra,
                descricao: descricao,
                idCategoria: idCategoriaMercado,
                idConta: idConta,
                idTag: TagSelecionada?.Id
            );

            // Cria CompraMercado
            long idCompra = _compraRepo.Inserir(conn, tx, idLancamento, MercadoSelecionado!.Id);

            // Inserir itens
            foreach (var it in Itens)
            {
                _itemRepo.Inserir(
                    conn, tx,
                    idCompra: idCompra,
                    idVariante: it.IdVariante,
                    precoUnit: it.PrecoUnit,
                    quantidade: it.Quantidade,
                    total: it.Total
                );
            }

            tx.Commit();

            // limpa a tela
            Itens.Clear();
            PrecoUnitAtual = 0;
            QuantidadeAtual = 1;
            ProdutoBaseSelecionado = null;
            VarianteSelecionada = null;

            OnPropertyChanged(nameof(TotalCompra));
            AtualizarBotoes();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    private bool PodeAtualizarItem()
    {
        return ItemSelecionado != null
        && MercadoSelecionado != null
        && ProdutoBaseSelecionado != null
        && VarianteSelecionada != null
        && PrecoUnitAtual > 0
        && QuantidadeAtual > 0;
    }

    private void AtualizarItem()
    {
        if (!PodeAtualizarItem()) return;

        var item = ItemSelecionado!;
        var novaVariante = VarianteSelecionada!;

        // Se trocou para uma variante que já existe em outro item, mescla
        var outro = Itens.FirstOrDefault(i =>
            i != item && i.IdVariante == novaVariante.Id);

        if (outro != null)
        {
            // mescla quantidade e recalcula preco médio ponderado
            var totalNovo = (outro.PrecoUnit * outro.Quantidade) + (PrecoUnitAtual * QuantidadeAtual);
            var qtdNova = outro.Quantidade + QuantidadeAtual;

            outro.Quantidade = qtdNova;
            outro.PrecoUnit = Math.Round(totalNovo / qtdNova, 2);

            // remove o item antigo (o que estava selecionado)
            Itens.Remove(item);
            ItemSelecionado = null;
        }
        else
        {
            // atualiza o próprio item
            item.SetVariante(novaVariante);   // vou explicar abaixo
            item.PrecoUnit = PrecoUnitAtual;
            item.Quantidade = QuantidadeAtual;
        }

        ItemSelecionado = null;
        ProdutoBaseSelecionado = null;
        VarianteSelecionada = null;

        PrecoUnitAtual = 0;
        QuantidadeAtual = 1;

        OnPropertyChanged(nameof(TotalCompra));
        AtualizarBotoes();
    }
    private void CarregarTiposTag()
    {
        TiposTag.Clear();
        foreach (var t in _tipoTagRepo.Listar())
            TiposTag.Add(t);
    }

    private void CarregarTags()
    {
        Tags.Clear();
        if (TipoTagSelecionado == null) return;

        foreach (var tag in _tagRepo.ListarPorTipo(TipoTagSelecionado.Id))
            Tags.Add(tag);
    }


    private void AtualizarBotoes()
    {
        AdicionarItemCommand.RaiseCanExecuteChanged();
        RemoverItemCommand.RaiseCanExecuteChanged();
        SalvarCompraCommand.RaiseCanExecuteChanged();
        AtualizarItemCommand.RaiseCanExecuteChanged();
    }
}