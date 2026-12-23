using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.Products;

public sealed record ProductResponse(Guid Id, string Name, decimal Price)
{
    public static ProductResponse From(Product product) =>
        new(product.Id, product.Name, product.Price);
}
