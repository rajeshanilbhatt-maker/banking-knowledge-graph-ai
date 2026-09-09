namespace BankingFraudAI.Models;

public sealed record TokenUsage(
    int RequestNumber,
    int HistoryMessageCount,
    int InputTokens,
    int OutputTokens)
{
    public int TotalTokens =>
        InputTokens + OutputTokens;
}