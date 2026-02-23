using Microsoft.EntityFrameworkCore;
using SistemaGastos.Data;

var builder = WebApplication.CreateBuilder(args);

// Configuración de la base de datos SQLite
builder.Services.AddDbContext<Contexto>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CadenaGastos")));

builder.Services.AddRazorPages();

var app = builder.Build();

// //comentarios: Crear un scope para obtener el DbContext y asegurarnos de que la base de datos y
// //comentarios: las tablas existan cuando se inicie la aplicación. Esto evita el error
// //comentarios: "no such table: Gastos" en entornos de desarrollo si no has aplicado migraciones.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<Contexto>();
    // //comentarios: EnsureCreated crea la BD y las tablas según el modelo EF si no existen.
    // //comentarios: Para producción usa migraciones y Database.Migrate().
    context.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting(); 
app.UseAuthorization();
app.MapRazorPages();

app.Run();