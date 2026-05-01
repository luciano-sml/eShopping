using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

/// Add IdentityServer4 services
builder.Services.AddIdentityServer(options =>
{
    options.EmitStaticAudienceClaim = true; // ensure 'aud' claim is present
})
.AddDeveloperSigningCredential() // for demo purposes; in production use a persistent key/certificate
.AddInMemoryApiScopes(new[] {
    new ApiScope("catalog_api", "Catalog API"),
    new ApiScope("ordering_api", "Ordering API"),
    new ApiScope("basket_api", "Basket API"),
    new ApiScope("shipping_api", "Shipping API")
})
.AddInMemoryClients(new[] {
    new Client {
        ClientId = "ecommerce_web_client",
        AllowedGrantTypes = GrantTypes.Code, // using OIDC code flow for a web app or Single Page App
        RedirectUris = { "https://localhost:5001/signin-oidc" }, // client app's redirect after login
        AllowedScopes = { "openid", "profile", "catalog_api", "ordering_api", "basket_api", "shipping_api" },
        RequirePkce = true,
        RequireClientSecret = false // (for a public SPA client; true for confidential clients)
    },
    new Client {
        ClientId = "ordering_service_client",
        ClientSecrets = { new Secret("P@ssw0rd".Sha256()) },
        AllowedGrantTypes = GrantTypes.ClientCredentials,
        AllowedScopes = { "catalog_api" } // allows Ordering service to call Catalog service
    }
})
.AddTestUsers(TestUsers.List); // optional: add some test users


var app = builder.Build();

app.UseIdentityServer();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
