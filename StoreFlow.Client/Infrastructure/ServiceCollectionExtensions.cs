using StoreFlow.Client.Infrastructure;
using StoreFlow.Library.Shared.Attributes;
using System.Reflection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAllApiClients(this IServiceCollection services, Action<HttpClient> configureClient)
    {
        const string clientName = "BackendApi";

        // 1. Register a named HttpClient ("BackendApi") with base settings (e.g., BaseAddress)
        // and attach a delegating handler that automatically injects the user's Bearer token on every request.
        services.AddHttpClient(clientName, configureClient)
                .AddHttpMessageHandler<BearerTokenHandler>();

        // 2. IMPORTANT !!! JWT Token Handling
        // Register dependencies needed by BearerTokenHandler to read the current HTTP context / user token.
        services.AddHttpContextAccessor();
        services.AddTransient<BearerTokenHandler>();

        // 3. Scan the Shared assembly for all interfaces marked with [ApiRoute] (e.g., ICategoryService).
        var sharedAssembly = typeof(ApiRouteAttribute).Assembly;
        var serviceInterfaces = sharedAssembly.GetTypes()
            .Where(t => t.IsInterface && t.GetCustomAttribute<ApiRouteAttribute>() != null);

        // 4. Loop through each discovered API interface and register a dynamic proxy in DI (dependency injection).
        foreach (var si in serviceInterfaces)
        {
            // Locate the static ApiClientProxy<TInterface>.Create(HttpClient) factory method via reflection.
            var createMethod = typeof(ApiClientProxy<>)
                .MakeGenericType(si)
                .GetMethod("Create", BindingFlags.Public | BindingFlags.Static)!;

            // Register the interface as Scoped: whenever a Controller/ViewModel requests it,
            // create a configured "BackendApi" HttpClient and wrap it in a dynamic proxy instance.
            services.AddScoped(si, sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                var client = factory.CreateClient(clientName);
                return createMethod.Invoke(null, new object[] { client })!;
            });
        }

        return services;
    }
}
