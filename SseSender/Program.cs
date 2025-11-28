using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// For simplicity, we listen on HTTP on port 7248
app.Urls.Add("http://localhost:7248");

// SSE endpoint
app.MapGet("/sse", (CancellationToken cancellationToken) =>
{
    Console.WriteLine("🔌  New client connected to /sse.");

    // Generate an infinite stream of strings
    async IAsyncEnumerable<string> Stream([EnumeratorCancellation] CancellationToken ct)
    {
        var counter = 0;

        while (!ct.IsCancellationRequested)
        {
            counter++;
            var message = $"Message {counter} - {DateTime.Now:HH:mm:ss}";
            Console.WriteLine($"➡️  Sending: {message}");

            yield return message;

            // Every one second
            await Task.Delay(TimeSpan.FromSeconds(1), ct);
        }
    }

    // Send stream as SSE
    return TypedResults.ServerSentEvents(Stream(cancellationToken), eventType: "message");
});

app.Run();