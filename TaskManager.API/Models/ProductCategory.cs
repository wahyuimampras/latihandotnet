using TaskManager.API.Models;

public class ProductCategory {
    public int Id { get; set; }
    public string Name { get; set; }
    
    // Relasi: Satu kategori bisa memiliki banyak produk
    public ICollection<Product> Products { get; set; }
}