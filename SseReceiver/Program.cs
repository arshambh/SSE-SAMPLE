using System.Net.Http;
using System.Net.ServerSentEvents;

// SSE server address (the same as configured in SseSender)
var sseUrl = "http://localhost:7248/sse";

Console.WriteLine($"Connecting to SSE at: {sseUrl}");

using HttpClient client = new();
client.Timeout = Timeout.InfiniteTimeSpan; // Long-lived connection

try
{
    // Get the raw stream from the server
    await using var stream = await client.GetStreamAsync(sseUrl);

    Console.WriteLine("✅ Connected to server, listening for events...\n(Press Ctrl+C to exit)");

    // SseParser parses the stream according to the text/event-stream standard
    await foreach (var item in SseParser.Create(stream).EnumerateAsync())
    {
        // item.Data is the text from data: ...
        Console.WriteLine($"📥 Message received: {item.Data}");

        // If needed, you can also access item.EventType, item.EventId, item.ReconnectionInterval
        // Console.WriteLine($"EventType: {item.EventType}, Id: {item.EventId}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}

Console.WriteLine("Receiver program terminated.");