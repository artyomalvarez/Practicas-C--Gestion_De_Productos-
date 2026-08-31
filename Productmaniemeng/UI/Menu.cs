using Productmaniemeng.Models;
using Productmaniemeng.Models.Exceptions;
using Productmaniemeng.Services;

namespace Productmaniemeng.UI;

/// <summary>
/// Capa 4: Interfaz de Usuario (Presentación en Consola).
/// Se comunica EXCLUSIVAMENTE con IProductService.
/// No conoce ni accede a IProductRepository ni a listas internas.
/// </summary>
public class Menu
{
    private readonly IProductService _service;

    public Menu(IProductService service)
    {
        _service = service;
    }

    public async Task StartAsync()
    {
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n=======================================================");
            Console.WriteLine("        📦 SISTEMA DE GESTIÓN DE INVENTARIO            ");
            Console.WriteLine("=======================================================");
            Console.WriteLine("  [1] Listar todos los productos (READ ALL)");
            Console.WriteLine("  [2] Buscar producto por ID (READ BY ID)");
            Console.WriteLine("  [3] Registrar nuevo producto (CREATE)");
            Console.WriteLine("  [4] Actualizar producto (UPDATE)");
            Console.WriteLine("  [5] Eliminar producto (DELETE)");
            Console.WriteLine("  [6] Buscar por nombre / descripción (LINQ Search)");
            Console.WriteLine("  [7] Ver productos con Stock Bajo (LINQ Filter)");
            Console.WriteLine("  [8] Ver valor total del inventario (LINQ Sum)");
            Console.WriteLine("  [0] Salir");
            Console.WriteLine("=======================================================");
            Console.Write("👉 Seleccione una opción: ");

            string? option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    await HandleListAllAsync();
                    break;
                case "2":
                    await HandleGetByIdAsync();
                    break;
                case "3":
                    await HandleCreateAsync();
                    break;
                case "4":
                    await HandleUpdateAsync();
                    break;
                case "5":
                    await HandleDeleteAsync();
                    break;
                case "6":
                    await HandleSearchAsync();
                    break;
                case "7":
                    await HandleLowStockAsync();
                    break;
                case "8":
                    await HandleTotalValueAsync();
                    break;
                case "0":
                    exit = true;
                    Console.WriteLine("\n👋 ¡Gracias por utilizar el sistema! Saliendo...");
                    break;
                default:
                    Console.WriteLine("\n⚠️ Opción no reconocida. Por favor, digite un número del menú.");
                    break;
            }
        }
    }

    // 1. LISTAR TODOS
    private async Task HandleListAllAsync()
    {
        try
        {
            Console.WriteLine("\n⏳ Consultando inventario...");
            var products = await _service.GetAllProductsAsync();

            if (!products.Any())
            {
                Console.WriteLine("ℹ️ El inventario está vacío actualmente.");
                return;
            }

            Console.WriteLine("\n📋 --- LISTA DE PRODUCTOS REGISTRADOS ---");
            foreach (var product in products)
            {
                // Hace uso del polimorfismo ToString()
                Console.WriteLine(product);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error inesperado: {ex.Message}");
        }
    }

    // 2. BUSCAR POR ID
    private async Task HandleGetByIdAsync()
    {
        try
        {
            Console.Write("\n🔎 Ingrese el ID del producto: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("⚠️ Entrada inválida: Debe ingresar un número entero.");
                return;
            }

            var product = await _service.GetProductByIdAsync(id);
            Console.WriteLine("\n✅ Producto encontrado:");
            Console.WriteLine(product);
        }
        catch (ProductNotFoundException ex)
        {
            Console.WriteLine($"\n🔍 [Aviso]: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\n⚠️ [Validación]: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ [Error]: {ex.Message}");
        }
    }

    // 3. REGISTRAR (CREATE)
    private async Task HandleCreateAsync()
    {
        try
        {
            Console.WriteLine("\n➕ --- REGISTRAR NUEVO PRODUCTO ---");

            Console.Write("Título: ");
            string title = Console.ReadLine() ?? string.Empty;

            Console.Write("Precio: ");
            if (!double.TryParse(Console.ReadLine(), out double price))
            {
                Console.WriteLine("⚠️ El precio debe ser un número decimal válido.");
                return;
            }

            Console.Write("Descripción: ");
            string desc = Console.ReadLine() ?? string.Empty;

            Console.Write("Stock inicial: ");
            if (!int.TryParse(Console.ReadLine(), out int stock))
            {
                Console.WriteLine("⚠️ El stock debe ser un número entero.");
                return;
            }

            var newProduct = new Product(0, title, price, desc, stock);

            await _service.RegisterProductAsync(newProduct);
            Console.WriteLine($"\n✅ ¡Producto '{title}' registrado con éxito! (ID asignado: {newProduct.Id})");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\n⚠️ [Validación]: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\n🚫 [Regla de Negocio]: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ [Error]: {ex.Message}");
        }
    }

    // 4. ACTUALIZAR (UPDATE)
    private async Task HandleUpdateAsync()
    {
        try
        {
            Console.WriteLine("\n✏️ --- ACTUALIZAR PRODUCTO ---");
            Console.Write("Ingrese el ID del producto que desea modificar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("⚠️ Debe ingresar un número entero.");
                return;
            }

            // Verificamos primero si existe para mostrar los datos actuales
            var existing = await _service.GetProductByIdAsync(id);
            Console.WriteLine($"\nDatos actuales: {existing}");

            Console.Write($"Nuevo Título (Enter para mantener '{existing.Title}'): ");
            string titleInput = Console.ReadLine() ?? "";
            string finalTitle = string.IsNullOrWhiteSpace(titleInput) ? existing.Title : titleInput;

            Console.Write($"Nuevo Precio (Enter para mantener '{existing.Price}'): ");
            string priceInput = Console.ReadLine() ?? "";
            double finalPrice = string.IsNullOrWhiteSpace(priceInput) ? existing.Price : double.Parse(priceInput);

            Console.Write($"Nueva Descripción (Enter para mantener '{existing.Description}'): ");
            string descInput = Console.ReadLine() ?? "";
            string finalDesc = string.IsNullOrWhiteSpace(descInput) ? existing.Description : descInput;

            Console.Write($"Nuevo Stock (Enter para mantener '{existing.Stock}'): ");
            string stockInput = Console.ReadLine() ?? "";
            int finalStock = string.IsNullOrWhiteSpace(stockInput) ? existing.Stock : int.Parse(stockInput);

            var updatedProduct = new Product(id, finalTitle, finalPrice, finalDesc, finalStock);
            await _service.UpdateProductAsync(updatedProduct);

            Console.WriteLine("\n✅ ¡Producto actualizado con éxito!");
        }
        catch (ProductNotFoundException ex)
        {
            Console.WriteLine($"\n🔍 [Aviso]: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\n⚠️ [Validación]: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ [Error]: {ex.Message}");
        }
    }

    // 5. ELIMINAR (DELETE)
    private async Task HandleDeleteAsync()
    {
        try
        {
            Console.WriteLine("\n🗑️ --- ELIMINAR PRODUCTO ---");
            Console.Write("Ingrese el ID del producto a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("⚠️ Debe ingresar un número entero.");
                return;
            }

            Console.Write($"¿Está seguro de eliminar el producto con ID {id}? (s/n): ");
            string? confirm = Console.ReadLine();

            if (confirm?.Trim().ToLower() == "s")
            {
                await _service.RemoveProductAsync(id);
                Console.WriteLine($"\n✅ Producto {id} eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("\n🚫 Operación cancelada por el usuario.");
            }
        }
        catch (ProductNotFoundException ex)
        {
            Console.WriteLine($"\n🔍 [Aviso]: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\n⚠️ [Validación]: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ [Error]: {ex.Message}");
        }
    }

    // 6. BUSCADOR LINQ
    private async Task HandleSearchAsync()
    {
        try
        {
            Console.Write("\n🔎 Ingrese el texto a buscar (título o descripción): ");
            string query = Console.ReadLine() ?? "";

            var results = await _service.SearchByTitleAsync(query);

            Console.WriteLine("\n📋 --- RESULTADOS DE BÚSQUEDA ---");
            if (!results.Any())
            {
                Console.WriteLine("ℹ️ No se encontraron productos que coincidan con la búsqueda.");
                return;
            }

            foreach (var p in results)
            {
                Console.WriteLine(p);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }

    // 7. STOCK BAJO LINQ
    private async Task HandleLowStockAsync()
    {
        try
        {
            Console.Write("\n📉 Ingrese el umbral de stock bajo (por defecto 5): ");
            string input = Console.ReadLine() ?? "";
            int threshold = string.IsNullOrWhiteSpace(input) ? 5 : int.Parse(input);

            var lowStock = await _service.GetLowStockProductsAsync(threshold);

            Console.WriteLine($"\n⚠️ --- PRODUCTOS CON STOCK <= {threshold} ---");
            if (!lowStock.Any())
            {
                Console.WriteLine("✅ No hay productos con stock crítico.");
                return;
            }

            foreach (var p in lowStock)
            {
                Console.WriteLine(p);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }

    // 8. TOTAL INVENTARIO LINQ
    private async Task HandleTotalValueAsync()
    {
        try
        {
            double total = await _service.GetTotalInventoryValueAsync();
            Console.WriteLine($"\n💰 --- VALOR TOTAL DEL INVENTARIO ---");
            Console.WriteLine($"Total acumulado: ${total:F2} USD");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }
}
