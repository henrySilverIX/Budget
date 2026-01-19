using Avalonia.Controls;
using Avalonia.Interactivity;
namespace OrcamentoApp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    private void AbrirCategorias_Click(object? sender, RoutedEventArgs e)
    {
        new CategoriaWindow().Show();
    }
    private void AbrirMercados_Click(object? sender, RoutedEventArgs e)
    {
        new MercadoWindow().Show();
    }

    private void AbrirProdutos_Click(object? sender, RoutedEventArgs e)
    {
        new ProdutoWindow().Show();
    }

    private void AbrirCompraMercado_Click(object? sender, RoutedEventArgs e)
    {
        new CompraMercadoWindow().Show();
    }

    private void AbrirOrcamento_Click(object? sender, RoutedEventArgs e)
    {
        new OrcamentoWindow().Show();
    }

    private void AbrirContas_Click(object? sender, RoutedEventArgs e)
    {
        new ContaWindow().Show();
    }

    private void AbrirTags_Click(object? sender, RoutedEventArgs e)
    {
        new TagWindow().Show();
    }

    private void AbrirLancamentos_Click(object? sender, RoutedEventArgs e)
    {
        new LancamentoWindow().Show();
    }



}