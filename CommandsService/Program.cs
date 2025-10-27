using CommandsService.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Ajouter les services nécessaires
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("InMem"));
builder.Services.AddScoped<ICommandRepo, CommandRepo>();
builder.Services.AddControllers(); // Active les [ApiController]
builder.Services.AddEndpointsApiExplorer(); // Pour Swagger
builder.Services.AddSwaggerGen(); // Génère la documentation OpenAPI

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
// Va chercher toutes les classes qui héritent de Profile dans le projet

var app = builder.Build();

// Activer Swagger uniquement en environnement de développement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

// Mappe tous les contrôleurs automatiquement
app.MapControllers();

app.Run();
