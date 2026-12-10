namespace StoreFlow.Library.Shared.Attributes
{
    /* This is so we can Route the various API calls correctly,
     * services as an interface so we can use [HttpGet("api/[entity]/method")] etc.
     */
    [AttributeUsage(AttributeTargets.Interface)]
    public sealed class ApiRouteAttribute : Attribute
    {
        public string Route { get; }
        public ApiRouteAttribute(string route) => Route = route.Trim('/');
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class HttpGetAttribute : Attribute
    {
        public string? Template { get; }
        public HttpGetAttribute(string? template = null) => Template = template?.Trim('/');
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class HttpPostAttribute : Attribute
    {
        public string? Template { get; }
        public HttpPostAttribute(string? template = null) => Template = template?.Trim('/');
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class HttpPutAttribute : Attribute
    {
        public string? Template { get; }
        public HttpPutAttribute(string? template = null) => Template = template?.Trim('/');
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class HttpDeleteAttribute : Attribute
    {
        public string? Template { get; }
        public HttpDeleteAttribute(string? template = null) => Template = template?.Trim('/');
    }
}
