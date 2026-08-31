using Productmaniemeng.Models;

namespace Productmaniemeng.Repositories;

/// <summary>
/// Capa 2: Implementación concreta del repositorio en memoria.
/// </summary>
public class ProductRepository : IProductRepository
{
    // Encapsulamiento: La lista es privada para que nadie externo pueda alterarla directamente
    private readonly List<Product> _products = new();

    public ProductRepository()
    {
        // Semilla de datos iniciales para poder probar desde el primer minuto
        _products.Add(new Product(1, "Laptop Gamer", 1200.50, "Portátil 16GB RAM RTX 4060", 8));
        _products.Add(new Product(2, "Mouse Inalámbrico", 25.99, "Mouse ergonómico 2.4GHz", 3)); // Stock bajo
        _products.Add(new Product(3, "Teclado Mecánico", 75.00, "Teclado RGB switches rojos", 15));
        _products.Add(new Product(4, "Monitor 24 Pulgadas", 180.00, "Monitor IPS 144Hz 1080p", 4)); // Stock bajo
    }

    // READ ALL: Devuelve todos los productos simulando lectura asíncrona
    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        await Task.Delay(50); // Simula tiempo de respuesta de I/O
        return _products;
    }

    // READ BY ID: Usa LINQ FirstOrDefault para buscar por ID o devolver null si no existe
    public async Task<Product?> GetByIdAsync(int id)
    {
        await Task.Delay(50);
        return _products.FirstOrDefault(p => p.Id == id);
    }

    // CREATE: Agrega el producto a la lista
    public async Task AddAsync(Product product)
    {
        await Task.Delay(50);
        _products.Add(product);
    }

    // UPDATE: Busca el registro existente y reemplaza sus propiedades
    public async Task<bool> UpdateAsync(Product product)
    {
        await Task.Delay(50);
        var existing = _products.FirstOrDefault(p => p.Id == product.Id);
        if (existing == null) return false;

        // Actualizamos los datos
        existing.Title = product.Title;
        existing.Price = product.Price;
        existing.Description = product.Description;
        existing.Stock = product.Stock;
        return true;
    }

    // DELETE: Busca el elemento y lo elimina de la colección
    public async Task<bool> DeleteAsync(int id)
    {
        await Task.Delay(50);
        var existing = _products.FirstOrDefault(p => p.Id == id);
        if (existing == null) return false;

        _products.Remove(existing);
        return true;
    }

    // AUXILIAR: Usa LINQ Any para verificar si ya existe un ID
    public async Task<bool> ExistsAsync(int id)
    {
        await Task.Delay(30);
        return _products.Any(p => p.Id == id);
    }
}
