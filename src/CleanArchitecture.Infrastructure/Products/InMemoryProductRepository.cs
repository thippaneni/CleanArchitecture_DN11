using System.Collections.Concurrent;
using CleanArchitecture.Application.Products;
using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Infrastructure.Products;

public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly ConcurrentDictionary<Guid, Product> products = new();

    public Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!products.TryAdd(product.Id, product))
        {
            throw new InvalidOperationException($"Product {product.Id} already exists.");
        }

        return Task.CompletedTask;
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        products.TryGetValue(id, out var product);
        return Task.FromResult(product);
    }

    public Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<Product> result = products.Values
            .OrderBy(product => product.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        return Task.FromResult(result);
    }
}
