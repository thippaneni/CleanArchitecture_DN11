using CleanArchitecture.Application.Products;

namespace CleanArchitecture.Api.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/", async (
            ListProductsHandler handler,
            CancellationToken cancellationToken) =>
        {
            var products = await handler.HandleAsync(cancellationToken);
            return TypedResults.Ok(products);
        })
        .WithName("ListProducts")
        .WithSummary("List products")
        .WithDescription("Returns every product currently stored in the repository.")
        .Produces<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", async Task<IResult> (
            Guid id,
            GetProductHandler handler,
            CancellationToken cancellationToken) =>
        {
            var product = await handler.HandleAsync(id, cancellationToken);
            return product is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(product);
        })
        .WithName("GetProduct")
        .WithSummary("Get one product by ID")
        .WithDescription("Returns a product when a product with the supplied ID exists.")
        .Produces<ProductResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", async Task<IResult> (
            CreateProductRequest request,
            CreateProductHandler handler,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 120)
            {
                return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(request.Name)] = ["Name is required and must be 120 characters or fewer."],
                });
            }

            if (request.Price <= 0)
            {
                return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(request.Price)] = ["Price must be greater than zero."],
                });
            }

            var product = await handler.HandleAsync(
                new CreateProductCommand(request.Name, request.Price),
                cancellationToken);

            return TypedResults.Created($"/api/products/{product.Id}", product);
        })
        .WithName("CreateProduct")
        .WithSummary("Create a product")
        .WithDescription("Creates a product with a name and a price greater than zero.")
        .Accepts<CreateProductRequest>("application/json")
        .Produces<ProductResponse>(StatusCodes.Status201Created)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        return group;
    }

    public sealed record CreateProductRequest(string Name, decimal Price);
}
