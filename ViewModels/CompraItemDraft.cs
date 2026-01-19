using OrcamentoApp.Models;

namespace OrcamentoApp.ViewModels;

public class CompraItemDraft : ViewModelBase
{
    public ProdutoVariante Variante { get; private set;}
    public int IdVariante => Variante.Id;

    private decimal _precoUnit;
    public decimal PrecoUnit
    {
        get => _precoUnit;
        set
        {
            if (SetProperty(ref _precoUnit, value))
                OnPropertyChanged(nameof(Total));
        }
    }

    private int _quantidade;
    public int Quantidade
    {
        get => _quantidade;
        set
        {
            if (SetProperty(ref _quantidade, value))
            OnPropertyChanged(nameof(Total));
        }
    }

    public decimal Total => PrecoUnit * Quantidade;
    public CompraItemDraft(ProdutoVariante variante, decimal precoUnit, int quantidade)
    {
        Variante = variante;
        _precoUnit = precoUnit;
        _quantidade = quantidade;
    }

    public void SetVariante(ProdutoVariante nova)
    {
        Variante = nova;
        OnPropertyChanged(nameof(Variante));
        OnPropertyChanged(nameof(IdVariante));
    }
}