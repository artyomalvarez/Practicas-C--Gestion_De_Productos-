# 📖 MANUAL UNIVERSAL DE DESARROLLO EN C# (GUÍA MAESTRA DE 8 HORAS)

> **Propósito:** Esta es tu guía de referencia rápida y protocolo de emergencia para cualquier prueba técnica o examen de desempeño en C#. Si en el examen te piden gestionar *Productos, Empleados, Vehículos, Pacientes o Libros*, **la receta es 100% la misma**.

---

## 🚀 0. Inicialización desde Terminal (Minuto 0 al 15)

Cuando tengas tu carpeta vacía de examen, abre la terminal y ejecuta estos comandos exactos en orden:

```bash
# 1. Inicializar Git y crear el .gitignore oficial de .NET
git init
dotnet new gitignore

# 2. Crear la Solución (.sln) y el Proyecto de Consola (.csproj)
# (Reemplaza 'Inventory' por el nombre del tema de tu examen)
dotnet new sln -n InventorySystem
dotnet new console -n InventoryApp

# 3. Vincular el proyecto de consola a la solución
dotnet sln add InventoryApp/InventoryApp.csproj

# 4. Crear las 4 carpetas de la arquitectura
mkdir -p InventoryApp/Models/Exceptions
mkdir -p InventoryApp/Repositories
mkdir -p InventoryApp/Services
mkdir -p InventoryApp/UI

# 5. Primer Commit de Git (¡Demuestra profesionalismo desde el inicio!)
git add .
git commit -m "feat: inicializacion de solucion y estructura de 4 capas"
```

> [!NOTE]
> ### ✍️ Primeros Archivos de Código a Crear (Paso a Paso)
>
> Apenas termines los comandos de terminal, crea estos 2 archivos en `Models/`:
>
> **1. `Models/Product.cs` (Entidad principal con POO):**
> ```csharp
> namespace InventoryApp.Models;
> 
> public class Product
> {
>     // 1. Atributos con encapsulamiento
>     public int Id { get; set; }
>     public string Title { get; set; } = string.Empty;
>     public double Price { get; set; }
>     public string Description { get; set; } = string.Empty;
>     public int Stock { get; set; }
> 
>     // 2. Constructor vacío
>     public Product() { }
> 
>     // 3. Constructor con parámetros
>     public Product(int id, string title, double price, string description, int stock)
>     {
>         Id = id;
>         Title = title;
>         Price = price;
>         Description = description;
>         Stock = stock;
>     }
> 
>     // 4. Polimorfismo para formatear la salida en consola
>     public override string ToString()
>     {
>         return $"[{Id}] {Title} | ${Price:F2} | Stock: {Stock} | {Description}";
>     }
> }
> ```
>
> **2. `Models/Exceptions/ProductNotFoundException.cs` (Herencia de POO):**
> ```csharp
> namespace InventoryApp.Models.Exceptions;
> 
> // Hereda de Exception para crear una excepción específica del dominio
> public class ProductNotFoundException : Exception
> {
>     public ProductNotFoundException(string message) : base(message) { }
> }
> ```

---

## 🧠 1. La Fórmula Mental: ¿Cómo pensar ante cualquier enunciado?

Cuando leas el enunciado del profesor, hazte estas **4 preguntas en orden**:

1. **¿Cuál es la entidad principal?** *(Ejemplo: `Product`, `Employee`, `Vehicle`, `Book`)*.
2. **¿Qué atributos tiene?** *(Ej: `Id`, `Name`/`Title`, `Price`/`Salary`, `Category`, `Stock`)*.
3. **¿Cuáles son las reglas de validación?** *(Ej: texto no vacío, números positivos, stock no negativo, IDs únicos)*.
4. **¿Qué reportes o filtros piden?** *(Ej: buscar por nombre, elementos con valor crítico, promedio o sumatoria)* ➔ **Esto es LINQ**.

---

## 🏛️ 2. Arquitectura Universal en 4 Capas

Crea siempre esta estructura de carpetas exacta:

```text
NombreDelProyecto/
│
├── Models/
│   ├── [Entidad].cs                      --> Molde de datos, propiedades y ToString() (POO)
│   └── Exceptions/
│       └── [Entidad]NotFoundException.cs --> Excepción personalizada (Herencia)
│
├── Repositories/
│   ├── I[Entidad]Repository.cs           --> Contrato de acceso a datos (Abstracción)
│   └── [Entidad]Repository.cs            --> Lista en memoria/archivo + CRUD primitivo + Async
│
├── Services/
│   ├── I[Entidad]Service.cs              --> Contrato de lógica de negocio
│   └── [Entidad]Service.cs               --> Validaciones (throw) + LINQ + Inyección del Repo
│
├── UI/
│   └── Menu.cs                           --> Bucle interactivo + try/catch + await
│
└── Program.cs                            --> Inyección de dependencias (4 líneas)
```

---

## 🗺️ 3. Diagrama Universal UML

