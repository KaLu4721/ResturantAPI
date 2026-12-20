using System.Diagnostics;
using System.Text;
using FluentValidation;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OllamaSharp;
using Restaurant.Application.Interfaces;
using Restaurant.Application.Reservations;
using Restaurant.Application.Reservations.FromText;
using Restaurant.Experiment;
using Restaurant.Infrastructure.Ai;

const int Repetitions = 3;

Console.OutputEncoding = Encoding.UTF8;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();
var model = configuration["Ollama:Model"]!;

var timeProvider = new FixedTimeProvider();
var chatClient = new OllamaApiClient(new Uri(configuration["Ollama:Url"]!), model);
var validator = new CreateReservationCommandValidator(timeProvider);

var parsers = new Dictionary<string, IReservationParser>
{
    [ParserModes.Prompt] = new PromptReservationParser(chatClient, timeProvider),
    [ParserModes.Structured] = new StructuredReservationParser(chatClient, timeProvider)
};

// Zagrevanje: prvi poziv učitava model u memoriju, pa bi iskrivio trajanje. Ne ulazi u rezultate.
Console.WriteLine($"Model: {model}. Zagrevanje...");
await parsers[ParserModes.Prompt].ParseAsync("Dobar dan", CancellationToken.None);

var measurements = new List<Measurement>();
var csv = new StringBuilder();
csv.AppendLine("Approach,TextNumber,Repetition,RawResponse,Parsed,Valid,Correct,DurationMs,Model");

foreach (var (approach, parser) in parsers)
{
    foreach (var testCase in TestCase.All)
    {
        for (var repetition = 1; repetition <= Repetitions; repetition++)
        {
            // Meri se samo poziv parsera: model i čitanje njegovog odgovora.
            var stopwatch = Stopwatch.StartNew();
            var result = await parser.ParseAsync(testCase.Text, CancellationToken.None);
            stopwatch.Stop();

            var parsed = result.Draft is not null;
            var valid = false;
            var correct = false;

            if (result.Draft is not null)
            {
                var (command, errorFields) = Check(result.Draft);
                valid = errorFields.Count == 0;
                correct = testCase.IsCorrect(result.Draft, command, errorFields);
            }

            measurements.Add(new Measurement(approach, parsed, valid, correct, stopwatch.ElapsedMilliseconds));
            csv.AppendLine(string.Join(",",
                approach, testCase.Number, repetition, Quote(result.RawResponse),
                parsed, valid, correct, stopwatch.ElapsedMilliseconds, model));

            Console.WriteLine(
                $"{approach} | tekst {testCase.Number} | {repetition}. put | parsirano: {parsed} | "
                + $"validno: {valid} | tačno: {correct} | {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}

await SaveAsync("results.csv", csv);

Console.WriteLine();
Console.WriteLine($"{"Pristup",-12}{"Poziva",8}{"Parsirano",12}{"Validno",10}{"Tačno",8}{"Prosek ms",12}");
foreach (var group in measurements.GroupBy(m => m.Approach))
{
    Console.WriteLine(
        $"{group.Key,-12}{group.Count(),8}{group.Count(m => m.Parsed),12}{group.Count(m => m.Valid),10}"
        + $"{group.Count(m => m.Correct),8}{group.Average(m => m.DurationMs),12:F0}");
}

// Dodatni ogled, van 30 poziva: šta model upiše za broj gostiju kad šema ne dozvoljava null?
var textWithoutPartySize = TestCase.All.Single(t => t.Number == 4).Text;
var strictCsv = new StringBuilder();
strictCsv.AppendLine("Repetition,RawResponse,Model");

Console.WriteLine();
Console.WriteLine($"Dodatni ogled (StrictReservationDraft): {textWithoutPartySize}");
for (var repetition = 1; repetition <= Repetitions; repetition++)
{
    var messages = new List<ChatMessage>
    {
        new(ChatRole.System, ReservationPrompt.BuildInstructions(timeProvider)),
        new(ChatRole.User, textWithoutPartySize)
    };
    var response = await chatClient.GetResponseAsync<StrictReservationDraft>(messages, ReservationPrompt.CreateOptions());

    strictCsv.AppendLine(string.Join(",", repetition, Quote(response.Text), model));
    Console.WriteLine($"{repetition}. put: {response.Text}");
}

await SaveAsync("results-strict.csv", strictCsv);

// UTF-8 sa BOM oznakom, da bi Excel ispravno prikazao č, ć, š, ž i đ.
static async Task SaveAsync(string fileName, StringBuilder content)
{
    var path = Path.GetFullPath(fileName);
    await File.WriteAllTextAsync(path, content.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    Console.WriteLine($"Rezultati: {path}");
}

// Isti put kao u API-ju: mapper, pa validator. Samo bez upisa u bazu.
(CreateReservationCommand? Command, List<string> ErrorFields) Check(ReservationDraft draft)
{
    try
    {
        var command = ReservationDraftMapper.ToCommand(draft);
        var errors = validator.Validate(command).Errors;
        return (command, errors.Select(e => e.PropertyName).Distinct().ToList());
    }
    catch (ValidationException exception)
    {
        return (null, exception.Errors.Select(e => e.PropertyName).Distinct().ToList());
    }
}

// Odgovor modela ima zareze, navodnike i nove redove, pa mora pod navodnike.
static string Quote(string value)
{
    return "\"" + value.Replace("\"", "\"\"") + "\"";
}
