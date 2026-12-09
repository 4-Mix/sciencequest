using Azure.AI.OpenAI;
using Azure.Identity;
using OpenAI.Chat;
using ScienceQuest.Application.Abstractions;

namespace ScienceQuest.Infrastructure.AI;

public sealed class AzureOpenAiClient : ILlmClient
{
    private readonly ChatClient _chatClient;

    public AzureOpenAiClient(
        string endpoint,
        string deploymentName)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
            throw new ArgumentException(
                "AI endpoint is required.");

        if (string.IsNullOrWhiteSpace(deploymentName))
            throw new ArgumentException(
                "AI deployment name is required.");

        var credential = new ManagedIdentityCredential();

        var azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            credential);

        _chatClient = azureClient.GetChatClient(
            deploymentName);
    }

    public async Task<string> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(userPrompt)
        };

        var options = new ChatCompletionOptions
        {
            MaxOutputTokenCount = 1000
        };

        var response = await _chatClient
            .CompleteChatAsync(
                messages,
                options,
                cancellationToken);

        var completion = response.Value;

        return string.Join(
            "\n",
            completion.Content
                .Where(part => !string.IsNullOrEmpty(part.Text))
                .Select(part => part.Text));
    }
}