```mermaid
classDiagram
    %% Capa 1: Modelo y Excepción
    class Entidad {
        +int Id
        +string Nombre
        +double Valor
        +int Cantidad
        +Entidad(int id, string nombre, double valor, int cantidad)
        +override ToString() string
    }

    class EntidadNotFoundException {
        +EntidadNotFoundException(string message)
    }
    Exception <|-- EntidadNotFoundException

    %% Capa 2: Repositorio
    class IEntidadRepository {
        <<interface>>
        +GetAllAsync() Task~IEnumerable~Entidad~~
        +GetByIdAsync(int id) Task~Entidad?~
        +AddAsync(Entidad item) Task
        +UpdateAsync(Entidad item) Task
        +DeleteAsync(int id) Task~bool~
        +ExistsAsync(int id) Task~bool~
    }

    class EntidadRepository {
        -List~Entidad~ _items
        +GetAllAsync() Task~IEnumerable~Entidad~~
        +GetByIdAsync(int id) Task~Entidad?~
        +AddAsync(Entidad item) Task
        +UpdateAsync(Entidad item) Task
        +DeleteAsync(int id) Task~bool~
        +ExistsAsync(int id) Task~bool~
    }
    IEntidadRepository <|.. EntidadRepository
    EntidadRepository o-- Entidad

    %% Capa 3: Servicio
    class IEntidadService {
        <<interface>>
        +GetAllAsync() Task~IEnumerable~Entidad~~
        +GetByIdAsync(int id) Task~Entidad~
        +RegisterAsync(Entidad item) Task
        +UpdateAsync(Entidad item) Task
        +DeleteAsync(int id) Task
        +FilterByConditionAsync() Task~IEnumerable~Entidad~~
        +CalculateMetricAsync() Task~double~
    }

    class EntidadService {
        -IEntidadRepository _repository
        +EntidadService(IEntidadRepository repository)
        +GetAllAsync() Task~IEnumerable~Entidad~~
        +GetByIdAsync(int id) Task~Entidad~
        +RegisterAsync(Entidad item) Task
        +UpdateAsync(Entidad item) Task
        +DeleteAsync(int id) Task
        +FilterByConditionAsync() Task~IEnumerable~Entidad~~
        +CalculateMetricAsync() Task~double~
    }
    IEntidadService <|.. EntidadService
    EntidadService o-- IEntidadRepository

    %% Capa 4: UI y Arranque
    class Menu {
        -IEntidadService _service
        +Menu(IEntidadService service)
        +StartAsync() Task
    }
    Menu o-- IEntidadService

    class Program {
        +static async Task Main()
    }
    Program ..> EntidadRepository : Instancia
    Program ..> EntidadService : Inyecta
    Program ..> Menu : Inyecta e Inicia
```

---

## ⏱️ 4. Cronograma Paso a Paso para las 8 Horas

Sigue esta secuencia estricta para no quedarte en blanco:

```
[ Min 00 - 30 ]  ──> Paso 0: Identificar entidad, crear carpetas y dibujar UML.
[ Min 30 - 75 ]  ──> Paso 1: Models/ (Crear la clase y la excepción personalizada).
[ Min 75 - 150 ] ──> Paso 2: Repositories/ (Crear interfaz IRepository e implementar Repository con datos semilla).
[ Min 150 - 250 ]──> Paso 3: Services/ (Crear interfaz IService, inyectar repo, validaciones con throw y LINQ).
[ Min 250 - 350 ]──> Paso 4: UI/ (Crear Menu.cs con switch-case, try/catch y await).
[ Min 350 - 420 ]──> Paso 5: Program.cs (Conectar las 4 capas y probar flujos).
[ Min 420 - 480 ]──> Paso 6: Limpieza de código, pruebas de errores y repaso de sustentación.
```

---

## 📋 5. Plantillas Universales de Código (Copia y Adapta)

### 🔹 Plantilla 1: `Models/Product.cs` (POO - Encapsulamiento y Polimorfismo)
```csharp
namespace NombreProyecto.Models;

public class Product
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public double Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Stock { get; set; }

    public Product() { }

    public Product(int id, string title, double price, string description, int stock)
    {
        Id = id;
        Title = title;
        Price = price;
        Description = description;
        Stock = stock;
    }

    // Polimorfismo
    public override string ToString()
    {
        return $"[{Id}] {Title} | Precio: ${Price:F2} | Stock: {Stock} | Detalle: {Description}";
    }
}
```

### 🔹 Plantilla 2: `Models/Exceptions/ProductNotFoundException.cs` (POO - Herencia)
```csharp
namespace NombreProyecto.Models.Exceptions;

public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(string message) : base(message) { }
}
```

