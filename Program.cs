using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Portafolio.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddTransient<IRepositorioProyectos, RepositorioProyectos>(); //  Serivcio transitorio. Son otros Scoped Delimitado tiempo de vida delimitado por una petición http y singuelton unico, el servicio que vive todo el tiempo.
// para usar cualquiera de los tres tipos de servicios, depende del tiempo de vida que tenga el dato.
//builder.Services.AddTransient<ServicioTransitorio>();
//builder.Services.AddScoped<ServicioDelimitado>();
//builder.Services.AddSingleton<ServicioUnico>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}") 
    .WithStaticAssets();


app.Run();
