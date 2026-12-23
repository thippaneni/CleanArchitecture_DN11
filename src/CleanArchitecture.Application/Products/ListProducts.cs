namespace CleanArchitecture.Application.Products;

public sealed class ListProductsHandler(IProductRepository products)
{
    public async Task<IReadOnlyList<ProductResponse>> HandleAsync(
        CancellationToken cancellationToken)
    {
        var productsInCatalog = await products.ListAsync(cancellationToken);
        return productsInCatalog.Select(ProductResponse.From).ToArray();
    }
}
