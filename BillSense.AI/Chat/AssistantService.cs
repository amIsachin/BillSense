using BillSense.Application.Chat;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace BillSense.AI.Chat;

internal class AssistantService(IChatCompletionService chatCompletionService) : IAssistantService
{
    public async Task<string> AskAsync(IReadOnlyList<ChatTurn> turns, CancellationToken cancellationToken = default)
    {
        ChatHistory chatHistory = new ChatHistory("You are BillSense, a helpful invoice assistant. Keep answers short.");
        foreach (var item in turns)
        {
            if (item.Role == "user")
            {
                chatHistory.AddUserMessage(item.Text);
            }
            else
            {
                chatHistory.AddAssistantMessage(item.Text);
            }
        }

        var settings = new OpenAIPromptExecutionSettings
        {
            MaxTokens = 1000,
        };

        var result = await chatCompletionService.GetChatMessageContentAsync(chatHistory, settings, cancellationToken: cancellationToken);
        return result.Content ?? string.Empty;
    }
}
