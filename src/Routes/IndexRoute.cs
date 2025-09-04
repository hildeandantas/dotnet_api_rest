using System.Security.Cryptography.X509Certificates;

namespace IndexRuoute.Routes;

public static class IndexRoute
{
    public static void IndexRoutes(this WebApplication app)
    {
        app.MapGet(pattern: "/", handler: () => new { Message = "Hello World!" });
    }
}