using System.Text.Json;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Options;
using OpenAI.Chat;
using spring2026_Project3_jkwest2.Models;
using spring2026_Project3_jkwest2.Options;

namespace spring2026_Project3_jkwest2.Services;

public class EntertainmentAiService : IEntertainmentAiService
{
    private readonly AiFoundryOptions _options;

    public EntertainmentAiService(IOptions<AiFoundryOptions> options)
    {
        _options = options.Value;
    }

    public async Task<IReadOnlyList<string>> GenerateMovieReviewsAsync(
        Movie movie,
        IEnumerable<string> actorNames,
        CancellationToken cancellationToken = default)
    {
        var castList = string.Join(", ", actorNames.DefaultIfEmpty("No cast data available"));
        var prompt =
            "Create exactly 5 original audience-style reviews for the movie below.\n" +
            "Return valid JSON only, with no markdown and no extra commentary.\n" +
            "Use this exact shape:\n" +
            "{\n" +
            "  \"items\": [\"review 1\", \"review 2\", \"review 3\", \"review 4\", \"review 5\"]\n" +
            "}\n\n" +
            $"Movie title: {movie.Title}\n" +
            $"Genre: {movie.Genre}\n" +
            $"Release year: {movie.ReleaseYear}\n" +
            $"Cast: {castList}\n\n" +
            "Each review should be 1-2 sentences and sound like a different person.";

        return await CompleteListRequestAsync(prompt, expectedCount: 5, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GenerateActorTweetsAsync(
        Actor actor,
        IEnumerable<string> movieTitles,
        CancellationToken cancellationToken = default)
    {
        var titles = string.Join(", ", movieTitles.DefaultIfEmpty("No movies listed"));
        var prompt =
            "Create exactly 10 fictional social-media posts about the actor below.\n" +
            "Return valid JSON only, with no markdown and no extra commentary.\n" +
            "Use this exact shape:\n" +
            "{\n" +
            "  \"items\": [\"tweet 1\", \"tweet 2\", \"tweet 3\", \"tweet 4\", \"tweet 5\", \"tweet 6\", \"tweet 7\", \"tweet 8\", \"tweet 9\", \"tweet 10\"]\n" +
            "}\n\n" +
            $"Actor name: {actor.Name}\n" +
            $"Gender: {actor.Gender}\n" +
            $"Age: {actor.Age}\n" +
            $"Related movies: {titles}\n\n" +
            "Make the posts feel like short tweets from different fans or critics.\n" +
            "Keep each post under 240 characters.";

        return await CompleteListRequestAsync(prompt, expectedCount: 10, cancellationToken);
    }

    private async Task<IReadOnlyList<string>> CompleteListRequestAsync(
        string prompt,
        int expectedCount,
        CancellationToken cancellationToken)
    {
        EnsureConfigured();

        var client = new AzureOpenAIClient(
            new Uri(_options.Endpoint),
            new AzureKeyCredential(_options.ApiKey));

        var chatClient = client.GetChatClient(_options.DeploymentName);
        var messages = new ChatMessage[]
        {
            new SystemChatMessage("You are a precise JSON generator for a movie and actor database website."),
            new UserChatMessage(prompt)
        };

        var completion = await chatClient.CompleteChatAsync(messages, cancellationToken: cancellationToken);
        var payload = ExtractTextPayload(completion.Value);
        var items = ParseItems(payload);

        if (items.Count != expectedCount)
        {
            throw new InvalidOperationException($"The AI returned {items.Count} items instead of {expectedCount}.");
        }

        return items;
    }

    private static string ExtractTextPayload(ChatCompletion completion)
    {
        return string.Concat(completion.Content.Select(part => part.Text)).Trim();
    }

    private static List<string> ParseItems(string payload)
    {
        try
        {
            using var document = JsonDocument.Parse(payload);
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                return document.RootElement
                    .EnumerateArray()
                    .Select(element => element.GetString())
                    .Where(text => !string.IsNullOrWhiteSpace(text))
                    .Cast<string>()
                    .ToList();
            }

            if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var propertyName in new[] { "items", "reviews", "tweets" })
                {
                    if (document.RootElement.TryGetProperty(propertyName, out var property)
                        && property.ValueKind == JsonValueKind.Array)
                    {
                        return property.EnumerateArray()
                            .Select(element => element.GetString())
                            .Where(text => !string.IsNullOrWhiteSpace(text))
                            .Cast<string>()
                            .ToList();
                    }
                }
            }
        }
        catch (JsonException)
        {
            var start = payload.IndexOf('[');
            var end = payload.LastIndexOf(']');
            if (start >= 0 && end > start)
            {
                var arrayPayload = payload[start..(end + 1)];
                return JsonSerializer.Deserialize<List<string>>(arrayPayload) ?? [];
            }
        }

        throw new InvalidOperationException("The AI response could not be parsed into a JSON list.");
    }

    private void EnsureConfigured()
    {
        if (string.IsNullOrWhiteSpace(_options.Endpoint)
            || string.IsNullOrWhiteSpace(_options.ApiKey)
            || string.IsNullOrWhiteSpace(_options.DeploymentName))
        {
            throw new InvalidOperationException(
                "Add the Azure AI Foundry endpoint, API key, and deployment name with the secrets manager before loading AI results.");
        }
    }
}
