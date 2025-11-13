using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddResponseCaching();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();

    });
});


var app = builder.Build();

app.UseResponseCaching();

app.UseCors();

app.MapGet("/api/productlist", (HttpContext ctx) =>
{
    ctx.Response.GetTypedHeaders().CacheControl = new()
    {
        Public = true,
        MaxAge = TimeSpan.FromSeconds(60)
    };
    var products = new[]
{

        new {
            Id = 1,
            Name = "Laptop",
            Price = 1200.50m,
            Stock = 25,
            Category = new {Id = 101, Name = "Electronics"}
            },

        new {
             Id = 2,
             Name = "Headphones",
             Price = 50.00m,
             Stock = 100,
             Category = new {Id = 102, Name = "Accessories"}
            }

    };
    return Results.Ok(products);
});

app.Run();