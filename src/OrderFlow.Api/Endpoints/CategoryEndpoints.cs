using OrderFlow.Application.Catalog.Categories;

namespace OrderFlow.Api.Endpoints;

public static class CategoryEndpoints
{
    public static IEndpointRouteBuilder MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/categories");

        group.MapGet("/", async (ICategoryService service, CancellationToken ct) =>
        {
            var categories = await service.ListAsync(ct);
            return TypedResults.Ok(categories);
        });

        group.MapPost("/", async (CreateCategoryRequest request, ICategoryService service, CancellationToken ct) =>
        {
            var response = await service.CreateAsync(request, ct);
            return TypedResults.Created($"/categories/{response.Id}", response);
        });

        return app;
    }
}
