namespace Productmaniemeng.Models;

public class Product
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public double Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Stock { get; set; }

    // Constructor vacío (útil para serialización y creación flexible)
    public Product() { }

    // Constructor con parámetros para inicializar objetos rápidamente
    public Product(int id, string title, double price, string description, int stock)
    {
        Id = id;
        Title = title;
        Price = price;
        Description = description;
        Stock = stock;
    }

    // Polimorfismo: Sobrescritura de ToString() para formatear la salida en consola
    public override string ToString()
    {
        return $"[{Id}] {Title} | Precio: ${Price:F2} | Stock: {Stock} | Detalle: {Description}";
    }
}