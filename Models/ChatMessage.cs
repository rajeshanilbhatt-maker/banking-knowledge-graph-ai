namespace BankingFraudAI.Models;

public sealed record ChatMessage(
    string Role,
    string Content);