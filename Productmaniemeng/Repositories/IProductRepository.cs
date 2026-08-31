using Productmaniemeng.Models;

namespace Productmaniemeng.Repositories;

/// <summary>
/// Capa 2: Contrato del Repositorio (Abstracción).
/// Define las operaciones directas de acceso y persistencia a los datos.
/// No contiene lógica de negocio ni validaciones de usuario.
/// </summary>
public interface IProductRepository
{
    // READ (Lectura)
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    
    // CREATE (Creación)
    Task AddAsync(Product product);
    
    // UPDATE (Actualización)
    Task<bool> UpdateAsync(Product product);
    
    // DELETE (Eliminación)
    Task<bool> DeleteAsync(int id);

    // CONSULTAS AUXILIARES
    Task<bool> ExistsAsync(int id);
}
