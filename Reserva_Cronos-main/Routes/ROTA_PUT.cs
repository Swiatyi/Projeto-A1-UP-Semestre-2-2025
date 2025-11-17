using CronosReserva.Models;

namespace CronosReserva.Routes; // Namespace que organiza as rotas

public static class ROTA_PUT // Classe estática para a rota de atualização total (PUT)
{
    public static void MapPutRoutes(this WebApplication app)
    {
        app.MapPut("/reservas/{id}", (int id, Reserva atualizada) => // Rota para atualizar completamente uma reserva pelo ID
        {
            var refItem = Database.Reservas.FirstOrDefault(r => r.Id == id); // Procura a reserva pelo ID
            if (refItem is null)
                return Results.NotFound("Reserva não encontrada."); // Retorna 404 se não achar a reserva

            // Atualiza TODOS os campos da reserva encontrada
            refItem.Id = atualizada.Id;
            refItem.Nome = atualizada.Nome;
            refItem.Telefone = atualizada.Telefone;
            refItem.DataInicio = atualizada.DataInicio;
            refItem.DiasAlugados = atualizada.DiasAlugados;
            refItem.Tamanho = atualizada.Tamanho;
            refItem.NomeLocal = atualizada.NomeLocal;
            refItem.ValorTotal = atualizada.ValorTotal;
            refItem.Descricao = atualizada.Descricao;
            refItem.Observacoes = atualizada.Observacoes;

            return Results.Ok(refItem); // Retorna 200 com a reserva atualizada
        });
    }
}
