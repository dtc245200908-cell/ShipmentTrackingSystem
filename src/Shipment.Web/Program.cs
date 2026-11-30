
using Shipment.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký Blazor Web App.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Đăng ký HttpClient kết nối Tracking API.
builder.Services.AddHttpClient("TrackingApi", client =>
{
    var apiUrl = builder.Configuration["TrackingApi:BaseUrl"]
        ?? "http://localhost:5100";

    client.BaseAddress = new Uri(apiUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found");

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
