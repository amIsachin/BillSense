namespace BillSense.Application.Chat;

public interface IAssistantService
{
    public Task<string> AskAsync(string question, CancellationToken cancellationToken = default);
}
