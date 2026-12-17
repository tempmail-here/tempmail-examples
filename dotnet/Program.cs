using System.Net;
using System.Net.Http.Json;
using TempMail.Here;

if (args is not ([] or ["--live"]))
{
    Console.Error.WriteLine("Expected no arguments or --live");
    return 1;
}

bool live = args.Length > 0;
var inbox = live ? Environment.GetEnvironmentVariable("TEMPMAIL_INBOX_ID") : "12";
var key = live ? Environment.GetEnvironmentVariable("TEMPMAIL_KEY") : "offline";
if (string.IsNullOrEmpty(inbox) || string.IsNullOrEmpty(key))
{
    Console.Error.WriteLine("Set TEMPMAIL_KEY and TEMPMAIL_INBOX_ID.");
    return 1;
}

try
{
    using var client = new TempMailClient(key, live ? null : new SamplePages());
    string? before = null;
    int total = 0;
    for (int i = 0; i < 2; i++)
    {
        var page = await client.ListMessagesAsync(inbox, before);
        total += page.Items.Length;
        before = page.Next;
        if (before is null) break;
    }
    Console.WriteLine($"{total}{(before is null ? "" : "+")} messages");
    return 0;
}
catch (ApiException error)
{
    Console.Error.WriteLine($"{error.Status} {error.Code}");
    return 1;
}
catch (Exception error) when (error is ArgumentException or HttpRequestException or TimeoutException or InvalidDataException)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

sealed class SamplePages : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        int last = request.RequestUri!.Query switch
        {
            "" => 26,
            "?before=26" => 1,
            _ => throw new InvalidOperationException("Unexpected cursor")
        };
        var items = Enumerable.Range(last, 25).Reverse().Select(id => new Summary
        {
            Id = id.ToString(),
            ReceivedAt = DateTimeOffset.UnixEpoch.AddSeconds(id),
            Sender = null, Subject = null, RawSize = null, HasAttachments = null
        });
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { requestId = Guid.Empty, items, next = last.ToString() })
        });
    }
}
