using SistemaControlCalidad.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Agrega servicios al contenedor
builder.Services.AddControllersWithViews();

// Repositorio en memoria como Singleton (persiste datos durante la ejecución)
builder.Services.AddSingleton<ICalidadRepository, CalidadRepository>();

var app = builder.Build();

// Configura el pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calidad}/{action=Index}/{id?}");

app.Run();
