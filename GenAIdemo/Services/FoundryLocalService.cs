using HealthGenAIDemo.Models;
using Microsoft.Extensions.Options;
using System.ClientModel;
using OpenAI;
using OpenAI.Chat;

namespace HealthGenAIDemo.Services;

public class FoundryLocalService
{
    private readonly LlmSettings _settings;

    public FoundryLocalService(IOptions<LlmSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task<string> GenerateAsync(string prompt)
    {

        var client = new OpenAIClient(
    new ApiKeyCredential(_settings.ApiKey),
    new OpenAIClientOptions
    {
        Endpoint = new Uri(_settings.BaseUrl)
    });

        ChatClient chatClient = client.GetChatClient(_settings.ModelName);

        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(
                "You are a safe health-data analysis assistant. " +
                "Use only the provided facts. " +
                "Do not diagnose disease. " +
                "Do not prescribe medicine. " +
                "Always end with: This is not medical advice."
            ),
            new UserChatMessage(prompt)
        };

        var response = await chatClient.CompleteChatAsync(messages);
        return response.Value.Content[0].Text;
    }
}