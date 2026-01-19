using System.Collections.ObjectModel;
using OrcamentoApp.Commands;
using OrcamentoApp.Data;
using OrcamentoApp.Models;

namespace OrcamentoApp.ViewModels;

public class TagTipoTagViewModel : ViewModelBase
{
    private readonly TipoTagRepository _tipoRepo = new();
    private readonly TagRepository _tagRepo = new();

    public ObservableCollection<TipoTag> Tipos { get; } = new();
    public ObservableCollection<Tag> Tags { get; } = new();

    // Seleção de TipoTag
    private TipoTag? _tipoSelecionado;
    public TipoTag? TipoSelecionado
    {
        get => _tipoSelecionado;
        set
        {
            if (SetProperty(ref _tipoSelecionado, value))
            {
                NomeTipo = value?.Nome ?? string.Empty;
                CarregarTags();
                TagSelecionada = null;
                AtualizarBotoes();
            }
        }
    }

    // Seleção de Tag
    private Tag? _tagSelecionada;
    public Tag? TagSelecionada
    {
        get => _tagSelecionada;
        set
        {
            if (SetProperty(ref _tagSelecionada, value))
            {
                NomeTag = value?.Nome ?? string.Empty;
                AtualizarBotoes();
            }
        }
    }

    // Campos de edição
    private string _nomeTipo = string.Empty;
    public string NomeTipo
    {
        get => _nomeTipo;
        set
        {
            if (SetProperty(ref _nomeTipo, value))
                AtualizarBotoes();
        }
    }

    private string _nomeTag = string.Empty;
    public string NomeTag
    {
        get => _nomeTag;
        set
        {
            if (SetProperty(ref _nomeTag, value))
                AtualizarBotoes();
        }
    }

    // Comandos para TipoTag
    public RelayCommand AdicionarTipoCommand { get; }
    public RelayCommand AtualizarTipoCommand { get; }
    public RelayCommand RemoverTipoCommand { get; }

    // Comandos para Tag
    public RelayCommand AdicionarTagCommand { get; }
    public RelayCommand AtualizarTagCommand { get; }
    public RelayCommand RemoverTagCommand { get; }

    public TagTipoTagViewModel()
    {
        AdicionarTipoCommand = new RelayCommand(AdicionarTipo, PodeAdicionarTipo);
        AtualizarTipoCommand = new RelayCommand(AtualizarTipo, PodeAtualizarTipo);
        RemoverTipoCommand = new RelayCommand(RemoverTipo, () => TipoSelecionado != null);

        AdicionarTagCommand = new RelayCommand(AdicionarTag, PodeAdicionarTag);
        AtualizarTagCommand = new RelayCommand(AtualizarTag, PodeAtualizarTag);
        RemoverTagCommand = new RelayCommand(RemoverTag, () => TagSelecionada != null);

        CarregarTipos();
    }

    private void CarregarTipos()
    {
        Tipos.Clear();
        foreach (var t in _tipoRepo.Listar())
            Tipos.Add(t);
    }

    private void CarregarTags()
    {
        Tags.Clear();
        if (TipoSelecionado == null) return;
        foreach (var tag in _tagRepo.ListarPorTipo(TipoSelecionado.Id))
            Tags.Add(tag);
    }

    // ---- Lógica TipoTag ----
    private bool PodeAdicionarTipo() => !string.IsNullOrWhiteSpace(NomeTipo);
    private bool PodeAtualizarTipo() => TipoSelecionado != null && !string.IsNullOrWhiteSpace(NomeTipo);

    private void AdicionarTipo()
    {
        if (!PodeAdicionarTipo()) return;
        _tipoRepo.Inserir(NomeTipo);
        NomeTipo = string.Empty;
        CarregarTipos();
    }

    private void AtualizarTipo()
    {
        if (!PodeAtualizarTipo() || TipoSelecionado == null) return;
        _tipoRepo.Atualizar(TipoSelecionado.Id, NomeTipo);
        TipoSelecionado = null;
        NomeTipo = string.Empty;
        CarregarTipos();
        Tags.Clear();
    }

    private void RemoverTipo()
    {
        if (TipoSelecionado == null) return;
        _tipoRepo.Remover(TipoSelecionado.Id);
        TipoSelecionado = null;
        NomeTipo = string.Empty;
        CarregarTipos();
        Tags.Clear();
    }

    // ---- Lógica Tag ----
    private bool PodeAdicionarTag() =>
        TipoSelecionado != null && !string.IsNullOrWhiteSpace(NomeTag);

    private bool PodeAtualizarTag() =>
        TagSelecionada != null && TipoSelecionado != null && !string.IsNullOrWhiteSpace(NomeTag);

    private void AdicionarTag()
    {
        if (!PodeAdicionarTag() || TipoSelecionado == null) return;
        _tagRepo.Inserir(NomeTag, TipoSelecionado.Id);
        NomeTag = string.Empty;
        CarregarTags();
    }

    private void AtualizarTag()
    {
        if (!PodeAtualizarTag() || TagSelecionada == null || TipoSelecionado == null) return;
        _tagRepo.Atualizar(TagSelecionada.Id, TipoSelecionado.Id, NomeTag);
        TagSelecionada = null;
        NomeTag = string.Empty;
        CarregarTags();
    }

    private void RemoverTag()
    {
        if (TagSelecionada == null) return;
        _tagRepo.Remover(TagSelecionada.Id);
        TagSelecionada = null;
        NomeTag = string.Empty;
        CarregarTags();
    }

    private void AtualizarBotoes()
    {
        AdicionarTipoCommand.RaiseCanExecuteChanged();
        AtualizarTipoCommand.RaiseCanExecuteChanged();
        RemoverTipoCommand.RaiseCanExecuteChanged();

        AdicionarTagCommand.RaiseCanExecuteChanged();
        AtualizarTagCommand.RaiseCanExecuteChanged();
        RemoverTagCommand.RaiseCanExecuteChanged();
    }
}
