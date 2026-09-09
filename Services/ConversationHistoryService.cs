using BankingFraudAI.Models;

namespace BankingFraudAI.Services;

public sealed class ConversationHistoryService
{
    private readonly List<ChatMessage> _messages = new();

    public IReadOnlyList<ChatMessage> Messages =>
        _messages.AsReadOnly();

    public PendingClarification? PendingClarification { get; private set; }

    public void AddUserMessage(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return;
        }

        _messages.Add(
            new ChatMessage(
                "user",
                content.Trim()));
    }

    public void AddAssistantMessage(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return;
        }

        _messages.Add(
            new ChatMessage(
                "assistant",
                content.Trim()));
    }

    public IReadOnlyList<ChatMessage> GetRecentMessages(
        int maxMessages = 6)
    {
        return _messages
            .TakeLast(maxMessages)
            .ToList();
    }

    public void SetPendingClarification(
        string originalQuestion,
        string clarificationQuestion)
    {
        PendingClarification =
            new PendingClarification(
                originalQuestion,
                clarificationQuestion);
    }

    public void ClearPendingClarification()
    {
        PendingClarification = null;
    }

    public void Clear()
    {
        _messages.Clear();
        PendingClarification = null;
    }
}