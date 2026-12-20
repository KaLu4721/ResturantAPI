using Microsoft.Extensions.AI;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;
using Restaurant.Application.Reservations.FromText;

namespace Restaurant.Infrastructure.Ai;

// Drugi pristup: format nije opisan rečima. Iz tipa ReservationDraft nastaje JSON šema,
// koja se šalje uz zahtev, pa Ollama ograničava odgovor na taj oblik.
public class StructuredReservationParser : IReservationParser
{
    private readonly IChatClient _chatClient;
    private readonly TimeProvider _timeProvider;

    public StructuredReservationParser(IChatClient chatClient, TimeProvider timeProvider)
    {
        _chatClient = chatClient;
        _timeProvider = timeProvider;
    }

    public async Task<ReservationParseResult> ParseAsync(string text, CancellationToken cancellationToken)
    {
        // Iste instrukcije kao u prvom pristupu, samo bez opisa JSON formata.
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, ReservationPrompt.BuildInstructions(_timeProvider)),
            new(ChatRole.User, text)
        };

        try
        {
            var response = await _chatClient.GetResponseAsync<ReservationDraft>(
                messages, ReservationPrompt.CreateOptions(), cancellationToken: cancellationToken);

            // Šema ne garantuje uspeh (npr. prekinut odgovor), pa i ovde parsiranje može da ne uspe.
            response.TryGetResult(out var draft);
            return new ReservationParseResult(response.Text, draft);
        }
        catch (HttpRequestException exception)
        {
            throw new ModelUnavailableException("Jezički model trenutno nije dostupan.", exception);
        }
    }
}
