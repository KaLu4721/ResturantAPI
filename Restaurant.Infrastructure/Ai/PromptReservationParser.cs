using System.Text.Json;
using Microsoft.Extensions.AI;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;
using Restaurant.Application.Reservations.FromText;

namespace Restaurant.Infrastructure.Ai;

// Prvi pristup: JSON format je opisan rečima, a model može i da ga ne ispoštuje.
// Namerno nema čišćenja odgovora ni ponovnih pokušaja, jer merimo koliko često ovo ne uspe.
public class PromptReservationParser : IReservationParser
{
    private const string JsonFormat = """
        Vrati samo JSON u ovom obliku:
        {
          "GuestName": string ili null,
          "PartySize": broj ili null,
          "Date": string ili null,
          "Time": string ili null
        }
        """;

    private readonly IChatClient _chatClient;
    private readonly TimeProvider _timeProvider;

    public PromptReservationParser(IChatClient chatClient, TimeProvider timeProvider)
    {
        _chatClient = chatClient;
        _timeProvider = timeProvider;
    }

    public async Task<ReservationParseResult> ParseAsync(string text, CancellationToken cancellationToken)
    {
        // Tekst gosta je posebna poruka, nikad spojen sa našim instrukcijama.
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, ReservationPrompt.BuildInstructions(_timeProvider) + "\n\n" + JsonFormat),
            new(ChatRole.User, text)
        };

        string rawResponse;
        try
        {
            var response = await _chatClient.GetResponseAsync(messages, ReservationPrompt.CreateOptions(), cancellationToken);
            rawResponse = response.Text;
        }
        catch (HttpRequestException exception)
        {
            throw new ModelUnavailableException("Jezički model trenutno nije dostupan.", exception);
        }

        try
        {
            return new ReservationParseResult(rawResponse, JsonSerializer.Deserialize<ReservationDraft>(rawResponse));
        }
        catch (JsonException)
        {
            return new ReservationParseResult(rawResponse, Draft: null);
        }
    }
}
