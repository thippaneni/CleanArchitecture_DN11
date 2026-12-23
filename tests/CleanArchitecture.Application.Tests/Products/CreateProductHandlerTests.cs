using CleanArchitecture.Application.Products;
using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.Tests.Products;

public sealed class CreateProductHandlerTests
{
    [Fact]
    public async Task HandleAsync_CreatesProductAndStoresIt()
    {
        var repository = new FakeProductRepository();
        var handler = new CreateProductHandler(repository);

        var result = await handler.HandleAsync(
            new CreateProductCommand("  Mechanical Keyboard  ", 89.99m),
            CancellationToken.None);

        Assert.Equal("Mechanical Keyboard", result.Name);
        Assert.Equal(89.99m, result.Price);
        Assert.Equal(result.Id, repository.StoredProduct?.Id);
    }

    [Theory]
    [InlineData("", 10)]
    [InlineData("Keyboard", 0)]
    [InlineData("Keyboard", -1)]
    public async Task HandleAsync_RejectsInvalidProduct(string name, decimal price)
    {
        var repository = new FakeProductRepository();
        var handler = new CreateProductHandler(repository);

        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            handler.HandleAsync(new CreateProductCommand(name, price), CancellationToken.None));

        Assert.Null(repository.StoredProduct);
    }

    private sealed class FakeProductRepository : IProductRepository
    {
        public Product? StoredProduct { get; private set; }

        public Task AddAsync(Product product, CancellationToken cancellationToken)
        {
            StoredProduct = product;
            return Task.CompletedTask;
        }

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(StoredProduct?.Id == id ? StoredProduct : null);

        public Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken)
        {
            IReadOnlyList<Product> products = StoredProduct is null ? [] : [StoredProduct];
            return Task.FromResult(products);
        }
    }
}
