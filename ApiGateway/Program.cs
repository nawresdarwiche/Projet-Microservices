using Ocelot.DependencyInjection;
using Ocelot.Middleware;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 🔹 Charger le fichier de configuration Ocelot.json
builder.Configuration.AddJsonFile("Ocelot.json", optional: false, reloadOnChange: true);

// 🔹 Ajouter Ocelot
builder.Services.AddOcelot();

// 🔹 Ajouter les contrôleurs (si tu veux exposer des endpoints internes)
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseOcelot();

app.MapControllers();

app.Run();
