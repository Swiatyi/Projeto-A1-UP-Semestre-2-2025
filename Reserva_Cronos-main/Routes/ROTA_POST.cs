using CronosReserva.Models;

namespace CronosReserva.Routes; // Namespace que organiza as rotas

public static class ROTA_POST // Classe estática para a rota de criação (POST)
{
    public static void MapPostRoutes(this WebApplication app)
    {
        app.MapPost("/reservas", (Reserva nova) => // Rota para criar uma nova reserva
        {
            nova.Id = Database.Reservas.Count + 1; // Incrementa na hora de adicionar o ID
            Database.Reservas.Add(nova); // Adiciona a nova reserva na lista
            return Results.Created($"/reservas/{nova.Id}", nova); // Retorna 201 (que criou um novo recurso com sucesso) com a localização da nova reserva
        });
    }
}