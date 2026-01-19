using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System.IO;

namespace OrcamentoApp.Views;

public partial class ProdutoWindow : Window
{
    public ProdutoWindow()
    {
        InitializeComponent();
    }

    private async void EscolherImagem_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        // pega VM atual
        if (DataContext is not OrcamentoApp.ViewModels.ProdutoViewModel vm)
            return;
        
        var files = await this.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Escolha uma imagem",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                FilePickerFileTypes.ImageAll
            }
        });

        if (files.Count == 0)
        {
            return;
        }

        await using var stream = await files[0].OpenReadAsync();
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);

        vm.ImagemSelecionada = ms.ToArray();
        
    }
}