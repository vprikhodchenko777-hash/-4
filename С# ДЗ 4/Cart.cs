namespace Shop;

internal class Cart
{
    private int itemsCount;
    private decimal total;

    public void Add(Product product, int quantity)
    {
        decimal sum = product.Sell(quantity);

        this.itemsCount += quantity;
        this.total += sum;
    }

    public decimal GetTotal() => this.total;

    public void PrintInfo()
    {
        Console.WriteLine($"В корзине {this.itemsCount} шт. на {this.total} грн");
    }
}