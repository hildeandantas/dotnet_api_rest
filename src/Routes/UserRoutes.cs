using App.Models;

public static class UserRouter
{
    public static void UserRoutes(this WebApplication app)
    {
        var route = app.MapGroup("/user");

        route.MapGet("/test", () => new { message = "User Route Test" });

        route.MapGet("/", () =>
        {


        });

        route.MapPost("/create", async (UserRequest request, AppDbContext context) =>
        {
            var user = new UserModel(request.name, request.surName, request.email, request.password, request.isAdmin);
            await context.AddAsync(user);
            await context.SaveChangesAsync();
            return user;
        });
    }
};