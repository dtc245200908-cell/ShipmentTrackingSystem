using Microsoft.AspNetCore.Builder;
using Notification.Service;
using Notification.Service.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddHostedService<Worker>();

var app = builder.Build();

app.MapHub<ShipmentNotificationHub>("/hubs/shipments");

app.MapGet("/", () => "Shipment Notification Service is running.");

app.Run();