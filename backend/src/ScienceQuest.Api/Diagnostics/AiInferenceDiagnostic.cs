using System.Diagnostics;
using ScienceQuest.Application.Abstractions;

namespace ScienceQuest.Api.Diagnostics;

public static class AiInferenceDiagnostic
{
    public static async Task<int> RunAsync(
        ILlmClient llmClient,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine("ScienceQuest AI - Inference Diagnostic");
        Console.WriteLine("Starting inference test...");

        const string systemPrompt = """
            Sei un tutor scientifico per uno studente italiano
            di 14 anni, del primo biennio di un istituto tecnico.

            Rispondi in italiano.
            Non risolvere esercizi assegnati.
            Fornisci spiegazioni chiare e sintetiche.
            """;

        const string userPrompt = """
            Individua tre prerequisiti fondamentali
            per comprendere le equazioni di primo grado.

            Per ciascuno spiega brevemente perché è necessario.
            """;

        var stopwatch = Stopwatch.StartNew();

        try
        {
            var response = await llmClient.CompleteAsync(
                systemPrompt,
                userPrompt,
                cancellationToken);

            stopwatch.Stop();

            if (string.IsNullOrWhiteSpace(response))
            {
                Console.Error.WriteLine(
                    "INFERENCE FAILED: Empty response.");

                return 1;
            }

            Console.WriteLine("Inference: SUCCESS");
            Console.WriteLine("Response received: YES");
            Console.WriteLine(
                $"Elapsed: {stopwatch.ElapsedMilliseconds} ms");

            // Non registriamo il contenuto completo
            // della risposta nei log.
            Console.WriteLine(
                $"Response length: {response.Length}");

            return 0;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            Console.Error.WriteLine(
                $"Inference FAILED: {ex.GetType().Name}");

            Console.Error.WriteLine(
                $"Elapsed: {stopwatch.ElapsedMilliseconds} ms");

            // Solo diagnostica: evitare dettagli sensibili nei log.
            return 1;
        }
    }
}