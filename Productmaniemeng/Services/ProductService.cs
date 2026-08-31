using Productmaniemeng.Models;
using Productmaniemeng.Models.Exceptions;
using Productmaniemeng.Repositories;

namespace Productmaniemeng.Services;

/// <summary>
/// Capa 3: Implementación de la Lógica de Negocio.
/// Aplica validaciones, maneja excepciones de negocio y ejecuta consultas LINQ.
/// </summary>
public class ProductService : IProductService
{
    // Inversión de Dependencias: Dependemos del contrato del repositorio, no de su implementación concreta
    private readonly IProductRepository _repository;

    // Inyección por Constructor
    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    // READ ALL: Obtiene todos los productos ordenados por ID usando LINQ
    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        var products = await _repository.GetAllAsync();
        // LINQ: OrderBy para garantizar un orden ascendente por ID
        return products.OrderBy(p => p.Id);
    }

    // READ BY ID: Valida el ID y lanza excepción si no se encuentra
    public async Task<Product> GetProductByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("El ID del producto debe ser un número entero mayor a 0.");
        }

        var product = await _repository.GetByIdAsync(id);

        // Si no existe, lanzamos nuestra excepción de dominio personalizada
        if (product == null)
        {
            throw new ProductNotFoundException($"No se encontró ningún producto con el ID {id}.");
        }

        return product;
    }

    // CREATE: Aplica todas las reglas de validación de negocio antes de registrar
    public async Task RegisterProductAsync(Product product)
    {
        // 1. Validar campos no nulos ni vacíos
        if (string.IsNullOrWhiteSpace(product.Title))
        {
            throw new ArgumentException("El título del producto es obligatorio.");
        }

        if (product.Price <= 0)
        {
            throw new ArgumentException("El precio debe ser mayor a 0.");
        }

        if (product.Stock < 0)
        {
            throw new ArgumentException("El stock no puede ser un valor negativo.");
        }

        // 2. Validar que no exista un producto con el mismo ID si el ID es provisto
        if (product.Id > 0 && await _repository.ExistsAsync(product.Id))
        {
            throw new InvalidOperationException($"Ya existe un producto registrado con el ID {product.Id}.");
        }

        // 3. Si el ID es 0 o no especificado, autogeneramos el siguiente ID con LINQ
        if (product.Id == 0)
        {
            var all = await _repository.GetAllAsync();
            // LINQ: Any() para verificar si hay elementos y Max() para obtener el ID más alto
            product.Id = all.Any() ? all.Max(p => p.Id) + 1 : 1;
        }

        await _repository.AddAsync(product);
    }

    // UPDATE: Valida datos y actualiza el producto existente
    public async Task UpdateProductAsync(Product product)
    {
        if (product.Id <= 0)
        {
            throw new ArgumentException("El ID del producto a actualizar debe ser mayor a 0.");
        }

        if (string.IsNullOrWhiteSpace(product.Title))
        {
            throw new ArgumentException("El título del producto no puede estar vacío.");
        }

        if (product.Price <= 0)
        {
            throw new ArgumentException("El precio debe ser mayor a 0.");
        }

        if (product.Stock < 0)
        {
            throw new ArgumentException("El stock no puede ser negativo.");
        }

        bool updated = await _repository.UpdateAsync(product);

        if (!updated)
        {
            throw new ProductNotFoundException($"No se pudo actualizar. El producto con ID {product.Id} no existe.");
        }
    }

    // DELETE: Elimina un producto por su ID
    public async Task RemoveProductAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("El ID debe ser mayor a 0.");
        }

        bool deleted = await _repository.DeleteAsync(id);

        if (!deleted)
        {
            throw new ProductNotFoundException($"No se pudo eliminar. El producto con ID {id} no existe.");
        }
    }

    // LINQ: Filtrar productos con stock menor o igual al umbral dado
    public async Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold)
    {
        var all = await _repository.GetAllAsync();
        // LINQ: Where para filtrar por condición y OrderBy para ordenar
        return all.Where(p => p.Stock <= threshold).OrderBy(p => p.Stock);
    }

    // LINQ: Búsqueda flexible por texto en título o descripción
    public async Task<IEnumerable<Product>> SearchByTitleAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return await GetAllProductsAsync();
        }

        var all = await _repository.GetAllAsync();
        // LINQ: Where con Contains ignorando mayúsculas/minúsculas
        return all.Where(p => p.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                              p.Description.Contains(query, StringComparison.OrdinalIgnoreCase));
    }

    // LINQ: Calcular valor total monetario del inventario (Precio * Stock de cada producto)
    public async Task<double> GetTotalInventoryValueAsync()
    {
        var all = await _repository.GetAllAsync();
        // LINQ: Sum para calcular el acumulado
        return all.Sum(p => p.Price * p.Stock);
    }
}