### 🔹 Plantilla 3: `Repositories/IProductRepository.cs` y `ProductRepository.cs` (Abstracción y Async)
```csharp
// IProductRepository.cs
using NombreProyecto.Models;
namespace NombreProyecto.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}

// ProductRepository.cs
namespace NombreProyecto.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();

    public ProductRepository()
    {
        // Semilla de prueba
        _products.Add(new Product(1, "Item A", 100.0, "Descripción A", 10));
        _products.Add(new Product(2, "Item B", 50.0, "Descripción B", 3));
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        await Task.Delay(50);
        return _products;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        await Task.Delay(50);
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public async Task AddAsync(Product product)
    {
        await Task.Delay(50);
        _products.Add(product);
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        await Task.Delay(50);
        var existing = _products.FirstOrDefault(p => p.Id == product.Id);
        if (existing == null) return false;
        existing.Title = product.Title;
        existing.Price = product.Price;
        existing.Description = product.Description;
        existing.Stock = product.Stock;
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await Task.Delay(50);
        var existing = _products.FirstOrDefault(p => p.Id == id);
        if (existing == null) return false;
        _products.Remove(existing);
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        await Task.Delay(30);
        return _products.Any(p => p.Id == id);
    }
}
```

### 🔹 Plantilla 4: `Services/ProductService.cs` (Validaciones, Excepciones y LINQ)
```csharp
using NombreProyecto.Models;
using NombreProyecto.Models.Exceptions;
using NombreProyecto.Repositories;

namespace NombreProyecto.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync() => await _repository.GetAllAsync();

    public async Task<Product> GetProductByIdAsync(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor a 0.");
        var item = await _repository.GetByIdAsync(id);
        if (item == null) throw new ProductNotFoundException($"No existe el registro con ID {id}.");
        return item;
    }

    public async Task RegisterProductAsync(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Title))
            throw new ArgumentException("El título no puede estar vacío.");
        if (product.Price <= 0)
            throw new ArgumentException("El precio debe ser mayor a 0.");
        if (product.Stock < 0)
            throw new ArgumentException("El stock no puede ser negativo.");

        if (product.Id == 0)
        {
            var all = await _repository.GetAllAsync();
            product.Id = all.Any() ? all.Max(p => p.Id) + 1 : 1; // LINQ Max y Any
        }
        await _repository.AddAsync(product);
    }

    public async Task UpdateProductAsync(Product product)
    {
        if (product.Id <= 0) throw new ArgumentException("ID inválido.");
        bool updated = await _repository.UpdateAsync(product);
        if (!updated) throw new ProductNotFoundException($"No existe el producto {product.Id}.");
    }

    public async Task RemoveProductAsync(int id)
    {
        if (id <= 0) throw new ArgumentException("ID inválido.");
        bool deleted = await _repository.DeleteAsync(id);
        if (!deleted) throw new ProductNotFoundException($"No existe el producto {id}.");
    }

    // LINQ: Filtro
    public async Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold)
    {
        var all = await _repository.GetAllAsync();
        return all.Where(p => p.Stock <= threshold).OrderBy(p => p.Stock);
    }

    // LINQ: Búsqueda
    public async Task<IEnumerable<Product>> SearchByTitleAsync(string query)
    {
        var all = await _repository.GetAllAsync();
        return all.Where(p => p.Title.Contains(query, StringComparison.OrdinalIgnoreCase));
    }

    // LINQ: Métrica acumulada
    public async Task<double> GetTotalInventoryValueAsync()
    {
        var all = await _repository.GetAllAsync();
        return all.Sum(p => p.Price * p.Stock);
    }
}
```

### 🔹 Plantilla 5: `Program.cs` (Ensamblaje en 4 líneas)
```csharp
using NombreProyecto.Repositories;
using NombreProyecto.Services;
using NombreProyecto.UI;

IProductRepository repository = new ProductRepository();
IProductService service = new ProductService(repository);
Menu menu = new Menu(service);

await menu.StartAsync();
```

---

## 🚨 6. Botón de Emergencia: ¿Qué hacer si te bloqueas?

| Síntoma de Bloqueo | ¿Qué está pasando? | Solución Rápida |
| :--- | :--- | :--- |
| **"No sé por dónde empezar"** | Quieres hacer la UI antes del modelo. | Deténte. Ve a `Models/` y escribe únicamente la clase entidad con sus propiedades. |
| **"Error rojo: No se encuentra el tipo..."** | Falta la referencia de namespace. | Agrega el `using NombreProyecto.Models;` o `using NombreProyecto.Repositories;` arriba del archivo. |
| **"La consola se cierra inmediatamente"** | Te faltó el `await` o un `Console.ReadLine()`. | Asegúrate de tener `await menu.StartAsync();` en `Program.cs`. |
| **"El profesor me pregunta por qué creé tantas carpetas"** | Quiere evaluar tu conocimiento de arquitectura. | *"Por Separación de Responsabilidades e Inversión de Dependencias (SOLID), para que la UI no conozca la persistencia y sea testeable."* |

---

## 🛠️ Comandos de Terminal
```bash
# Compilar
dotnet build

# Ejecutar
dotnet run --project Productmaniemeng/Productmaniemeng.csproj
```


