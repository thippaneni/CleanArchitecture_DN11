# Clean Architecture with .NET 11

Companion sample for the OvertimeTechie article **Building Clean Architecture with .NET 11**.

Companion article: [Building Clean Architecture with .NET 11](https://overtimetechie.com/posts/building-clean-architecture-dotnet-11/).

## Requirements

- .NET 11 SDK
- Docker Desktop or another compatible container runtime (optional, for the container walkthrough)

## Run locally

From this directory:

```powershell
dotnet restore CleanArchitecture.slnx
dotnet run --project src/CleanArchitecture.Api
```

The API uses an in-memory repository for this focused architecture example. In Development, the interactive API documentation is available at `/scalar/v1` and the OpenAPI document at `/openapi/v1.json`; `/health` is the health endpoint. The API listens at the URL printed by `dotnet run`.

Create a product:

```http
POST /api/products/
Content-Type: application/json

{
  "name": "Mechanical Keyboard",
  "price": 89.99
}
```

List products with `GET /api/products/` or retrieve a product using the ID returned by the create request.

## API reference

The interactive API documentation is available in Development at `/scalar/v1`. The underlying OpenAPI document is at `/openapi/v1.json`. Endpoint summaries and response metadata are exposed in both.

| Method | Path | Success response | Errors |
| --- | --- | --- | --- |
| `GET` | `/api/products/` | `200 OK` with a product array | None |
| `GET` | `/api/products/{id}` | `200 OK` with a product | `404 Not Found` |
| `POST` | `/api/products/` | `201 Created` with the created product | `400 Bad Request` for invalid name or price |

Product objects contain:

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Mechanical Keyboard",
  "price": 89.99
}
```

Create requests require a non-empty name of at most 120 characters and a price greater than zero:

```json
{
  "name": "Mechanical Keyboard",
  "price": 89.99
}
```

## Project boundaries

- `src/CleanArchitecture.Domain` owns the Product entity and its invariants. It has no project dependencies.
- `src/CleanArchitecture.Application` owns product use cases and the `IProductRepository` port. It depends on Domain.
- `src/CleanArchitecture.Infrastructure` implements that port with a thread-safe in-memory adapter. It depends inward on Application and Domain.
- `src/CleanArchitecture.Api` hosts HTTP endpoints and composes the other projects.
- `tests/CleanArchitecture.Application.Tests` checks the create-product use case with a fake repository.

The in-memory repository is intentionally a teaching adapter. State is lost when the process restarts and is not shared across tasks. Replace it with a durable adapter and integration tests before using the API for real customer data or running more than one task.

## Test strategy

Run the application unit tests with:

```powershell
dotnet test CleanArchitecture.slnx
```

The unit tests cover creation, normalization, and invalid product input. If a database adapter is added, add integration tests against that adapter and a disposable database. Keep the domain tests independent from infrastructure.

## Container image

Build and run the sample container from this directory:

```powershell
docker build -t clean-architecture-api:local .
docker run --rm -p 8080:8080 clean-architecture-api:local
```

The container listens on port 8080 and uses the `/health` endpoint for health checks.

## AWS deployment notes

The included container can be used for a short-lived demonstration on Amazon ECS with AWS Fargate. Use an ECR image, a task definition, and an ECS service. Configure the load balancer to reach container port 8080 and health-check `/health`.

This demonstration does not provide durable storage or authentication. Do not use it for production data. Before production, add a persistent repository (for example, PostgreSQL on Amazon RDS), migrations, authentication and authorization, secrets management, and an appropriate network boundary. Set task and service scaling only after replacing the in-memory adapter.

## GitHub publication

This local sample is ready for review. Add its GitHub repository URL to the blog article and update `blog_post_source_code_mappings.txt` after the repository is published.
