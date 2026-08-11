var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("Frontend");

app.MapGet("/api/orders", () =>
{
    var orders = new[]
    {
        new
        {
            id = 1,
            item = "Pizza",
            price = 350
        },
        new
        {
            id = 2,
            item = "Burger",
            price = 250
        },
        new
        {
            id = 3,
            item = "Pasta",
            price = 300
        }
    };

    return Results.Ok(orders);
});

app.Run();