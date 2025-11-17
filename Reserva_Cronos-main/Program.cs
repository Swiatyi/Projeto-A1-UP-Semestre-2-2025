using CronosReserva.Models;
using CronosReserva.Routes;

var builder = WebApplication.CreateBuilder(args);

// Adiciona CORS para permitir requisições do frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Habilita o CORS
app.UseCors("PermitirTudo");

// Serve arquivos estáticos (HTML, CSS, JS, imagens)
app.UseStaticFiles();

// Inicializa o banco de dados
Database.Dados();

// Mapeia as rotas da API
app.MapGetRoutes();
app.MapDeleteRoutes();
app.MapPostRoutes();
app.MapPutRoutes();

app.Run();