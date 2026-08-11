namespace FoodOrderingAPI.Models;

public class Order
{
    public int Id { get; set; }

    public string Item { get; set; } = string.Empty;

    public decimal Price { get; set; }
}
