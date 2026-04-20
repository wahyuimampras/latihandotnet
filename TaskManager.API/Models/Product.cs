using TaskManager.API.Models;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required decimal Price { get; set; } 
    public required int Stock { get; set; } 
    public string? ImageUrl { get; set; }
    
    public int ProductCategoryId { get; set; }
    
    // Tambahkan tanda '?' agar tidak wajib diisi saat input data (hanya ID-nya yang wajib)
    public ProductCategory? ProductCategory { get; set; } 
}