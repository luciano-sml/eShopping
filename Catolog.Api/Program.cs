using Catalog.Application.Handlers;
using Catalog.Application.Mappers;
using Catalog.Domain.Repositories;
using Catalog.Infrastructure.Context;
using Catalog.Infrastructure.Repositories;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddDbContext<CatalogContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CatalogDatabase")));

//DI
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile(new CatalogMappingProfile());
});
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
});
//builder.Services.AddScoped<ICatalogContext, CatalogContext>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

builder.Services.AddOpenApi();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.Authority = "https://localhost:5005"; // URL of Identity microservice
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = "https://localhost:5005", // must match Identity server's issuer
        ValidateAudience = true,
        ValidAudience = "catalog_api", // token must be intended for the Catalog API
        ValidateLifetime = true
        // (Other options like clock skew, etc., can be set as needed)
    };
    options.RequireHttpsMetadata = false; // for development, allow HTTP. In production, use true (HTTPS only).
});

builder.Services.AddAuthorization(options =>
{
    // Define a default policy that requires authenticated users
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    // (We will add specific role/claim-based policies in the next sections)
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); 
}


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
