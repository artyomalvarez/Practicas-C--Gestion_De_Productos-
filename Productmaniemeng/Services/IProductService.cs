using Productmaniemeng.Models;

namespace Productmaniemeng.Services;

/// <summary>
/// Capa 3: Contrato de Lógica de Negocio (Abstracción).
/// Define las operaciones que la interfaz de usuario (UI) puede solicitar.
/// </summary>
public interface IProductService
{
    // CRUD Principal
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product> GetProductByIdAsync(int id);
    Task RegisterProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task RemoveProductAsync(int id);

    // Consultas Avanzadas con LINQ
    Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold);
    Task<IEnumerable<Product>> SearchByTitleAsync(string query);
    Task<double> GetTotalInventoryValueAsync();
}
