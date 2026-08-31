namespace Productmaniemeng.Models.Exceptions;

// Herencia: Heredamos de Exception para crear una excepción específica del negocio
public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(string message) : base(message) { }
}
