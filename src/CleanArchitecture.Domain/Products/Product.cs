namespace CleanArchitecture.Domain.Products;

public sealed class Product
{
    private Product(Guid id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    public Guid Id { get; }

    public string Name { get; }

    public decimal Price { get; }

    public static Product Create(string name, decimal price)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var normalizedName = name.Trim();
        if (normalizedName.Length > 120)
        {
            throw new ArgumentException("Product name must be 120 characters or fewer.", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Product price must be greater than zero.");
        }

        return new Product(Guid.NewGuid(), normalizedName, decimal.Round(price, 2));
    }
}
