using Microsoft.EntityFrameworkCore;
using PlatformService.Data;
using PlatformService.SyncDataServices.Http;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuration de la DB selon l'environnement
// ----------------------
if (builder.Environment.IsDevelopment())
{
    // En dev / test, on utilise InMemory
    builder.Services.AddDbContext<AppDbContext>(opt =>
        opt.UseInMemoryDatabase("InMem"));
    Console.WriteLine("--> Using InMemory Database");
}
else
{
    // En prod, on utilise SQL Server
    builder.Services.AddDbContext<AppDbContext>(opt =>
        opt.UseSqlServer(builder.Configuration.GetConnectionString("PlatformsConn")));
    Console.WriteLine("--> Using SQL Server Database");
}

builder.Services.AddScoped<IPlatformRepo, PlatformRepo>();
    // À chaque fois qu'on me demande un IPlatformRepo, je vais fournir un PlatformRepo
    // L’interface permet de découpler le contrôleur de l’implémentation.
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
// Va chercher toutes les classes qui héritent de Profile dans le projet
builder.Services.AddHttpClient<ICommandDataClient, HttpCommandDataClient>();


// Juste pour log l'URL de CommandService
Console.WriteLine($"--> CommandService Endpoint {builder.Configuration["CommandService"]}");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
PrepDb.PrepPopulation(app, app.Environment.IsProduction());
app.Run();
