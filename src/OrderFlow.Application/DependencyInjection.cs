using Microsoft.Extensions.DependencyInjection;

using OrderFlow.Application.Catalog.Categories;

namespace OrderFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();

        return services;
    }
}
