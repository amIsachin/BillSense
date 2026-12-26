using BillSense.Application.Chat;
using Microsoft.SemanticKernel.ChatCompletion;

namespace BillSense.AI.Chat;

internal class AssistantService(IChatCompletionService chatCompletionService) : IAssistantService
{
    public async Task<string> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        ChatHistory chatHistory = new ChatHistory();
        chatHistory.AddUserMessage(question);

        var result = await chatCompletionService.GetChatMessageContentAsync(chatHistory, cancellationToken: cancellationToken);
        return result.Content ?? string.Empty;
    }
}
