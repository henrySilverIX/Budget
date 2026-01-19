using Avalonia.Media.Imaging;
using System.IO;
namespace OrcamentoApp.Models;

public class ProdutoVariante
{
    public int Id { get; set; }
    public int IdProdutoBase { get; set; }
    public string? Marca { get; set; }
    public string? Unidade { get; set;}
    public double? Quantidade { get; set; }
    public byte[]? Img { get; set; }

    public Bitmap? ImagemBitmap
    {
        get
        {
            if (Img == null || Img.Length == 0) return null;
            using var ms = new MemoryStream(Img);
            return new Bitmap(ms);
        }
    }
}