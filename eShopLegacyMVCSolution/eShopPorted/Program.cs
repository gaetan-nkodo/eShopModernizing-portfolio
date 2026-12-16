using Autofac;
using Autofac.Extensions.DependencyInjection;
using eShopPorted;
using eShopPorted.Models;
using eShopPorted.Modules;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
_ = AppInfo.StartTime;

builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_1;
});

bool useMockData = builder.Configuration.GetValue<bool>("UseMockData");
if (!useMockData)
{
    string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    builder.Services.AddDbContext<CatalogDBContext>(options => options.UseSqlServer(connectionString));
}

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container =>
    container.RegisterModule(new ApplicationModule(useMockData)));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.MapControllerRoute(name: "default", pattern: "{controller=Catalog}/{action=Index}/{id?}");

app.Run();

public partial class Program { }