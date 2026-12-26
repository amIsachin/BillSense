namespace BillSense.Application.Chat;

public interface IAssistantService
{
    public Task<string> AskAsync(IReadOnlyList<ChatTurn> turns, CancellationToken cancellationToken = default);
}
