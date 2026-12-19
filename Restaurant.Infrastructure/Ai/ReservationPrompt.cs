using System.Globalization;
using Microsoft.Extensions.AI;

namespace Restaurant.Infrastructure.Ai;

// Ono što je zajedničko za oba parsera, da bi poređenje bilo pošteno.
public static class ReservationPrompt
{
    // Temperatura 0: model uvek bira najverovatniju reč, pa su odgovori ponovljivi.
    public static ChatOptions CreateOptions()
    {
        return new ChatOptions { Temperature = 0 };
    }

    public static string BuildInstructions(TimeProvider timeProvider)
    {
        // Model ne zna koji je danas dan, a bez toga ne može da izračuna "sutra" i "u petak".
        var today = timeProvider.GetLocalNow();
        var dayOfWeek = today.ToString("dddd", CultureInfo.GetCultureInfo("sr-Latn-RS"));
        var date = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        return $"""
            Iz poruke gosta restorana izdvoj podatke za rezervaciju stola.
            Danas je {dayOfWeek}, {date}.

            Podaci:
            - GuestName: ime ili prezime na koje je rezervacija
            - PartySize: broj osoba, kao ceo broj
            - Date: datum rezervacije u obliku yyyy-MM-dd
            - Time: vreme rezervacije u obliku HH:mm

            Ako neki podatak nije naveden u poruci, za njega vrati null. Ništa ne izmišljaj.
            Ako navedeni datum ne postoji u kalendaru, prepiši ga kako je naveden i ne ispravljaj ga.
            """;
    }
}
