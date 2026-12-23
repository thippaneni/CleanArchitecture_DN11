namespace CleanArchitecture.Application.Products;

public sealed class GetProductHandler(IProductRepository products)
{
    public async Task<ProductResponse?> HandleAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(id, cancellationToken);
        return product is null ? null : ProductResponse.From(product);
    }
}
