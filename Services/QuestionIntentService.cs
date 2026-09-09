namespace BankingFraudAI.Services;

public sealed class QuestionIntentService
{
    private static readonly string[] AmbiguousRankingPhrases =
    {
        "best customer",
        "top customer",
        "most valuable customer",
        "best client",
        "top client",
        "most valuable client"
    };

    private static readonly string[] SupportedCriteria =
    {
        "most transactions",
        "highest number of transactions",
        "maximum number of transactions",
        "most accounts",
        "highest number of accounts",
        "maximum number of accounts",
        "most beneficiaries",
        "highest number of beneficiaries",
        "most alerts",
        "highest number of alerts",
        "most fraud alerts"
    };

    public bool RequiresCustomerRankingClarification(
        string question)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return false;
        }

        var normalized =
            question.Trim().ToLowerInvariant();

        var containsRankingPhrase =
            AmbiguousRankingPhrases.Any(
                normalized.Contains);

        if (!containsRankingPhrase)
        {
            return false;
        }

        var containsSupportedCriteria =
            SupportedCriteria.Any(
                normalized.Contains);

        return !containsSupportedCriteria;
    }

    public string BuildCustomerRankingClarification()
    {
        return
            "On what basis should I identify the best customer? " +
            "For example, most transactions, most accounts, " +
            "most beneficiaries, or most fraud alerts.";
    }
}