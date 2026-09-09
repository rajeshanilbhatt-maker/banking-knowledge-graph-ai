using BankingFraudAI.Models;

namespace BankingFraudAI.Services;

public sealed class TokenUsageService
{
    private readonly List<TokenUsage> _usage = [];

    public IReadOnlyList<TokenUsage> Usage =>
        _usage;

    public void Add(
        int historyMessageCount,
        int inputTokens,
        int outputTokens)
    {
        var requestNumber =
            _usage.Count + 1;

        _usage.Add(
            new TokenUsage(
                requestNumber,
                historyMessageCount,
                inputTokens,
                outputTokens));
    }

    public void PrintLatest()
    {
        var latest =
            _usage.LastOrDefault();

        if (latest is null)
        {
            return;
        }

        Console.WriteLine();

        Console.WriteLine(
            "==========================================");

        Console.WriteLine(
            " TOKEN USAGE");

        Console.WriteLine(
            "==========================================");

        Console.WriteLine(
            $"Request number:       {latest.RequestNumber}");

        Console.WriteLine(
            $"History messages:     {latest.HistoryMessageCount}");

        Console.WriteLine(
            $"Input tokens:         {latest.InputTokens}");

        Console.WriteLine(
            $"Output tokens:        {latest.OutputTokens}");

        Console.WriteLine(
            $"Total tokens:         {latest.TotalTokens}");

        Console.WriteLine(
            "==========================================");
    }

    public void PrintSummary()
    {
        Console.WriteLine();

        Console.WriteLine(
            "==========================================");

        Console.WriteLine(
            " TOKEN USAGE SUMMARY");

        Console.WriteLine(
            "==========================================");

        foreach (var item in _usage)
        {
            Console.WriteLine(
                $"Request {item.RequestNumber}: " +
                $"History={item.HistoryMessageCount}, " +
                $"Input={item.InputTokens}, " +
                $"Output={item.OutputTokens}, " +
                $"Total={item.TotalTokens}");
        }

        Console.WriteLine(
            "==========================================");
    }
}