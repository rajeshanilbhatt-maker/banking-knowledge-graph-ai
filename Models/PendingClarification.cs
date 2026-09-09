namespace BankingFraudAI.Models;

public sealed record PendingClarification(
    string OriginalQuestion,
    string ClarificationQuestion);