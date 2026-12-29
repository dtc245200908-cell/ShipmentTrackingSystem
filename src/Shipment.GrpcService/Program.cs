using Microsoft.EntityFrameworkCore;
using Tracking.Application.Interfaces;
using Tracking.Infrastructure.Data;
using Tracking.Infrastructure.Repositories;
using Shipment.GrpcService.Services;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Kestrel sử dụng HTTP/2 không TLS cho gRPC.
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5264, listenOptions =>
    {
        listenOptions.Protocols =
            Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2;
    });
});

// Đọc chuỗi kết nối PostgreSQL.
var connectionString =
    builder.Configuration.GetConnectionString("TrackingDatabase")
    ?? throw new InvalidOperationException(
        "Chưa cấu hình ConnectionStrings:TrackingDatabase."
    );

// Đăng ký gRPC.
builder.Services.AddGrpc();

// Đăng ký PostgreSQL và EF Core.
builder.Services.AddDbContext<TrackingDbContext>(options =>
    options.UseNpgsql(connectionString));

// Đăng ký Repository.
builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();

var app = builder.Build();

// Kiểm tra dịch vụ.
app.MapGet("/", () => Results.Ok(new
{
    service = "Shipment.GrpcService",
    status = "running"
}));

// Đăng ký gRPC endpoint.
app.MapGrpcService<ShipmentStatusGrpcService>();

app.Run();