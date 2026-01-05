using FoodHub.Web.Components;
using FoodHub.Shared.Services;
using FoodHub.Web.Services;
using FoodHub.Shared.Controller;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var connectionString = builder.Configuration.GetConnectionString("MariaDbConnection");
builder.Services.AddSingleton(new FoodHub.Shared.Controller.MariaDbService(connectionString));
var connectionstring = builder.Configuration.GetConnectionString("MariaDbConnection");
builder.Services.AddSingleton(new FoodHub.Shared.Controller.CustomerDb(connectionstring));
builder.Services.AddSingleton(new FoodHub.Shared.Controller.OrderManagement(connectionstring));
builder.Services.AddSingleton(new FoodHub.Shared.Controller.salesController(connectionstring));
builder.Services.AddSingleton(new FoodHub.Shared.Controller.orderDetailscontroller(connectionstring));
// Add device-specific services used by the FoodHub.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(FoodHub.Shared._Imports).Assembly);

app.Run();
