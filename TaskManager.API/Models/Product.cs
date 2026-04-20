namespace TaskManager.API.Models;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; } // 'required' memastikan title tidak null
    public required decimal Price { get; set; } 
    public required int Stock { get; set; } 
    public string? ImageUrl { get; set; }
    // Relasi ke Category
// Foreign Key ke ProductCategory
    public int ProductCategoryId { get; set; }
    public ProductCategory? ProductCategory { get; set; }
}