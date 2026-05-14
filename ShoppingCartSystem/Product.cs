using System;

class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Brand { get; private set; }
    public string Category { get; private set; }
    public double Price { get; private set; }
    public int RemainingStock { get; private set; }

    public Product(int id, string name, string brand, string category, double price, int stock)
    {
        this.Id = id;
        this.Name = name;
        this.Brand = brand;
        this.Category = category;
        this.Price = price;
        this.RemainingStock = stock;
    }

    public void DisplayProduct()
    {
        Console.WriteLine($"{Id}. {Name} - ₱{Price} (Stock: {RemainingStock})");
    }

    public bool HasEnoughStock(int qty)
    {
        return RemainingStock >= qty;
    }

    public void DeductStock(int qty)
    {
        RemainingStock -= qty;
    }

    public void AddStock(int qty)
    {
        RemainingStock += qty;
    }

    public double GetItemTotal(int qty)
    {
        return Price * qty;
    }
}