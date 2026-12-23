using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.Products;

public sealed record CreateProductCommand(string Name, decimal Price);

public sealed class CreateProductHandler(IProductRepository products)
{
    public async Task<ProductResponse> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = Product.Create(command.Name, command.Price);
        await products.AddAsync(product, cancellationToken);
        return ProductResponse.From(product);
    }
}
