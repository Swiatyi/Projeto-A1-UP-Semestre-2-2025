using CronosReserva.Models; 

namespace CronosReserva.Routes; // Namespace que organiza as rotas

public static class ROTA_DELETE // Classe estática para a rota de exclusão (DELETE)
{
    public static void MapDeleteRoutes(this WebApplication app) 
    {
        List<Reserva> reservas = new List<Reserva>(); // Lista local (não é para a exclusão, apenas declarada)

        app.MapDelete("/reservas/{id}", (int id) => // Rota DELETE para excluir uma reserva pelo ID
        {
            var reservas = Database.Reservas; // Obtém a lista de reservas armazenada no "banco" em memória (classe database)

            var refItem = reservas.FirstOrDefault(r => r.Id == id); // Procura a reserva pelo ID
            if (refItem is null)
                return Results.NotFound("Reserva não encontrada."); // Retorna erro 404 (pq não encontrou a reserva)

            reservas.Remove(refItem); // Remove reserva
            return Results.NoContent(); // Retorna 204 (sucesso)
        });
    }
}