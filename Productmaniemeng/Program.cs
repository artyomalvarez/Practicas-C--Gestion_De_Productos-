using Productmaniemeng.Repositories;
using Productmaniemeng.Services;
using Productmaniemeng.UI;

// 1. Instanciamos el Repositorio (Capa 2)
IProductRepository repository = new ProductRepository();

// 2. Inyectamos el Repositorio en el Servicio (Capa 3)
IProductService service = new ProductService(repository);

// 3. Inyectamos el Servicio en la UI (Capa 4)
Menu menu = new Menu(service);

// 4. Iniciamos la aplicación de forma asíncrona
await menu.StartAsync();
