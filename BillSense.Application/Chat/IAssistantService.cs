namespace BillSense.Application.Chat;

public interface IAssistantService
{
    public IAsyncEnumerable<string> StreamAsync(IReadOnlyList<ChatTurn> turns, CancellationToken cancellationToken = default);
}
