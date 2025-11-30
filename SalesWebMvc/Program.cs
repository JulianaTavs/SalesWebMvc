using Microsoft.EntityFrameworkCore;
using SalesWebMvc.Data;
using SalesWebMvc.Models;
using SalesWebMvc.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<SalesWebMvcContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SalesWebMvcContext") ?? throw new InvalidOperationException("Connection string 'SalesWebMvcContext' not found.")));

// 1. Registrando o SellerService como Scoped
// Isso significa que uma nova instância do SellerService será criada
// a cada nova requisição (request) HTTP.
builder.Services.AddScoped<SellerService>();

builder.Services.AddScoped<SeedingService>();

builder.Services.AddScoped<DepartmentService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

using(var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // 1. OBTÉM O CONTEXTO DO BANCO DE DADOS
        var context = services.GetRequiredService<SalesWebMvcContext>();

        // 2. Aplica todas as Migrations pendentes, garantindo que o banco de dados
        // e o esquema existam ANTES de tentar ler ou escrever dados.
        context.Database.Migrate();

        // 3. EXECUTA O SERVIÇO DE SEEDING(de popular o banco de dados)
        var seeder = services.GetRequiredService<SeedingService>();
        seeder.Seed();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
        throw;
    }
   
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
