namespace Shop;

internal class Product
{
    private string name;
    private decimal price;
    private int stock;

    public Product(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Название товара не может быть пустым", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price), "Цена должна быть больше 0");
        }

        this.name = name;
        this.price = price;
        this.stock = stock;
    }

    public string GetName() => this.name;
    public int GetStock() => this.stock;

    public decimal Sell(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity), "Количество должно быть больше 0");
        }

        if (quantity > this.stock)
        {
            throw new InvalidOperationException(
                $"Недостаточно «{this.name}» на складе: есть {this.stock}, нужно {quantity}");
        }

        this.stock -= quantity;

        return this.price * quantity;
    }
}