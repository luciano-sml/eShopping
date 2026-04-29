using MassTransit;
using MassTransit.RabbitMqTransport;
using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.EntityFrameworkCore;
using Ordering.Infrastructure.EventBus;
using Ordering.Infrastructure.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddMassTransit(x =>
{
    // 1. Add consumers (message handlers) that this microservice needs to respond to
    x.AddConsumer<PaymentCompletedConsumer>();
    x.AddConsumer<PaymentFailedConsumer>();
    // (We will define these consumer classes to handle events from Payment service)
    // 2. Configure the bus with RabbitMQ
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("rabbitmq", "/", h => {
            h.Username("guest");
            h.Password("guest");
        });
        // Configure receive endpoints for the consumers
        cfg.ReceiveEndpoint("ordering-service-events", e =>
        {
            e.ConfigureConsumer<PaymentCompletedConsumer>(context);
            e.ConfigureConsumer<PaymentFailedConsumer>(context);
        });
    });
    // 3. (Optional) Configure Outbox support with EF Core for reliability
    x.AddEntityFrameworkOutbox<OrderContext>(o =>
    {
        o.UseSqlServer();   // or whatever DB is being used
        o.UseBusOutbox();   // ensures that messages published within an EF transaction are not sent until commit
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
