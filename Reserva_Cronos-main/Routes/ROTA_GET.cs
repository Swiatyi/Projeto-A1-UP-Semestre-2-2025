using CronosReserva.Models;

namespace CronosReserva.Routes; // Namespace que organiza as rotas

public static class ROTA_GET // Classe estática para a rota de consulta, mostrar as reservas (GET)
{
    public static void MapGetRoutes(this WebApplication app)
    {
        app.MapGet("/", () => "CRONOS(API) de Reservas em funcionamento!");

        app.MapGet("/reservas", () => Database.Reservas); // Retorna todas as reservas

        app.MapGet("/reservas/{id}", (int id) => 
        {
            var reserva = Database.Reservas.FirstOrDefault(r => r.Id == id); // Procura a reserva pelo ID
            return reserva != null ? Results.Ok(reserva) // Retorna 200 com a reserva certa
            : Results.NotFound("Reserva não encontrada."); // Retorna 404 caso não seja encontrado a reserva
        });
    }
}