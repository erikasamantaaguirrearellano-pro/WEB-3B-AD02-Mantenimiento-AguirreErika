using MantenimientoAutomotriz.Data;
using MantenimientoAutomotriz.Data.Repositorios;
using MantenimientoAutomotriz.Servicios;

var builder = WebApplication.CreateBuilder(args);

// MVC + mensajes de enlace de datos en español
builder.Services.AddControllersWithViews(opciones =>
{
    var mensajes = opciones.ModelBindingMessageProvider;
    mensajes.SetValueMustNotBeNullAccessor(campo => $"El campo {campo} es obligatorio.");
    mensajes.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"El valor '{valor}' no es válido para {campo}.");
    mensajes.SetValueIsInvalidAccessor(valor => $"El valor '{valor}' no es válido.");
    mensajes.SetMissingBindRequiredValueAccessor(campo => $"Falta el valor del campo {campo}.");
});

// ----- Inyección de dependencias -----
// Capa de datos
builder.Services.AddSingleton<ConexionDb>();
builder.Services.AddScoped<IVehiculoRepositorio, VehiculoRepositorio>();
builder.Services.AddScoped<ITipoMantenimientoRepositorio, TipoMantenimientoRepositorio>();
builder.Services.AddScoped<IMantenimientoRepositorio, MantenimientoRepositorio>();

// Capa de negocio
builder.Services.AddScoped<IMantenimientoServicio, MantenimientoServicio>();

var app = builder.Build();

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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
